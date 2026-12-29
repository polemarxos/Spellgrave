using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Everything that only a phone has: touch controls, vibration, the back button, picture size. "-phone" turns it on in a computer build, for tests.</summary>
    public static class Phone
    {
        static int on = -1; public static bool On { get { if (on < 0) on = Application.isMobilePlatform || Array.IndexOf(Environment.GetCommandLineArgs(), "-phone") >= 0 ? 1 : 0; return on == 1; } } public static string Device => On ? "phone" : "computer";
        public struct Finger { public int id; public Vector2 p; public TouchPhase phase; public Finger(int i, Vector2 q, TouchPhase f) { id = i; p = q; phase = f; } }
        /// <summary>Self-test: fingers that are not there.</summary>
        public static List<Finger> Fake; static readonly List<Finger> now = new List<Finger>();
        public static bool Left { get => PlayerPrefs.GetInt("lefty", 0) == 1; set => PlayerPrefs.SetInt("lefty", value ? 1 : 0); } public static bool Buzz { get => PlayerPrefs.GetInt("buzz", 1) == 1; set => PlayerPrefs.SetInt("buzz", value ? 1 : 0); }
        static readonly int[] Rates = { 60, 90, 120, 30 }; public static int Rate { get => Mathf.Clamp(PlayerPrefs.GetInt("rate", 0), 0, 3); set { PlayerPrefs.SetInt("rate", (value + 4) % 4); Application.targetFrameRate = Rates[Rate]; } } public static string RateName => Rates[Rate] + " fps" + (Rate == 3 ? ", saves battery" : "");

        // ---- the stick and the dash button, in pixels from the bottom left ----
        public static float Unit => Screen.height / 640f; public static Rect Safe => Screen.safeArea.width > 10 ? Screen.safeArea : new Rect(0, 0, Screen.width, Screen.height);
        static int stick = -1, dash = -1; public static Vector2 From, Knob, Move; public static bool Held => stick >= 0; public static float Pressed; public static float Reach => 74 * Unit; public static float DashR => 66 * Unit;
        public static Vector2 DashAt { get { var s = Safe; return new Vector2(Left ? s.xMin + 122 * Unit : s.xMax - 122 * Unit, 128 * Unit); } }
        public static void Read(Sim s, bool live)
        {
            now.Clear(); if (Fake != null) now.AddRange(Fake); else for (int i = 0; i < Input.touchCount; i++) { var t = Input.GetTouch(i); now.Add(new Finger(t.fingerId, t.position, t.phase)); }
            Pressed = Mathf.Max(0, Pressed - Time.unscaledDeltaTime * 5); foreach (var f in now) if (f.phase == TouchPhase.Began) began[f.id] = live ? new Vector2(-1, -1) : f.p; else if (f.phase == TouchPhase.Ended && !live && began.TryGetValue(f.id, out var b0) && b0.x >= 0 && (b0 - f.p).magnitude < 40 * Unit) { TapAt = new Vector2(f.p.x, Screen.height - f.p.y); tapF = Time.frameCount; } if (!live) { stick = dash = -1; Move = Vector2.zero; return; } bool still = false; foreach (var f in now)
            {
                bool gone = f.phase == TouchPhase.Ended || f.phase == TouchPhase.Canceled; if (f.phase == TouchPhase.Began)
                {
                    bool top = f.p.y > Screen.height - 96 * Unit && f.p.x > Safe.xMax - 120 * Unit; if (top) { Stop = true; continue; } // the pause button
                    bool mine = Left ? f.p.x < Screen.width * .42f : f.p.x > Screen.width * .58f; if (mine) { dash = f.id; Pressed = 1; s.Dash(); } else if (stick < 0) { stick = f.id; From = Knob = f.p; }
                }
                if (f.id == stick) { if (gone) { stick = -1; Move = Vector2.zero; } else { still = true; Knob = f.p; var d = Knob - From; float l = d.magnitude; if (l > Reach) { From = Knob - d / l * Reach; d = Knob - From; l = Reach; } Move = l < Reach * .14f ? Vector2.zero : d / l * Mathf.Clamp01(l / (Reach * .6f)); } } if (f.id == dash && gone) dash = -1;
            }
            if (!still && stick >= 0) { stick = -1; Move = Vector2.zero; }
        }

        /// <summary>A tap with any finger, also while the other thumb still rests on the screen.</summary>
        public static bool Tapped(Rect r) => tapF == Time.frameCount && r.Contains(TapAt); static readonly Dictionary<int, Vector2> began = new Dictionary<int, Vector2>(); static Vector2 TapAt; static int tapF = -9; public static bool Stop;

        // ---- dragging lists: a finger that moved is not a tap ----
        static Vector2 down; static bool was; public static bool Dragged; public static float Drag; public static Vector2 DownAt => down;
        public static void Lists() { bool h = Input.GetMouseButton(0); Vector2 p = Input.mousePosition; if (h && !was) { down = last = p; Dragged = false; Drag = 0; } else if (h) { if ((p - down).magnitude > 14 * Unit) Dragged = true; Drag = Dragged ? (p.y - last.y) / Unit : 0; last = p; } else Drag *= Mathf.Exp(-Time.unscaledDeltaTime * 5); was = h; } static Vector2 last;

        public static void Setup() { Application.targetFrameRate = Rates[Rate]; QualitySettings.vSyncCount = 0; Input.multiTouchEnabled = true; Screen.sleepTimeout = SleepTimeout.NeverSleep; if (Application.isMobilePlatform) Screen.orientation = ScreenOrientation.AutoRotation; full = new Vector2Int(Mathf.Max(Screen.width, Screen.height), Mathf.Min(Screen.width, Screen.height)); Size(); } static Vector2Int full;
        /// <summary>High draws at up to 1080 lines, medium 900, low 720. Nobody sees more on a screen this small, and it keeps the phone cool.</summary>
        public static void Size() { if (!Application.isMobilePlatform || full.y == 0) return; int h = Mathf.Min(full.y, Pref.Quality == 2 ? 1080 : Pref.Quality == 1 ? 900 : 720); Screen.SetResolution(full.x * h / full.y, h, true); }
        public static void Home() { Java(a => a.Call<bool>("moveTaskToBack", true)); }
        public static void Tick(int ms, int power) { if (Game.PadNow) { Pad.Rumble(ms * 4, power + 60); return; } if (!On || !Buzz) return; Java(a => { using (var v = a.Call<AndroidJavaObject>("getSystemService", "vibrator")) using (var c = new AndroidJavaClass("android.os.VibrationEffect")) using (var e = c.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, power)) v.Call("vibrate", e); }); }
        public static void Java(Action<AndroidJavaObject> f)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using (var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var a = u.GetStatic<AndroidJavaObject>("currentActivity")) f(a); } catch (Exception e) { Debug.LogWarning("[Phone] " + e.Message); }
#endif
        }
    }
}
