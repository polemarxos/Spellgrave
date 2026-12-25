using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Plays the game by itself and saves screenshots: -autotest [scenario] -shots [folder].</summary>
    public class AutoTest : MonoBehaviour
    {
        string dir = "."; int errors; Game g;
        static string Arg(string n, string d) { var a = Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == n) return a[i + 1]; return d; }
        IEnumerator Start()
        {
            g = Game.I; dir = Arg("-shots", "."); string sc = Arg("-autotest", "all"); Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors++; }; g.held = true; bool nec = Pref.Necro; UnityEngine.Random.InitState(7); QualitySettings.vSyncCount = 0; QualitySettings.antiAliasing = 2;
            Debug.Log($"[Test] {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height} scenario {sc}"); yield return null; yield return null;
            if (sc == "all" || sc == "menu")
            {
                PlayerPrefs.DeleteAll(); foreach (int i in new[] { 0, 3, 7, 6 }) { g.Select(i); for (int k = 0; k < 90; k++) Tick(1 / 30f); yield return Shot("menu_" + ClassDef.All[i].name.ToLower()); }
                g.Select(3); for (int k = 0; k < 60; k++) Tick(1 / 30f); Hud.Peek = 2; Tick(.01f); yield return Shot("menu_tip"); Hud.Peek = -1; PlayerPrefs.SetInt("souls", 640); foreach (int i in new[] { 0, 1, 2, 5, 9 }) PlayerPrefs.SetInt("up" + i, 1 + i % 4); PlayerPrefs.SetInt("up3", 8); foreach (int i in new[] { 0, 1, 2, 3, 5, 11 }) PlayerPrefs.SetInt("feat" + i, 1); PlayerPrefs.SetInt("open0", 2); PlayerPrefs.SetInt("open1", 1); PlayerPrefs.SetInt("open2", 0); PlayerPrefs.SetInt("charm", 1); for (int i = 0; i < 8; i++) { PlayerPrefs.SetInt("w2_" + i, 3); PlayerPrefs.SetInt("d2_" + i, 1); }
                foreach (int m in new[] { 1, 2 }) { Pref.Map = m; Pref.Diff = 1; for (int i = 0; i < 8; i++) Pref.SetSkin(i, m == 1 ? 1 : 3); g.Scene(); g.Select(m == 1 ? 5 : 1); for (int k = 0; k < 90; k++) Tick(1 / 30f); yield return Shot("menu_map" + m); } for (int i = 0; i < 8; i++) Pref.SetSkin(i, 2); g.Skins(); Tick(.01f); yield return Shot("menu_green"); for (int i = 0; i < 8; i++) Pref.SetSkin(i, 0); g.Skins();
                g.page = Page.Upgrades; Tick(.01f); yield return Shot("upgrades"); g.page = Page.Feats; Tick(.01f); yield return Shot("feats"); g.page = Page.None; yield return Pages(); yield return GearShots(); g.settings = true; Tick(.01f); yield return Shot("settings"); g.settings = false; PlayerPrefs.DeleteAll();
            } Pref.Necro = true;
            if (sc == "all" || sc == "deep") yield return Deep(); if (sc == "deep") { }
            else if (sc == "film") { yield return Film(); }
            else if (sc != "menu") for (int i = 0; i < 8; i++)
            {
                string n = ClassDef.All[i].name.ToLower(); if (sc != "all" && sc != n) continue; int map = int.Parse(Arg("-map", (i % 3).ToString())); g.Play((Cls)i, 500 + i, new Loadout { map = map }); g.sim.god = true; if (sc == "all" && i == 0) { yield return Run(4); yield return Shot(n + "_start"); }
                g.sim.Skip(170, 13); yield return Run(186); yield return Shot(n + "_1"); g.sim.StartEvent(i % 6); yield return Run(g.sim.t + 7 + i % 3 * 3); yield return Shot(n + "_event"); if (i % 3 == 1) { g.sim.queue++; while (g.mode != Mode.Pick) Play1(false); Tick(.4f); yield return Shot(n + "_pick"); Decide(); g.mode = Mode.Pause; Tick(.01f); yield return Shot(n + "_pause"); g.mode = Mode.Play; }
                g.sim.Skip(560, 22); yield return Run(575); yield return Shot(n + "_2"); for (int k = 0; k < 14; k++) Play1(); yield return Shot(n + "_3"); { var w = System.Diagnostics.Stopwatch.StartNew(); double a = 0, b = 0; for (int k = 0; k < 120; k++) { Decide(); g.sim.Bot(); w.Restart(); g.Step(1 / 60f); a += w.Elapsed.TotalMilliseconds; w.Restart(); Tick(1 / 60f); b += w.Elapsed.TotalMilliseconds; } Debug.Log($"[Test] {n}: rules {a / 120:0.00} ms, view {b / 120:0.00} ms with {g.sim.en.Count} enemies"); }
                g.sim.Skip(800, 20); yield return Run(812); g.sim.Dash(); for (int k = 0; k < 5; k++) Play1(); yield return Shot(n + "_4");
                if (i >= 5 || sc != "all") { g.sim.Skip(899, 0); yield return Run(9999); for (int k = 0; k < 60; k++) Play1(); yield return Shot(n + "_boss1"); if (g.sim.boss != null) g.sim.boss.hp = g.sim.boss.max; for (int q = 0; q < 900 && g.sim.warns.Count + g.sim.foes.Count < 6; q++) Play1(); for (int k = 0; k < 14; k++) Play1(); yield return Shot(n + "_boss2"); for (int k = 0; k < 140; k++) Play1(); yield return Shot(n + "_boss3"); if (g.sim.boss != null) g.sim.boss.hp = 1; int lim = 0; while (g.mode != Mode.End && lim++ < 900) { Play1(); if (lim == 60) yield return Shot(n + "_win"); } Tick(.1f); yield return Shot(n + "_end"); }
                Debug.Log($"[Test] {n} map {map} loot {g.finds.Count} relics {g.sim.relics.Count} ok, {g.sim.kills} kills, t {g.sim.t:0}, enemies {g.sim.en.Count}, allies {g.sim.allies.Count}, errors {errors}");
            }
            Pref.Necro = nec; File.WriteAllText(Path.Combine(dir, "autotest.log"), $"done, {errors} errors\n"); Debug.Log($"[Test] done, {errors} errors"); Application.Quit();
        }
        /// <summary>Fills the bags of every hero, for pictures of the gear page and for strong runs.</summary>
        static void FillBags(int lv) { var r = new System.Random(5); PlayerPrefs.DeleteAll(); Bag.Forget(); for (int c = 0; c < 8; c++) { var l = new System.Collections.Generic.List<string>(); for (int s = 0; s < 7; s++) for (int k = 0; k < Gear.Kinds; k++) { if (r.Next(10) < 3 && k != 2 + c % 4 && k != 6 + c % 2) continue; var i = Item.Make((Cls)c, (Slot)s, k, r); i.lv = k == 6 + c % 2 ? 50 : 1 + r.Next(lv); l.Add(i.Save()); } PlayerPrefs.SetString("gear" + c, string.Join(";", l)); PlayerPrefs.SetInt("dust" + c, 12 + c); for (int s = 0; s < 7; s++) PlayerPrefs.SetInt("worn" + c + "_" + s, c % 3 == 0 ? 6 + c % 2 : 2 + c % 4); } PlayerPrefs.SetInt("souls", 18400); PlayerPrefs.SetInt("tips", 255); PlayerPrefs.SetInt("open0", 9); PlayerPrefs.SetInt("open1", 5); PlayerPrefs.SetInt("open2", 2); PlayerPrefs.SetInt("necro", 1); }
        IEnumerator GearShots()
        {
            FillBags(40); g.Skins(); g.Select(0); g.page = Page.None; Pref.Diff = 7; for (int k = 0; k < 90; k++) Tick(1 / 30f); yield return Shot("menu_geared"); g.page = Page.Gear; int n = 0; foreach (var (c, s, k) in new[] { (3, 0, 7), (1, 1, 3), (0, 6, 4), (4, 4, 8), (7, 0, 5), (2, 5, 6), (5, 2, 8), (6, 0, 2) }) { g.Select(c); g.hud.slot = s; g.hud.kind = k; if (n == 1) Hud.PeekRoll = 1; for (int i = 0; i < 90; i++) Tick(1 / 30f); yield return Shot("gear_" + n++); } g.page = Page.None; PlayerPrefs.DeleteAll(); Bag.Forget(); PlayerPrefs.SetInt("necro", 1);
            g.Select(3); g.page = Page.Gear; g.hud.slot = 0; g.hud.kind = 2; for (int i = 0; i < 60; i++) Tick(1 / 30f); yield return Shot("gear_empty"); g.page = Page.None;
        }
        /// <summary>Daily run, collection, account and the gamepad in every menu.</summary>
        IEnumerator Pages()
        {
            FillBags(30); var r = new System.Random(3); for (int i = 0; i < (int)Ty.Count; i++) if (i % 7 != 5) PlayerPrefs.SetInt("by" + i, r.Next(EnemyDef.All[i].boss ? 30 : 24000) + 1); for (int i = 0; i < 20; i++) if (i % 4 != 2) PlayerPrefs.SetInt("rel" + i, 1); for (int c = 0; c < 8; c++) { int n = r.Next(60) + 1; PlayerPrefs.SetInt("runs" + c, n * 2); PlayerPrefs.SetInt("w2_" + c, n); PlayerPrefs.SetInt("d2_" + c, r.Next(9)); PlayerPrefs.SetInt("t" + c, 960); PlayerPrefs.SetInt("k" + c, 4000 + r.Next(5000)); PlayerPrefs.SetInt("sum" + c, n * 5200); PlayerPrefs.SetInt("lv" + c, 40 + r.Next(30)); PlayerPrefs.SetInt("ts" + c, 900 + r.Next(9000)); }
            g.page = Page.Collection; for (int i = 0; i < 4; i++) { g.hud.tab = i; Tick(.01f); yield return Shot("collection_" + i); } g.page = Page.Daily; Tick(.01f); yield return Shot("daily"); PlayerPrefs.SetInt("day", Daily.Today - 1); PlayerPrefs.SetInt("dayN", 4); Tick(.01f); yield return Shot("daily_streak");
            string days = ""; for (int d = Daily.Today; d < Daily.Today + 10; d++) { var q = Daily.Of(d); days += $" {q.cls}/{q.load.map}/{q.load.diff}/{q.rule.name}/{RelicDef.All[q.load.relics[0]].name}+{RelicDef.All[q.load.relics[1]].name};"; } Debug.Log("[Test] days:" + days);
            g.page = Page.Account; var cl = Cloud.I; foreach (Cloud.Step s in new[] { Cloud.Step.Out, Cloud.Step.Create, Cloud.Step.SignIn, Cloud.Step.Recover, Cloud.Step.Key, Cloud.Step.Choose, Cloud.Step.Delete }) { cl.step = s; cl.user = "night_owl"; cl.pass = cl.pass2 = "secret1"; cl.key = "ABCD-EFGH-JKLM-NPQR"; if (s == Cloud.Step.Choose) { cl.found = Cloud.Look(Cloud.Pack(), 1798200000000); cl.found.souls = 5210; cl.found.items = 131; } Tick(.01f); yield return Shot("account_" + s.ToString().ToLower()); } cl.found = null; cl.key = null; cl.step = Cloud.Step.Out;
            g.pad = true; foreach (Page p in Enum.GetValues(typeof(Page))) { g.page = p; for (int k = 0; k < 4; k++) { Tick(.01f); yield return null; } var (a, b, miss) = g.hud.Reach(); Debug.Log($"[Test] gamepad on {p}: {a} of {b} buttons{miss}"); if (a < b) errors++; if (p == Page.None || p == Page.Gear) { yield return Shot("pad_" + p.ToString().ToLower()); } } g.page = Page.None; g.settings = true; for (int k = 0; k < 4; k++) yield return null; { var (a, b, miss) = g.hud.Reach(); Debug.Log($"[Test] gamepad on settings: {a} of {b}{miss}"); if (a < b) errors++; } g.settings = false;
            for (int k = 0; k < 3; k++) yield return null; g.page = Page.Collection; g.hud.tab = 0; for (int k = 0; k < 5; k++) yield return null; g.hud.Move(1, 0); g.hud.Press(); for (int k = 0; k < 3; k++) yield return null; if (g.hud.tab != 1) errors++; Debug.Log("[Test] gamepad press on Collection: tab " + g.hud.tab + " page " + g.page); g.pad = false; g.page = Page.None;
            // outfits and saving to text and back
            Bag.Change(0, 1); Bag.Wear(0, 0, 1 == Bag.WornKind(0, 0) ? -1 : Bag.Of(0)[1] != null ? 1 : -1); int w1 = Bag.WornKind(0, 0); Bag.Change(0, 0); int w0 = Bag.WornKind(0, 0); string pack = Cloud.Pack(); Cloud.Unpack(pack); bool same = Cloud.Pack() == pack; Debug.Log($"[Test] outfits {w0} and {w1}, save text {pack.Length} characters, whole again: {same}"); if (!same || w0 == w1) errors++;
            string host = Arg("-cloud", ""); if (host != "") yield return Account(host); PlayerPrefs.DeleteAll(); Bag.Forget(); PlayerPrefs.SetInt("necro", 1);
        }
        IEnumerator Account(string host)
        {
            CloudNet.Host = host; var c = Cloud.I; string u = "test" + Environment.TickCount % 100000; IEnumerator Wait() { yield return null; for (int k = 0; k < 4000 && c.busy; k++) yield return null; yield return null; } void Is(string n, bool ok) { Debug.Log($"[Test] cloud, {n}: {(ok ? "ok" : "FAILED")} {c.status}"); if (!ok) errors++; }
            string mine = Cloud.Pack(); c.SignOut(); c.user = u; c.pass = c.pass2 = "secret1"; c.Create(); yield return Wait(); Is("create", c.step == Cloud.Step.Key && Cloud.In); string rec = c.key; c.step = Cloud.Step.In; Pref.Souls += 777; c.Sync(true); yield return Wait(); Is("save", c.status == null); string saved = Cloud.Pack(); long at = Cloud.At;
            c.SignOut(); PlayerPrefs.DeleteAll(); Bag.Forget(); c.user = u; c.pass = "wrong"; c.SignIn(); yield return Wait(); Is("wrong password", !Cloud.In); c.pass = "secret1"; c.SignIn(); yield return Wait(); Is("sign in on an empty computer", Cloud.In && Cloud.Pack() == saved);
            // another computer saves newer progress, first with nothing new here, then with both changed
            string k0 = PlayerPrefs.GetString("acct_key"); void Other(int souls) { using (var n = new CloudNet()) n.Put(CloudNet.Save(u), JsonUtility.ToJson(new B { v = 1, t = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), s = CloudCrypto.SealText(Convert.FromBase64String(k0), "spellgrave 1\n" + System.Text.RegularExpressions.Regex.Replace(saved, "souls\ti\t\\d+", "souls\ti\t" + souls)) })); }
            Other(50001); c.Sync(true); yield return Wait(); Is("newer progress is taken", Pref.Souls == 50001); Other(60002); Pref.Souls = 7; c.Sync(true); yield return Wait(); Is("both changed: the player chooses", c.step == Cloud.Step.Choose); c.KeepHere(); yield return Wait(); Is("keep this computer", Pref.Souls == 7 && c.step == Cloud.Step.In); Other(60003); Pref.Souls = 8; c.Sync(true); yield return Wait(); c.UseCloud(); Is("use the account", Pref.Souls == 60003);
            c.SignOut(); c.user = u; c.rec = rec; c.pass = c.pass2 = "newsecret"; c.Recover(); yield return Wait(); Is("recovery key", Cloud.In); c.Delete(); yield return Wait(); Is("delete", !Cloud.In); c.user = u; c.pass = "newsecret"; c.SignIn(); yield return Wait(); Is("gone after deleting", !Cloud.In); c.status = null; Cloud.Unpack(mine);
        }
        [Serializable] class B { public int v; public long t; public string s; }
        /// <summary>First-run tips, mini-bosses, relics, drops, the new enemies, and the Abyss with full gear.</summary>
        IEnumerator Deep()
        {
            PlayerPrefs.DeleteAll(); Bag.Forget(); Pref.Necro = true; g.Play(Cls.Mage, 11, new Loadout()); for (int k = 0; k < 160; k++) Play1(); yield return Shot("tip_first");
            for (int m = 0; m < 3; m++) for (int w = 0; w < 2; w++)
            {
                var c = new[] { Cls.Knight, Cls.Warlock, Cls.Ranger, Cls.Barbarian, Cls.Paladin, Cls.Rogue }[m * 2 + w]; string n = $"mini_{m}{w}"; g.Play(c, 40 + m * 2 + w, new Loadout { map = m }); g.sim.god = true; g.sim.Skip(w == 0 ? 296 : 596, w == 0 ? 14 : 24); int lim = 0; while (g.sim.mini == null && lim++ < 900) { Decide(); g.sim.Bot(); g.Step(1 / 50f); } g.sim.mini.max = g.sim.mini.hp = 1e6f; for (int k = 0; k < 70; k++) Play1(); yield return Shot(n + "_a"); for (int q = 0; q < 700 && g.sim.warns.Count + g.sim.foes.Count < 5; q++) Play1(); for (int k = 0; k < 16; k++) Play1(); yield return Shot(n + "_b");
                g.sim.mini.hp = 1; lim = 0; bool chest = false; while (lim++ < 1500 && g.sim.relics.Count == 0 && g.sim.picking != 2) { bool now = g.sim.gems.Exists(x => x.kind == 3); if (now && !chest) { chest = true; for (int k = 0; k < 8; k++) Play1(false); yield return Shot(n + "_chest"); } if (g.mode == Mode.Pick && g.sim.picking == 2) break; Play1(); } while (g.mode == Mode.Pick && g.sim.picking != 2) g.Pick(0); for (int q = 0; q < 2000 && g.mode != Mode.Pick; q++) Play1(false); Tick(.4f); if (g.mode == Mode.Pick) yield return Shot(n + "_relic"); for (int k = 0; k < 50; k++) Play1(); yield return Shot(n + "_after"); Debug.Log($"[Test] {n}: relics {g.sim.relics.Count}, drops {g.finds.Count}, errors {errors}");
            }
            for (int c = 0; c < 8; c++) { FillBags(50); Bag.Forget(); var lo = new Loadout { map = c % 3, diff = 5 + c * 4 % 31, gear = new Item[7] }; int leg = 6 + (c / 2 + c) % 2; for (int s = 0; s < 7; s++) { lo.gear[s] = Item.Make((Cls)c, (Slot)s, leg, new System.Random(c)); lo.gear[s].lv = 50; } g.Play((Cls)c, 60 + c, lo); g.sim.god = true; g.sim.Skip(700, 26); yield return Run(716); yield return Shot("abyss_" + c); }
            g.Play(Cls.Paladin, 5, new Loadout { map = 1, diff = 20 }); g.sim.god = true; g.sim.Skip(899, 30); yield return Run(9999); g.sim.boss.hp = g.sim.boss.max * .2f; for (int k = 0; k < 150; k++) Play1(); yield return Shot("abyss_boss"); if (g.sim.boss != null) g.sim.boss.hp = 1; int t = 0; while (g.mode != Mode.End && t++ < 900) Play1(); Tick(.1f); yield return Shot("abyss_end"); PlayerPrefs.DeleteAll(); Bag.Forget(); PlayerPrefs.SetInt("necro", 1); g.PlayDaily(Daily.Of(Daily.Today)); g.sim.god = true; yield return Run(3); yield return Shot("daily_run"); Debug.Log($"[Test] daily: relics {g.sim.relics.Count}, fused {g.sim.H.fu.Length}, done {Pref.DailyDone}, streak {Pref.Streak}"); g.sim.god = false; g.sim.Skip(899, 40); g.sim.god = true; yield return Run(9999); g.sim.boss.hp = 1; t = 0; while (g.mode != Mode.End && t++ < 900) Play1(); Tick(.1f); yield return Shot("daily_end"); Debug.Log($"[Test] daily paid {Pref.DailyPaid}, open maps {Pref.MapOpen(1)}"); g.ToMenu(); g.page = Page.Daily; Tick(.1f); yield return Shot("daily_done"); g.page = Page.None; PlayerPrefs.DeleteAll(); Bag.Forget(); Debug.Log($"[Test] deep done, errors {errors}");
        }
        /// <summary>Real frames, 30 a second, a few seconds of every hero (made into a video outside).</summary>
        IEnumerator Film()
        {
            int f = 0; IEnumerator Frame() { yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(dir, $"f{f++:00000}.jpg"), t.EncodeToJPG(92)); Destroy(t); }
            int sec = int.Parse(Arg("-sec", "4")); string who = Arg("-who", "0123456m"); PlayerPrefs.DeleteAll(); Pref.Necro = true; foreach (char ch in who)
            {
                if (ch == 'm') { g.ToMenu(); for (int i = 0; i < 8; i++) { g.Select(new[] { 0, 7, 1, 3, 5, 6, 4, 2 }[i]); for (int k = 0; k < 24; k++) { yield return null; g.Step(1 / 30f); g.Draw(1 / 30f); yield return Frame(); } } continue; }
                bool bossy = ch == 'b'; int c = bossy ? 7 : ch - '0'; g.Play((Cls)c, 900 + c, new Loadout { map = bossy ? 2 : c % 3 }); g.sim.god = true; g.sim.Skip(bossy ? 898 : 500 + c * 20, 34); yield return Run(bossy ? 9999 : g.sim.t + 6); g.msgT = bossy ? g.msgT : 0;
                for (int k = 0; k < sec * 30; k++) { yield return null; for (int q = 0; q < 2; q++) { Decide(); g.sim.Bot(); if (k % 75 == 40 && q == 0) g.sim.Dash(); g.Step(1 / 60f); } Decide(); g.Draw(1 / 30f); yield return Frame(); }
            }
        }
        /// <summary>Bot play without drawing until a time (or until the boss is up when t is past it).</summary>
        IEnumerator Run(float t) { int n = 0; while (g.sim.t < t && !(t > 2000 && g.sim.boss != null && g.sim.boss.st == St.Boss) && n++ < 60 * 400) { Decide(); g.sim.Bot(); g.Step(1 / 50f); if (n % 400 == 0) yield return null; } for (int i = 0; i < 45; i++) Play1(); }
        void Decide() { while (g.mode == Mode.Pick) { int k = g.cards.IndexOf(Sim.BotPick(g.cards)); g.Pick(k); } }
        void Play1(bool pick = true) { if (pick) Decide(); g.sim.Bot(); g.Step(1 / 50f); Tick(1 / 50f); }
        void Tick(float dt) { Art.Mute = true; if (g.mode != Mode.Play) g.Step(dt); g.Draw(dt); Art.Mute = false; }
        IEnumerator Shot(string n)
        {
            // one clean frame, drawn exactly once
            yield return null; g.Draw(.001f); yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(dir, n + ".jpg"), t.EncodeToJPG(90)); Destroy(t); yield return null;
        }
    }
}
