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
            if (sc == "all" || sc == "menu") { Pref.Necro = false; foreach (int i in new[] { 0, 3, 6 }) { g.Select(i); for (int k = 0; k < 90; k++) Tick(1 / 30f); yield return Shot("menu_" + ClassDef.All[i].name.ToLower()); } g.settings = true; Tick(.01f); yield return Shot("settings"); g.settings = false; } Pref.Necro = true;
            if (sc != "menu") for (int i = 0; i < 7; i++)
            {
                if (sc == "boss" && i != 0 && i != 3) continue; string n = ClassDef.All[i].name.ToLower(); g.Play((Cls)i, 500 + i); g.sim.god = true; if (sc == "all" && i == 0) { yield return Run(4); yield return Shot(n + "_start"); }
                yield return Run(sc == "all" ? 62 + i * 3 : 62); yield return Shot(n + "_1"); for (int k = 0; k < 12; k++) Play1(); yield return Shot(n + "_2"); if (i == 1 || i == 6) { while (g.mode != Mode.Pick) { Play1(false); } Tick(.4f); yield return Shot(n + "_pick"); }
                yield return Run(150); yield return Shot(n + "_3"); g.sim.Dash(); for (int k = 0; k < 5; k++) Play1(); yield return Shot(n + "_dash");
                if (i % 3 == 0) { yield return Run(400); for (int k = 0; k < 90; k++) Play1(); yield return Shot(n + "_boss1"); for (int q = 0; q < 6 && g.sim.warns.Count == 0; q++) for (int k = 0; k < 40 && g.sim.warns.Count == 0; k++) Play1(); for (int k = 0; k < 12; k++) Play1(); yield return Shot(n + "_boss2"); if (g.sim.boss != null) g.sim.boss.hp = 1; int lim = 0; while (g.mode != Mode.End && lim++ < 900) { Play1(); if (lim == 60) yield return Shot(n + "_win"); } Tick(.1f); yield return Shot(n + "_end"); }
                Debug.Log($"[Test] {n} ok, {g.sim.kills} kills, t {g.sim.t:0}, enemies {g.sim.en.Count}, allies {g.sim.allies.Count}, errors {errors}");
            }
            Pref.Necro = nec; File.WriteAllText(Path.Combine(dir, "autotest.log"), $"done, {errors} errors\n"); Debug.Log($"[Test] done, {errors} errors"); Application.Quit();
        }
        /// <summary>Bot play without drawing until a time (or until the boss is up when t is past it).</summary>
        IEnumerator Run(float t) { int n = 0; while (g.sim.t < t && !(t > 300 && g.sim.boss != null && g.sim.boss.st == St.Boss) && n++ < 60 * 400) { Decide(); g.sim.Bot(); g.Step(1 / 50f); if (n % 400 == 0) yield return null; } for (int i = 0; i < 45; i++) Play1(); }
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
