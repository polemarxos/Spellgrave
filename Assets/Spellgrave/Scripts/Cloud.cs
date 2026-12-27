using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>
    /// Cloud save with an account: user name, password and a recovery key that is shown once, like the other games.
    /// The progress is sealed on this computer before it leaves it. It is sent when something changed, and when the game closes.
    /// If another computer saved in the meantime, the newer progress is loaded, or the player chooses when both changed.
    /// </summary>
    public class Cloud : MonoBehaviour
    {
        [Serializable] class Blob { public int v = 1; public long t; public string s; }
        public class Copy { public long t; public string text; public int souls, items, wins; }
        public enum Step { Out, Create, SignIn, Recover, Key, Choose, In, Delete }
        public static Cloud I; public Step step; public string status, key; public bool busy; public Copy found; public string user = "", pass = "", pass2 = "", rec = ""; string pendUser; byte[] pendKey; float next, retry = 20; bool started, quitting, quitDone, look, ask; long looked; float touched; readonly ConcurrentQueue<Action> main = new ConcurrentQueue<Action>();
        public static bool Off; public static string User => PlayerPrefs.GetString("acct_user", ""); static byte[] Key { get { try { var s = PlayerPrefs.GetString("acct_key", ""); return s.Length > 0 ? Convert.FromBase64String(s) : null; } catch (FormatException) { return null; } } } public static bool In => User.Length > 0 && Key != null; public static long At => long.TryParse(PlayerPrefs.GetString("cloud_t", "0"), out var t) ? t : 0; static string Sig { get => PlayerPrefs.GetString("cloud_sig", ""); set => PlayerPrefs.SetString("cloud_sig", value); }
        static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        void Awake() { I = this; version = Application.version; step = In ? Step.In : Step.Out; if (!Off && !Application.isMobilePlatform) Application.wantsToQuit += Quit; } void OnDestroy() => Application.wantsToQuit -= Quit;

        // ---- the progress as text ----
        public static string Pack() { var b = new StringBuilder(); foreach (var k in Pref.Keys()) { if (!PlayerPrefs.HasKey(k)) continue; if (k.StartsWith("gear")) b.Append(k).Append("\ts\t").Append(PlayerPrefs.GetString(k)).Append('\n'); else b.Append(k).Append("\ti\t").Append(PlayerPrefs.GetInt(k)).Append('\n'); } return b.ToString(); }
        public static void Unpack(string t) { foreach (var k in Pref.Keys()) PlayerPrefs.DeleteKey(k); var ok = new HashSet<string>(Pref.Keys()); foreach (var l in t.Split('\n')) { var p = l.Split('\t'); if (p.Length != 3 || !ok.Contains(p[0])) continue; if (p[1] == "s") PlayerPrefs.SetString(p[0], p[2]); else if (int.TryParse(p[2], out int v)) PlayerPrefs.SetInt(p[0], v); } PlayerPrefs.Save(); Bag.Forget(); }
        /// <summary>Which progress this is, without what changes by just looking around in the menu.</summary>
        static string Sign(string t) { var b = new StringBuilder(); foreach (var l in t.Split('\n')) { if (l.StartsWith("cls\t") || l.StartsWith("map\t") || l.StartsWith("diff\t") || l.StartsWith("gnew") || l.StartsWith("tips")) continue; b.Append(l).Append('\n'); } using (var h = System.Security.Cryptography.SHA256.Create()) return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(b.ToString()))); }
        public static Copy Look(string text, long t) { var c = new Copy { t = t, text = text }; foreach (var l in text.Split('\n')) { var p = l.Split('\t'); if (p.Length != 3) continue; if (p[0] == "souls") int.TryParse(p[2], out c.souls); else if (p[0].StartsWith("gear")) c.items += p[2].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length; else if (p[0].StartsWith("w2_") && int.TryParse(p[2], out int w)) c.wins += w; } return c; }
        static bool Empty(Copy c) => c.items == 0 && c.wins == 0 && c.souls < 50;

        // ---- work off the main thread ----
        void Run(string say, Func<Action> work, bool quiet = false) { if (busy) return; busy = true; if (!quiet) status = say; new Thread(() => { Action done; try { done = work(); } catch (Exception e) { string m = e.Message; done = () => { status = quiet ? (e is CloudNet.Offline ? "Offline. Your progress will be saved when the connection is back." : m) : m; next = Time.unscaledTime + 60; }; } main.Enqueue(() => { busy = false; done?.Invoke(); }); }) { IsBackground = true, Name = "cloud" }.Start(); }
        void Update()
        {
            while (main.TryDequeue(out var a)) a(); if (Off || !In) return; var g = Game.I;
            if (Input.anyKey || Input.touchCount > 0 || (Input.mousePosition - mouse).sqrMagnitude > 4) { mouse = Input.mousePosition; if (Time.unscaledTime - touched > 40) Look(); touched = Time.unscaledTime; }
            if (step == Step.Choose) { if (g.mode != Mode.Menu) ask = true; else if (ask && g.page == Page.None && !g.settings && !Story.On) { ask = false; g.page = Page.Account; } return; } // nothing is saved until he has chosen, so ask again after every night
            if (busy || step == Step.Key || Time.unscaledTime < next) return; bool night = g.mode == Mode.Play || g.mode == Mode.Pick; if (night && !look) return; bool dirty = Sign(Pack()) != Sig; if (night && dirty) { look = false; return; } next = Time.unscaledTime + 10;
            if (!started || look || dirty) Sync();
        }
        Vector3 mouse;
        /// <summary>Somebody came back to the game, or starts a night: has another device saved in the meantime?</summary>
        public void Look() { if (Off || !In || Now - looked < 15000) return; look = true; next = 0; }

        // ---- the progress that was not chosen stays on this device ----
        static Copy old; static string oldOf; /// <summary>The other progress from the last choice, or null.</summary>
        public static Copy Old { get { if (oldOf == User) return old; oldOf = User; old = null; var p = PlayerPrefs.GetString("cloud_old", "").Split(new[] { '\n' }, 3); if (p.Length == 3 && p[0] == User && long.TryParse(p[1], out var t)) old = Look(p[2], t); return old; } }
        static void Keep(string text, long t) { if (Empty(Look(text, t))) return; PlayerPrefs.SetString("cloud_old", User + "\n" + t + "\n" + text); PlayerPrefs.Save(); oldOf = null; }
        /// <summary>The two change places, so this can be taken back as well. It is saved to the account by the next look.</summary>
        public void BringBack() { var o = Old; if (busy || o == null) return; Keep(Pack(), Now); Unpack(o.text); Game.I.Reload(); next = 0; status = "The other progress is back. The one you had is kept in its place."; }

        /// <summary>A save that the key doesn't open belongs to a new account with the same name: never write over it.</summary>
        static Copy Open(byte[] k, string json, bool sure = false) { if (json == null) return null; Blob b = null; string t = null; try { b = JsonUtility.FromJson<Blob>(json); t = CloudCrypto.OpenText(k, b.s); } catch (Exception) { } if (t == null) { if (sure) return null; throw new Exception("The save of this account can't be opened. Sign out and sign in again."); } int cut = t.IndexOf('\n'); { var h = t.Substring(0, cut).Split(' '); long by = h.Length > 2 ? Rank(h[2]) : 0, me = Rank(version); if (by > me) throw new Exception("Your account was used with a newer version. Update the game first."); if (by < Rank("1.0.0") && me >= Rank("1.0.0")) return null; /* a save from the beta */ } return Look(t.Substring(cut + 1), b.t); }
        static string Close(byte[] k, string text, long t) => JsonUtility.ToJson(new Blob { t = t, s = CloudCrypto.SealText(k, "spellgrave 2 " + version + "\n" + text) }); static string version = "0"; /// <summary>Which version wrote it, as one number that can be compared.</summary>
        static long Rank(string v) { long n = 0; var p = v.Split('.'); for (int i = 0; i < 3; i++) n = n * 100000 + (i < p.Length && int.TryParse(p[i], out int k) ? k : 0); return n; }

        /// <summary>Looks at the server first, then sends this computer's progress or takes the newer one.</summary>
        public void Sync(bool say = false)
        {
            string u = User, text = Pack(), sig = Sign(text); var k = Key; long at = At; bool dirty = sig != Sig; look = false; looked = Now; string topic = CloudNet.Save(u); Run("Saving", () =>
            {
                using (var net = new CloudNet())
                {
                    var c = Open(k, net.Get(topic)); if (c != null && c.t != at && Sign(c.text) != sig) { if (!dirty || Empty(Look(text, 0))) return () => { if (Sign(Pack()) != sig) { next = 0; status = null; return; } /* he earned or bought something in this second */ Take(c); status = "Loaded the newer progress of your account"; Updater.Note(status); started = true; }; return () => { found = c; step = Step.Choose; started = ask = true; status = null; }; }
                    if (c != null && Sign(c.text) == sig) return () => { Done(c.t, sig); if (say) status = null; }; long t = Now; net.Put(topic, Close(k, text, t)); return () => { Done(t, sig); status = null; };
                }
            }, !say);
        }
        void Done(long t, string sig) { started = true; PlayerPrefs.SetString("cloud_t", t.ToString()); Sig = sig; PlayerPrefs.Save(); }
        void Take(Copy c) { Unpack(c.text); Done(c.t, Sign(Pack())); found = null; var g = Game.I; g.Reload(); }
        void Enter(string u, byte[] k) { PlayerPrefs.SetString("acct_user", u); PlayerPrefs.SetString("acct_key", Convert.ToBase64String(k)); PlayerPrefs.SetString("cloud_t", "0"); Sig = ""; PlayerPrefs.Save(); pass = pass2 = rec = ""; started = false; }
        public void SignOut() { if (busy) return; foreach (var k in new[] { "acct_user", "acct_key", "cloud_t", "cloud_sig" }) PlayerPrefs.DeleteKey(k); PlayerPrefs.Save(); step = Step.Out; status = null; pass = pass2 = rec = ""; }

        // ---- the buttons ----
        bool Name(out string u) { u = CloudCrypto.CleanUser(user); if (CloudCrypto.ValidUser(u) && u == user.Trim().ToLowerInvariant()) return true; status = "User names have 3 to 16 letters (a to z), digits or _"; return false; } bool Twice() { if (pass.Length < 6) { status = "Use a password of at least 6 characters"; return false; } if (pass != pass2) { status = "The two passwords are not the same"; return false; } return true; }
        public void Create()
        {
            if (!Name(out var u) || !Twice()) return; string p = pass, text = Pack(), sig = Sign(text); Run("Creating your account", () =>
            {
                using (var net = new CloudNet()) if (net.Get(CloudNet.Acct(u)) != null) return () => status = "That user name is taken. Try another, or sign in."; var a = CloudCrypto.Create(p, out var k, out var r); long t = Now; string json = JsonUtility.ToJson(a); // key stretching takes a moment, so the line is opened again after it
                using (var net = new CloudNet()) { if (net.Get(CloudNet.Acct(u)) != null) return () => status = "That user name is taken. Try another, or sign in."; net.Put(CloudNet.Acct(u), json); net.Put(CloudNet.Save(u), Close(k, text, t)); } return () => { Enter(u, k); Done(t, sig); key = r; step = Step.Key; status = null; };
            });
        }
        public void SignIn() { if (!Name(out var u)) return; string p = pass; Run("Signing in", () => { using (var net = new CloudNet()) { var a = Account(net, u); if (a == null) return () => status = "There is no account with that name"; var k = CloudCrypto.SignIn(a, p); if (k == null) return () => status = "Wrong password"; return After(net, u, k); } }); }
        public void Recover() { if (!Name(out var u) || !Twice()) return; string p = pass, r = rec; if (CloudCrypto.CleanRecovery(r).Length != 16) { status = "The recovery key has 16 letters and digits"; return; } Run("Checking the recovery key", () => { using (var net = new CloudNet()) { var a = Account(net, u); if (a == null) return () => status = "There is no account with that name"; var n = CloudCrypto.Recover(a, r, p, out var k); if (n == null) return () => status = "That recovery key doesn't belong to this account"; net.Put(CloudNet.Acct(u), JsonUtility.ToJson(n)); return After(net, u, k); } }); }
        static CloudCrypto.Account Account(CloudNet net, string u) { var j = net.Get(CloudNet.Acct(u)); return j == null ? null : JsonUtility.FromJson<CloudCrypto.Account>(j); }
        /// <summary>Signed in: an empty computer takes the account's progress, otherwise the player chooses.</summary>
        Action After(CloudNet net, string u, byte[] k) { var c = Open(k, net.Get(CloudNet.Save(u)), true); return () => { Enter(u, k); var here = Look(Pack(), 0); status = null; step = Step.In; if (c == null) { next = 0; return; } if (Sign(c.text) == Sign(here.text)) { Done(c.t, Sign(c.text)); return; } if (Empty(here)) { Take(c); status = "Your progress is here"; return; } found = c; started = true; step = Step.Choose; }; }
        public void UseCloud() { if (busy || found == null) return; step = Step.In; Keep(Pack(), Now); Take(found); status = "Loaded the progress of your account"; } public void KeepHere() { if (busy || found == null) return; PlayerPrefs.SetString("cloud_t", found.t.ToString()); Sig = ""; Keep(found.text, found.t); found = null; step = Step.In; Sync(true); }
        public void Delete() { string u = User; Run("Deleting your account", () => { using (var net = new CloudNet()) { net.Drop(CloudNet.Save(u)); net.Drop(CloudNet.Acct(u)); } return () => { PlayerPrefs.DeleteKey("cloud_old"); oldOf = null; SignOut(); status = "Your account and its cloud save are deleted. The progress on this " + Phone.Device + " stays."; }; }); }

        /// <summary>The phone puts the game away: save now, without waiting for the next turn.</summary>
        public void Away() { if (Off || !In || busy || step == Step.Choose || step == Step.Key || !started || Sign(Pack()) == Sig) return; Sync(); }

        // ---- closing the game: wait a few seconds for the last save ----
        public static bool Leaving => I && I.quitting; bool Quit() { if (quitDone || !In || step == Step.Choose || busy && !quitting) return true; if (quitting) return false; string text = Pack(), sig = Sign(text); if (sig == Sig || !started) return true; quitting = true; string u = User; var k = Key; long at = At, t = Now; Run("Saving", () => { using (var net = new CloudNet()) { var c = Open(k, net.Get(CloudNet.Save(u))); if (c != null && c.t != at) return () => { }; net.Put(CloudNet.Save(u), Close(k, text, t)); } return () => Done(t, sig); }, true); StartCoroutine(Leave()); return false; }
        System.Collections.IEnumerator Leave() { float end = Time.realtimeSinceStartup + 7; while (busy && Time.realtimeSinceStartup < end) yield return null; quitDone = true; Application.Quit(); }
    }
}
