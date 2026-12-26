using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The moving pictures of the story. Every scene is played inside the game with its own places, people and light. A scene depends only on its clock, so it can start anywhere.</summary>
    public partial class Film
    {
        /// <summary>Somebody on the stage: any mesh on any skeleton, posed on the processor.</summary>
        class Puppet
        {
            readonly Skel sk; readonly List<(MeshData d, Mesh m, Material mat, Texture2D t, float[] px)> parts = new List<(MeshData, Mesh, Material, Texture2D, float[])>(); readonly float[] pose, tmp, world; readonly Matrix4x4[] one = new Matrix4x4[1]; readonly Vector4[] v1 = new Vector4[1], v2 = { new Vector4(0, 0, 1, 0) }; readonly MaterialPropertyBlock b = new MaterialPropertyBlock(); Matrix4x4 at; /// <summary>A colour laid over everything (alpha = how much): ice, a ghost, light.</summary>
            public Vector4 tint;
            public Puppet(string skel, string tex, int glow, int rim, params string[] meshes)
            {
                sk = Art.Skeleton(skel); pose = new float[sk.bones * 10]; tmp = new float[sk.bones * 10]; world = new float[sk.bones * 12];
                foreach (var n in meshes) { var d = Art.Data(n, sk); var t = new Texture2D(d.slots * 3, 1, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var m = Art.Mat("Crowd"); m.enableInstancing = true; m.SetTexture("_MainTex", Art.Tex(tex)); m.SetTexture("_BoneTex", t); m.SetVector("_BoneSize", new Vector4(d.slots * 3, 1)); m.SetColor("_Glow", Art.Ui(glow)); m.SetColor("_Rim", Art.Ui(rim)); parts.Add((d, Art.Build(d), m, t, new float[d.slots * 12])); }
            }
            /// <summary>Stands at a place and does what the list says: from second "at" on this clip, blended in over a third of a second.</summary>
            public void Act(float t, Vector3 p, float yaw, float s, params (float at, string clip, bool loop)[] keys)
            {
                int k = 0; while (k < keys.Length - 1 && t >= keys[k + 1].at) k++; var q = keys[k]; sk.Sample(sk.Get(q.clip), Mathf.Max(0, t - q.at), q.loop, pose); if (k > 0 && t - q.at < .35f) { var o = keys[k - 1]; float w = (t - q.at) / .35f; sk.Sample(sk.Get(o.clip), Mathf.Max(0, t - o.at), o.loop, tmp); sk.Blend(pose, tmp, 1 - w * w * (3 - 2 * w)); }
                sk.World(pose, world); at = Matrix4x4.TRS(p, Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), Vector3.one * s); if (Art.Mute) return; one[0] = at; v1[0] = tint; b.SetVectorArray("_Tint", v1); b.SetVectorArray("_Anim", v2); foreach (var x in parts) { x.d.Row(world, x.px, 0); x.t.SetPixelData(x.px, 0); x.t.Apply(false); Graphics.DrawMeshInstanced(x.m, 0, x.mat, one, 1, b, UnityEngine.Rendering.ShadowCastingMode.On, true); }
            }
            public Vector3 Bone(string n, float up = 0) { int i = sk.Bone(n) * 12; return at.MultiplyPoint3x4(new Vector3(world[i + 3], world[i + 7] + up, world[i + 11])); }
            /// <summary>The same figure without one of its things.</summary>
            public Puppet Without(string part) { foreach (var x in parts) { var l = new List<int>(); for (int i = 0; i < x.d.tris.Length; i++) if (x.d.parts[(int)x.d.part[x.d.tris[i]]] != part) l.Add(x.d.tris[i]); x.m.triangles = l.ToArray(); } return this; }
            public void Free() { foreach (var p in parts) { Object.Destroy(p.m); Object.Destroy(p.mat); Object.Destroy(p.t); } }
        }

        // ---------- which pages move, and how their cuts lie ----------
        /// <summary>The start of every shot, in seconds.</summary>
        static readonly Dictionary<string, float[]> Cuts = new Dictionary<string, float[]> { ["spell"] = new[] { 0f, 7 }, ["grave"] = new[] { 0f, 6.5f }, ["pupils"] = new[] { 0f, 9 }, ["away"] = new[] { 0f }, ["reads"] = new[] { 0f }, ["escape"] = new[] { 0f }, ["still"] = new[] { 0f }, ["told"] = new[] { 0f }, ["sleep"] = new[] { 0f }, ["wait"] = new[] { 0f }, ["lantern"] = new[] { 0f }, ["ferry"] = new[] { 0f }, ["mask"] = new[] { 0f }, ["late"] = new[] { 0f }, ["cross"] = new[] { 0f },
            ["boss0"] = new[] { 0f, 7 }, ["boss1"] = new[] { 0f, 7.5f }, ["boss2"] = new[] { 0f, 7 }, ["seal0"] = new[] { 0f }, ["seal1"] = new[] { 0f, 5.5f }, ["seal2"] = new[] { 0f }, ["open"] = new[] { 0f }, ["free"] = new[] { 0f }, ["dawn"] = new[] { 0f, 6.5f }, ["rest"] = new[] { 0f } };
        public static bool Has(string pic) => Cuts.ContainsKey(pic); public static Film Now; public static bool On => Now != null;
        /// <summary>Seconds this picture has already run on the pages before (the names of the makers roll over the last one).</summary>
        public static float Ahead; static float Clock => Story.T + Ahead;
        /// <summary>How black the screen is: at the start and around a cut.</summary>
        public static float Dark { get { if (Now == null) return 1; float d = 1 - Mathf.Clamp01(Clock / .8f); foreach (float c in Cuts[Now.pic]) if (c > 0) d = Mathf.Max(d, 1 - Mathf.Clamp01(Mathf.Abs(Clock - c) / .4f)); return d; } }

        readonly Game g; readonly string pic; readonly FxView fx; WorldView W => g.world; Sim set; int shot = -1; float t, was; readonly Dictionary<string, Puppet> cast = new Dictionary<string, Puppet>(); static Batch hat; readonly System.Random dice = new System.Random(5);
        Film(Game g, string pic) { this.g = g; this.pic = pic; fx = g.fx; }
        /// <summary>Called for every page. The stage stays open as long as the next page moves too.</summary>
        public static void Open(Game g, string pic) { Ahead = 0; if (!Has(pic)) { Close(); return; } if (Now != null) { Now.Clean(); } Now = new Film(g, pic); }
        void Clean() { foreach (var p in cast.Values) p.Free(); cast.Clear(); fx.Clear(); }
        public static void Close() { if (Now == null) return; var n = Now; Now = null; n.Clean(); n.g.Restage(); }

        Puppet P(string n) { if (cast.TryGetValue(n, out var p)) return p; switch (n) { case "mage": p = new Puppet("kay", "first", 0, 0xb48aff, "mage"); break; case "magefree": p = new Puppet("kay", "first", 0, 0xb48aff, "mage").Without("2H_Staff"); break; case "magebare": p = new Puppet("kay", "first", 0, 0xb48aff, "mage").Without("Mage_Hat"); break; case "caller": p = new Puppet("kay", "skeleton", 0x7dff9a, 0x3f9a70, "skelmage"); break; case "king": p = new Puppet("kay", "skelice", 0x7ae8ff, 0x4a9ae0, "warrior"); break; case "forge": p = new Puppet("kay", "cinder", 0, 0xff5a14, "forgelord"); break; case "dread": p = new Puppet("kay", "ferry", 0x8af4ff, 0x3ac0d0, "ferry"); break; case "spirit": p = new Puppet("kay", "spirit", 0x9ad0ff, 0x9ad8ff, "spirit"); break; case "girl": p = new Puppet("kay", "girl", 0, 0xffc0d8, "girl"); break; case "demon": p = new Puppet("demon", "demon", 0, 0xff5a8a, "demon"); break; case "folk0": case "folk1": case "folk2": case "folk3": string f = new[] { "rogue", "barbarian", "ranger", "knight" }[n[4] - '0']; p = new Puppet("kay", f == "ranger" ? "rogue" : f, 0, 0xbfeaff, "b_" + f); break; default: p = new Puppet("kay", "runaway", 0xffd070, 0x6a8aff, "runaway"); break; } cast[n] = p; return p; }
        /// <summary>True in the one frame in which the clock passes this second.</summary>
        bool Hit(float s) => was < s && t >= s && t - was < .5f; float R(float a, float b) => a + (float)dice.NextDouble() * (b - a); static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        void Stage(int map, System.Predicate<Placed> away) { set = new Sim(Cls.Knight, 77, new Loadout { map = map }); set.allies.Clear(); set.props.RemoveAll(away); W.Build(set); g.Look(map); fx.Clear(); }
        /// <summary>The camera glides from a to b and looks from la to lb.</summary>
        void Cam(Vector3 a, Vector3 b, Vector3 la, Vector3 lb, float from, float to, float fov = 36) { float k = S(from, to, t), slow = Mathf.Max(0, t - to) * .02f; var c = g.cam; c.fieldOfView = fov; var p = Vector3.Lerp(a, b, k + slow * (1 - k * .5f)); c.transform.position = p + new Vector3(Mathf.Sin(t * .7f) * .05f, Mathf.Sin(t * .9f) * .04f, 0); c.transform.LookAt(Vector3.Lerp(la, lb, k)); }
        void Air(int fog, int back, int sun, float power, int sky, int side, int low, float k = 1, int fog0 = 0, int back0 = 0, int sun0 = 0, float power0 = 0, int sky0 = 0, int side0 = 0, int low0 = 0)
        {
            Color M(int a, int b) => k >= 1 ? Art.Ui(a) : Color.Lerp(Art.Ui(b), Art.Ui(a), k); Shader.SetGlobalVector("_FogC", M(fog, fog0).linear); Shader.SetGlobalVector("_FogR", new Vector4(20, 74, 1)); g.cam.backgroundColor = M(back, back0); g.sun.color = M(sun, sun0); g.sun.intensity = Mathf.Lerp(power0, power, k); RenderSettings.ambientSkyColor = M(sky, sky0); RenderSettings.ambientEquatorColor = M(side, side0); RenderSettings.ambientGroundColor = M(low, low0);
        }
        /// <summary>Stars and a moon, far behind everything.</summary>
        void Night(Vector3 moon, float size, int col, float bright = 1) { var o = g.cam.transform.position; for (int i = 0; i < 90; i++) { float a = i * 2.39996f, h = .06f + .8f * Mathf.Repeat(i * .618f, 1), c = Mathf.Sqrt(1 - h * h * .8f); W.Ball(o + new Vector3(Mathf.Sin(a) * c, h, Mathf.Abs(Mathf.Cos(a)) * c + .1f) * 150, Mathf.Min(1, bright) * (.12f + .22f * Mathf.Repeat(i * .37f, 1)) * (.8f + .2f * Mathf.Sin(t * 2 + i)), 0xdfe4ff, 1.4f * bright); } if (size > 0) W.Ball(o + moon.normalized * 152, size * Mathf.Min(1, bright), col, 1.15f * bright); }
        /// <summary>A ring of writing that turns.</summary>
        void Script(Vector3 c, float r, float turn, int col, float bright, float show = 1, float tilt = 0) { int n = (int)(r * 13); var q0 = Quaternion.Euler(tilt, 0, tilt * .6f); for (int i = 0; i < n * show; i++) { float h = Mathf.Repeat(i * .7548f, 1), a = i / (float)n * Mathf.PI * 2 + turn; if (h < .16f) continue; var q = q0 * Quaternion.Euler(0, a * Mathf.Rad2Deg, 0); var p = c + q * new Vector3(0, 0, r); W.Stroke(p, q * Quaternion.Euler(0, 0, h * 50 - 25), new Vector3(.022f, .07f + .11f * h, .022f), col, bright); if (i % 2 == 0) W.Stroke(p + q * new Vector3(.08f, .1f * (h - .5f), 0), q, new Vector3(.09f, .02f, .02f), col, bright); } }
        void Sheets(float rate, Vector3 c, float w, float h) { for (float n = rate * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(c.x + R(-w, w), c.y + R(0, h), c.z + R(-w, w) * .6f, R(-.5f, .5f), -R(.4f, 1), R(-.4f, .4f), 5, R(.16f, .3f), 0xf2e6c6, .95f, 0, 0, 1, true); } }
        void Dust(float rate, Vector3 c, float w, float h, int col, float up = .4f, float size = .12f) { for (float n = rate * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(c.x + R(-w, w), c.y + R(0, h), c.z + R(-w, w), R(-.3f, .3f), up * R(.5f, 1.5f), R(-.3f, .3f), R(1.4f, 3), size * R(.6f, 1.6f), col, 1.8f, -.3f, 0, 1, false); } }
        void Leaves(float rate) { for (float n = rate * dt; n > 0; n--) { if (R(0, 1) > n) break; fx.Part(R(-14, 14), R(4, 8), R(-6, 14), R(-1.6f, -.4f), -R(.7f, 1.3f), R(-.5f, .5f), 6, .2f, R(0, 1) < .5f ? 0xd8722a : 0xc89a3a, 1, 0, 0, .9f, true); } }
        void Hat(Vector3 p, float yaw, float roll, float s) { if (hat == null) { var m = Art.Mat("Prop"); m.mainTexture = Art.Tex("first"); hat = new Batch(Art.Part(Art.Data("mage", Art.Skeleton("kay")), "Mage_Hat"), m, true); } hat.Add(Matrix4x4.TRS(p, Quaternion.Euler(-6, yaw * Mathf.Rad2Deg, roll), Vector3.one * s), Vector4.zero); }
        void Lamp(float x, float z, int col, float power) => fx.Light(x, z, col, power);
        const float Pi = Mathf.PI; float dt;

        public void Draw(float step)
        {
            dt = step; was = t; t = Clock; var cuts = Cuts[pic]; int now = 0; while (now < cuts.Length - 1 && t >= cuts[now + 1]) now++; bool cut = now != shot; if (cut) { shot = now; was = t - .001f; }
            float s = t - cuts[now]; switch (pic) { case "spell": if (now == 0) Mourning(cut, s); else Casting(cut, s); break; case "grave": if (now == 0) Falling(cut, s); else Rising(cut, s); break; case "pupils": if (now == 0) Sealing(cut, false); else Heroes(cut, s); break; case "away": Sealing(cut, true); break; case "reads": Reading(cut); break; case "escape": Escape(cut); break; case "still": Dawn(cut); break; case "told": Told(cut); break; case "sleep": Asleep(cut); break; case "wait": Waiting(cut); break; case "lantern": Lantern(cut); break; case "ferry": Coming(cut); break; case "mask": Unmasked(cut); break; case "late": Late(cut); break; case "cross": Over(cut); break; default: Old(now, cut, s); break; }
            W.Marks(set, fx, g.clock); W.DrawStill(); W.Flush(); hat?.Flush(); Shader.SetGlobalVector("_HeroPos", g.cam.transform.position + g.cam.transform.forward * .5f); Shader.SetGlobalVector("_BossPos", Vector4.zero); fx.Tick(step, g.cam); fx.Draw(lampAt); g.post.hurt = 0;
        }
        Vector3 lampAt;

        // ---------- 1: he lost everyone, and began the spell ----------
        void Mourning(bool cut, float s)
        {
            if (cut) Stage(0, p => p.x * p.x + p.z * p.z < 90 || p.z < 2 && p.z > -26 && Mathf.Abs(p.x) < 13); Air(0x34265a, 0x1a1440, 0xc8b0ff, .8f, 0x6a68b8, 0x504a88, 0x3a2a40); lampAt = new Vector3(0, 0, 2.2f);
            for (int i = 0; i < 3; i++) { float x = (i - 1) * 2.1f; W.Prop("gravestone", new Vector3(x, 0, 3 + (i == 1 ? .5f : 0)), Pi + (i - 1) * -.12f, 1.75f); W.Prop("candle_triple", new Vector3(x + .75f, 0, 2.2f), i, 1.5f, true); fx.Mark(3, x + .7f, 2.2f, 2.4f, Art.Hex(0xff9a3c), .5f); }
            P("mage").Act(s, new Vector3(0, 0, -.1f), 0, 1.12f, (0, "2H_Melee_Idle", true)); Leaves(5); Dust(5, new Vector3(0, .2f, 2), 5, 2, 0xffc070); fx.Mark(6, 0, -.1f, .9f, Color.black, .5f);
            Cam(new Vector3(4.6f, 2.2f, -10.4f), new Vector3(2.9f, 2, -8.2f), new Vector3(.4f, .7f, 1), new Vector3(.5f, .7f, 1.4f), 0, 8, 38); Night(new Vector3(-.36f, .2f, 1), 8, 0xe8ecff);
        }
        void Casting(bool cut, float s)
        {
            if (cut) Stage(3, p => p.x * p.x + p.z * p.z < 40 || p.z < 0 && p.z > -22 && Mathf.Abs(p.x) < 6); Air(0x1c1a4c, 0x100e2e, 0xa8b0ff, .8f, 0x6a68c8, 0x504a98, 0x46305a); float k = S(.8f, 4, s); lampAt = new Vector3(0, 0, -.4f);
            P("mage").Act(s, Vector3.zero, Pi, 1.12f, (0, "2H_Melee_Idle", true), (.9f, "Spellcast_Raise", false), (2, "Spellcasting", true)); fx.Mark(4, 0, 0, 3.4f, Art.Hex(0xb06aff, 1.5f), k, .001f); fx.Mark(3, 0, 0, 6, Art.Hex(0x8a4aff), .8f * k); if (k > 0) { Lamp(.6f, -1.6f, 0xa870ff, .55f * k); Script(new Vector3(0, .9f, 0), 2.3f, t * .5f, 0xc890ff, 2.6f, k); Script(new Vector3(0, 2.3f, 0), 3, -t * .38f, 0xffd890, 2.4f, S(2.5f, 6, s), 9); Script(new Vector3(0, 3.7f, 0), 2.1f, t * .6f, 0xc890ff, 2.6f, S(4.5f, 8, s), -7); }
            Dust(40 * k, new Vector3(0, .1f, 0), 3.2f, .6f, 0xb07aff, 2.6f, .2f); Sheets(5, new Vector3(0, 2, 2), 8, 5); if (Hit(9) || Hit(11.2f) || Hit(14) || Hit(17)) fx.Ring(0, 0, .5f, 12, 1.6f, 0xb06aff, 2, false);
            Cam(new Vector3(3.6f, 1.2f, -6.4f), new Vector3(-3, 5.2f, -9.6f), new Vector3(0, .8f, 0), new Vector3(0, .9f, 0), 0, 11, 40);
        }
        // ---------- 2: he died, and the spell went on ----------
        void Falling(bool cut, float s)
        {
            if (cut) Stage(3, p => p.x * p.x + p.z * p.z < 40 || p.z < 0 && p.z > -22 && Mathf.Abs(p.x) < 6); Air(0x1c1a4c, 0x100e2e, 0xa8b0ff, .7f, 0x6a68c8, 0x504a98, 0x46305a); lampAt = new Vector3(0, 0, -.4f); float bad = S(1.9f, 4.5f, s);
            var who = P(s < 2 ? "mage" : "magebare"); who.Act(s, Vector3.zero, Pi, 1.12f, (0, "Spellcasting", true), (1.7f, "Death_A", false));
            if (s >= 2) { float q = Mathf.Clamp01((s - 2) / 1.1f), hop = s < 3.1f ? 0 : .22f * Mathf.Max(0, Mathf.Sin(Mathf.Clamp01((s - 3.1f) / .35f) * Pi)); var a = new Vector3(0, 2, .35f); var b = new Vector3(2.1f, .1f, -.5f); var h = Vector3.Lerp(a, b, q); h.y = Mathf.Lerp(a.y, b.y, q * q) + 1.1f * q * (1 - q) + hop; Hat(h, Pi + q * 2.2f, -34 * Mathf.Sin(q * Pi) + 3, 1.12f); fx.Mark(6, h.x, h.z, .8f, Color.black, .45f * q); } // his hat comes off and lies on the floor if (Hit(1.7f)) { fx.Ring(0, 0, .5f, 9, .9f, 0xffffff, 2, false); fx.Burst(0, 1.6f, 0, 40, 0xc890ff, 0xffffff, 6, 1, .3f, 1.6f, 0, 0, false); }
            int c = bad < .5f ? 0xc890ff : 0x7dffb0; fx.Mark(4, 0, 0, 3.4f + bad, Art.Hex(c, 1.5f), 1, .001f); fx.Mark(3, 0, 0, 6 + 3 * bad, Art.Hex(bad < .5f ? 0x8a4aff : 0x2aa070), .8f); Lamp(.6f, -1.6f, c, .5f); float w = t * (.5f + bad * 1.2f); Script(new Vector3(0, .9f, 0), 2.3f + bad * .8f, w, c, 2.6f); Script(new Vector3(0, 2.3f, 0), 3 + bad * 1.4f, -w * .8f, bad < .5f ? 0xffd890 : 0xa8ffd0, 2.4f, 1, 9); Script(new Vector3(0, 3.7f, 0), 2.1f + bad * 2, w * 1.1f, c, 2.6f, 1, -7); Dust(40, new Vector3(0, .1f, 0), 3.6f, .6f, c, 2.6f, .2f); Sheets(8, new Vector3(0, 2, 2), 8, 5);
            Cam(new Vector3(-3, 3.4f, -8.4f), new Vector3(1.4f, 1.5f, -6), new Vector3(0, .7f, 0), new Vector3(0, .2f, 0), 0, 6.5f, 40);
        }
        void Rising(bool cut, float s)
        {
            if (cut) Stage(0, p => p.x * p.x + p.z * p.z < 100 || p.z < 4 && p.z > -28 && Mathf.Abs(p.x) < 14); Air(0x2c2856, 0x161440, 0xa8bcff, 1.05f, 0x7484cc, 0x5a5898, 0x3a3050); lampAt = new Vector3(0, 0, -20);
            for (int i = 0; i < 15; i++)
            {
                float x = (i % 5 - 2) * 3.3f + (i / 5 % 2) * 1.5f, z = i / 5 * 3.6f + .4f, at = .5f + Mathf.Repeat(i * .618f, 1) * 4.2f, q = s - at; W.Prop(i % 3 == 0 ? "grave_A" : i % 3 == 1 ? "gravestone" : "grave_B", new Vector3(x, 0, z + 1.4f), Pi + (i % 4 - 1.5f) * .08f, 1.35f); if (q < 0) { fx.Mark(3, x, z, 1.4f, Art.Hex(0x4affa0), .5f * S(-1, 0, q)); continue; }
                float up = EnemyDef.Of(Ty.Minion).dur[(int)Cl.Rise]; fx.Mark(3, x, z, 2.2f, Art.Hex(0x4affa0), Mathf.Max(0, 1 - q * .3f)); float go = Mathf.Max(0, q - up - .5f) * 1.7f; var p = new Vector3(x * (1 + go * .02f), 0, z - go); if (p.z < -14) continue; var ty = i == 7 ? Ty.Warrior : i % 4 == 1 ? Ty.Rogue : Ty.Minion; float sc = i == 7 ? 1.6f : 1.02f; bool walk = q > up + .5f; W.Extra(ty, p, Pi + Mathf.Sin(i * 3f) * .12f, sc, q < up ? "Spawn_Ground_Skeletons" : walk ? "Running_" + (ty == Ty.Rogue ? "C" : "A") : "Idle_Combat", q < up ? q : walk ? (q - up) * .55f + i : q); if (q < up * .7f && R(0, 1) < .3f) fx.Smoke(x, z, 1, .6f, 0x5a4034, .4f);
            }
            for (int i = 0; i < 3; i++) W.Extra(Ty.Wraith, new Vector3(Mathf.Sin(s * .5f + i * 2.1f) * 6, 3 + i * .7f + Mathf.Sin(s + i) * .3f, 7 + i * 1.5f + Mathf.Cos(s * .5f + i * 2.1f) * 3), s * .5f + i * 2.1f + Pi / 2, .9f, "Fast_Flying", s + i); Dust(22, new Vector3(0, .1f, 3), 9, .5f, 0x5affa8, 1.4f, .16f); Leaves(3);
            Cam(new Vector3(-3.4f, 1.5f, -8.6f), new Vector3(2.4f, 2.3f, -10.4f), new Vector3(0, .5f, 3), new Vector3(0, .4f, 3), 0, 10, 40); Night(new Vector3(.4f, .19f, 1), 9, 0xd8ffe8);
        }
        // ---------- 3: three seals, and the pupil who ran away with the first page ----------
        void Sealing(bool cut, bool fourth)
        {
            if (cut) Stage(0, p => p.x * p.x + p.z * p.z < 110 || p.z < 4 && p.z > -28 && Mathf.Abs(p.x) < 14); Air(0x2e2252, 0x17113a, 0xa8b0ff, .75f, 0x6468b8, 0x504888, 0x362a48); float s = t; lampAt = new Vector3(0, 0, 1.4f);
            W.Prop("grave_A", new Vector3(0, 0, 2.6f), Pi, 1.5f); Hat(new Vector3(.12f, 3.0f, 2.6f), Pi + .3f, -8, 1.25f); for (int i = 0; i < 2; i++) W.Prop("candle_triple", new Vector3((i * 2 - 1) * 1.9f, 0, 2.4f), i, 1.7f, true);
            (string who, Vector3 p, int c, string hold)[] q = { ("caller", new Vector3(-4.1f, 0, 1.2f), 0x5aff9a, "Spellcasting"), ("king", new Vector3(4.1f, 0, 1.2f), 0x6ac8ff, "Spellcasting"), ("forge", new Vector3(2.5f, 0, -2.6f), 0xff8a3a, "Spellcasting") }; var grave = new Vector3(0, .5f, 2.2f);
            for (int i = 0; i < 3; i++) { float at = (fourth ? -3 : 1) + i * 1.4f, k = S(at + .4f, at + 1.4f, s); var d = grave - q[i].p; float yaw = Mathf.Atan2(d.x, d.z); P(q[i].who).Act(s, q[i].p, yaw, 1.3f, (-9, "Idle_Combat", true), (at, "Spellcast_Raise", false), (at + 1, q[i].hold, true)); fx.Mark(6, q[i].p.x, q[i].p.z, 1, Color.black, .5f); if (k <= 0) continue; if (Hit(at + 1.2f)) { fx.Ring(0, 2.2f, .5f, 6, .8f, q[i].c, 2, false); fx.Burst(0, .8f, 2.2f, 26, q[i].c, 0xffffff, 5, .9f, .3f, 1.6f, 0, 0, false); } fx.Mark(4, 0, 2.2f, 2 + i * .9f, Art.Hex(q[i].c, 1.4f), .95f * k, .001f); fx.Beam(P(q[i].who).Bone("handslotr", .3f), grave, q[i].c, t + i); fx.Mark(3, q[i].p.x, q[i].p.z, 2.4f, Art.Hex(q[i].c), .5f * k); if (i == (int)(s * 3) % 3) Lamp(q[i].p.x * .5f, 1.4f, q[i].c, .9f); }
            Dust(16, new Vector3(0, .1f, 2), 4, .5f, 0xb07aff, 1.6f, .16f); Leaves(3);
            if (fourth)
            {   // he begs, nobody listens, and he runs past us with the page in his hand
                float run = Mathf.Max(0, s - 5.6f), turn = S(5.1f, 5.7f, s); var p = new Vector3(-1.6f - run * 1.1f, 0, -2.4f - run * 4.6f); P("runaway").Act(s, p, turn * (Pi + .24f) + (1 - turn) * .3f, 1.05f, (0, "Idle", true), (1.2f, "Hit_A", false), (1.9f, "Spellcast_Raise", false), (3.1f, "Idle", true), (3.6f, "Throw", false), (5.1f, "Running_B", true)); fx.Mark(6, p.x, p.z, .9f, Color.black, .5f); if (s > 4.2f) { var h = P("runaway").Bone("handslotr", .35f); W.Sheet(h, turn * Pi + Mathf.Sin(t * 3) * .3f, .75f); fx.Mark(3, h.x, h.z, 2.6f, Art.Hex(Sim.PageCol), .8f); Lamp(h.x, h.z, Sim.PageCol, .9f); Dust(26, h, .3f, .3f, Sim.PageCol, .3f, .14f); }
                Cam(new Vector3(1.6f, 2.2f, -11.2f), new Vector3(.2f, 2, -12.4f), new Vector3(-.2f, .9f, 0), new Vector3(-.6f, .8f, -1), 1, 8, 40);
            }
            else Cam(new Vector3(-3.6f, 1.9f, -10.6f), new Vector3(1.6f, 4, -12.4f), new Vector3(0, 1, 1), new Vector3(0, .9f, .6f), 0, 9, 40); Night(new Vector3(fourth ? .42f : -.34f, .185f, 1), 8, 0xe8e4ff);
        }
        /// <summary>The heroes who stand together in the story: the player's own, but never fewer than eight.</summary>
        static System.Collections.Generic.List<int> Together() { var l = new System.Collections.Generic.List<int>(); foreach (int c in Game.Order) if (Game.Unlocked((Cls)c) || c < 8) l.Add(c); return l; }
        void Heroes(bool cut, float s)
        {
            if (cut) { Stage(0, p => Mathf.Abs(p.x) < 7.5f && p.z < 27 || p.z < 4 && p.z > -32 && Mathf.Abs(p.x) < 13); foreach (var r in W.rigs) { r.Play("idle", 0); r.Play("run", 0); } } Air(0x3a2a58, 0x1c1640, 0xffb880, .95f, 0x7478b8, 0x585488, 0x40304a); const float V = 5, stop = 6.6f; bool on = s < stop; float z0 = 22 - Mathf.Min(s, stop) * V; lampAt = new Vector3(0, 0, z0 - 2);
            var all = Together(); for (int i = 0; i < all.Count; i++) { int c = all[i]; float k = i - (all.Count - 1) / 2f, x = k * Mathf.Min(1.75f, 14f / all.Count), z = z0 + Mathf.Abs(k) * 9.2f / Mathf.Max(8, all.Count); var r = W.rigs[c]; if (!on) r.Play("idle", .3f); r.Tick(dt, on ? V / (4.45f * 1.12f) : 1); r.Draw(WorldView.HeroAt(x, 0, z, Pi - (on ? 0 : x * .04f)), Vector4.zero); fx.Mark(6, x, z, .85f, Color.black, .5f); fx.Mark(3, x, z, 2.2f, Art.Hex(ClassDef.All[c].color), on ? .25f : .5f); if (on && R(0, 1) < dt * 7) fx.Part(x + R(-.3f, .3f), .1f, z, R(-.5f, .5f), .7f, .8f, .6f, .8f, 0x6a5444, 1, 1, 0, .3f, true); }
            if (Hit(9 + stop)) { fx.Shake(.4f); fx.Ring(0, z0, 1, 9, .7f, 0xffd890, 1.5f, false); } Leaves(9); for (int i = 0; i < 6; i++) W.Extra(Ty.Wraith, new Vector3(Mathf.Sin(s * .4f + i * 1.05f) * 11, 4.5f + (i % 3), z0 + 14 + Mathf.Cos(s * .4f + i * 1.05f) * 4), s * .4f + i * 1.05f + Pi / 2, .9f, "Fast_Flying", s + i);
            var o = new Vector3(0, 0, z0); Cam(o + new Vector3(2.6f, 1.5f, -7.6f), o + new Vector3(-1.8f, 2.7f, -11), o + new Vector3(0, .8f, 0), o + new Vector3(0, .5f, 0), 0, 8.5f, 42); Night(new Vector3(-.34f, .18f, 1), 10, 0xffe0b0);
        }

        // ---------- the tower ----------
        void Hall(bool cut) { if (cut) Stage(3, p => p.x * p.x + p.z * p.z < 60 || p.z < 0 && p.z > -26 && Mathf.Abs(p.x) < 9); Air(0x1c1a4c, 0x100e2e, 0xb0b8ff, .85f, 0x6c6cd0, 0x524ca0, 0x4a325c); }
        void Class(float s, float leave, bool face) { for (int i = 0; i < 11; i++) { int row = i < 5 ? 0 : 1; float k = row == 0 ? i - 2 : i - 7.5f, x = k * 1.75f, z = -2.6f - row * 1.9f + Mathf.Abs(k) * .35f, look = face ? Mathf.Atan2(-x, 1.6f - z) + Mathf.Sin(s * .8f + i * 2) * .14f : Pi + Mathf.Sin(i * 5f) * .3f, q = s - leave - Mathf.Repeat(i * .618f, 1) * 4.6f; if (q > 0) { if (q - dt <= 0) { fx.Burst(x, 1.2f, z, 14, 0xbfe0ff, 0xffffff, 2.4f, 1.1f, .26f, 1.6f, 0, -1, false); fx.Snd("chime", .12f); } } W.Extra(Ty.Ghost, new Vector3(x, q > 0 ? .3f * Mathf.Max(0, 1 - q * 3) + .02f : .34f + Mathf.Sin(s * 1.7f + i * 1.3f) * .1f, z), look, .74f, q > 0 ? "Death" : "Flying_Idle", q > 0 ? q : s + i * .37f, i % 4); if (q < 0) fx.Mark(3, x, z, 1.5f, Art.Hex(0x7ab8ff), .4f); } }
        void Guards(float s, float down) { foreach (int k in new[] { -1, 1 }) W.Extra(Ty.Armour, new Vector3(k * 5.6f, .17f * S(down + .4f, down + 1, s), 1.4f), Pi + k * .5f, 1.5f, s > down ? "Death_A" : "Idle_Combat", s > down ? s - down : s + k); }
        void Reading(bool cut)
        {
            Hall(cut); float s = t; lampAt = new Vector3(0, 0, .4f); W.Prop("lectern", new Vector3(-1.5f, 0, .9f), .5f, 1.15f); W.Prop("book_open", new Vector3(-1.5f, 1.62f, .9f), .5f, .8f); P("runaway").Act(s, new Vector3(0, .5f + Mathf.Sin(s * 1.3f) * .08f, 1.2f), Pi, 1.5f, (0, "Idle", true), (2.2f, "Spellcast_Raise", false), (3.4f, "Spellcasting", true)); var h = new Vector3(1.75f, 3 + Mathf.Sin(s * 1.8f) * .08f, .6f); W.Sheet(h, -.25f, 1.35f); fx.Mark(3, 0, .4f, 4, Art.Hex(Sim.PageCol), .7f); Lamp(1.6f, -.8f, Sim.PageCol, .55f + .08f * Mathf.Sin(s * 9));
            float k = S(2.6f, 6, s); fx.Mark(4, 0, 1.2f, 3.2f, Art.Hex(Sim.PageCol, 1.2f), .8f * k, .001f); Script(new Vector3(0, .9f, 1.2f), 2.6f, s * .45f, Sim.PageCol, 2.3f, k); Script(new Vector3(0, 4.2f, 1.2f), 2.4f, -s * .32f, Sim.PageCol, 2.1f, S(4.5f, 9, s), 8); Class(s, 1e6f, true); Guards(s, 1e6f); Sheets(5, new Vector3(0, 2, 0), 8, 5); Dust(16, new Vector3(0, .3f, 0), 5, 2.5f, 0xffd890);
            Cam(new Vector3(-4.6f, 3.4f, -11.6f), new Vector3(2.8f, 5, -11), new Vector3(0, 1.1f, 0), new Vector3(0, 1, .4f), 0, 11, 40);
        }
        void Escape(bool cut)
        {
            Hall(cut); float s = t, fly = Mathf.Max(0, s - 4.6f), y = S(1.6f, 3.4f, s) * .7f + fly * fly * 1.9f; var p = new Vector3(fly * fly * .5f, y, 1.2f - fly * 1.2f); lampAt = new Vector3(0, 0, -1); if (y < 24) { P("runaway").Act(s, p, Pi, 1.75f, (0, "Idle", true), (.6f, "Spellcast_Raise", false), (1.8f, "Spellcasting", true)); W.Runaway(p, Pi, 1.75f, s, s < 1.6f ? .3f : 1); fx.Mark(3, p.x, p.z, 5, Art.Hex(Sim.PageCol), .8f * Mathf.Max(0, 1 - y * .08f)); Lamp(p.x + 1.4f, p.z - 1, Sim.PageCol, Mathf.Max(0, 1.3f - y * .1f)); }
            if (Hit(4.6f)) { fx.Ring(0, 1.2f, 1, 14, 1.1f, Sim.PageCol, 2, false); fx.Smoke(0, 1.2f, 22, 2, 0x6a6488, .5f); for (int i = 0; i < 70; i++) { float a = R(0, 6.28f), v = R(2, 7); fx.Part(0, R(.5f, 3), 1.2f, Mathf.Sin(a) * v, R(1, 6), Mathf.Cos(a) * v, R(3, 6), R(.18f, .34f), 0xf2e6c6, .95f, 0, 1.2f, 1, true); } fx.Snd("whoosh_heavy", .5f); }
            for (int i = 0; i < 8; i++) { float a = s * .7f + i * .785f, r = 5.4f - S(3, 6, s) * -1.5f; W.Extra(Ty.Ghost, new Vector3(Mathf.Sin(a) * r, .5f + Mathf.Sin(s * 2 + i) * .3f, 1.2f + Mathf.Cos(a) * r * .7f), a + Pi / 2, .74f, "Fast_Flying", s + i * .3f, i % 4); } Sheets(12, new Vector3(0, 3, 0), 7, 5); Dust(20, new Vector3(0, .3f, 1), 4, 3, 0xffd890, .8f);
            Cam(new Vector3(2.4f, 1.2f, -8.6f), new Vector3(-1.2f, 1.6f, -10.2f), new Vector3(0, 1.4f, 1), new Vector3(0, 2.4f, 1), 0, 6, 44);
        }
        // ---------- after the ending: the sun is up, but not over the tower ----------
        void Dawn(bool cut)
        {
            if (cut) Stage(0, p => p.x * p.x + p.z * p.z < 50 || p.z < 4 && p.z > -28 && Mathf.Abs(p.x) < 14 || p.z > 0 && Mathf.Abs(p.x - p.z * .16f) < 7 + p.z * .06f); Air(0xd08c80, 0xe8a088, 0xffc890, 1.25f, 0x9890c0, 0xa88088, 0x5a4438); lampAt = new Vector3(0, -9, 0); float s = t; var o = new Vector3(9, 0, 62);
            W.Prop("building_tower_A_blue", o, Pi, 13); if (cut) for (int i = 0; i < 90; i++) Cloud(o, R(.5f, 5)); for (float n = 24 * dt; n > 0; n--) { if (R(0, 1) > n) break; Cloud(o, 5); } for (int i = 0; i < 14; i++) W.Ball(o + new Vector3(Mathf.Sin(i * 2.4f) * 12, 24 + i % 5 * 1.4f, -15), .14f + .06f * (i % 3), 0xe0e8ff, 2.4f * (.7f + .3f * Mathf.Sin(s * 3 + i))); W.Ball(o + new Vector3(0, 13, -6), .8f + .1f * Mathf.Sin(s * 5), Sim.PageCol, 2.6f);
            for (int i = 0; i < 7; i++) { float a = s * .5f + i * .6f; W.Bird(new Vector3(-10 + s * 1.5f + i % 3 * 1.6f - i * .8f, 6.5f + Mathf.Sin(a) * .5f + i * .35f, 14 + i), .35f, s * 9 + i); } Leaves(4); Dust(8, new Vector3(0, .3f, 4), 9, 3, 0xffe8b0);
            int c = Pref.Class; var rig = W.rigs[c]; if (cut) rig.Play("idle", 0); rig.Tick(dt, 1); rig.Draw(WorldView.HeroAt(-4.4f, 0, 0, .35f), Vector4.zero); fx.Mark(6, -4.4f, 0, .9f, Color.black, .4f);
            Cam(new Vector3(-3.6f, 2.4f, -10.4f), new Vector3(-1.6f, 2.6f, -9.4f), new Vector3(-2.6f, 2.4f, 6), new Vector3(1.6f, 4.4f, 14), 0, 9, 42);
        }
        void Cloud(Vector3 o, float life) { float a = R(0, 6.28f), r = Mathf.Sqrt(R(0, 1)); fx.Part(o.x + Mathf.Sin(a) * r * 15, 29 + (1 - r) * 5 + R(-2, 2), o.z + Mathf.Cos(a) * r * 8 - 6, R(-.5f, .5f), R(-.1f, .1f), 0, life, R(7, 12), new[] { 0x3a2f66, 0x2a2254, 0x4c4080 }[(int)R(0, 2.99f)], 1, .1f, 0, .8f, true); }
        void Pair(float s, float beat, float page) { int c = Pref.Class; var rig = W.rigs[c]; rig.Tick(dt, 1); rig.Draw(WorldView.HeroAt(-2.1f, 0, -.9f, 1.05f), Vector4.zero); fx.Mark(6, -2.1f, -.9f, .9f, Color.black, .5f); }
        void Told(bool cut)
        {
            Hall(cut); float s = t; if (cut) W.rigs[Pref.Class].Play("idle", 0); Pair(s, 0, 0); var p = new Vector3(1.7f, 0, 1.3f); float low = S(3, 7, s); P("runaway").Act(s, p, Pi + 1.05f, 1.35f, (0, "Idle_Combat", true), (3.2f, "Hit_A", false), (4, "Idle", true)); W.Runaway(p, Pi + 1.05f, 1.35f, s * (1 - low * .6f), .5f - .5f * low); fx.Mark(3, 1, .4f, 4, Art.Hex(Sim.PageCol), .5f); Lamp(-.2f, -1, Sim.PageCol, .4f - .15f * low); lampAt = new Vector3(-1, 0, -1.4f);
            for (int i = 0; i < 6; i++) W.Extra(Ty.Ghost, new Vector3((i - 2.5f) * 2.3f, .34f + Mathf.Sin(s * 1.5f + i) * .1f, 4.4f + (i % 2) * .8f), Pi + Mathf.Sin(s * .6f + i) * .2f, .74f, "Flying_Idle", s + i * .4f, i % 4); Sheets(3, new Vector3(0, 2, 1), 7, 5); Dust(12, new Vector3(0, .3f, 1), 5, 2.5f, 0xffd890, .2f);
            Cam(new Vector3(-1.6f, 2.2f, -11.6f), new Vector3(.8f, 2, -10.2f), new Vector3(.2f, 1, .4f), new Vector3(.3f, 1.1f, .5f), 0, 10, 38);
        }
        void Asleep(bool cut)
        {
            Hall(cut); float s = t, up = S(3, 12, s); Air(0xd89a78, 0xf4bc88, 0xffcc88, 1.5f, 0xb0a4d0, 0xb89098, 0x6e5048, up, 0x1c1a4c, 0x100e2e, 0xb0b8ff, .85f, 0x6c6cd0, 0x524ca0, 0x4a325c); lampAt = new Vector3(0, -20 * up, .4f); W.Prop("lectern", new Vector3(0, 0, .5f), 0, 1.15f); P("runaway").Act(s, new Vector3(-1.2f, 0, 1.6f), Pi - .35f, 1.12f, (0, "Idle", true)); float k = S(.6f, 2.4f, s); if (s < 11) { W.Sheet(Vector3.Lerp(new Vector3(-.3f, 2.3f, .9f), new Vector3(0, 1.62f, .42f), k), 0, 1.05f * (1 - S(9, 11, s)), k * 65); fx.Mark(3, 0, .4f, 3.6f, Art.Hex(Sim.PageCol), .6f * (1 - up)); }
            Class(s, 2.6f, false); Guards(s, 7); Dust(26 * up, new Vector3(0, .3f, 0), 7, 4, 0xffe0a0, .3f); Sheets(3, new Vector3(0, 2, 1), 7, 5); if (up > .05f) W.Ball(g.cam.transform.position + new Vector3(-26, 8 + 30 * up, 146), 11, 0xffe0a0, 2.2f * up);
            Cam(new Vector3(2.6f, 2.4f, -9.6f), new Vector3(-1.6f, 3.4f, -10.8f), new Vector3(0, .7f, .4f), new Vector3(0, 1, 1), 0, 12, 40);
        }
    }
}
