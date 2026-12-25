using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Spellgrave
{
    /// <summary>
    /// Windows player only: on start, asks GitHub for the latest release, and if it is newer than this build,
    /// downloads Spellgrave-Windows.zip, counts down on the menu, quits and runs a batch file that waits for
    /// the game to close, unzips over the game folder and starts it again. "-noupdate" turns it off.
    /// </summary>
    public class Updater : MonoBehaviour
    {
        const string Api = "https://api.github.com/repos/polemarxos/Spellgrave/releases/latest";
        const string AssetName = "Spellgrave-Windows.zip";
        public static string Status;
        public static bool Busy;
        /// <summary>Android: a newer version is out and can be fetched.</summary>
        public static bool Ready; static string apk; static long job = -1; const string ApkName = "Spellgrave.apk";
        /// <summary>A short line at the top of the phone's menu.</summary>
        public static void Note(string s) { if (Ready || Busy) return; Status = s; noteT = Time.unscaledTime + 2.6f; } static float noteT;
        void Update() { if (noteT > 0 && Time.unscaledTime > noteT) { noteT = 0; if (!Ready && !Busy) Status = null; } }
        /// <summary>Android's own download manager fetches the file, and its installer asks the player.</summary>
        public static void Fetch()
        {
            Ready = false; Busy = true; Status = "Downloading the update"; Phone.Java(a =>
            {
                using (var dm = a.Call<AndroidJavaObject>("getSystemService", "download")) using (var uri = new AndroidJavaClass("android.net.Uri")) using (var env = new AndroidJavaClass("android.os.Environment")) using (var u = uri.CallStatic<AndroidJavaObject>("parse", apk)) using (var r = new AndroidJavaObject("android.app.DownloadManager$Request", u))
                { r.Call<AndroidJavaObject>("setTitle", "Spellgrave"); r.Call<AndroidJavaObject>("setMimeType", "application/vnd.android.package-archive"); r.Call<AndroidJavaObject>("setDestinationInExternalFilesDir", a, env.GetStatic<string>("DIRECTORY_DOWNLOADS"), "Spellgrave-" + DateTime.UtcNow.Ticks + ".apk"); r.Call<AndroidJavaObject>("setNotificationVisibility", 1); job = dm.Call<long>("enqueue", r); }
            }); if (job < 0) { Busy = false; Status = null; Application.OpenURL(apk); } else FindAnyObjectByType<Updater>().StartCoroutine(Watch());
        }
        static IEnumerator Watch()
        {
            while (job >= 0)
            {
                yield return new WaitForSecondsRealtime(.5f); bool seen = false; Phone.Java(a =>
                {
                    using (var dm = a.Call<AndroidJavaObject>("getSystemService", "download")) using (var q = new AndroidJavaObject("android.app.DownloadManager$Query"))
                    {
                        q.Call<AndroidJavaObject>("setFilterById", new long[] { job }); using (var c = dm.Call<AndroidJavaObject>("query", q))
                        {
                            if (c == null || !c.Call<bool>("moveToFirst")) return; seen = true; int st = c.Call<int>("getInt", c.Call<int>("getColumnIndex", "status")); long done = c.Call<long>("getLong", c.Call<int>("getColumnIndex", "bytes_so_far")), all = c.Call<long>("getLong", c.Call<int>("getColumnIndex", "total_size")); c.Call("close"); if (all > 0) Status = $"Downloading the update: {done * 100 / all}%"; if (st == 16) seen = false; if (st != 8) return;
                            using (var f = dm.Call<AndroidJavaObject>("getUriForDownloadedFile", job)) using (var i = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW")) { i.Call<AndroidJavaObject>("setDataAndType", f, "application/vnd.android.package-archive"); i.Call<AndroidJavaObject>("addFlags", 0x10000001); a.Call("startActivity", i); } job = -1; Status = "Tap Install in the window that Android opened";
                        }
                    }
                }); if (!seen && job >= 0) { job = -1; Busy = false; Status = "The download failed. Try again later."; noteT = Time.unscaledTime + 5; }
            }
            yield return new WaitForSecondsRealtime(20); Busy = false; Status = null;
        }

        public static void Begin(MonoBehaviour host)
        {
            if (Application.platform != RuntimePlatform.WindowsPlayer && Application.platform != RuntimePlatform.Android) return;
            foreach (var a in Environment.GetCommandLineArgs()) if (a == "-noupdate" || a == "-autotest") return;
            host.gameObject.AddComponent<Updater>();
        }

        [Serializable] class Asset { public string name; public string browser_download_url; }
        [Serializable] class Release { public string tag_name; public Asset[] assets; }

        static int[] Ver(string v)
        {
            v = v.TrimStart('v', 'V');
            var parts = v.Split('.');
            var r = new int[3];
            for (int i = 0; i < 3 && i < parts.Length; i++) int.TryParse(parts[i], out r[i]);
            return r;
        }

        static bool Newer(string remote, string local)
        {
            var a = Ver(remote); var b = Ver(local);
            for (int i = 0; i < 3; i++) if (a[i] != b[i]) return a[i] > b[i];
            return false;
        }

        IEnumerator Start()
        {
            using (var req = UnityWebRequest.Get(Api))
            {
                req.SetRequestHeader("User-Agent", "Spellgrave-Updater");
                req.SetRequestHeader("Accept", "application/vnd.github+json");
                req.timeout = 15;
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { UnityEngine.Debug.Log("[Updater] check failed: " + req.error); yield break; }
                Release rel = null;
                try { rel = JsonUtility.FromJson<Release>(req.downloadHandler.text); } catch { }
                if (rel == null || string.IsNullOrEmpty(rel.tag_name)) yield break;
                if (!Newer(rel.tag_name, Application.version)) { UnityEngine.Debug.Log($"[Updater] up to date ({Application.version})"); yield break; }
                if (Application.platform == RuntimePlatform.Android) { if (rel.assets != null) foreach (var x in rel.assets) if (x.name == ApkName) apk = x.browser_download_url; if (apk != null) { Status = "A new version is out"; Ready = true; } yield break; }
                string url = null;
                if (rel.assets != null) foreach (var a in rel.assets) if (a.name == AssetName) url = a.browser_download_url;
                if (url == null) yield break;

                // only update from the menu: never interrupt a run
                while (Game.I && Game.I.mode != Mode.Menu) yield return new WaitForSeconds(2f);
                Busy = true;
                Status = $"Downloading update {rel.tag_name}...";
                string zip = Path.Combine(Path.GetTempPath(), "Spellgrave_update.zip");
                using (var dl = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET))
                {
                    dl.downloadHandler = new DownloadHandlerFile(zip) { removeFileOnAbort = true };
                    dl.SetRequestHeader("User-Agent", "Spellgrave-Updater");
                    var op = dl.SendWebRequest();
                    while (!op.isDone) { Status = $"Downloading update {rel.tag_name}... {Mathf.RoundToInt(dl.downloadProgress * 100)}%"; yield return null; }
                    if (dl.result != UnityWebRequest.Result.Success) { Status = "Update failed: " + dl.error; Busy = false; yield break; }
                }
                for (int s = 5; s > 0; s--)
                {
                    if (Game.I && Game.I.mode != Mode.Menu) { Status = "Update ready: it installs next time you are in the menu"; Busy = false; yield break; }
                    Status = $"Update {rel.tag_name} downloaded: restarting in {s}...";
                    yield return new WaitForSeconds(1f);
                }
                Install(zip);
            }
        }

        static void Install(string zip)
        {
            try
            {
                string dir = Path.GetDirectoryName(Application.dataPath);
                string exe = Path.Combine(dir, "Spellgrave.exe");
                int pid = Process.GetCurrentProcess().Id;
                string bat = Path.Combine(Path.GetTempPath(), "Spellgrave_update.bat");
                File.WriteAllText(bat,
$@"@echo off
:wait
tasklist /FI ""PID eq {pid}"" | find ""{pid}"" >nul && (timeout /t 1 /nobreak >nul & goto wait)
tar -xf ""{zip}"" -C ""{dir}""
if errorlevel 1 powershell -NoProfile -Command ""Expand-Archive -Force '{zip}' '{dir}'""
del ""{zip}""
start """" ""{exe}""
");
                Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{bat}\"") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden });
                Application.Quit();
            }
            catch (Exception e) { Status = "Update failed: " + e.Message; Busy = false; }
        }
    }
}
