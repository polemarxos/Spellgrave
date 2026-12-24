using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Spellgrave
{
    /// <summary>Draws the graveyard and everything alive in it.</summary>
    public class WorldView
    {
        readonly Dictionary<string, Mesh> props = Art.Props(); readonly List<GameObject> ground = new List<GameObject>(); readonly Material propMat, lampMat, grassMat, groundMat; readonly List<(Mesh m, Material mat, Matrix4x4[] x)> still = new List<(Mesh, Material, Matrix4x4[])>(); readonly MaterialPropertyBlock none = new MaterialPropertyBlock();
        readonly Crowd[] crowd = new Crowd[(int)Ty.Count]; readonly Crowd bones, demon; readonly Batch glow, gem, spike, knife, axe, bolt; public readonly HeroRig[] rigs = new HeroRig[ClassDef.All.Length];
        static readonly Vector4 Ice = new Vector4(.17f, .6f, 1, .62f), Fire = new Vector4(1, .1f, .007f, .28f), Venom = new Vector4(.12f, .6f, .04f, .22f), Hex = new Vector4(.55f, .02f, .25f, .3f);

        public WorldView()
        {
            for (int i = 0; i < crowd.Length; i++) { var T = EnemyDef.All[i]; var sk = Art.Skeleton(T.skel); for (int c = 0; c < T.clips.Length; c++) { var k = sk.Get(T.clips[c]); T.dur[c] = k.dur; T.foot[c] = k.foot; } crowd[i] = new Crowd(T.skel, T.mesh, T.tex, T.glow, T.rim, T.clips); }
            bones = new Crowd("kay", "minion", "necro", 0x5fffe8, 0x2a8a90, new[] { "Spawn_Ground_Skeletons", "Running_A", "Idle_Combat", "1H_Melee_Attack_Chop", "Death_C_Skeletons" }); demon = new Crowd("demon", "demon", "demon", 0, 0xa03060, new[] { "Idle", "Run", "Punch", "Death" });
            for (int i = 0; i < rigs.Length; i++) rigs[i] = new HeroRig(ClassDef.All[i]);
            propMat = Art.Mat("Prop"); propMat.mainTexture = Art.Tex("props0"); lampMat = Art.Mat("Prop"); lampMat.mainTexture = Art.Tex("props0"); lampMat.SetFloat("_Lamp", 1); grassMat = Art.Mat("Grass"); groundMat = Art.Mat("Ground"); var kay = Art.Skeleton("kay");
            glow = new Batch(Art.Ball(), Art.Mat("Glow"), false); gem = new Batch(Art.Octa(), Art.Mat("Glow"), false); spike = new Batch(Art.Cone(5, .42f, 2.6f), Art.Mat("Prop"), true); spike.mat.mainTexture = Texture2D.whiteTexture;
            Material W(string t) { var m = Art.Mat("Prop"); m.mainTexture = Art.Tex(t); return m; }
            knife = new Batch(Art.Piece(Art.Data("rogue", kay), "Knife", 1.15f), W("rogue"), true); axe = new Batch(Art.Piece(Art.Data("barbarian", kay), "1H_Axe", 1.7f), W("barbarian"), true); bolt = new Batch(Art.Ball(6, 8), Art.Mat("Glow"), false);
        }
        public void Build(Sim s)
        {
            foreach (var g in ground) Object.Destroy(g); ground.Clear(); still.Clear(); var sh = new Vector4[3]; for (int i = 0; i < 3; i++) sh[i] = new Vector4(s.shrines[i].x, 0, s.shrines[i].z); Shader.SetGlobalVectorArray("_Shrines", sh);
            var bag = new Dictionary<string, List<Matrix4x4>>(); void Put(string n, float x, float z, float ry, float k) { if (!bag.TryGetValue(n, out var l)) bag[n] = l = new List<Matrix4x4>(); l.Add(Matrix4x4.TRS(new Vector3(x, 0, z), Quaternion.Euler(0, ry * Mathf.Rad2Deg, 0), Vector3.one * k)); }
            foreach (var p in s.props) Put(p.name, p.x, p.z, p.ry, p.s); float fl = props["fence"].bounds.size.x * 1.35f; int n = Mathf.RoundToInt(Mathf.PI * 2 * (Sim.Arena + 1.5f) / fl); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; Put(Random.value < .14f ? "fence_broken" : "fence", Mathf.Cos(a) * (Sim.Arena + 1.5f), Mathf.Sin(a) * (Sim.Arena + 1.5f), -a - Mathf.PI / 2, 1.35f); }
            foreach (var k in bag) { if (!props.TryGetValue(k.Key, out var m)) { Debug.LogError("[World] no prop " + k.Key); continue; } still.Add((m, k.Key.Contains("lantern") || k.Key.Contains("candle") || k.Key.Contains("jackolantern") ? lampMat : propMat, k.Value.ToArray())); }
            var plane = new Mesh { vertices = new[] { new Vector3(-95, 0, -95), new Vector3(-95, 0, 95), new Vector3(95, 0, 95), new Vector3(95, 0, -95) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, uv = new Vector2[4], triangles = new[] { 0, 1, 2, 0, 2, 3 } }; plane.RecalculateBounds(); Obj("ground", plane, groundMat); Grass(s);
        }
        void Obj(string name, Mesh m, Material mat) { var g = new GameObject(name); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; ground.Add(g); }
        void Grass(Sim s)
        {
            const int C = 6; const float half = 60; var v = new List<Vector3>[C * C]; var c = new List<Color>[C * C]; var u = new List<Vector2>[C * C]; var f = new List<Vector2>[C * C]; for (int i = 0; i < C * C; i++) { v[i] = new List<Vector3>(); c[i] = new List<Color>(); u[i] = new List<Vector2>(); f[i] = new List<Vector2>(); }
            int Cell(float x, float z) => Mathf.Clamp((int)((x + half) / (2 * half) * C), 0, C - 1) * C + Mathf.Clamp((int)((z + half) / (2 * half) * C), 0, C - 1);
            for (int n = 0; n < 9500;)
            {
                float a = Random.value * Mathf.PI * 2, r = Mathf.Sqrt(Random.value) * 58, x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (s.Path(x, z) < .5f) continue; n++; int k = Cell(x, z); float sc = Random.Range(.7f, 1.5f); var col = Color.HSVToRGB(Random.Range(.12f, .22f), Random.Range(.5f, .7f), Random.Range(.26f, .42f)).linear; col.a = 1; float rot = Random.value * 6;
                for (int i = 0; i < 6; i++) { float b = i / 6f * Mathf.PI * 2 + rot + Random.value * .5f, q = Random.Range(.05f, .16f) * sc, h = Random.Range(.28f, .62f) * sc, w = .055f * sc, bx = Mathf.Cos(b) * q, bz = Mathf.Sin(b) * q, o = b + 1.2f; v[k].Add(new Vector3(x + bx - Mathf.Cos(o) * w, 0, z + bz - Mathf.Sin(o) * w)); v[k].Add(new Vector3(x + bx + Mathf.Cos(o) * w, 0, z + bz + Mathf.Sin(o) * w)); v[k].Add(new Vector3(x + bx * 2.6f, h, z + bz * 2.6f)); for (int t = 0; t < 3; t++) { c[k].Add(col); u[k].Add(new Vector2(t == 2 ? 1 : 0, 0)); f[k].Add(new Vector2(x, z)); } }
            }
            for (int n = 0; n < 3200; n++)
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

        public void Draw(Sim s, FxView fx, float time)
        {
            foreach (var e in s.en)
            {
                var C = crowd[(int)e.ty]; float y = e.y; bool big = e.ty == Ty.Boss; if (e.Dead && !big && e.tm > 1.5f) y -= (e.tm - 1.5f) * 1.1f; if (e.T.fly && e.st == St.Rise) y -= (1 - Mathf.Min(1, e.tm / .6f)) * 2.6f; string A = e.T.clips[(int)e.c], B = e.T.clips[(int)e.p];
                Vector4 t = e.freeze > 0 ? Ice : e.curse > 0 ? Hex : e.burn > 0 ? Fire : e.poison > 0 ? Venom : Vector4.zero; if (big && e.freeze <= 0) t.w *= .25f; C.batch.Add(At(e.x, y, e.z, e.rot, e.sc), t, new Vector4(C.Row(A, e.ct), C.Row(B, e.pt), Smooth(e.mix), e.fl * (big ? .035f : .2f)));
            }
            foreach (var a in s.allies)
            {
                var C = a.demon ? demon : bones; float y = a.gone > 1.1f ? -(a.gone - 1.1f) * 1.2f : 0; C.batch.Add(At(a.x, y, a.z, a.rot, a.demon ? a.sc * .95f : a.sc), a.demon ? Vector4.zero : new Vector4(.05f, .6f, .65f, .22f), new Vector4(C.Row(a.clip, a.ct), C.Row(a.prev, a.pt), Smooth(a.mix), a.fl * .2f)); fx.Mark(0, a.x, a.z, a.demon ? 1.2f * a.sc : .75f, Art.Hex(a.demon ? 0xff4a6a : 0x5fe0d8), a.gone > 0 ? 0 : .5f);
            }
            foreach (var c in crowd) c.batch.Flush(); bones.batch.Flush(); demon.batch.Flush();
            Vector4 Hot(int c, float b) { var q = Art.Hex(c, b); return new Vector4(q.r, q.g, q.b, 0); }
            foreach (var q in s.shots)
            {
                float yaw = Mathf.Atan2(q.vx, q.vz); if (q.shard) glow.Add(Matrix4x4.TRS(new Vector3(q.x, 1, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), new Vector3(.08f, .08f, .32f)), Hot(0xbdf0ff, 2.2f)); else if (q.k == Sk.Fire) glow.Add(At(q.x, q.y, q.z, 0, .22f), Hot(0xff8a2a, 2.6f));
                else if (q.k == Sk.Daggers) knife.Add(At(q.x, q.y, q.z, yaw, 1), Vector4.zero); else if (q.k == Sk.Axes) axe.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(90, 0, 0) * Quaternion.Euler(0, 0, q.spin * Mathf.Rad2Deg) * Quaternion.Euler(-90, 0, 0), Vector3.one * (q.r > 1 ? 1.35f : 1)), Vector4.zero); else bolt.Add(Matrix4x4.TRS(new Vector3(q.x, q.y, q.z), Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0), new Vector3(.07f, .07f, .8f)), Hot(0xf0f0b0, 1.6f));
            }
            foreach (var (x, z) in s.H.orbs) glow.Add(At(x, 1.1f, z, 0, .3f), Hot(s.Has(Fu.Sun) ? 0xffa03a : 0xd07aff, 2.4f));
            foreach (var m in s.mets) { float k = m.l / m.L; var c = m.ice ? new Vector4(.16f, .5f, 1.1f, 1) : new Vector4(1.3f, .26f, .04f, 1); glow.Add(Matrix4x4.TRS(new Vector3(m.x + k * 7, k * 22 + .5f, m.z + k * 7), Quaternion.Euler(k * 400 + m.rx * 50, k * 250, 0), Vector3.one * 1.05f), c); }
            foreach (var g in s.gems) { float k = g.v < 0 ? .3f : g.v > 4 ? .28f : .18f; var c = Hot(g.v < 0 ? 0x5aff7a : g.v > 4 ? 0xff7ad8 : g.v > 1 ? 0x3fe0a0 : 0x2f9dff, 1.35f + .25f * Mathf.Sin(g.a * 2)); c.w = 1; gem.Add(Matrix4x4.TRS(new Vector3(g.x, g.y + Mathf.Sin(g.a) * .08f, g.z), Quaternion.Euler(0, g.a * Mathf.Rad2Deg, 0), new Vector3(k, k * 1.3f, k)), c); }
            foreach (var p in fx.spikes) { float u = .9f - p.l, k = Mathf.Min(1, u / .08f) * Mathf.Min(1, p.l / .25f); spike.Add(Matrix4x4.TRS(new Vector3(p.x, -.1f, p.z), Quaternion.Euler(Mathf.Sin(p.r) * 13, p.r * Mathf.Rad2Deg, Mathf.Cos(p.r) * 13), new Vector3(p.s, Mathf.Max(.01f, k * p.s), p.s)), new Vector4(p.c.r, p.c.g, p.c.b, 1)); }
            foreach (var z in s.zones) if (z.trap) { gem.Add(Matrix4x4.TRS(new Vector3(z.x, .25f, z.z), Quaternion.Euler(0, time * 200, 0), Vector3.one * .3f), Hot(0xff6a2a, 1.5f + Mathf.Sin(time * 14))); fx.Mark(0, z.x, z.z, 1.1f, Art.Hex(0xc8e070), .7f); }
            glow.Flush(); gem.Flush(); spike.Flush(); knife.Flush(); axe.Flush(); bolt.Flush();
            foreach (var w in s.warns) fx.Mark(1, w.x, w.z, w.r, Art.Hex(0xff3a34), .85f * Mathf.Min(1, w.P * 8 + .1f), w.P, .06f);
        }
        public void Marks(Sim s, FxView fx, float time, bool shrines) { foreach (var q in s.shrines) if (shrines) fx.Mark(4, q.x, q.z, 4.4f, Art.Hex(0xffb45a), q.done ? .22f : .85f, q.done ? 1 : q.p); for (int i = 0; i < s.lamps.Count; i++) { var l = s.lamps[i]; fx.Mark(3, l.x, l.z, l.r, Art.Hex(0xff9a3c), .3f * (.9f + .1f * Mathf.Sin(time * 7 + i * 2)), 0, .035f); } }
    }
}
