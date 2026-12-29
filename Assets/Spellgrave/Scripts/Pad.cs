using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>
    /// The gamepad. Every system numbers the buttons and sticks of a pad differently, so the game asks for A, B, a stick, and this class knows where they are:
    /// Xbox and PlayStation pads on Windows, all pads on Android. The axes Ax1 to Ax10 of the input settings are the raw ones.
    /// </summary>
    public static class Pad
    {
        public enum B { A, B, X, Y, LB, RB, Back, Start }
        // Windows, Xbox | Windows, PlayStation | Android, all
        static readonly int[][] Map = { new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, new[] { 1, 2, 0, 3, 4, 5, 8, 9 }, new[] { 0, 1, 2, 3, 4, 5, 11, 10 } };
        static readonly string[] Xbox = { "A", "B", "X", "Y", "LB", "RB", "View", "Menu" }, Sony = { "X", "O", "Square", "Triangle", "L1", "R1", "Share", "Options" };
        /// <summary>0 the game looks for itself, 1 Xbox, 2 PlayStation.</summary>
        public static int Choice { get => Mathf.Clamp(PlayerPrefs.GetInt("padkind", 0), 0, 2); set { PlayerPrefs.SetInt("padkind", (value + 3) % 3); look = 0; } }
        public static string ChoiceName => new[] { "Automatic", "Xbox", "PlayStation" }[Choice];
        /// <summary>Is a pad there, and has it just been pulled out or run out of battery?</summary>
        public static bool Here { get; private set; } public static bool Lost { get; private set; } public static bool IsSony { get; private set; } static float look; static bool droid = Application.platform == RuntimePlatform.Android, linux = Application.platform == RuntimePlatform.LinuxPlayer;
        /// <summary>Self-test: a pad that is not there.</summary>
        public static HashSet<B> Fake; public static Vector2 FakeStick; public static bool FakeSony;

        public static void Step(float dt)
        {
            Lost = false; if (rumble > 0 && (rumble -= dt) <= 0) Motor(0, 0); if ((look -= dt) > 0) return; look = 1; bool was = Here, sony = false; Here = Fake != null; string[] names = Fake != null ? new[] { FakeSony ? "Wireless Controller" : "Xbox" } : Input.GetJoystickNames();
            foreach (var n in names) { if (string.IsNullOrEmpty(n)) continue; Here = true; string s = n.ToLowerInvariant(); if (!s.Contains("xbox") && !s.Contains("xinput") && (s.Contains("wireless controller") || s.Contains("dualsense") || s.Contains("dualshock") || s.Contains("playstation") || s.Contains("ps4") || s.Contains("ps5") || s.Contains("sony"))) sony = true; }
            IsSony = Choice == 0 ? sony : Choice == 2; Lost = was && !Here;
        }
        static int[] Now => Map[droid ? 2 : IsSony && !linux ? 1 : 0];
        public static bool Down(B b) => Fake != null ? Fake.Contains(b) : Input.GetKeyDown(KeyCode.JoystickButton0 + Now[(int)b]); public static bool Down(B a, B b) => Down(a) || Down(b);
        /// <summary>What is written on the button.</summary>
        public static string Name(B b) => (IsSony ? Sony : Xbox)[(int)b];
        static float Ax(int n) => Input.GetAxisRaw("Ax" + n); static bool Ps => IsSony && !droid && !linux;
        public static float X => Fake != null ? FakeStick.x : Ax(1); public static float Y => Fake != null ? FakeStick.y : -Ax(2);
        /// <summary>The cross: right and up are positive.</summary>
        public static float DX => Fake != null ? 0 : Ax(droid ? 5 : Ps || linux ? 7 : 6); public static float DY => Fake != null ? 0 : droid ? -Ax(6) : linux ? -Ax(8) : Ax(Ps ? 8 : 7);
        static bool pulled; /// <summary>The right trigger, once each time it is pulled.</summary>
        public static bool Trigger() { if (Fake != null || droid || linux) return false; if (Ps) return Input.GetKeyDown(KeyCode.JoystickButton7); bool on = Ax(10) > .5f, first = on && !pulled; pulled = on; return first; }

        // ---- it shakes when the hero is hurt ----
        static float rumble; public static void Rumble(int ms, int power) { if (!Phone.Buzz || !Here) return; float p = Mathf.Clamp01(power / 255f); rumble = ms / 1000f + .06f; Motor(p, Mathf.Min(1, p * 1.4f)); }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [StructLayout(LayoutKind.Sequential)] struct Vib { public ushort low, high; } [DllImport("xinput1_4.dll", EntryPoint = "XInputSetState")] static extern int Set(int user, ref Vib v); static bool none;
        static void Motor(float a, float b) { if (none) return; try { var v = new Vib { low = (ushort)(a * 65535), high = (ushort)(b * 65535) }; for (int i = 0; i < 4; i++) Set(i, ref v); } catch (Exception e) { none = true; Debug.LogWarning("[Pad] no rumble: " + e.Message); } }
#elif UNITY_ANDROID && !UNITY_EDITOR
        static void Motor(float a, float b)
        {
            if (b <= 0) return; try { using (var dev = new AndroidJavaClass("android.view.InputDevice")) foreach (int id in dev.CallStatic<int[]>("getDeviceIds")) using (var d = dev.CallStatic<AndroidJavaObject>("getDevice", id)) { if (d == null || (d.Call<int>("getSources") & 0x401) != 0x401) continue; using (var v = d.Call<AndroidJavaObject>("getVibrator")) { if (v == null || !v.Call<bool>("hasVibrator")) continue; using (var c = new AndroidJavaClass("android.os.VibrationEffect")) using (var e = c.CallStatic<AndroidJavaObject>("createOneShot", (long)Mathf.Max(20, rumble * 1000), Mathf.Clamp((int)(b * 255), 1, 255))) v.Call("vibrate", e); } } } catch (Exception e) { Debug.LogWarning("[Pad] " + e.Message); }
        }
#else
        static void Motor(float a, float b) { }
#endif
    }
}
