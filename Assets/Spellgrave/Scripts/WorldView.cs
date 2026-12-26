using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Spellgrave
{
    /// <summary>Draws the graveyard and everything alive in it.</summary>
    public class WorldView
    {
        readonly Dictionary<string, (Mesh m, int tex)> props = Art.Props(); readonly List<GameObject> ground = new List<GameObject>(); readonly Material[] propMat = new Material[Tx], lampMat = new Material[Tx], dynMat = new Material[Tx]; const int Tx = 6; readonly Material grassMat, groundMat; readonly List<(Mesh m, Material mat, Matrix4x4[] x)> still = new List<(Mesh, Material, Matrix4x4[])>(); readonly MaterialPropertyBlock none = new MaterialPropertyBlock();
        readonly Crowd[] crowd = new Crowd[(int)Ty.Count], ally = new Crowd[AllyDef.All.Length]; readonly Crowd[] ghosts = new Crowd[3]; readonly Crowd rider; readonly Batch glow, gem, spike, knife, axe, bolt, shield, blade, hammer, star, wing, body, bow, magnet, tips, wind; readonly Dictionary<string, Batch> dyn = new Dictionary<string, Batch>(); public readonly HeroRig[] rigs = new HeroRig[ClassDef.All.Length]; int map;
        static readonly Vector4 Ice = new Vector4(.17f, .6f, 1, .62f), Fire = new Vector4(1, .1f, .007f, .28f), Venom = new Vector4(.12f, .6f, .04f, .22f), Hex = new Vector4(.55f, .02f, .25f, .3f), Dazed = new Vector4(.85f, .6f, .15f, .22f), Ghost = new Vector4(.2f, .5f, 1, .8f), Soul = new Vector4(.35f, .85f, 1, .75f), Smoked = new Vector4(.2f, .25f, .24f, .35f);

        public WorldView()
        {
            for (int i = 0; i < crowd.Length; i++) { var T = EnemyDef.All[i]; var sk = Art.Skeleton(T.skel); for (int c = 0; c < T.clips.Length; c++) { var k = sk.Get(T.clips[c]); T.dur[c] = k.dur; T.foot[c] = k.foot; } if (T.run > 0) T.foot[0] = T.run; crowd[i] = new Crowd(T.skel, T.mesh, T.tex, T.glow, T.rim, T.clips); }
            for (int i = 0; i < ally.Length; i++) { var D = AllyDef.All[i]; if (D.skel != null) ally[i] = new Crowd(D.skel, D.mesh, D.tex, D.glow, D.rim, new[] { D.spawn, D.idle, D.run, D.atk, D.die }); } for (int i = 0; i < 3; i++) { var T = EnemyDef.Of(Ty.Ghost); ghosts[i] = new Crowd(T.skel, T.mesh, "ghost" + (i + 1), T.glow, T.rim, T.clips); } rider = new Crowd("kay", "knight", "knight", 0, 0xb0e0ff, new[] { "Running_A" });
            for (int i = 0; i < rigs.Length; i++) rigs[i] = new HeroRig(ClassDef.All[i]); var kay = Art.Skeleton("kay");
            for (int i = 0; i < Tx; i++) { propMat[i] = W("props" + i); lampMat[i] = W("props" + i); lampMat[i].SetFloat("_Lamp", 1); dynMat[i] = W("props" + i); } grassMat = Art.Mat("Grass"); groundMat = Art.Mat("Ground");
            box = new Batch(Art.Cube(), White(), true); glow = new Batch(Art.Ball(), Art.Mat("Glow"), false); gem = new Batch(Art.Octa(), Art.Mat("Glow"), false); spike = new Batch(Art.Cone(5, .42f, 2.6f), White(), true); body = new Batch(Art.Octa(), White(), true); wing = new Batch(Art.Wing(), White(), true); star = new Batch(Art.Star4(), White(), true); wind = new Batch(Funnel.Make(), White(), true); magnet = new Batch(Horseshoe.Make(false), White(), true); tips = new Batch(Horseshoe.Make(true), White(), true);
            Batch P(string mesh, string part, float len, string tex = null) => new Batch(Art.Piece(Art.Data(mesh, kay), part, len), W(tex ?? mesh), true); knife = P("rogue", "Knife", 1.15f); axe = P("barbarian", "1H_Axe", 1.7f); shield = P("knight", "Badge_Shield", 1.25f); blade = P("knight", "1H_Sword", 1.5f); hammer = P("paladin", "Holy_Hammer", 1.5f); bow = P("ranger", "2H_Crossbow", 2.1f, "rogue"); bolt = new Batch(Art.Ball(6, 8), Art.Mat("Glow"), false);
        }
        static Material W(string t) { var m = Art.Mat("Prop"); m.mainTexture = Art.Tex(t); return m; } static Material White() { var m = Art.Mat("Prop"); m.mainTexture = Texture2D.whiteTexture; return m; }
        /// <summary>A piece of scenery that comes and goes: a chest, a banner, a lantern.</summary>
        Batch Dyn(string n, bool lamp = false) { string k = n + (lamp ? "*" : ""); if (!dyn.TryGetValue(k, out var b)) { var q = props[n]; dyn[k] = b = new Batch(q.m, lamp ? lampMat[q.tex] : dynMat[q.tex], true); } return b; }
        public void Build(Sim s)
        {
            foreach (var g in ground) { Object.Destroy(g.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(g); } ground.Clear(); still.Clear(); map = s.load.map; var sh = new Vector4[3]; for (int i = 0; i < 3; i++) sh[i] = new Vector4(s.plazas[i].x, 0, s.plazas[i].z); Shader.SetGlobalVectorArray("_Shrines", sh); groundMat.SetFloat("_X", map); foreach (var m in propMat) m.SetFloat("_Snow", map == 1 ? .92f : 0); foreach (var m in lampMat) m.SetFloat("_Snow", map == 1 ? .8f : 0); foreach (var m in propMat) { m.SetFloat("_Dark", map == 2 ? .8f : 1); m.SetFloat("_Fade", 1); }
            Snowy(0); Shader.SetGlobalVector("_BossPos", Vector4.zero); foreach (var t in new[] { Ty.Minion, Ty.Rogue, Ty.Warrior, Ty.Archer, Ty.Caster }) { var m = crowd[(int)t].batch.mat; m.SetTexture("_MainTex", Art.Tex(s.map.tex)); if (t != Ty.Rogue && t != Ty.Caster) m.SetColor("_Glow", Art.Ui(s.map.glow)); }
            var bag = new Dictionary<string, List<Matrix4x4>>(); foreach (var p in s.props) { if (!bag.TryGetValue(p.name, out var l)) bag[p.name] = l = new List<Matrix4x4>(); l.Add(Matrix4x4.TRS(new Vector3(p.x, p.y, p.z), Quaternion.Euler(0, p.ry * Mathf.Rad2Deg, 0), Vector3.one * p.s)); }
            foreach (var k in bag) { if (!props.TryGetValue(k.Key, out var q)) { Debug.LogError("[World] no prop " + k.Key); continue; } still.Add((q.m, k.Key.Contains("lantern") || k.Key.Contains("candle") || k.Key.Contains("torch") ? lampMat[q.tex] : propMat[q.tex], k.Value.ToArray())); }
            var plane = new Mesh { vertices = new[] { new Vector3(-95, 0, -95), new Vector3(-95, 0, 95), new Vector3(95, 0, 95), new Vector3(95, 0, -95) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, uv = new Vector2[4], triangles = new[] { 0, 1, 2, 0, 2, 3 } }; plane.RecalculateBounds(); Obj("ground", plane, groundMat); if (map < 2) Grass(s);
        }
        void Obj(string name, Mesh m, Material mat) { var g = new GameObject(name); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; ground.Add(g); }
        void Grass(Sim s)
        {
            const int C = 6; const float half = 60; var v = new List<Vector3>[C * C]; var c = new List<Color>[C * C]; var u = new List<Vector2>[C * C]; var f = new List<Vector2>[C * C]; for (int i = 0; i < C * C; i++) { v[i] = new List<Vector3>(); c[i] = new List<Color>(); u[i] = new List<Vector2>(); f[i] = new List<Vector2>(); }
            int Cell(float x, float z) => Mathf.Clamp((int)((x + half) / (2 * half) * C), 0, C - 1) * C + Mathf.Clamp((int)((z + half) / (2 * half) * C), 0, C - 1);
            for (int n = 0; n < (map == 1 ? 2600 : 9500);)
            {
                float a = Random.value * Mathf.PI * 2, r = Mathf.Sqrt(Random.value) * 58, x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (s.Path(x, z) < .5f) continue; n++; int k = Cell(x, z); float sc = Random.Range(.7f, 1.5f); var col = Color.HSVToRGB(Random.Range(.12f, .22f), Random.Range(.5f, .7f), Random.Range(.26f, .42f)).linear; if (map == 1) col = Color.HSVToRGB(Random.Range(.5f, .6f), Random.Range(.12f, .28f), Random.Range(.3f, .5f)).linear; col.a = 1; float rot = Random.value * 6;
                for (int i = 0; i < 6; i++) { float b = i / 6f * Mathf.PI * 2 + rot + Random.value * .5f, q = Random.Range(.05f, .16f) * sc, h = Random.Range(.28f, .62f) * sc, w = .055f * sc, bx = Mathf.Cos(b) * q, bz = Mathf.Sin(b) * q, o = b + 1.2f; v[k].Add(new Vector3(x + bx - Mathf.Cos(o) * w, 0, z + bz - Mathf.Sin(o) * w)); v[k].Add(new Vector3(x + bx + Mathf.Cos(o) * w, 0, z + bz + Mathf.Sin(o) * w)); v[k].Add(new Vector3(x + bx * 2.6f, h, z + bz * 2.6f)); for (int t = 0; t < 3; t++) { c[k].Add(col); u[k].Add(new Vector2(t == 2 ? 1 : 0, 0)); f[k].Add(new Vector2(x, z)); } }
            }
            for (int n = 0; n < (map == 1 ? 0 : 3200); n++)
            {
                float a = Random.value * Mathf.PI * 2, r = Mathf.Sqrt(Random.value) * 56, x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; int k = Cell(x, z); var col = Color.HSVToRGB(Random.Range(.03f, .1f), Random.Range(.75f, .95f), Random.Range(.4f, .72f)).linear; col.a = 0; var q = Quaternion.Euler(Random.Range(-14f, 14f), Random.value * 360, Random.Range(-14f, 14f)); float w = Random.Range(.08f, .18f), h = w * .62f; var o = new Vector3(x, .05f + Random.value * .03f, z);
                Vector3 A = o + q * new Vector3(-w, 0, -h), B = o + q * new Vector3(-w, 0, h), D = o + q * new Vector3(w, 0, h), E = o + q * new Vector3(w, 0, -h); foreach (var p in new[] { A, B, D, A, D, E }) { v[k].Add(p); c[k].Add(col); u[k].Add(Vector2.zero); f[k].Add(new Vector2(x, z)); }
            }
            for (int i = 0; i < C * C; i++) { if (v[i].Count == 0) continue; var m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.SetVertices(v[i]); m.SetColors(c[i]); m.SetUVs(0, u[i]); m.SetUVs(1, f[i]); var nr = new Vector3[v[i].Count]; var t = new int[v[i].Count]; for (int k = 0; k < t.Length; k++) { nr[k] = Vector3.up; t[k] = k; } m.normals = nr; m.triangles = t; m.RecalculateBounds(); var b = m.bounds; b.Expand(1); m.bounds = b; Obj("grass", m, grassMat); }
        }
        public void DrawStill() { if (Art.Mute) return; foreach (var s in still) for (int i = 0; i < s.x.Length; i += 500) { int n = Mathf.Min(500, s.x.Length - i); if (i == 0 && n == s.x.Length) Graphics.DrawMeshInstanced(s.m, 0, s.mat, s.x, n, none, ShadowCastingMode.On, true); else { var part = new Matrix4x4[n]; System.Array.Copy(s.x, i, part, 0, n); Graphics.DrawMeshInstanced(s.m, 0, s.mat, part, n, none, ShadowCastingMode.On, true); } } }

        static Matrix4x4 At(float x, float y, float z, float yaw, float s) { float sn = Mathf.Sin(yaw) * s, cs = Mathf.Cos(yaw) * s; var m = new Matrix4x4(); m.m00 = cs; m.m02 = sn; m.m03 = x; m.m11 = s; m.m13 = y; m.m20 = -sn; m.m22 = cs; m.m23 = z; m.m33 = 1; return m; }
        public static Matrix4x4 HeroAt(float x, float y, float z, float yaw) => At(x, y, z, yaw, 1.12f);
        static float Smooth(float m) => m * m * (3 - 2 * m);

        static Vector4 Hot(int c, float b) { var q = Art.Hex(c, b); return new Vector4(q.r, q.g, q.b, 0); } static Vector4 Flat(int c, float b = 1) { var q = Art.Hex(c, b); return new Vector4(q.r, q.g, q.b, 1); }
        static Matrix4x4 Lie(float x, float y, float z, float yaw, float spin, float s) => Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0) * Quaternion.Euler(0, spin * Mathf.Rad2Deg, 0), Vector3.one * s);

        static Vector4 Champ(int k) { var c = Art.Hex(Sim.ChampCol[k]); return new Vector4(c.r, c.g, c.b, .42f); }
        public void Draw(Sim s, FxView fx, float time)
        {
            var H = s.H; foreach (var e in s.en)
            {
                var C = crowd[(int)e.ty]; float y = e.y; bool big = e.Boss; if (e.ty == Ty.Ghost) { int hat = (e.side > 0 ? 1 : 0) + (e.sc > .74f ? 2 : 0); if (hat > 0) C = ghosts[hat - 1]; } if (e.ty >= Ty.Teacher) y += Guests(e, fx, time); if (e.Dead && !big && e.tm > 1.5f) y -= (e.tm - 1.5f) * 1.1f; if (e.T.fly && e.st == St.Rise) y -= (1 - Mathf.Min(1, e.tm / .6f)) * 2.6f; string A = e.T.clips[(int)e.c], B = e.T.clips[(int)e.p];
                Vector4 t = e.freeze > 0 ? Ice : e.stun > 0 ? Dazed : e.curse > 0 ? Hex : e.burn > 0 ? Fire : e.poison > 0 ? Venom : e.smoke > 0 ? Smoked : e.champ > 0 ? Champ(e.champ) : Vector4.zero; if (big && e.freeze <= 0) t.w *= .25f; C.batch.Add(At(e.x, y, e.z, e.rot, e.sc), t, new Vector4(C.Row(A, e.ct), C.Row(B, e.pt), Smooth(e.mix), e.fl * (big ? .03f : .09f)));
                if (e.marked > 0) fx.Mark(1, e.x, e.z, 1.5f + e.T.r, Art.Hex(0xff2a5a), .9f, 1 - e.marked / 2, .06f); if (e.champ > 0 && !e.Dead) { int cc = Sim.ChampCol[e.champ]; fx.Mark(0, e.x, e.z, 1.3f, Art.Hex(cc, 1.7f), .95f); fx.Mark(3, e.x, e.z, 2.8f, Art.Hex(cc), .55f); if (Random.value < .3f) fx.Part(e.x + Random.Range(-.7f, .7f), Random.Range(.2f, 2.6f), e.z + Random.Range(-.5f, .5f), 0, 1.8f, 0, .7f, .4f, cc, 1.8f, -.6f, 0, 1, false); } if (e.ty == Ty.Thief && !e.Dead) { fx.Mark(0, e.x, e.z, 1.5f, Art.Hex(0xffd23a, 1.6f), .9f); fx.Mark(3, e.x, e.z, 2.6f, Art.Hex(0xffc02a), .5f); }
            }
            foreach (var a in s.allies)
            {
                var D = a.D; if (a.k == Al.Ballista) { float bk = a.aux * 1.2f; spike.Add(Matrix4x4.TRS(new Vector3(a.x, 0, a.z), Quaternion.identity, new Vector3(1.3f, .42f, 1.3f) * a.sc), Flat(0x5a4028)); bow.Add(Matrix4x4.TRS(new Vector3(a.x - Mathf.Sin(a.rot) * bk, 1.15f * a.sc, a.z - Mathf.Cos(a.rot) * bk), Quaternion.Euler(0, a.rot * Mathf.Rad2Deg, 0), Vector3.one * a.sc), Vector4.zero); fx.Mark(0, a.x, a.z, 1.1f, Art.Hex(D.color), .6f); continue; }
                if (a.k == Al.Soul) { var W = crowd[(int)Ty.Wraith]; W.batch.Add(At(a.x, .6f + Mathf.Sin(time * 2) * .15f - (a.gone > 0 ? -a.gone * 3 : 0), a.z, time * .6f, .85f), Soul, new Vector4(W.Row("Flying_Idle", time), W.Row("Flying_Idle", time), 1, a.fl * .25f)); continue; }
                var C = ally[(int)a.k]; float y = a.gone > 1.1f ? -(a.gone - 1.1f) * 1.2f : 0; if (a.gone >= 9) continue; C.batch.Add(At(a.x, y, a.z, a.rot, a.sc * D.scale), D.tint == null ? Vector4.zero : new Vector4(D.tint[0], D.tint[1], D.tint[2], D.tint[3]), new Vector4(C.Row(a.clip, a.ct), C.Row(a.prev, a.pt), Smooth(a.mix), a.fl * .2f)); if (a.gone <= 0) fx.Mark(0, a.x, a.z, D.mark * a.sc, Art.Hex(D.color), .5f);
            }
            foreach (var q in s.shots)
            {
                float yaw = Mathf.Atan2(q.vx, q.vz); switch (q.k)
                {
                    case Look.Fire: glow.Add(At(q.x, q.y, q.z, 0, .22f * q.big), Hot(0xff8a2a, 2.6f)); break;
                    case Look.Shard: glow.Add(Matrix4x4.TRS(new Vector3(q.x, 1, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), new Vector3(.08f, .08f, .32f)), Hot(0xbdf0ff, 2.2f)); break;
                    case Look.Dagger: knife.Add(At(q.x, q.y, q.z, yaw, q.big), Vector4.zero); break;
                    case Look.Axe: axe.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(90, 0, 0) * Quaternion.Euler(0, 0, q.spin * Mathf.Rad2Deg) * Quaternion.Euler(-90, 0, 0), Vector3.one * (q.big > 1 ? q.big : q.r > 1 ? 1.35f : 1)), Vector4.zero); break;
                    case Look.Shield: shield.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(0, q.spin * Mathf.Rad2Deg, 0) * Quaternion.Euler(0, 0, 90), Vector3.one * q.big), Vector4.zero); break;
                    case Look.Blade: blade.Add(At(q.x, q.y, q.z, yaw, q.big), q.col == 0x9af0e0 ? new Vector4(.4f, 1, .85f, .6f) : Vector4.zero); break;
                    case Look.Star: star.Add(Lie(q.x, q.y, q.z, 0, q.spin * 1.4f, 1.15f * q.big), Flat(0xb8c4d4)); break;
                    case Look.Hammer: hammer.Add(Lie(q.x, q.y, q.z, 0, q.spin * .7f, 1.1f * q.big), new Vector4(1, .72f, .2f, .25f)); break;
                    case Look.Skull: Dyn("skull").Add(At(q.x, q.y - .25f, q.z, yaw, 1.15f * q.big), Flat(0x7a3ad8)); break;
                    case Look.Boulder: Dyn("rock_single_E").Add(Matrix4x4.TRS(new Vector3(q.x, 1, q.z), Quaternion.Euler(q.spin * 40, yaw * Mathf.Rad2Deg, 0), Vector3.one * 5), Vector4.zero); break;
                    case Look.Rider: rider.batch.Add(At(q.x, 0, q.z, yaw, (q.r > 1.5f ? 1.5f : 1.25f) * q.big), Ghost, new Vector4(rider.Row("Running_A", q.spin * .11f), rider.Row("Running_A", q.spin * .11f), 1, .12f)); break;
                    case Look.Spirit: if (q.big > 2) { var gw = crowd[(int)Ty.Wraith]; gw.batch.Add(At(q.x, .5f + Mathf.Sin(q.spin * .2f) * .2f, q.z, yaw, 1.5f), Soul, new Vector4(gw.Row("Fast_Flying", q.spin * .05f), gw.Row("Fast_Flying", q.spin * .05f), 1, .2f)); fx.Mark(3, q.x, q.z, 3, Art.Hex(0x6af0e0), .7f); break; } glow.Add(Matrix4x4.TRS(new Vector3(q.x, 1.2f + Mathf.Sin(q.spin * .4f) * .2f, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), new Vector3(.2f, .2f, .4f) * q.big), Hot(0x8affe8, 1.8f)); break;
                    case Look.Feather: gem.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, q.spin * 20), new Vector3(.11f, .03f, .42f) * q.big), Hot(0xffd87a, 2)); break;
                    default: bolt.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), new Vector3(.07f, .07f, q.k == Look.Shard2 ? .4f : .8f) * q.big), Hot(q.k == Look.Splinter ? 0x9af0b0 : q.k == Look.Shard2 ? 0xc8f0c0 : 0xf0f0b0, 1.6f)); break;
                }
            }
            foreach (var f in s.foes) if (f.col == Sim.PageCol && !f.orb) { float a = time * 5 + f.vx * 3; Dyn("sheet").Add(Matrix4x4.TRS(new Vector3(f.x, 1.15f, f.z), Quaternion.Euler(62 + Mathf.Sin(a) * 24, Mathf.Atan2(f.vx, f.vz) * Mathf.Rad2Deg, a * 40), Vector3.one * 1.5f), Vector4.zero); fx.Mark(3, f.x, f.z, 1.1f, Art.Hex(Sim.PageCol), .75f); } else if (f.col == Sim.PageCol) { float a = Mathf.Atan2(f.vx, f.vz) * Mathf.Rad2Deg; var q = Quaternion.Euler(0, a, 0); var c = new Vector3(f.x, .9f, f.z); int h = (int)Mathf.Repeat(Mathf.Round(a / 10), 4); var hot = Hot(Sim.PageCol, 2.1f); glow.Add(Matrix4x4.TRS(c, q * Quaternion.Euler(0, 0, h * 14 - 20), new Vector3(.07f, .55f, .07f)), hot); glow.Add(Matrix4x4.TRS(c + q * new Vector3(0, h % 2 == 0 ? .3f : -.05f, 0), q, new Vector3(.42f, .07f, .07f)), hot); if (h > 1) glow.Add(Matrix4x4.TRS(c + q * new Vector3(.3f, -.25f, 0), q, new Vector3(.07f, .28f, .07f)), hot); fx.Mark(3, f.x, f.z, 1.2f, Art.Hex(Sim.PageCol), .6f); } else if (f.orb) { glow.Add(At(f.x, 1.1f, f.z, 0, .34f + .04f * Mathf.Sin(time * 14)), Hot(f.col, 2)); fx.Mark(3, f.x, f.z, 1.1f, Art.Hex(f.col), .5f); } else { bolt.Add(Matrix4x4.TRS(new Vector3(f.x, 1.1f, f.z), Quaternion.Euler(0, Mathf.Atan2(f.vx, f.vz) * Mathf.Rad2Deg, 0), new Vector3(.08f, .08f, .65f)), Hot(0xff7a5a, 2)); fx.Mark(3, f.x, f.z, .7f, Art.Hex(0xff4a3a), .5f); }
            foreach (var st in s.seats) { s.me = st; H = st.H;
            foreach (var o in H.orbs) { if (o.kind == 2) blade.Add(Lie(o.x, 1.1f, o.z, o.a, Mathf.PI / 2, o.s), Vector4.zero); else if (o.kind == 3) Dyn("bone_A").Add(Lie(o.x, 1.1f, o.z, o.a, time * 6, 2.2f * o.s), Vector4.zero); else glow.Add(At(o.x, 1.1f, o.z, 0, .3f * o.s), Hot(o.kind == 1 ? 0xffa03a : 0xd07aff, 2.4f)); }
            float hs = H.path[(int)Sk.Hawk] == 1 ? 2.3f : H.path[(int)Sk.Hawk] == 2 ? .85f : 1; foreach (var h in H.hawks) { var r = Quaternion.Euler(h.dive ? 35 : 0, h.rot * Mathf.Rad2Deg, 0); var c = new Vector3(h.x, h.y, h.z); float flap = h.dive ? 38 : Mathf.Sin(time * 11 + h.a) * 32; body.Add(Matrix4x4.TRS(c, r, new Vector3(.15f, .13f, .42f) * hs), Flat(0x7a4a24)); body.Add(Matrix4x4.TRS(c + r * new Vector3(0, .06f, .38f) * hs, r, new Vector3(.1f, .1f, .16f) * hs), Flat(0xf0e4c8)); wing.Add(Matrix4x4.TRS(c, r * Quaternion.Euler(0, 0, flap), Vector3.one * 1.05f * hs), Flat(0x9a6434)); wing.Add(Matrix4x4.TRS(c, r * Quaternion.Euler(0, 180, 0) * Quaternion.Euler(0, 0, flap), new Vector3(1.05f, 1.05f, -1.05f) * hs), Flat(0x9a6434)); fx.Mark(6, h.x, h.z, .6f, Color.black, .4f); }
            } s.me = s.mine; H = s.H;
            foreach (var m in s.mets)
            {
                float k = Mathf.Clamp01(m.l / m.L); if (m.k == Mk.Rock) { Dyn("rock_single_E").Add(Matrix4x4.TRS(new Vector3(Mathf.Lerp(m.x, m.fx, k), 1 + Mathf.Sin(k * Mathf.PI) * 5, Mathf.Lerp(m.z, m.fz, k)), Quaternion.Euler(k * 600, k * 300, 0), Vector3.one * (m.r > 3 ? 7 : 5.5f) * m.big), Vector4.zero); continue; }
                if (m.k == Mk.Hammer) { hammer.Add(Matrix4x4.TRS(new Vector3(m.x, 1.7f + k * k * 20, m.z), Quaternion.Euler(90, 30, 0), Vector3.one * (m.r > 3 ? 3.4f : 2.8f) * m.big), new Vector4(1, .75f, .25f, .3f)); continue; }
                glow.Add(Matrix4x4.TRS(new Vector3(m.x + k * 7, k * 22 + .5f, m.z + k * 7), Quaternion.Euler(k * 400 + m.rx * 50, k * 250, 0), Vector3.one * 1.05f * m.big), m.k == Mk.Ice ? new Vector4(.16f, .5f, 1.1f, 1) : new Vector4(1.3f, .26f, .04f, 1));
            }
            foreach (var g in s.gems) { if (g.kind == 3) { Dyn("chest_gold").Add(At(g.x, Mathf.Abs(Mathf.Sin(time * 3)) * .12f, g.z, Mathf.PI, 1.7f), Vector4.zero); fx.Mark(3, g.x, g.z, 4, Art.Hex(0xffc83a, 1.3f), .8f); fx.Mark(4, g.x, g.z, 2.6f, Art.Hex(0xffd27a, 1.4f), .9f, .001f); if (UnityEngine.Random.value < .3f) fx.Part(g.x + UnityEngine.Random.Range(-1f, 1f), .5f, g.z + UnityEngine.Random.Range(-1f, 1f), 0, 2.4f, 0, 1, .3f, 0xffd27a, 1.6f, -.2f, 0, 1, false); continue; } if (g.kind == 4) { var mm = Matrix4x4.TRS(new Vector3(g.x, 1.25f + g.y - .45f + Mathf.Sin(time * 3) * .12f, g.z), Quaternion.Euler(24, Mathf.Sin(time * 1.6f) * 32, 0), Vector3.one * 1.15f); magnet.Add(mm, Flat(0xe8303a)); tips.Add(mm, Flat(0xe8ecf4)); fx.Mark(3, g.x, g.z, 3.6f, Art.Hex(0xff4a4a, 1.4f), .8f); float w0 = Mathf.Repeat(time * .8f, 1); fx.Mark(0, g.x, g.z, 3.4f * (1 - w0) + .4f, Art.Hex(0x9fd8ff, 1.4f), w0 * .9f); if (UnityEngine.Random.value < .25f) fx.Part(g.x + UnityEngine.Random.Range(-1f, 1f), 1.2f, g.z + UnityEngine.Random.Range(-1f, 1f), 0, 1.8f, 0, .8f, .25f, 0x9fd8ff, 1.6f, -.2f, 0, 1, false); continue; } float k = g.kind == 1 ? .3f : g.kind == 2 ? .25f : g.v > 4 ? .28f : .18f; var c = Hot(g.kind == 1 ? 0x5aff7a : g.kind == 2 ? 0xe8e0ff : g.v > 4 ? 0xff7ad8 : g.v > 1 ? 0x3fe0a0 : 0x2f9dff, (g.kind == 2 ? 1.9f : 1.35f) + .25f * Mathf.Sin(g.a * 2)); c.w = 1; gem.Add(Matrix4x4.TRS(new Vector3(g.x, g.y + Mathf.Sin(g.a) * .08f, g.z), Quaternion.Euler(0, g.a * Mathf.Rad2Deg, 0), new Vector3(k, k * (g.kind == 2 ? 2 : 1.3f), k)), c); if (g.kind == 2) fx.Mark(3, g.x, g.z, .9f, Art.Hex(0xb8a0ff), .5f); }
            foreach (var p in fx.spikes) { float u = .9f - p.l, k = Mathf.Min(1, u / .08f) * Mathf.Min(1, p.l / .25f); spike.Add(Matrix4x4.TRS(new Vector3(p.x, -.1f, p.z), Quaternion.Euler(Mathf.Sin(p.r) * 13, p.r * Mathf.Rad2Deg, Mathf.Cos(p.r) * 13), new Vector3(p.s, Mathf.Max(.01f, k * p.s), p.s)), new Vector4(p.c.r, p.c.g, p.c.b, 1)); }
            foreach (var z in s.zones)
            {
                float f = Mathf.Min(1, z.l * 2) * Mathf.Min(1, z.age * 5); switch (z.k)
                {
                    case Zk.Tornado: wind.Add(Matrix4x4.TRS(new Vector3(z.x, 0, z.z), Quaternion.Euler(Mathf.Sin(time * 5) * 5, -time * 720, Mathf.Cos(time * 4) * 5), new Vector3(z.r * 1.15f, z.r * 1.25f, z.r * 1.15f) * f), Flat(0xd6d2cc)); for (int i = 0; i < 5; i++) { float ta = time * 7 + i * 1.257f, u = .3f + .14f * i, w = z.r * (.35f + .6f * u); Dyn("rock_single_E").Add(Matrix4x4.TRS(new Vector3(z.x + Mathf.Sin(ta) * w, u * z.r, z.z + Mathf.Cos(ta) * w), Quaternion.Euler(ta * 90, ta * 50, 0), Vector3.one * .28f * z.r), Vector4.zero); } fx.Mark(3, z.x, z.z, z.r * 1.2f, Art.Hex(0xc89a60), .5f * f); break;
                    case Zk.Trap: if (z.p == 1) { for (int i = 0; i < 3; i++) glow.Add(Matrix4x4.TRS(new Vector3(z.x, .25f + i * .42f, z.z), Quaternion.identity, new Vector3(i == 1 ? .62f : .52f, .2f, i == 1 ? .62f : .52f)), Flat(i == 1 ? 0x8a4a24 : 0x6a3418)); fx.Mark(0, z.x, z.z, z.r, Art.Hex(0xff6a2a), .35f); } gem.Add(Matrix4x4.TRS(new Vector3(z.x, z.p == 1 ? 1.6f : .25f, z.z), Quaternion.Euler(0, time * 200, 0), Vector3.one * .3f), Hot(z.lv > 3 ? 0x5ac8ff : 0xff6a2a, 1.5f + Mathf.Sin(time * 14))); fx.Mark(0, z.x, z.z, 1.1f, Art.Hex(0xc8e070), .7f); break;
                    case Zk.Rift: glow.Add(At(z.x, 1.2f, z.z, 0, .5f + .1f * Mathf.Sin(time * 20)), Flat(0x1a0630)); fx.Mark(3, z.x, z.z, z.r, Art.Hex(0x8a3aff), .9f * f); fx.Mark(0, z.x, z.z, z.r * (z.l % .5f) * 2, Art.Hex(0xc88aff), .6f * f); break;
                    case Zk.Banner: Dyn("banner_red").Add(Matrix4x4.TRS(new Vector3(z.x, .75f, z.z), Quaternion.Euler(0, 180 + Mathf.Sin(time * 2) * 8, 0), Vector3.one * .95f * f), Vector4.zero); spike.Add(Matrix4x4.TRS(new Vector3(z.x, 0, z.z + .18f), Quaternion.identity, new Vector3(.22f, 1.75f * f, .22f)), Flat(0x5a4028)); fx.Mark(0, z.x, z.z, z.r, Art.Hex(0xff5a4a, 1.3f), .8f * f); fx.Mark(3, z.x, z.z, z.r, Art.Hex(0xff3a2a), .3f * f); break;
                    case Zk.Smoke: fx.Mark(0, z.x, z.z, z.r, Art.Hex(0x9ab8b0), .5f * f); break;
                    case Zk.Caltrop: if (z.p == 1) { for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI * 2; spike.Add(Matrix4x4.TRS(new Vector3(z.x + Mathf.Sin(a) * .85f, 0, z.z + Mathf.Cos(a) * .85f), Quaternion.Euler(-Mathf.Cos(a) * (z.tick > 1.2f ? 62 : 24), 0, Mathf.Sin(a) * (z.tick > 1.2f ? 62 : 24)), new Vector3(.2f, .26f * f, .2f)), Flat(0xb8b0b4)); } fx.Mark(0, z.x, z.z, 1, Art.Hex(0xffa060), .6f * f); break; } for (int i = 0; i < 6; i++) { float a = i * 2.4f + z.x * 7, r = z.r * (.25f + .12f * i); spike.Add(Matrix4x4.TRS(new Vector3(z.x + Mathf.Sin(a) * r, 0, z.z + Mathf.Cos(a) * r), Quaternion.Euler(Mathf.Sin(a) * 25, a * 60, Mathf.Cos(a) * 25), new Vector3(.24f, .13f * f, .24f)), Flat(z.lv > 2 ? 0x9ac86a : 0xb0b4b8)); } break;
                    case Zk.Venom: fx.Mark(3, z.x, z.z, z.r * 1.15f, Art.Hex(0x7ae02a), .7f * f); break;
                    case Zk.Hex: fx.Mark(4, z.x, z.z, z.r, Art.Hex(0xe02a8a, 1.3f), .9f * f, .001f); fx.Mark(3, z.x, z.z, z.r, Art.Hex(0x8a1a6a), .5f * f); break;
                    case Zk.Rain: fx.Mark(0, z.x, z.z, z.r, Art.Hex(0xe8d8a0), .7f * f); break;
                    case Zk.Holy: fx.Mark(4, z.x, z.z, z.r, Art.Hex(0xffd45a, 1.2f), .8f * f, .001f); fx.Mark(3, z.x, z.z, z.r * 1.1f, Art.Hex(0xffa02a), .5f * f); break;
                    case Zk.Lava: if (z.p == 1) { fx.Mark(3, z.x, z.z, z.r * 1.35f, Art.Hex(0x1a6aff, 1.6f), .95f * f); fx.Mark(0, z.x, z.z, z.r, Art.Hex(0x6ac0ff), .8f * f); break; } fx.Mark(3, z.x, z.z, z.r * 1.35f, Art.Hex(0xff3a08, 1.6f), .95f * f); fx.Mark(0, z.x, z.z, z.r, Art.Hex(0xff7a2a), .8f * f); break;
                }
            }
            foreach (var st in s.seats) { s.me = st; H = st.H;
            if (H.dead <= 0)
            {
                if (s.Lv(Sk.Hallow) > 0) { float r = (3 + (s.Lv(Sk.Hallow) > 1 ? .75f : 0) + (s.Lv(Sk.Hallow) > 3 ? .75f : 0)) * s.S.area; fx.Mark(4, H.x, H.z, r, Art.Hex(0xffc84a), .55f, .001f); fx.Mark(3, H.x, H.z, r, Art.Hex(0xffb03a), .4f); }
                if (s.Lv(Sk.Mist) > 0) fx.Mark(0, H.x, H.z, (3 + (s.Lv(Sk.Mist) > 1 ? .8f : 0) + (s.Lv(Sk.Mist) > 3 ? .8f : 0)) * s.S.area, Art.Hex(0x5ab88a), .5f);
                for (int i = 0; i < H.shield; i++) for (int k = 0; k < 6; k++) { float a = time * 2.4f + k * Mathf.PI / 3 + i * .5f; gem.Add(Matrix4x4.TRS(new Vector3(H.x + Mathf.Sin(a) * (1.15f + i * .3f), 1.2f, H.z + Mathf.Cos(a) * (1.15f + i * .3f)), Quaternion.Euler(0, a * Mathf.Rad2Deg, 0), new Vector3(.2f, .3f, .05f)), Hot(0xffc84a, 1.8f)); } if (H.cry > 0) fx.Mark(0, H.x, H.z, 1.5f, Art.Hex(0xff5a2a, 1.5f), .8f);
            }
            } s.me = s.mine; H = s.H;
            if (s.boss != null) Shader.SetGlobalVector("_BossPos", new Vector4(s.boss.x, 1, s.boss.z, s.won > 0 ? 0 : 1)); Event(s, fx, time); Flush();
            if (map == 3 && s.boss != null) foreach (var w in s.warns) Words(w); glow.Flush();
            foreach (var w in s.warns) { if (w.ball) { float k = w.P; glow.Add(Matrix4x4.TRS(new Vector3(Mathf.Lerp(w.sx, w.x, k), 1.6f + Mathf.Sin(k * Mathf.PI) * 4.5f - k * 1.2f, Mathf.Lerp(w.sz, w.z, k)), Quaternion.identity, Vector3.one * .55f), new Vector4(.62f, .75f, .95f, 1)); fx.Mark(1, w.x, w.z, w.r, Art.Hex(0xff5a50), .7f * Mathf.Min(1, k * 8 + .1f), k, .06f); } else fx.Mark(1, w.x, w.z, w.r, Art.Hex(0xff3a34), .85f * Mathf.Min(1, w.P * 8 + .1f), w.P, .06f); }
        }
        public void Flush() { foreach (var c in crowd) c.batch.Flush(); foreach (var c in ghosts) c.batch.Flush(); foreach (var c in ally) c?.batch.Flush(); rider.batch.Flush(); box.Flush(); foreach (var b in new[] { glow, gem, spike, knife, axe, bolt, shield, blade, hammer, star, wing, body, bow, magnet, tips, wind }) b.Flush(); foreach (var b in dyn.Values) b.Flush(); }
        // ---------- for the moving story ----------
        readonly Batch box; public void Box(Vector3 p, Quaternion q, Vector3 size, int col) => box.Add(Matrix4x4.TRS(p, q, size), Flat(col));
        /// <summary>A pointed crystal that stands on its foot.</summary>
        public void Crystal(Vector3 p, Quaternion q, float w, float h, int col) => spike.Add(Matrix4x4.TRS(p, q, new Vector3(w / .42f, h / 2.6f, w / .42f)), Flat(col));
        /// <summary>Snow on the things that the story puts there itself.</summary>
        public void Snowy(float k) { foreach (var m in dynMat) m.SetFloat("_Snow", k); }
        public void Prop(string n, Vector3 p, float yaw, float s, bool lamp = false) { var b = Dyn(n, lamp); var m = lamp ? lampMat : dynMat; b.Add(At(p.x, p.y, p.z, yaw, s), Vector4.zero); }
        public void Extra(Ty ty, Vector3 p, float yaw, float s, string clip, float time, int hat = 0) { var C = ty == Ty.Ghost && hat > 0 ? ghosts[hat - 1] : crowd[(int)ty]; float r = C.Row(clip, time); C.batch.Add(At(p.x, p.y, p.z, yaw, s), Vector4.zero, new Vector4(r, r, 1, 0)); }
        public void Ball(Vector3 p, float r, int col, float bright) => glow.Add(At(p.x, p.y, p.z, 0, r), Hot(col, bright));
        public void Puff(Vector3 p, float r, int col) => glow.Add(At(p.x, p.y, p.z, 0, r), Flat(col));
        public void Stroke(Vector3 p, Quaternion q, Vector3 size, int col, float bright) => glow.Add(Matrix4x4.TRS(p, q, size), Hot(col, bright));
        public void Sheet(Vector3 p, float yaw, float s, float tilt = 0) => Dyn("first_page_lantern", true).Add(Matrix4x4.TRS(p, Quaternion.Euler(tilt, yaw * Mathf.Rad2Deg, 5), Vector3.one * s), Vector4.zero);
        public void Bird(Vector3 p, float s, float flap) { body.Add(Matrix4x4.TRS(p, Quaternion.Euler(0, 90, 0), new Vector3(.15f, .13f, .5f) * s), Flat(0x2a1c30)); for (int k = -1; k < 2; k += 2) wing.Add(Matrix4x4.TRS(p, Quaternion.Euler(0, k > 0 ? 90 : 270, 0) * Quaternion.Euler(0, 0, Mathf.Sin(flap) * 32), new Vector3(1.05f, 1.05f, k * 1.05f) * s), Flat(0x33243a)); }
        /// <summary>What the bosses of the tower carry with them. Returns how high they float.</summary>
        float Guests(Enemy e, FxView fx, float time)
        {
            if (e.ty == Ty.Teacher) { if (!e.Dead) fx.Mark(3, e.x, e.z, 3.4f, Art.Hex(0x8a4aff), .35f); return 0; }
            if (e.ty == Ty.Captain) { if (!e.Dead) for (int i = 0; i < 2; i++) if (Random.value < .5f) fx.Part(e.x + Random.Range(-.4f, .4f), 4.6f + Random.Range(0, .8f), e.z + Random.Range(-.4f, .4f), Random.Range(-.4f, .4f), 2.6f, Random.Range(-.4f, .4f), .6f, .9f, Random.value < .6f ? 0x2a78ff : 0x9ae0ff, 1.7f, -1, 0, 1, false); return 0; }
            bool up = !e.Dead && e.st != St.Rise && e.hp < e.max * .5f; e.lift = Mathf.MoveTowards(e.lift, up ? 1.1f : 0, Time.deltaTime * 1.4f); float y = e.lift > 0 ? e.lift + Mathf.Sin(time * 2) * .16f * e.lift : 0; if (e.Dead && e.tm > 1.2f) return y; Runaway(new Vector3(e.x, y + e.y, e.z), e.rot, e.sc, time, up ? 1 : .45f); fx.Mark(3, e.x + Mathf.Sin(e.rot - 1) * 2.3f, e.z + Mathf.Cos(e.rot - 1) * 2.3f, 3.4f, Art.Hex(Sim.PageCol), .6f); fx.Mark(4, e.x, e.z, 3.4f, Art.Hex(Sim.PageCol), .5f, .001f); if (Random.value < .3f) fx.Part(e.x + Random.Range(-2.4f, 2.4f), 2 + y + Random.Range(0, 3f), e.z + Random.Range(-1f, 1f), 0, -.9f, 0, 1.4f, .22f, 0xf6e6bc, 1, 0, 0, 1, true); return y;
        }
        /// <summary>His wings of torn pages and the first page of the spell above his hand.</summary>
        public void Runaway(Vector3 p, float yaw, float sc, float time, float beat)
        {
            var q = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0); float f = (Mathf.Sin(time * (3 + beat * 4)) * 15 + 6) * beat - 4; for (int s = -1; s < 2; s += 2) Dyn(s > 0 ? "paperwing_r" : "paperwing_l").Add(Matrix4x4.TRS(p + q * new Vector3(-s * .2f, 1.1f, -.38f) * sc, q * Quaternion.Euler(-8, -s * (14 + f), -s * f * .5f), Vector3.one * sc), Vector4.zero);
            Dyn("first_page_lantern", true).Add(Matrix4x4.TRS(p + q * new Vector3(-.95f, 2.3f + Mathf.Sin(time * 2.2f) * .07f, .55f) * sc, q * Quaternion.Euler(-34 + Mathf.Sin(time * 1.4f) * 5, 180 + Mathf.Sin(time * .9f) * 14, 6), Vector3.one * sc * .8f), Vector4.zero);
        }
        /// <summary>In the tower the ground does not just turn red: words are written on it.</summary>
        void Words(Warn w)
        {
            if (w.ball || w.r > 3) return; float h = Mathf.Abs(Mathf.Sin(w.x * 12.9898f + w.z * 78.233f)) * 43.7f; h -= Mathf.Floor(h); float k = Mathf.Min(1, w.P * 3), a = h * 6; var c = Hot(Sim.PageCol, .7f + 1.6f * w.P); for (int i = 0; i < 4; i++) { float o = (i - 1.5f) * .42f * w.r, l = (.16f + .2f * Mathf.Repeat(h * (i + 3) * 7.3f, 1)) * w.r * k; glow.Add(Matrix4x4.TRS(new Vector3(w.x + Mathf.Sin(a) * o, .09f, w.z + Mathf.Cos(a) * o), Quaternion.Euler(0, a * Mathf.Rad2Deg + (Mathf.Repeat(h * (i + 5) * 3.1f, 1) - .5f) * 50, 0), new Vector3(l, .02f, .055f)), c); }
        }
        void Event(Sim s, FxView fx, float time)
        {
            var e = s.ev; if (e == null) return; float bob = .85f + .15f * Mathf.Sin(time * 4); switch (e.k)
            {
                case Ev.Shrine: fx.Mark(4, e.x, e.z, e.r, Art.Hex(0xffb45a), .95f, Mathf.Max(.001f, e.p)); fx.Mark(3, e.x, e.z, e.r * 1.3f, Art.Hex(0xff9a3c), .35f * bob); break;
                case Ev.Chest: Dyn("chest_gold").Add(At(e.x, e.on ? Mathf.Abs(Mathf.Sin(time * 16)) * .06f : 0, e.z, Mathf.PI, 1.5f), Vector4.zero); fx.Mark(3, e.x, e.z, 3.4f, Art.Hex(e.on ? 0xff3a2a : 0xffc83a), .7f * bob); if (e.on) fx.Mark(4, e.x, e.z, 3, Art.Hex(0xff5a3a), .8f, Mathf.Max(.001f, e.p)); break;
                case Ev.Lanterns: foreach (var q in e.spots) { Dyn("lantern_standing", q.lit).Add(At(q.x, 0, q.z, 0, 2.6f), q.lit ? Vector4.zero : new Vector4(.05f, .06f, .12f, .75f)); if (q.lit) fx.Mark(3, q.x, q.z, 5, Art.Hex(0xff9a3c), .6f * bob); else fx.Mark(0, q.x, q.z, 1.8f, Art.Hex(0xffd27a, 1.3f), .9f * bob); } break;
                case Ev.Ritual: fx.Mark(4, e.x, e.z, 5, Art.Hex(0xc05aff, 1.2f), .95f, 1 - e.left / e.L + .001f); fx.Mark(3, e.x, e.z, 6, Art.Hex(0x8a2aff), .5f * bob); break;
                case Ev.Soul: fx.Mark(4, e.x, e.z, 3.4f, Art.Hex(0x6ae0ff, 1.2f), .9f, Mathf.Max(.001f, e.p)); fx.Mark(3, e.x, e.z, 4.5f, Art.Hex(0x3aa8ff), .5f * bob); if (!e.on) { var W = crowd[(int)Ty.Wraith]; W.batch.Add(At(e.x, .6f, e.z, time * .6f, .85f), Soul, new Vector4(W.Row("Flying_Idle", time), W.Row("Flying_Idle", time), 1, 0)); } break;
            }
        }
        public void Marks(Sim s, FxView fx, float time) { for (int i = 0; i < s.lamps.Count; i++) { var l = s.lamps[i]; fx.Mark(3, l.x, l.z, l.r, Art.Hex(0xff9a3c), .3f * (.9f + .1f * Mathf.Sin(time * 7 + i * 2)), 0, .035f); } }
    }
}
