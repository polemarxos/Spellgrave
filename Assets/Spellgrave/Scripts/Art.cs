using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Spellgrave
{
    public static class Art
    {
        /// <summary>Set by the self-test: move everything on, but draw nothing.</summary>
        public static bool Mute;
        static readonly Dictionary<string, Skel> skels = new Dictionary<string, Skel>(); static readonly Dictionary<string, MeshData> datas = new Dictionary<string, MeshData>(); static readonly Dictionary<string, Texture2D> texs = new Dictionary<string, Texture2D>();
        public static Skel Skeleton(string n) { if (!skels.TryGetValue(n, out var s)) skels[n] = s = new Skel(Resources.Load<TextAsset>("Models/" + n + "_skel").bytes); return s; }
        public static MeshData Data(string n, Skel sk) { if (!datas.TryGetValue(n, out var d)) datas[n] = d = new MeshData(Resources.Load<TextAsset>("Models/" + n + "_mesh").bytes, sk); return d; }
        public static Texture2D Tex(string n) { if (!texs.TryGetValue(n, out var t)) { texs[n] = t = Resources.Load<Texture2D>("Tex/" + n); if (!t) Debug.LogError("[Art] no texture " + n); } return t; }
        public static Material Mat(string shader) { var m = Resources.Load<Material>("Mats/" + shader); if (!m) { Debug.LogError("[Art] no material " + shader); return new Material(Shader.Find("Spellgrave/" + shader)); } return new Material(m) { enableInstancing = true }; }
        public static Color Hex(int h, float b = 1, float a = 1) { var c = new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear; return new Color(c.r * b, c.g * b, c.b * b, a); }
        public static Color Ui(int h, float a = 1) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f, a);

        /// <summary>Which squares of the palette (16 across, 8 down) are the clothes of a hero, and how bright they are on average. The second group is a different cloth: plate, fur or leather.</summary>
        static readonly Dictionary<string, (string a, float la, string b, float lb)> Cloth = new Dictionary<string, (string, float, string, float)> { ["mage"] = ("32 33 34 35 46 47 48 49 50 51 62 63", 0.071f, "", 0.000f), ["knight"] = ("32 33 48 49", 0.271f, "6 7 14 15 22 23 30 31", 0.225f), ["rogue"] = ("32 33 34 35 48 49 50 51", 0.114f, "", 0.000f), ["ranger"] = ("32 33 34 35 48 49 50 51", 0.125f, "", 0.000f), ["warlock"] = ("32 33 34 35 48 49 50 51", 0.025f, "", 0.000f), ["barbarian"] = ("32 33 34 35 48 49 50 51", 0.138f, "14 15 30 31 86 87", 0.102f), ["skelmage"] = ("68 69 84 85", 0.061f, "", 0.000f), ["paladin"] = ("32 33 48 49", 0.188f, "6 7 14 15 22 23 30 31", 0.555f), ["druid"] = ("32 33 34 35 48 49 50 51 97 98 99", 0.144f, "", 0.000f), ["monk"] = ("32 33 46 47 48 49 62 63 96", 0.216f, "8 9 10 11 24 25 26 27", 0.136f), ["engineer"] = ("32 33 34 35 48 49 50 51", 0.253f, "96 100 101", 0.090f), ["bard"] = ("32 33 46 47 48 49 62 63 96", 0.118f, "", 0.000f) };
        /// <summary>For every corner: 0 = never changes colour, more = clothes, one over their brightness.</summary>
        static float[] Dyed(MeshData d, string hero)
        {
            var o = new float[d.verts]; if (hero == null || !Cloth.TryGetValue(hero, out var q)) return o; var cell = new float[128]; foreach (var s in q.a.Split(' ')) cell[int.Parse(s)] = 1 / q.la; if (q.b != "") foreach (var s in q.b.Split(' ')) cell[int.Parse(s)] = 1 / q.lb;
            for (int i = 0; i < d.tris.Length; i += 3) { float u = 0, v = 0; for (int k = 0; k < 3; k++) { int n = d.tris[i + k]; u += d.uv[n * 2] / 3; v += (1 - d.uv[n * 2 + 1]) / 3; } float g = cell[Mathf.Clamp((int)(v * 8), 0, 7) * 16 + Mathf.Clamp((int)(u * 16), 0, 15)]; if (g > 0) for (int k = 0; k < 3; k++) o[d.tris[i + k]] = g; } return o;
        }
        public static Mesh Build(MeshData d, string hero = null)
        {
            var dye = Dyed(d, hero);
            var m = new Mesh { name = "body" }; var p = new Vector3[d.verts]; var n = new Vector3[d.verts]; var u = new List<Vector4>(d.verts); var bi = new List<Vector4>(d.verts); var bw = new List<Vector4>(d.verts);
            for (int i = 0; i < d.verts; i++) { p[i] = new Vector3(d.pos[i * 3], d.pos[i * 3 + 1], d.pos[i * 3 + 2]); n[i] = new Vector3(d.nor[i * 3], d.nor[i * 3 + 1], d.nor[i * 3 + 2]); u.Add(new Vector4(d.uv[i * 2], d.uv[i * 2 + 1], d.glow[i], dye[i])); bi.Add(new Vector4(d.bi[i * 4], d.bi[i * 4 + 1], d.bi[i * 4 + 2], d.bi[i * 4 + 3])); bw.Add(new Vector4(d.bw[i * 4], d.bw[i * 4 + 1], d.bw[i * 4 + 2], d.bw[i * 4 + 3])); }
            m.vertices = p; m.normals = n; m.SetUVs(0, u); m.SetUVs(1, bi); m.SetUVs(2, bw); m.triangles = d.tris; m.bounds = new Bounds(Vector3.up, Vector3.one * 8); return m;
        }
        /// <summary>One named piece (a weapon) as a plain mesh, centred, longest side along +Z.</summary>
        public static Mesh Piece(MeshData d, string part, float length)
        {
            if (System.Array.IndexOf(d.parts, part) < 0) { Debug.LogError("[Art] no part " + part); part = d.parts[0]; } var map = new Dictionary<int, int>(); var p = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
            for (int i = 0; i < d.tris.Length; i++) { int v = d.tris[i]; if (d.parts[(int)d.part[v]] != part) continue; if (!map.TryGetValue(v, out var k)) { map[v] = k = p.Count; p.Add(new Vector3(d.pos[v * 3], d.pos[v * 3 + 1], d.pos[v * 3 + 2])); n.Add(new Vector3(d.nor[v * 3], d.nor[v * 3 + 1], d.nor[v * 3 + 2])); u.Add(new Vector2(d.uv[v * 2], d.uv[v * 2 + 1])); } t.Add(k); }
            var b = new Bounds(p[0], Vector3.zero); foreach (var v in p) b.Encapsulate(v); var s = b.size; float L = Mathf.Max(s.x, s.y, s.z); Quaternion q = s.y >= s.x && s.y >= s.z ? Quaternion.FromToRotation(Vector3.up, Vector3.forward) : s.x >= s.z ? Quaternion.FromToRotation(Vector3.right, Vector3.forward) : Quaternion.identity;
            for (int i = 0; i < p.Count; i++) { p[i] = q * (p[i] - b.center) * (length / L); n[i] = q * n[i]; } var m = new Mesh(); m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        /// <summary>One named piece as it is, standing on its lowest point, the middle at the origin.</summary>
        public static Mesh Part(MeshData d, string part)
        {
            var map = new Dictionary<int, int>(); var p = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); for (int i = 0; i < d.tris.Length; i++) { int v = d.tris[i]; if (d.parts[(int)d.part[v]] != part) continue; if (!map.TryGetValue(v, out var k)) { map[v] = k = p.Count; p.Add(new Vector3(d.pos[v * 3], d.pos[v * 3 + 1], d.pos[v * 3 + 2])); n.Add(new Vector3(d.nor[v * 3], d.nor[v * 3 + 1], d.nor[v * 3 + 2])); u.Add(new Vector2(d.uv[v * 2], d.uv[v * 2 + 1])); } t.Add(k); }
            var b = new Bounds(p[0], Vector3.zero); foreach (var v in p) b.Encapsulate(v); var o = new Vector3(b.center.x, b.min.y, b.center.z); for (int i = 0; i < p.Count; i++) p[i] -= o; var m = new Mesh(); m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        /// <summary>One named piece exactly where it was made.</summary>
        public static Mesh Raw(MeshData d, string part)
        {
            if (System.Array.IndexOf(d.parts, part) < 0) Debug.LogError("[Art] no part " + part); var map = new Dictionary<int, int>(); var p = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); for (int i = 0; i < d.tris.Length; i++) { int v = d.tris[i]; if (d.parts[(int)d.part[v]] != part) continue; if (!map.TryGetValue(v, out var k)) { map[v] = k = p.Count; p.Add(new Vector3(d.pos[v * 3], d.pos[v * 3 + 1], d.pos[v * 3 + 2])); n.Add(new Vector3(d.nor[v * 3], d.nor[v * 3 + 1], d.nor[v * 3 + 2])); u.Add(new Vector2(d.uv[v * 2], d.uv[v * 2 + 1])); } t.Add(k); }
            var m = new Mesh { name = part }; m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        public static Dictionary<string, (Mesh m, int tex)> Props()
        {
            var o = new Dictionary<string, (Mesh, int)>(); var r = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Models/props").bytes));
            for (int k = r.ReadInt32(); k > 0; k--)
            {
                string name = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())); int tex = r.ReadInt32(), c = r.ReadInt32(); var p = new Vector3[c]; var n = new Vector3[c]; var u = new Vector2[c];
                for (int i = 0; i < c; i++) p[i] = new Vector3(-r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); for (int i = 0; i < c; i++) n[i] = new Vector3(-r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); for (int i = 0; i < c; i++) u[i] = new Vector2(r.ReadSingle(), 1 - r.ReadSingle());
                var t = new int[r.ReadInt32()]; for (int i = 0; i < t.Length; i++) t[i] = r.ReadInt32(); for (int i = 0; i < t.Length; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
                var m = new Mesh { name = name, indexFormat = c > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.vertices = p; m.normals = n; m.uv = u; m.triangles = t; m.RecalculateBounds(); o[name] = (m, tex);
            }
            return o;
        }
        /// <summary>A throwing star: four flat blades.</summary>
        public static Mesh Star4() { var v = new List<Vector3> { Vector3.up * .06f, Vector3.down * .06f }; var f = new List<int>(); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4, r = i % 2 == 0 ? .5f : .13f; v.Add(new Vector3(Mathf.Sin(a) * r, 0, Mathf.Cos(a) * r)); f.AddRange(new[] { 0, 2 + i, 2 + (i + 1) % 8, 1, 2 + (i + 1) % 8, 2 + i }); } return Flat(v.ToArray(), f.ToArray()); }
        /// <summary>One wing, root at the origin, pointing along +X. Seen from both sides.</summary>
        public static Mesh Wing() { var v = new[] { new Vector3(0, 0, .16f), new Vector3(.55f, .04f, .22f), new Vector3(1.05f, 0, -.02f), new Vector3(.8f, 0, -.16f), new Vector3(.45f, 0, -.24f), new Vector3(0, 0, -.2f) }; var f = new List<int>(); for (int i = 1; i < 5; i++) f.AddRange(new[] { 0, i, i + 1, 0, i + 1, i }); return Flat(v, f.ToArray()); }
        public static Mesh Cube() { var v = new Vector3[8]; for (int i = 0; i < 8; i++) v[i] = new Vector3((i & 1) - .5f, (i >> 1 & 1) - .5f, (i >> 2) - .5f); int[] f = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 }; return Flat(v, f); }
        public static Mesh Octa() { var v = new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back }; int[] f = { 0, 4, 2, 0, 2, 5, 0, 5, 3, 0, 3, 4, 1, 2, 4, 1, 5, 2, 1, 3, 5, 1, 4, 3 }; return Flat(v, f); }
        public static Mesh Cone(int sides, float r, float h) { var v = new List<Vector3> { Vector3.up * h }; var f = new List<int>(); for (int i = 0; i < sides; i++) { float a = i * Mathf.PI * 2 / sides; v.Add(new Vector3(Mathf.Sin(a) * r, 0, Mathf.Cos(a) * r)); f.Add(0); f.Add(1 + i); f.Add(1 + (i + 1) % sides); } return Flat(v.ToArray(), f.ToArray()); }
        static Mesh Flat(Vector3[] v, int[] f) { var p = new Vector3[f.Length]; var t = new int[f.Length]; for (int i = 0; i < f.Length; i++) { p[i] = v[f[i]]; t[i] = i; } var m = new Mesh { vertices = p, triangles = t, uv = new Vector2[f.Length] }; m.RecalculateNormals(); m.RecalculateBounds(); return m; }
        public static Mesh Ball(int lat = 10, int lon = 14) { var p = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i <= lat; i++) for (int j = 0; j <= lon; j++) { float a = Mathf.PI * i / lat, b = Mathf.PI * 2 * j / lon; p.Add(new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b))); } for (int i = 0; i < lat; i++) for (int j = 0; j < lon; j++) { int k = i * (lon + 1) + j; t.AddRange(new[] { k, k + 1, k + lon + 1, k + 1, k + lon + 2, k + lon + 1 }); } var m = new Mesh(); m.SetVertices(p); m.SetTriangles(t, 0); m.SetNormals(p); m.RecalculateBounds(); return m; }
    }

    /// <summary>Many copies of one mesh in a few draw calls.</summary>
    /// <summary>A whirlwind: seven tilted rings of wind, wide at the top and small at the ground. One unit high, about one wide.</summary>
    public static class Funnel
    {
        public static Mesh Make()
        {
            var v = new System.Collections.Generic.List<Vector3>(); var t = new System.Collections.Generic.List<int>(); const int N = 90, K = 6, Strands = 3; const float Turns = 2.3f; // three ribbons of dust that wind upwards
            for (int r = 0; r < Strands; r++)
            {
                Vector3 P(int a, int b) { float u = a / (float)N, x = (u * Turns + r / (float)Strands) * Mathf.PI * 2, y = b / (float)K * Mathf.PI * 2, R = .09f + .2f * u + .42f * u * u, thin = Mathf.Min(1, Mathf.Min(u, 1 - u) * 7 + .02f), w = (.03f + .02f * u) * thin, h = (.07f + .045f * u) * thin; return new Vector3(Mathf.Cos(x) * (R + Mathf.Cos(y) * w), .05f + u * .95f + Mathf.Sin(y) * h, Mathf.Sin(x) * (R + Mathf.Cos(y) * w)); }
                for (int i = 0; i < N; i++) for (int k = 0; k < K; k++) { int o = v.Count; v.Add(P(i, k)); v.Add(P(i, k + 1)); v.Add(P(i + 1, k + 1)); v.Add(P(i + 1, k)); t.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 }); }
            }
            var m = new Mesh { name = "Funnel" }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
    }
    /// <summary>The magnet: a horseshoe made of blocks. The red bow, or its two pale tips.</summary>
    public static class Horseshoe
    {
        public static Mesh Make(bool tips)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 mid) { var q = Vector3.Cross(b - a, c - a).normalized; if (Vector3.Dot(q, (a + b + c + d) / 4 - mid) < 0) { q = -q; (b, d) = (d, b); } int i = v.Count; v.AddRange(new[] { a, b, c, d }); for (int k = 0; k < 4; k++) n.Add(q); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
            void Block(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1) { var z = new Vector3(0, 0, .17f); var mid = (a0 + a1 + b0 + b1) / 4; Quad(a0 - z, a1 - z, b1 - z, b0 - z, mid); Quad(a0 + z, a1 + z, b1 + z, b0 + z, mid); Quad(a0 - z, a0 + z, b0 + z, b0 - z, mid); Quad(a1 - z, a1 + z, b1 + z, b1 - z, mid); Quad(a0 - z, a0 + z, a1 + z, a1 - z, mid); Quad(b0 - z, b0 + z, b1 + z, b1 - z, mid); }
            const float I = .3f, O = .68f, T = .55f; if (tips) foreach (float s in new[] { -1f, 1f }) Block(new Vector3(s * I, T), new Vector3(s * O, T), new Vector3(s * I, T + .3f), new Vector3(s * O, T + .3f));
            else { foreach (float s in new[] { -1f, 1f }) Block(new Vector3(s * I, 0), new Vector3(s * O, 0), new Vector3(s * I, T), new Vector3(s * O, T)); const int K = 10; for (int i = 0; i < K; i++) { float a = Mathf.PI + Mathf.PI * i / K, b = Mathf.PI + Mathf.PI * (i + 1) / K; var A = new Vector3(Mathf.Cos(a), Mathf.Sin(a)); var B = new Vector3(Mathf.Cos(b), Mathf.Sin(b)); Block(A * I, A * O, B * I, B * O); } }
            var m = new Mesh { name = "Horseshoe" }; m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
    }

    /// <summary>A round heart, about two units high, for the drops that heal.</summary>
    public static class Heart
    {
        public static Mesh Make()
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); const int K = 28; var c = new Vector3(0, .1f, 0);
            Vector3 P(int i, float s, float z) { float a = i * Mathf.PI * 2 / K, x = Mathf.Pow(Mathf.Sin(a), 3), y = (13 * Mathf.Cos(a) - 5 * Mathf.Cos(2 * a) - 2 * Mathf.Cos(3 * a) - Mathf.Cos(4 * a)) / 16; return new Vector3(x * s, c.y + (y - c.y) * s, z); }
            void Tri(Vector3 a, Vector3 b, Vector3 d) { var q = Vector3.Cross(b - a, d - a); if (q.sqrMagnitude < 1e-9f) return; q.Normalize(); if (Vector3.Dot(q, (a + b + d) / 3 - c) < 0) { q = -q; (b, d) = (d, b); } int i = v.Count; v.Add(a); v.Add(b); v.Add(d); for (int k = 0; k < 3; k++) n.Add(q); t.Add(i); t.Add(i + 1); t.Add(i + 2); }
            foreach (float s in new[] { -1f, 1f }) for (int i = 0; i < K; i++) { var o0 = P(i, 1, 0); var o1 = P(i + 1, 1, 0); var m0 = P(i, .8f, s * .3f); var m1 = P(i + 1, .8f, s * .3f); Tri(o0, o1, m0); Tri(o1, m1, m0); Tri(m0, m1, c + new Vector3(0, 0, s * .42f)); }
            var m = new Mesh { name = "Heart" }; m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
    }

    public class Batch
    {
        const int N = 500; public readonly Mesh mesh; public readonly Material mat; readonly Matrix4x4[] m = new Matrix4x4[N]; readonly Vector4[] tint = new Vector4[N], anim; readonly MaterialPropertyBlock b = new MaterialPropertyBlock(); int n; readonly bool shadow;
        public Batch(Mesh mesh, Material mat, bool shadow, bool animated = false) { this.mesh = mesh; this.mat = mat; this.shadow = shadow; mat.enableInstancing = true; if (animated) anim = new Vector4[N]; }
        public void Add(Matrix4x4 x, Vector4 t, Vector4 a = default) { if (n == N) Flush(); m[n] = x; tint[n] = t; if (anim != null) anim[n] = a; n++; }
        public void Flush() { if (n == 0 || Art.Mute) { n = 0; return; } b.SetVectorArray("_Tint", tint); if (anim != null) b.SetVectorArray("_Anim", anim); Graphics.DrawMeshInstanced(mesh, 0, mat, m, n, b, shadow ? ShadowCastingMode.On : ShadowCastingMode.Off, true); n = 0; }
    }

    /// <summary>Clips baked into a texture of bone matrices (60 rows a second); the graphics card poses every enemy from it.</summary>
    public class Crowd
    {
        public struct Span { public int st, n; public bool loop; public float foot; } public readonly Dictionary<string, Span> clips = new Dictionary<string, Span>(); public readonly Batch batch;
        public Crowd(string skel, string mesh, string tex, int glow, int rim, IEnumerable<string> names)
        {
            var sk = Art.Skeleton(skel); var d = Art.Data(mesh, sk); var loops = new HashSet<string> { "Running_A", "Running_C", "Walking_A", "2H_Melee_Attack_Spin", "Idle_Combat", "Fast_Flying", "Flying_Idle", "Idle", "Run", "Walk", "Gallop", "Unarmed_Idle" }; int rows = 0; var list = new List<Skel.Clip>();
            foreach (var n in names) { if (clips.ContainsKey(n)) continue; var c = sk.Get(n); int k = Mathf.Max(2, Mathf.RoundToInt(c.dur * 60)); clips[n] = new Span { st = rows, n = k, loop = loops.Contains(n), foot = c.foot }; rows += k; list.Add(c); }
            int w = d.slots * 3; var px = new float[w * 4 * rows]; var pose = new float[sk.bones * 10]; var world = new float[sk.bones * 12]; foreach (var c in list) { var s = clips[c.name]; for (int i = 0; i < s.n; i++) { sk.Sample(c, i / 60f, false, pose); sk.World(pose, world); d.Row(world, px, (s.st + i) * w * 4); } }
            var t = new Texture2D(w, rows, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixelData(px, 0); t.Apply(false, true);
            var m = Art.Mat("Crowd"); m.SetTexture("_MainTex", Art.Tex(tex)); m.SetTexture("_BoneTex", t); m.SetVector("_BoneSize", new Vector4(w, rows)); m.SetColor("_Glow", Art.Ui(glow)); m.SetColor("_Rim", Art.Ui(rim)); batch = new Batch(Art.Build(d), m, true, true);
        }
        public float Row(string clip, float time) { var s = clips[clip]; int f = Mathf.Max(0, (int)(time * 60)); return s.st + (s.loop ? f % s.n : Mathf.Min(s.n - 1, f)); }
    }

    /// <summary>One hero: posed on the CPU, so the legs can run while the arms attack.</summary>
    public class HeroRig
    {
        public int cls; public HeroRig beast; public float wolfT, biteT = 9; public int bites; readonly float[] arms; readonly bool player; readonly Skel sk; readonly List<(MeshData d, Mesh m, Material mat, Texture2D t, float[] px)> parts = new List<(MeshData, Mesh, Material, Texture2D, float[])>(); readonly float[] pose, tmp, world, upper; Skel.Clip cur, prev, cast; float ct, pt, mix = 1, castT, castSp; bool loop = true, prevLoop; public string clip; readonly string idle; readonly int hand, left; readonly bool reader; readonly float[] leftArm; readonly Skel.Clip hold; readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        public HeroRig(ClassDef d)
        {
            sk = Art.Skeleton("kay"); pose = new float[sk.bones * 10]; tmp = new float[sk.bones * 10]; world = new float[sk.bones * 12]; upper = sk.Mask("chest", .85f); hand = sk.Bone("handslotr"); left = sk.Bone("handslotl"); reader = d.model == "warlock"; if (reader) { leftArm = sk.Mask("upperarml"); hold = sk.Get("2H_Ranged_Aiming"); } idle = d.model == "mage" || d.model == "skelmage" ? "2H_Melee_Idle" : d.model == "ranger" ? "2H_Ranged_Aiming" : d.model == "barbarian" || d.model == "knight" || d.model == "paladin" || d.model == "engineer" || d.model == "bear" ? "Idle_Combat" : d.model == "druid" ? "2H_Melee_Idle" : d.model == "monk" ? "Unarmed_Idle" : "Idle"; player = d.model == "bard"; if (player) { arms = sk.Mask("upperarml"); var o = sk.Mask("upperarmr"); for (int i = 0; i < o.Length; i++) arms[i] = Mathf.Max(arms[i], o[i]); hold = sk.Get("2H_Ranged_Aiming"); }
            name = d.model; Add(reader ? "warlock" : name == "bear" ? "bear" : "b_" + name, d.tex, name == "skelmage" ? 0x5fffe8 : name == "engineer" ? 0x6ae0ff : name == "bear" ? 0x9aff6a : 0); Weapon(0, 0x8a8494); Play("idle", 0);
        }
        /// <summary>The Druid as a bear: the same bones, so every movement fits.</summary>
        public static HeroRig Bear() => new HeroRig(new ClassDef { model = "bear", tex = "bear" });
        bool Newer => name == "druid" || name == "monk" || name == "engineer" || name == "bard";
        readonly string name; string held = "";
        /// <summary>Common and Rare gear and the first two Epic sets use one weapon shape, the rest the other. The set gives the colour.</summary>
        public void Weapon(int kind, int color, bool look = false)
        {
            if (name == "bear") return; string shape = kind < 4 || name == "ranger" ? "a" : "b", mesh = reader ? "warlockbook" : $"w_{name}_{shape}", tex = Newer ? name : reader ? "mage" : name == "ranger" ? "rogue" : name == "skelmage" ? (shape == "a" ? "skeleton" : "mage") : shape == "b" && (name == "barbarian" || name == "rogue" || name == "mage") ? "skeleton" : name;
            if (held != mesh) { if (parts.Count > 1) parts.RemoveAt(1); Add(mesh, tex, name == "druid" ? shape == "a" ? 0x8aff5a : 0xffd060 : name == "monk" ? 0xffc04a : name == "engineer" ? 0x6ae0ff : name == "bard" ? 0xfff4d0 : 0); held = mesh; } var c = Art.Hex(color); parts[1].mat.SetVector("_Dye", new Vector4(c.r, c.g, c.b, look ? .7f : kind < 1 ? 0 : kind < 2 ? .3f : .62f)); parts[1].mat.SetFloat("_DyeGlow", look ? .8f : kind < 2 ? 0 : kind != 6 && kind != 7 && kind < 14 ? .35f : .9f);
        }
        void Add(string mesh, string tex, int glow) { var d = Art.Data(mesh, sk); var t = new Texture2D(d.slots * 3, 1, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var m = Art.Mat("Crowd"); m.enableInstancing = true; m.SetTexture("_MainTex", Art.Tex(tex)); m.SetTexture("_BoneTex", t); m.SetVector("_BoneSize", new Vector4(d.slots * 3, 1)); m.SetColor("_Glow", Art.Ui(glow)); m.SetColor("_Rim", new Color(.72f, .56f, .4f)); parts.Add((d, Art.Build(d, parts.Count == 0 ? name : null), m, t, new float[d.slots * 12])); }
        public void Play(string n, float fade = .14f) { if (clip == n) return; clip = n; prev = cur; pt = ct; prevLoop = loop; string real = n == "idle" ? idle : n == "run" ? "Running_A" : n == "dash" ? "Dodge_Forward" : n == "leap" ? "1H_Melee_Attack_Jump_Chop" : n == "die" ? "Death_A" : n == "cheer" ? "Cheer" : n == "spin" ? "2H_Melee_Attack_Spin" : n; cur = sk.Get(real); loop = n == "idle" || n == "run" || n == "cheer" || n == "spin"; ct = 0; mix = prev == null || fade <= 0 ? 1 : 0; fadeT = fade; }
        float fadeT = .14f; public float Foot => cur.foot; public float Dur => cur.dur;
        public void Cast(string n, float speed) { cast = sk.Get(n); castT = 0; castSp = speed; }
        public void Tick(float dt, float rate)
        {
            ct += dt * rate; pt += dt; if (mix < 1) mix = Mathf.Min(1, mix + dt / fadeT); sk.Sample(cur, ct, loop, pose); if (mix < 1 && prev != null) { sk.Sample(prev, pt, prevLoop, tmp); sk.Blend(pose, tmp, 1 - mix * mix * (3 - 2 * mix)); }
            float busy = 0; if (cast != null) { castT += dt * castSp; float u = castT / cast.dur; if (u >= 1) cast = null; else { sk.Sample(cast, castT, false, tmp); busy = Mathf.Clamp01(Mathf.Min(u / .12f, (1 - u) / .28f)); sk.Blend(pose, tmp, busy, upper); } } if (player && clip != "die" && clip != "dash" && clip != "cheer") { sk.Sample(hold, .3f, false, tmp); sk.Blend(pose, tmp, 1 - busy * .75f, arms); }
            if (reader && clip != "die" && clip != "dash") { sk.Sample(hold, .3f, false, tmp); sk.Blend(pose, tmp, 1, leftArm); }
            sk.World(pose, world); for (int i = 0; i < parts.Count; i++) { var p = parts[i]; if (reader && i == 1 && clip != "die") Open(p.px); else p.d.Row(world, p.px, 0); p.t.SetPixelData(p.px, 0); p.t.Apply(false); }
        }
        /// <summary>The open book: page side up and towards the reader, spine away from him.</summary>
        void Open(float[] o) { const float a = .72f, b = .69f; float x = world[left * 12 + 3] + .05f, y = world[left * 12 + 7] + .12f, z = world[left * 12 + 11] + .05f; float[] m = { -1, 0, 0, x, 0, b, a, y, 0, a, -b, z }; System.Array.Copy(m, o, 12); }
        /// <summary>Hero colours: the colour of the clothes; w = 0 leaves them as they were made.</summary>
        public void Skin(Vector4 v) { parts[0].mat.SetVector("_Skin", v); }
        public Vector3 Hand(Matrix4x4 m) => m.MultiplyPoint3x4(new Vector3(world[hand * 12 + 3], world[hand * 12 + 7], world[hand * 12 + 11]));
        readonly Matrix4x4[] one = new Matrix4x4[1]; readonly Vector4[] v1 = new Vector4[1], v2 = { new Vector4(0, 0, 1, 0) };
        public void Draw(Matrix4x4 m, Vector4 tint, float flash = 0) { if (Art.Mute) return; one[0] = m; v1[0] = tint; v2[0] = new Vector4(0, 0, 1, flash); block.SetVectorArray("_Tint", v1); block.SetVectorArray("_Anim", v2); foreach (var p in parts) Graphics.DrawMeshInstanced(p.m, 0, p.mat, one, 1, block, ShadowCastingMode.On, true); }
    }
}
