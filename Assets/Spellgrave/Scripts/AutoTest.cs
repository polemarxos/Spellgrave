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
                g.page = Page.Upgrades; Tick(.01f); yield return Shot("upgrades"); g.page = Page.Feats; Tick(.01f); yield return Shot("feats"); g.page = Page.None; g.settings = true; Tick(.01f); yield return Shot("settings"); g.settings = false; PlayerPrefs.DeleteAll();
            } Pref.Necro = true;
            if (sc == "film") { yield return Film(); }
            else if (sc != "menu") for (int i = 0; i < 8; i++)
            {
                string n = ClassDef.All[i].name.ToLower(); if (sc != "all" && sc != n) continue; int map = int.Parse(Arg("-map", (i % 3).ToString())); g.Play((Cls)i, 500 + i, new Loadout { map = map }); g.sim.god = true; if (sc == "all" && i == 0) { yield return Run(4); yield return Shot(n + "_start"); }
                g.sim.Skip(170, 13); yield return Run(186); yield return Shot(n + "_1"); g.sim.StartEvent(i % 6); yield return Run(g.sim.t + 7 + i % 3 * 3); yield return Shot(n + "_event"); if (i % 3 == 1) { g.sim.queue++; while (g.mode != Mode.Pick) Play1(false); Tick(.4f); yield return Shot(n + "_pick"); Decide(); g.mode = Mode.Pause; Tick(.01f); yield return Shot(n + "_pause"); g.mode = Mode.Play; }
                g.sim.Skip(560, 22); yield return Run(575); yield return Shot(n + "_2"); for (int k = 0; k < 14; k++) Play1(); yield return Shot(n + "_3"); { var w = System.Diagnostics.Stopwatch.StartNew(); double a = 0, b = 0; for (int k = 0; k < 120; k++) { Decide(); g.sim.Bot(); w.Restart(); g.Step(1 / 60f); a += w.Elapsed.TotalMilliseconds; w.Restart(); Tick(1 / 60f); b += w.Elapsed.TotalMilliseconds; } Debug.Log($"[Test] {n}: rules {a / 120:0.00} ms, view {b / 120:0.00} ms with {g.sim.en.Count} enemies"); }
                g.sim.Skip(800, 20); yield return Run(812); g.sim.Dash(); for (int k = 0; k < 5; k++) Play1(); yield return Shot(n + "_4");
                if (i >= 5 || sc != "all") { g.sim.Skip(899, 0); yield return Run(9999); for (int k = 0; k < 60; k++) Play1(); yield return Shot(n + "_boss1"); if (g.sim.boss != null) g.sim.boss.hp = g.sim.boss.max; for (int q = 0; q < 900 && g.sim.warns.Count + g.sim.foes.Count < 6; q++) Play1(); for (int k = 0; k < 14; k++) Play1(); yield return Shot(n + "_boss2"); for (int k = 0; k < 140; k++) Play1(); yield return Shot(n + "_boss3"); if (g.sim.boss != null) g.sim.boss.hp = 1; int lim = 0; while (g.mode != Mode.End && lim++ < 900) { Play1(); if (lim == 60) yield return Shot(n + "_win"); } Tick(.1f); yield return Shot(n + "_end"); }
                Debug.Log($"[Test] {n} map {map} ok, {g.sim.kills} kills, t {g.sim.t:0}, enemies {g.sim.en.Count}, allies {g.sim.allies.Count}, errors {errors}");
            }
            Pref.Necro = nec; File.WriteAllText(Path.Combine(dir, "autotest.log"), $"done, {errors} errors\n"); Debug.Log($"[Test] done, {errors} errors"); Application.Quit();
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
