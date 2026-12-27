using UnityEngine;

namespace Spellgrave
{
    // The story of the fifth map: the dead at the harbour, the girl with the lantern, and the last ferry.
    public partial class Film
    {
        // ---------- the open sea: no quay, only what the scene puts there ----------
        void Sea(bool cut, bool day) { if (cut) { Stage(4, p => true); W.Quay(0); } if (day) Air(0xe0a898, 0xf0b890, 0xffd8a8, 1.35f, 0xb8a8d0, 0xb898a0, 0x6a5a60); else Air(0x1e4a5c, 0x143848, 0xc8e4ff, 1f, 0x5e94b4, 0x46728c, 0x30444f); Shader.SetGlobalVector("_FogR", new Vector4(day ? 30 : 24, day ? 120 : 84, 1)); }
        void Pier(float x, float z, float yaw, int n, float s = 1) { for (int k = 0; k < n; k++) W.Prop(k % 3 == 1 ? "pier_B" : "pier_A", new Vector3(x + Mathf.Sin(yaw) * k * 6 * s, 0, z + Mathf.Cos(yaw) * k * 6 * s), yaw, s); }
        void Post(float x, float z, float yaw, bool light = false) { W.Prop("harbour_lantern", new Vector3(x, .1f, z), yaw, 1.15f, true); var p = new Vector3(x - Mathf.Cos(yaw) * .7f, 2.5f, z + Mathf.Sin(yaw) * .7f); fx.Mark(3, p.x, p.z, 2, Art.Hex(0xffa040), .25f); if (light) Lamp(p.x, p.z, 0xffb050, .7f); }
        void House(Vector3 p, float s, float turn, float power = .6f) { W.Prop("lighthouse_lantern", p, Pi, s, true); W.Light(fx, p + new Vector3(0, 8.05f * s, 0), turn, power, 60, t); }
        void Fogs(float rate, float w, float z0, float z1, int col, float a) { for (float n = rate * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(R(-w, w), R(.2f, 1.6f), R(z0, z1), R(-.7f, .7f), .05f, 0, R(5, 8), R(3, 6), col, 1, 0, 0, a, true); } }
        void Glints(float rate, int col) { Dust(rate, new Vector3(0, .3f, 2), 9, 4, col, .25f, .1f); }

        /// <summary>Her oar, held in the right hand, the blade up and away from her.</summary>
        void Oar(Puppet p, float yaw, float k, float lean = .35f) => W.PropAt("ferry_oar", Matrix4x4.TRS(p.Bone("handslotr"), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0) * Quaternion.Euler(0, 0, -lean * Mathf.Rad2Deg), Vector3.one * k) * Matrix4x4.Translate(new Vector3(0, -1, 0)));

        // ---------- 1: the dead wait ----------
        void Waiting(bool cut)
        {
            Sea(cut, false); float s = t; Pier(0, -12, 0, 6); Pier(-4.6f, 6.5f, -Pi / 2, 2, .85f); Pier(4.8f, 10, Pi / 2, 3, .85f); House(new Vector3(-15, -.6f, 20), 1.5f, .95f + Mathf.Sin(s * .32f) * .9f); W.Prop("shipwreck", new Vector3(14.5f, -2.2f, 23), 2.4f, 1.35f); W.Prop("rowboat", new Vector3(-5.6f, -.3f + .05f * Mathf.Sin(s), -2.4f), .3f, 2.3f); W.Prop("rowboat_grey", new Vector3(6.4f, -.3f + .05f * Mathf.Sin(s + 1), 2.6f), -.6f, 2.3f);
            foreach (var (x, z, y) in new[] { (-2.7f, -3f, 0f), (2.7f, .6f, Pi), (-2.7f, 5f, 0f), (2.7f, 9f, Pi) }) Post(x, z, y, z < 1); for (int i = 0; i < 13; i++) { float x = Mathf.Sin(i * 2.7f) * 1.35f, z = -6.6f + i * 1.35f + s * .75f; W.Extra(i % 4 == 2 ? Ty.Rogue : Ty.Minion, new Vector3(x, .1f, z), Mathf.Sin(i * 3f) * .12f, 1.02f, i % 4 == 2 ? "Running_C" : "Running_A", s * .42f + i * .3f); fx.Mark(6, x, z, .8f, Color.black, .4f); }
            W.Extra(Ty.Fog, new Vector3(5.2f, .6f + .2f * Mathf.Sin(s * 1.3f), -1.6f), Pi + .7f, .8f, "Flying_Idle", s); W.Extra(Ty.Fog, new Vector3(-9.4f, .5f + .2f * Mathf.Sin(s * 1.1f + 2), 1.5f), Pi - .7f, .75f, "Flying_Idle", s + .8f); Fogs(4, 16, -4, 24, 0x6aa0b4, .16f); Glints(9, 0xffd8a0); lampAt = new Vector3(0, 0, -7);
            Cam(new Vector3(-2.8f, 5.4f, -17), new Vector3(-.4f, 4.3f, -13.6f), new Vector3(.4f, .4f, 4), new Vector3(.4f, .5f, 5), 0, 8, 42); Night(new Vector3(.42f, .2f, 1), 9, 0xe8f4ff);
        }
        // ---------- 2: the girl at the end of the pier ----------
        void Lantern(bool cut)
        {
            Sea(cut, false); float s = t, turn = S(3.6f, 5.4f, s); Pier(0, -9, 0, 2); Post(-2.1f, -.9f, Pi + .3f); W.Prop("crates_stacked", new Vector3(-1.5f, .1f, -5.2f), .4f, .7f); var g1 = P("girl"); g1.Act(s, new Vector3(.1f, .1f, -.7f), .55f + 1.35f * turn, 1.05f, (0, "Idle", true)); fx.Mark(6, .1f, -.7f, .7f, Color.black, .5f); var h = g1.Bone("handslotr", -.34f); W.Prop("hand_lantern", h, .55f + 1.35f * turn, .75f, true); W.Ball(h, .15f + .015f * Mathf.Sin(s * 11), 0xffc060, 1.1f); fx.Mark(3, h.x, h.z, 1.9f, Art.Hex(0xffa040), .4f); Lamp(h.x, h.z - .4f, 0xffb050, .4f); lampAt = new Vector3(1.4f, 0, -2);
            for (int i = 0; i < 2; i++) W.Extra(Ty.Fog, new Vector3(i == 0 ? -7.4f : 8, .5f + .2f * Mathf.Sin(s * 1.2f + i * 2), i == 0 ? 6 : 10), i == 0 ? Pi - .6f : Pi + .4f, .8f, "Flying_Idle", s + i); W.Prop("rowboat_grey", new Vector3(6.6f, -.3f, 7), .6f, 2.2f); Fogs(4, 14, 0, 18, 0x6aa0b4, .15f); Glints(8, 0xffd8a0);
            Cam(new Vector3(3.8f, 2.7f, -9.2f), new Vector3(2.5f, 2, -6.6f), new Vector3(-.3f, .55f, 0), new Vector3(0, .35f, 0), 0, 8, 38); Night(new Vector3(-.34f, .17f, 1), 11, 0xe8f4ff);
        }
        void Hands(float s, float from) { foreach (var (i, x, z, k) in new[] { (0, -3f, -5.4f, 1.25f), (1, 3.4f, -5.2f, 1.3f), (2, 5.6f, -2.6f, 1.15f), (3, -7.2f, -1.4f, 1.2f), (4, 1.2f, -6.6f, 1.05f), (5, 7.4f, .4f, 1.2f), (6, -5.4f, -4.4f, 1.1f) }) W.Prop("dead_hand", new Vector3(x, -1.7f + 1.6f * S(from + i * .35f, from + 1.2f + i * .35f, s) + .05f * Mathf.Sin(s * 2 + i), z), Pi + Mathf.Sin(i * 2f) * .6f, k); }
        // ---------- 3: she comes out of the fog ----------
        void Coming(bool cut)
        {
            Sea(cut, false); Air(0x16323e, 0x10262f, 0xb8dcff, .8f, 0x4a7c98, 0x36586c, 0x22323a); Shader.SetGlobalVector("_FogR", new Vector4(11, 34, 1)); float s = t, k = S(0, 5.4f, s); Pier(-5.4f, -11, 0, 1); var p = new Vector3(Mathf.Lerp(2.6f, .2f, k), .06f * Mathf.Sin(s * 1.7f), Mathf.Lerp(24, .4f, k)); float yaw = Pi + Mathf.Lerp(-.25f, .1f, k); W.Prop("ferryboat", p + new Vector3(0, -.6f, 0), yaw, 5.2f); P("dread").Act(s, p + new Vector3(0, .45f, 0), yaw, 2.5f, (0, "Idle", true)); fx.Mark(3, p.x, p.z, 6, Art.Hex(0x2ab8c8), .5f); Lamp(p.x + 1.4f, p.z - 3.4f, 0x7ae8ff, 1.1f * k); lampAt = new Vector3(0, 0, -5); Hands(s, 3.4f); if (Hit(5.2f)) { fx.Shake(.5f); fx.Ring(0, 0, 2, 12, 1.3f, Sim.TideCol, 1.4f, false); }
            Fogs(9, 14, -3, 14, 0x4a8090, .2f); for (float n = 26 * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(p.x + R(-3, 3), .1f, p.z + R(-3, 1), R(-.6f, .6f), R(.3f, 1), 0, R(1, 2), R(.1f, .24f), 0x8af4ff, 1.8f, -.3f, 0, 1, false); }
            Cam(new Vector3(-1.5f, 2.5f, -13.6f), new Vector3(-.7f, 2.1f, -12), new Vector3(.4f, 2.4f, 0), new Vector3(.2f, 2.3f, 0), 0, 5.6f, 42); if (k > .2f) return; Night(new Vector3(.1f, .2f, 1), 0, 0);
        }
        // ---------- 4: the mask falls ----------
        void Unmasked(bool cut)
        {
            Sea(cut, false); float s = t, q = Mathf.Max(0, s - 2.6f), warm = S(3.4f, 7, s); Pier(-5.4f, -11, 0, 1); House(new Vector3(13, -.8f, 30), 1.3f, 2.2f + s * .1f, .4f); W.Prop("ferryboat", new Vector3(0, -.6f, 0), Pi, 5.2f); lampAt = new Vector3(0, 0, -5);
            if (q <= 0) P("dread").Act(s, new Vector3(0, .45f, 0), Pi - .1f, 2.5f, (0, "Idle", true), (.6f, "Hit_A", false), (1.5f, "Idle", true)); else { P("spirit").Act(s, new Vector3(0, .45f, 0), Pi - .1f, 2.35f, (0, "Unarmed_Idle", true), (3.8f, "Spellcast_Raise", false), (5.6f, "Unarmed_Idle", true)); Oar(P("spirit"), Pi - .1f, 1.5f, .35f + .45f * S(3.8f, 4.3f, s) * (1 - S(5.2f, 6, s))); W.Prop("ferry_mask", new Vector3(.25f + q * 1.75f, Mathf.Max(-6, 3.7f + q * 2 - q * q * 3.1f), -.6f - q), Pi - q * .5f, 2.45f); }
            if (Hit(2.6f)) { fx.Burst(0, 3.4f, -.8f, 60, 0xd8fbff, 0x8af4ff, 5, 1.4f, .34f, 1.8f, 0, 0, false); fx.Ring(0, -.5f, 1, 12, 1.2f, 0xbff4ff, 2, false); fx.Snd("chime", .5f); } if (Hit(4.1f)) { fx.Burst(2.9f, .2f, -2.1f, 40, 0xc8f4ff, 0x6ac8d4, 6, .9f, .3f, 1.2f, 0, 9, false); fx.Ring(2.9f, -2.1f, .4f, 4, .9f, 0xa8ecf4, 1.4f, false); fx.Snd("ice", .25f); }
            float flash = S(2, 2.6f, s) * (1 - S(2.6f, 3.8f, s)); if (flash > 0) W.Ball(new Vector3(0, 3.1f, -.6f), 1.9f * flash, 0xd8fbff, .55f * flash); Lamp(1.6f, -3.6f, 0x9ae8ff, 1.1f * (1 - warm * .5f)); Lamp(-2.6f, -4, 0xffd0a0, .8f * warm); fx.Mark(3, 0, 0, 6, Art.Hex(q > 0 ? 0x7ac8ff : 0x2ab8c8), .5f); Fogs(4, 14, 0, 16, 0x5a94a8, .16f); Glints(10, 0xa8f0ff);
            Cam(new Vector3(-1.9f, 2.5f, -13.6f), new Vector3(-.8f, 2.9f, -10.4f), new Vector3(.2f, 2.1f, 0), new Vector3(.1f, 2, 0), 0, 8, 40); Night(new Vector3(.4f, .2f, 1), 8, 0xe0f4ff);
        }
        // ---------- 5: "You are late" ----------
        void Late(bool cut)
        {
            Sea(cut, true); float s = t; for (int i = 0; i < 2; i++) Pier(-3.2f + i * 4.6f, -5, 0, 2, 1.02f); W.Prop("ferryboat", new Vector3(7, -.4f, 5.2f), 1.1f, 4); P("spirit").Act(s, new Vector3(6.6f, .5f, 5), Pi + .55f, 1.45f, (0, "Unarmed_Idle", true)); Oar(P("spirit"), Pi + .55f, .95f, .3f); lampAt = new Vector3(0, 0, -4);
            float go = S(0, 2.6f, s), x = Mathf.Lerp(3.7f, 1, go); var f = P("magefree"); f.tint = new Vector4(.62f, .42f, 1, .3f); f.Act(s, new Vector3(x, .1f, -.5f), -Pi / 2 - .15f, 1.15f, (0, "Walking_A", true), (2.4f, "Idle", true)); float run = S(2.9f, 4.5f, s); P("girl").Act(s, new Vector3(Mathf.Lerp(-3.8f, -.25f, run), .1f, Mathf.Lerp(-1.2f, -.85f, run)), Mathf.Lerp(Pi + .5f, Pi / 2 + .1f, S(1.6f, 2.6f, s)), .92f, (0, "Idle", true), (2.8f, "Running_A", true), (4.5f, "Cheer", true)); fx.Mark(6, x, -.5f, .8f, Color.black, .35f); if (Hit(4.6f)) fx.Burst(.4f, 1.6f, -.8f, 26, 0xffe0c0, 0xffffff, 2.4f, 1.6f, .2f, 1.6f, 0, -.4f, false);
            Dust(12, new Vector3(0, .4f, 0), 7, 3.5f, 0xffe8b0, .3f, .12f); Cam(new Vector3(-1.9f, 2.3f, -11.6f), new Vector3(.2f, 1.9f, -8.4f), new Vector3(0, .7f, 0), new Vector3(.6f, .55f, 0), 0, 8, 38); Sun(new Vector3(.3f, .06f, 1), 11);
        }
        void Sun(Vector3 d, float size) { var o = g.cam.transform.position; W.Ball(o + d.normalized * 152, size, 0xffe8b0, 1.9f); for (int i = 0; i < 6; i++) W.Bird(new Vector3(-12 + t * 1.4f + i % 3 * 1.7f - i * .8f, 8 + Mathf.Sin(t * .5f + i) * .5f + i * .35f, 24 + i), .35f, t * 9 + i); }
        // ---------- 6: the boats go over ----------
        void Over(bool cut)
        {
            Sea(cut, true); float s = t; Pier(-5.6f, -13, 0, 2, .95f); House(new Vector3(13, -.8f, 15), 1.4f, 0, 0); lampAt = new Vector3(0, 0, -4); var b = new Vector3(0, .06f * Mathf.Sin(s * 1.6f), -4.6f + s * 1.25f); W.Prop("ferryboat", b + new Vector3(0, -.4f, 0), 0, 4); P("spirit").Act(s, b + new Vector3(-.2f, .45f, -1.7f), 0, 1.1f, (0, "Unarmed_Idle", true)); var f = P("magefree"); f.tint = new Vector4(.62f, .42f, 1, .3f); f.Act(s, b + new Vector3(1.35f, .4f, .7f), -.12f, 1.12f, (0, "Idle", true)); P("girl").Act(s, b + new Vector3(-1.4f, .4f, .4f), .2f, .9f, (0, "Idle", true)); Oar(P("spirit"), 0, .72f, .3f + .06f * Mathf.Sin(s * 1.6f));
            foreach (var (x, z, n) in new[] { (-7.8f, 7f, 2), (6.6f, 10f, 2), (-3.6f, 18f, 2), (3.4f, 25f, 1), (-11f, 27f, 2) }) { var p = new Vector3(x, .05f * Mathf.Sin(s * 1.5f + x), z + s * .8f); W.Prop("rowboat_grey", p + new Vector3(0, -.4f, 0), 0, 3.4f); for (int i = 0; i < n; i++) W.Extra(Ty.Minion, p + new Vector3(i * .95f - .47f * (n - 1), .35f, 0), Mathf.Sin(x + i) * .15f, 1, "Idle_Combat", s * .5f + i); }
            for (float n = 14 * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(b.x + R(-1.6f, 1.6f), .08f, b.z - 3, R(-.4f, .4f), .1f, -.5f, R(1, 2), R(.3f, .7f), 0xffffff, .8f, 0, 0, .4f, true); } Dust(8, new Vector3(0, .5f, 4), 10, 4, 0xfff0c0, .3f, .12f);
            Cam(new Vector3(-2.4f, 3.3f, -16), new Vector3(0, 5.6f, -17), new Vector3(0, .6f, 0), new Vector3(0, .4f, 8), 0, 8, 42); Sun(new Vector3(-.07f, .055f, 1), 12);
        }
    }
}
