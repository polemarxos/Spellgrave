using UnityEngine;

namespace Spellgrave
{
    // A boss does not just stand there: the night holds its breath for four seconds while he comes. Any key or a tap skips it. Not in online games, where nobody can wait for the others.
    public partial class Game
    {
        /// <summary>Seconds into the entrance, below zero when there is none.</summary>
        public float intro = -1; public const float IntroLen = 4.6f; Enemy met; System.Collections.Generic.List<Gem> kept; float introWas, introYaw, baseX, baseZ; const float WalkV = 2, IceAt = 2.95f; bool introOut; public bool Entering => intro >= 0; /// <summary>Self-test: he only stands there for his picture.</summary>
        public static bool Pose;
        /// <summary>How black the screen is at the two cuts.</summary>
        public float IntroDark => intro < .3f ? 1 - intro / .3f : Mathf.Clamp01((intro - IntroLen + .3f) / .3f); public Enemy Guest => met;
        /// <summary>What stands under the boss's name.</summary>
        public static string Title(Ty t, int map) => EnemyDef.Of(t).mini ? "Mini-boss" : t == Ty.First ? "He will not let the night end" : map == 0 ? "The first pupil" : map == 1 ? "The second pupil" : map == 2 ? "The third pupil" : map == 3 ? "The fourth pupil" : "She lets nobody across";
        string Fight => sim.boss.ty == Ty.First ? "last" : "boss" + sim.load.map;

        /// <summary>True while the night waits.</summary>
        bool Entrance(float dt)
        {
            if (Co || mode != Mode.Play) return false; if (sim.boss != null && sim.boss != met && sim.won <= 0 && !sim.boss.Dead) { met = sim.boss; intro = 0; introWas = -.01f; introOut = false; introYaw = Angle(met); baseX = met.x; baseZ = met.z; sim.en.RemoveAll(q => q.Dead && q != met); kept = new System.Collections.Generic.List<Gem>(sim.gems); sim.gems.Clear(); sim.warns.Clear(); fx.Clear(); sound.Music(Fight); if (settings) settings = false; }
            if (intro < 0) return false; if (settings) return true; introWas = intro; intro += dt; if (introOut && intro < IntroLen - .3f) intro = IntroLen - .3f; var e = met; if (intro >= IntroLen) { EndIntro(); e.y = 0; e.x = baseX; e.z = baseZ; e.vx = e.vz = 0; e.tm = Mathf.Max(e.tm, 1.45f); e.Play(Cl.Idle, .2f); fx.shake = 0; return false; }
            foreach (var q in sim.en) if (q.Dead && q != e) { q.tm += dt; q.ct += dt; q.mix = Mathf.Min(1, q.mix + dt / .16f); } var H = sim.H; H.vx = H.vz = 0; e.ct += dt * e.rate; e.pt += dt; e.mix = Mathf.Min(1, e.mix + dt / Mathf.Max(.01f, e.fade)); e.rate = 1; float t = intro; bool At(float s) => introWas < s && t >= s; float R(float a, float b) => Random.Range(a, b); float S(float a, float b) { float x = Mathf.Clamp01((t - a) / (b - a)); return x * x * (3 - 2 * x); }
            e.rot = Mathf.Atan2(H.x - e.x, H.z - e.z) * 0 + introYaw; if (Pose) { e.y = 0; return true; } if (e.ty == Ty.First)
            {
                e.y = -5.2f * (1 - S(.2f, 2.2f)) + .02f; if (At(.02f)) e.Play(Cl.Idle, .01f); if (At(2.1f)) e.Play(Cl.Summon, .25f); for (int i = 0; i < 2; i++) if (R(0, 1) < .8f) { float a = R(0, 6.28f), r = R(1, 5); fx.Part(e.x + Mathf.Sin(a) * r, .1f, e.z + Mathf.Cos(a) * r, 0, R(3, 7), 0, R(.6f, 1.3f), .4f, R(0, 1) < .6f ? 0xb06aff : 0xffffff, 1.7f, -.6f, 0, 1, false); } if (At(.3f) || At(1.2f) || At(2.4f)) { fx.Ring(e.x, e.z, 1, 14, 1.1f, 0xb06aff, 2, false); fx.Shake(.5f); fx.Snd("boom", .6f); } if (At(2.4f)) fx.Snd("roar", .9f);
            }
            else if (sim.load.map == 0)
            {   // she climbs out of the ground and calls
                e.y = -4.2f * (1 - S(.3f, 2)); if (At(.02f)) e.Play(Cl.Idle, .01f); if (At(1.9f)) e.Play(Cl.Cast, .25f); if (t < 2 && R(0, 1) < .7f) fx.Smoke(e.x + R(-1.4f, 1.4f), e.z + R(-1.4f, 1.4f), 1, .6f, 0x5a4034, .5f); if (R(0, 1) < .7f) fx.Part(e.x + R(-3, 3), .1f, e.z + R(-3, 3), 0, R(1.5f, 4), 0, R(.7f, 1.4f), .34f, 0x7dff9a, 1.7f, -.4f, 0, 1, false); if (At(.3f)) { fx.Shake(.5f); fx.Snd("spikes", .7f); } if (At(2.6f)) { fx.Ring(e.x, e.z, 1, 15, 1.2f, 0x7dff9a, 2, false); fx.Burst(e.x, 4.5f, e.z, 60, 0x7dff9a, 0xffffff, 8, 1.1f, .4f, 1.7f, 0, 0, false); fx.Shake(.7f); fx.Snd("roar", .8f); }
            }
            else if (sim.load.map == 1)
            {   // he walks out of a snowstorm and splits the ground with his axe
                float left = Mathf.Max(0, 2.1f - t), storm = 1 - S(1.2f, 3), dx = Mathf.Sin(introYaw), dz = Mathf.Cos(introYaw); e.x = baseX - dx * left * WalkV; e.z = baseZ - dz * left * WalkV; if (At(.02f)) e.Play(Cl.Walk, .01f); if (At(2.1f)) e.Play(Cl.Atk, .25f); if (t < 2.1f) e.rate = 1.05f; if (At(.6f) || At(1.2f) || At(1.8f)) { fx.Shake(.35f); fx.Snd("step_dirt", 1); fx.Smoke(e.x, e.z, 5, 1.2f, 0xdcecff, .4f); }
                for (int i = 0; i < 7; i++) if (R(0, 1) < .25f + .75f * storm) { float w = R(-9, 9), b = R(-7, 2.5f); fx.Part(baseX + dx * b + dz * w, R(.2f, 6), baseZ + dz * b - dx * w, dz * 9 * storm + R(-1, 1), -R(.6f, 2.2f), -dx * 9 * storm + R(-1, 1), R(.7f, 1.6f), R(.07f, .17f), 0xe6f2ff, .9f, 0, 0, .9f, true); } if (R(0, 1) < .5f * storm) fx.Smoke(baseX - dx * 5 + dz * R(-5, 5), baseZ - dz * 5 - dx * R(-5, 5), 1, 2.4f, 0xc4d8f4, .45f); if (At(.05f)) fx.Snd("whoosh_heavy", .6f);
                if (At(IceAt)) { fx.Shake(1.1f); fx.Snd("boom", .9f); fx.Snd("ice", .9f); fx.Ring(e.x, e.z, 1, 16, 1, 0xbfeaff, 1.6f, false); fx.Smoke(e.x + dx * 2, e.z + dz * 2, 18, 2.4f, 0xdcecff, .4f); fx.Burst(e.x + dx * 2, .5f, e.z + dz * 2, 60, 0xeaf6ff, 0x8ad8ff, 10, 1.1f, .3f, 1.4f, 0, 9, false); } if (At(IceAt + .35f)) fx.Snd("roar", .8f);
            }
            else if (sim.load.map == 2)
            {   // up through the fire, and one blow with the hammer
                e.y = -4.4f * (1 - S(.4f, 1.5f)); if (At(.02f)) e.Play(Cl.Idle, .01f); if (At(1.7f)) e.Play(Cl.Atk, .2f); int n = t < 1.6f ? 4 : 1; for (int i = 0; i < n; i++) { float a = R(0, 6.28f), r = R(.6f, 2.4f); fx.Part(e.x + Mathf.Sin(a) * r, .1f, e.z + Mathf.Cos(a) * r, 0, R(3, 7), 0, R(.4f, .9f), R(.4f, 1), R(0, 1) < .6f ? 0xff6a1a : 0xffc04a, 1.7f, -.5f, 0, 1, false); } if (At(.35f)) { fx.Shake(.6f); fx.Snd("fire", .9f); fx.Ring(e.x, e.z, 1, 9, .8f, 0xff6a1a, 2, false); } if (At(2.75f)) { fx.Shake(1.2f); fx.Snd("clank", .8f); fx.Snd("boom", .9f); fx.Ring(e.x, e.z, 1, 16, .9f, 0xffb04a, 2, false); fx.Burst(e.x + Mathf.Sin(e.rot) * 2.6f, .4f, e.z + Mathf.Cos(e.rot) * 2.6f, 70, 0xffc04a, 0xff5a1a, 10, 1, .3f, 1.8f, 0, 10, false); } if (At(3.1f)) fx.Snd("roar", .7f);
            }
            else if (sim.load.map == 4 && e.ty == Ty.Beacon)
            {   // the stones move, and what looked like a lighthouse stands up
                e.y = -3.4f * (1 - S(.3f, 2.1f)); if (At(.02f)) e.Play(Cl.Idle, .01f); if (At(2.2f)) e.Play(Cl.Cast, .25f); if (t < 2.2f && R(0, 1) < .7f) fx.Smoke(e.x + R(-2.4f, 2.4f), e.z + R(-2.4f, 2.4f), 1, 1.1f, 0x6a7a88, .5f); if (At(.3f) || At(.9f) || At(1.5f)) { fx.Shake(.5f); fx.Snd("spikes", .6f); } if (R(0, 1) < .6f) fx.Part(e.x + R(-3, 3), .1f, e.z + R(-3, 3), 0, R(2, 5), 0, R(.4f, .9f), R(.12f, .3f), 0xbff4ff, 1.2f, 6, 0, 1, true); if (At(2.4f)) { fx.Ring(e.x, e.z, 1, 14, 1, 0xffd070, 2, false); fx.Shake(.8f); fx.Snd("boom", .7f); fx.Snd("roar", .6f); }
            }
            else if (sim.load.map == 4)
            {   // out of the fog in her boat, on a wave that carries it over the stone; the Harbour Master walks behind his
                float left = 13 * (1 - S(.1f, 2.3f)), dx = Mathf.Sin(introYaw), dz = Mathf.Cos(introYaw); e.x = baseX - dx * left; e.z = baseZ - dz * left; bool boat = e.ty == Ty.Ferry; if (!boat) { left = Mathf.Max(0, 2.2f - t) * WalkV; e.x = baseX - dx * left; e.z = baseZ - dz * left; } e.y = boat ? .75f + .1f * Mathf.Sin(t * 3) : 0; if (At(.02f)) e.Play(boat ? Cl.Idle : Cl.Walk, .01f); if (At(2.3f)) e.Play(Cl.Cast, .3f); if (At(.05f)) fx.Snd("whoosh_heavy", .7f); if (At(.5f)) fx.Snd("chain_creak", .8f);
                for (int i = 0; i < 6; i++) { float w = R(-3.2f, 3.2f), b = R(-5, 5); fx.Part(e.x + dx * b + dz * w, .15f, e.z + dz * b - dx * w, dx * left * .5f, R(.4f, 1.6f), dz * left * .5f, R(.5f, 1.1f), R(.3f, .8f), R(0, 1) < .5f ? 0x8adce4 : 0xe4fbff, .8f, 1.2f, 0, .55f, true); } if (R(0, 1) < .7f) fx.Smoke(e.x + R(-6, 6), e.z + R(-6, 6), 1, 2.8f, 0x7aa8b8, .4f);
                if (At(2.3f)) { fx.Shake(1); fx.Snd("boom", .8f); fx.Ring(e.x, e.z, 1, 14, 1, Sim.TideCol, 2, false); fx.Smoke(e.x + dx * 3, e.z + dz * 3, 16, 2.6f, 0xa8d8e4, .4f); fx.Burst(e.x + dx * 3, .4f, e.z + dz * 3, 70, 0xbff4ff, 0x4adce0, 10, 1.1f, .34f, 1.5f, 0, 9, false); } if (At(2.9f)) { fx.Snd("roar", .9f); fx.Shake(.6f); }
            }
            else
            {   // down from the dark under the roof, in a storm of pages
                e.y = 15 * (1 - S(.2f, 2.5f)); if (At(.02f)) e.Play(Cl.Idle, .01f); if (At(2.4f)) e.Play(Cl.Cast, .3f); for (int i = 0; i < 2; i++) if (R(0, 1) < .8f) { float a = R(0, 6.28f), r = R(1.5f, 4.5f); fx.Part(e.x + Mathf.Sin(a) * r, e.y + R(0, 5), e.z + Mathf.Cos(a) * r, Mathf.Cos(a) * 4, R(-1.5f, .5f), -Mathf.Sin(a) * 4, R(1, 2), R(.2f, .36f), 0xf2e6c6, .95f, 0, 0, 1, true); } if (At(.3f)) fx.Snd("whoosh_heavy", .8f); if (At(2.8f)) { fx.Ring(e.x, e.z, 1, 15, 1.1f, Sim.PageCol, 2, false); fx.Shake(.7f); fx.Snd("roar", .7f); fx.Snd("boom", .5f); for (int i = 0; i < 50; i++) { float a = R(0, 6.28f), v = R(3, 9); fx.Part(e.x, R(1, 5), e.z, Mathf.Sin(a) * v, R(0, 5), Mathf.Cos(a) * v, R(2, 4), R(.2f, .36f), 0xf2e6c6, .95f, 0, 2, 1, true); } }
            }
            return true;
        }
        /// <summary>Everything that lay on the ground is there again.</summary>
        void EndIntro() { if (kept != null) { sim.gems.InsertRange(0, kept); kept = null; } intro = -1; }
        public void SkipIntro() { if (intro > .6f) introOut = true; }
        /// <summary>Looks for the side from which nothing stands in the way.</summary>
        float Angle(Enemy e)
        {
            float best = -1, yaw = Mathf.PI; for (int i = 0; i < 24; i++) { float a = Mathf.PI + (i % 2 == 0 ? 1 : -1) * (i / 2) * .27f, free = 9; for (float d = 2; d < 14; d += .8f) { float x = e.x + Mathf.Sin(a) * d, z = e.z + Mathf.Cos(a) * d; if (x * x + z * z > 42 * 42) free = Mathf.Min(free, 0); foreach (var c in sim.allies) free = Mathf.Min(free, Mathf.Sqrt((c.x - x) * (c.x - x) + (c.z - z) * (c.z - z)) - 1.2f); free = Mathf.Min(free, Mathf.Sqrt((sim.H.x - x) * (sim.H.x - x) + (sim.H.z - z) * (sim.H.z - z)) - 1.2f); foreach (var c in sim.cols) free = Mathf.Min(free, Mathf.Sqrt((c.x - x) * (c.x - x) + (c.z - z) * (c.z - z)) - c.r); } if (sim.load.map == 1 && e.ty != Ty.First) for (float d = 1; d < 5; d++) foreach (var c in sim.cols) free = Mathf.Min(free, Mathf.Sqrt((c.x - e.x + Mathf.Sin(a) * d) * (c.x - e.x + Mathf.Sin(a) * d) + (c.z - e.z + Mathf.Cos(a) * d) * (c.z - e.z + Mathf.Cos(a) * d)) - c.r - .8f); if (sim.load.map == 4 && e.ty != Ty.First) foreach (float w in new[] { .5f, .3f, .1f, -.12f }) for (float d = 2; d < 17; d += .5f) { float x = e.x + Mathf.Sin(a + w) * d, z = e.z + Mathf.Cos(a + w) * d; free = Mathf.Min(free, Mathf.Sqrt((sim.H.x - x) * (sim.H.x - x) + (sim.H.z - z) * (sim.H.z - z)) - 1.6f); foreach (var c in sim.cols) free = Mathf.Min(free, Mathf.Sqrt((c.x - x) * (c.x - x) + (c.z - z) * (c.z - z)) - c.r - .4f); } float v = Mathf.Min(free, 2.2f) - i * .02f; if (v > best) { best = v; yaw = a; } }
            return yaw;
        }
        /// <summary>The camera stands low in front of him.</summary>
        void IntroCam()
        {
            var e = met; float k = intro / IntroLen, h = e.sc, side = .5f - .62f * k, d = (5 - .9f * k) * h; if (Phone.On) d *= .94f; if (!Pose && sim.load.map == 4 && e.ty != Ty.First) d *= e.ty == Ty.Beacon ? 1.3f : e.ty == Ty.Ferry ? 1.3f : 1.18f; if (Pose) { d *= 1.16f; side = -.42f; } float a = introYaw + side; var c = new Vector3(baseX + Mathf.Sin(a) * d, (.6f + .45f * k) * h, baseZ + Mathf.Cos(a) * d); float s = fx.shake * fx.shake * .35f, up = Mathf.Clamp(e.y, -1.4f * h, 3.4f * h); c += new Vector3(Random.Range(-s, s), Random.Range(-s, s), Random.Range(-s, s)); cam.transform.position = c; cam.transform.LookAt(new Vector3(baseX, (sim.load.map == 4 && !Pose ? 1.12f : .98f) * h + up * .8f, baseZ)); cam.fieldOfView = 40;
        }
        void IntroThings()
        {
            var e = met; int m = e.ty == Ty.First ? 9 : sim.load.map; float t = intro; float G(float a, float b) { float x = Mathf.Clamp01((t - a) / (b - a)); return x * x * (3 - 2 * x); }
            int col = m == 9 ? 0xb06aff : m == 0 ? 0x5aff9a : m == 1 ? 0x6ac8ff : m == 2 ? 0xff7a2a : m == 4 ? Sim.TideCol : Sim.PageCol; fx.Mark(4, e.x, e.z, 1.7f * e.sc, Art.Hex(col, 1.4f), .9f * G(.1f, .8f), .001f); fx.Mark(3, e.x, e.z, 2.6f * e.sc, Art.Hex(col), (m == 1 ? .3f : .7f) * G(.1f, .8f)); fx.Light(e.x + Mathf.Sin(introYaw) * 3, e.z + Mathf.Cos(introYaw) * 3, col, m == 1 ? .4f : .8f); fx.Light(e.x + Mathf.Sin(introYaw + .8f) * 4, e.z + Mathf.Cos(introYaw + .8f) * 4, m == 1 ? 0xcfe6ff : 0xffe0c0, .6f);
            if (Pose) return; if (m == 4 && e.ty == Ty.Ferry) { world.Prop("ferryboat", new Vector3(e.x, -.5f + .1f * Mathf.Sin(t * 3), e.z), introYaw, 5.2f); for (int i = 0; i < 7; i++) { float a = introYaw + 1.1f + i * .68f, k = G(1.9f + i * .12f, 2.6f + i * .12f); world.Prop("dead_hand", new Vector3(baseX + Mathf.Sin(a) * 4.3f, -1.6f + 1.55f * k + .05f * Mathf.Sin(t * 5 + i), baseZ + Mathf.Cos(a) * 4.3f), a + Mathf.PI, 1.25f); } } if (m == 1 && t > IceAt) for (int i = 0; i < 14; i++) { float a = i * .449f + .2f, near = Mathf.Cos(a - introYaw), k = G(IceAt + i % 4 * .06f, IceAt + .25f + i % 4 * .06f), h = (near > .2f ? .8f : 1.8f + i % 3 * .8f) * k, r = 3.4f + i % 2 * .7f; world.Crystal(new Vector3(e.x + Mathf.Sin(a) * r, -.05f, e.z + Mathf.Cos(a) * r), Quaternion.Euler(Mathf.Cos(a) * 24, i * 25, -Mathf.Sin(a) * 24), .5f, h + .01f, i % 2 == 0 ? 0x5a9ad8 : 0x88c0ec); }
            if (m == 0) for (int i = 0; i < 5; i++) { float a = introYaw + 2 + i * .56f, r = 4.6f; world.Extra(i == 2 ? Ty.Warrior : Ty.Minion, new Vector3(e.x + Mathf.Sin(a) * r, 0, e.z + Mathf.Cos(a) * r), introYaw, i == 2 ? 1.5f : 1.02f, "Spawn_Ground_Skeletons", Mathf.Max(0, t - 1.5f - i * .12f)); }
        }
    }

    public partial class Hud
    {
        /// <summary>Two black bars and the name.</summary>
        void IntroPage()
        {
            if (Game.Pose) return; bool ph = Phone.On; if (ph) Canvas(); float t = g.intro, w = ph ? W : 1920, h = ph ? 640 : 1080, bar = Screen.height * .1f * Mathf.Clamp01(t / .5f); Ink = new Color(.02f, .01f, .03f, 1); GUI.DrawTexture(new Rect(0, 0, Screen.width, bar), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, Screen.height - bar, Screen.width, bar), Texture2D.whiteTexture); Ink = Color.white;
            float a = Mathf.Clamp01((t - 1.9f) / .5f); if (a > 0) { var c = Art.Ui(0xffd890); c.a = a; var d = Moon; d.a = Mathf.Clamp01((t - 2.4f) / .5f); float y = h * .69f; Txt(X(0, y, w, ph ? 70 : 120), g.Guest.T.name, (int)((ph ? 58 : 100) * (1.12f - .12f * a)), c, 2, TextAnchor.MiddleCenter); Txt(X(0, y + (ph ? 68 : 118), w, ph ? 34 : 50), Game.Title(g.Guest.ty, g.sim.load.map), ph ? 25 : 36, d, 0, TextAnchor.MiddleCenter); }
            if (t > .6f) { var c = Dim; c.a = .75f * Mathf.Clamp01((t - .6f) / .5f); Txt(X(0, h - (ph ? 48 : 78), w - (ph ? 26 : 50), 34), ph && !g.pad ? "Tap to skip" : g.pad ? Pad.Name(Pad.B.A) + ": skip" : "Space: skip", ph ? 18 : 22, c, 0, TextAnchor.MiddleRight); }
            float k = g.IntroDark; if (k > 0) { Ink = new Color(.03f, .01f, .06f, k); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); Ink = Color.white; } if (Event.current.type == EventType.MouseDown) { Event.current.Use(); g.SkipIntro(); }
        }
    }
}
