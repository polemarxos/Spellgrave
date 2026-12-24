using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Spellgrave
{
    /// <summary>Skeleton with its clips (30 fps). Converted from glTF to Unity's left-handed axes by flipping X. No Unity types.</summary>
    public class Skel
    {
        public string[] names; public int[] parent; public int bones; public float[] rest;
        public class Clip { public string name; public int frames; public float dur, foot; public float[] d; }
        public Dictionary<string, Clip> clips = new Dictionary<string, Clip>(); Dictionary<string, int> index = new Dictionary<string, int>();
        const int S = 10;
        static string Str(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
        static void Fix(float[] a) { for (int i = 0; i < a.Length; i += S) { a[i] = -a[i]; a[i + 4] = -a[i + 4]; a[i + 5] = -a[i + 5]; } }
        static float[] Floats(BinaryReader r, int n) { var b = r.ReadBytes(n * 4); var f = new float[n]; Buffer.BlockCopy(b, 0, f, 0, b.Length); return f; }
        public Skel(byte[] data)
        {
            var r = new BinaryReader(new MemoryStream(data)); bones = r.ReadInt32(); names = new string[bones]; parent = new int[bones]; rest = new float[bones * S];
            for (int i = 0; i < bones; i++) { names[i] = Str(r); parent[i] = r.ReadInt32(); Array.Copy(Floats(r, S), 0, rest, i * S, S); index[names[i]] = i; }
            Fix(rest);
            for (int n = r.ReadInt32(); n > 0; n--) { var c = new Clip { name = Str(r), frames = r.ReadInt32() }; c.dur = r.ReadSingle(); c.foot = r.ReadSingle(); c.d = Floats(r, c.frames * bones * S); Fix(c.d); clips[c.name] = c; }
        }
        public int Bone(string n) => index.TryGetValue(n, out var i) ? i : -1;
        public Clip Get(string n) { if (clips.TryGetValue(n, out var c)) return c; throw new Exception("no clip " + n); }

        /// <summary>Writes the local pose (pos, rot, scale per bone) at a time.</summary>
        public void Sample(Clip c, float t, bool loop, float[] o)
        {
            if (loop) { t %= c.dur; if (t < 0) t += c.dur; } else t = Math.Max(0, Math.Min(t, c.dur));
            float f = Math.Min(t * 30f, c.frames - 1); int a = (int)f, b = Math.Min(a + 1, c.frames - 1); f -= a; int A = a * bones * S, B = b * bones * S;
            for (int i = 0; i < bones * S; i += S) Mix(c.d, A + i, c.d, B + i, f, o, i);
        }
        static void Mix(float[] a, int i, float[] b, int j, float w, float[] o, int k)
        {
            float dot = a[i + 3] * b[j + 3] + a[i + 4] * b[j + 4] + a[i + 5] * b[j + 5] + a[i + 6] * b[j + 6], s = dot < 0 ? -w : w, v = 1 - w, q0 = a[i + 3] * v + b[j + 3] * s, q1 = a[i + 4] * v + b[j + 4] * s, q2 = a[i + 5] * v + b[j + 5] * s, q3 = a[i + 6] * v + b[j + 6] * s, l = 1f / (float)Math.Sqrt(q0 * q0 + q1 * q1 + q2 * q2 + q3 * q3);
            for (int q = 0; q < 3; q++) { o[k + q] = a[i + q] * v + b[j + q] * w; o[k + 7 + q] = a[i + 7 + q] * v + b[j + 7 + q] * w; }
            o[k + 3] = q0 * l; o[k + 4] = q1 * l; o[k + 5] = q2 * l; o[k + 6] = q3 * l;
        }
        /// <summary>Blends pose b into a; weight per bone = w * mask (mask null = all).</summary>
        public void Blend(float[] a, float[] b, float w, float[] mask = null) { for (int i = 0; i < bones; i++) { float m = mask == null ? w : w * mask[i]; if (m > .001f) Mix(a, i * S, b, i * S, m, a, i * S); } }
        /// <summary>1 for the bone and everything under it.</summary>
        public float[] Mask(string root, float rootWeight = 1) { var m = new float[bones]; int r = Bone(root); for (int i = 0; i < bones; i++) { int p = i; while (p >= 0 && p != r) p = parent[p]; if (p == r) m[i] = i == r ? rootWeight : 1; } return m; }
        /// <summary>Local pose to 3x4 world matrices (row major, 12 floats per bone). Parents always come first.</summary>
        public void World(float[] p, float[] w)
        {
            var l = new float[12];
            for (int i = 0; i < bones; i++)
            {
                int k = i * S; float x = p[k + 3], y = p[k + 4], z = p[k + 5], q = p[k + 6], a = p[k + 7], b = p[k + 8], c = p[k + 9];
                l[0] = (1 - 2 * (y * y + z * z)) * a; l[1] = 2 * (x * y - z * q) * b; l[2] = 2 * (x * z + y * q) * c; l[3] = p[k];
                l[4] = 2 * (x * y + z * q) * a; l[5] = (1 - 2 * (x * x + z * z)) * b; l[6] = 2 * (y * z - x * q) * c; l[7] = p[k + 1];
                l[8] = 2 * (x * z - y * q) * a; l[9] = 2 * (y * z + x * q) * b; l[10] = (1 - 2 * (x * x + y * y)) * c; l[11] = p[k + 2];
                if (parent[i] < 0) Array.Copy(l, 0, w, i * 12, 12); else Mul(w, parent[i] * 12, l, 0, w, i * 12);
            }
        }
        public static void Mul(float[] a, int i, float[] b, int j, float[] o, int k)
        {
            for (int r = 0; r < 3; r++) { float x = a[i + r * 4], y = a[i + r * 4 + 1], z = a[i + r * 4 + 2], t = a[i + r * 4 + 3]; for (int c = 0; c < 4; c++) o[k + r * 4 + c] = x * b[j + c] + y * b[j + 4 + c] + z * b[j + 8 + c] + (c == 3 ? t : 0); }
        }
    }

    /// <summary>Skinned mesh data. A slot is a bone plus the matrix that brings mesh space into bone space.</summary>
    public class MeshData
    {
        public int slots, verts; public int[] slotBone; public float[] slotMat; public string[] parts;
        public float[] pos, nor, uv, bi, bw, glow, part; public int[] tris;
        static string Str(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
        static float[] Floats(BinaryReader r, int n) { var b = r.ReadBytes(n * 4); var f = new float[n]; Buffer.BlockCopy(b, 0, f, 0, b.Length); return f; }
        public MeshData(byte[] data, Skel sk)
        {
            var r = new BinaryReader(new MemoryStream(data)); int n = r.ReadInt32(); var bone = new int[n]; var mat = new float[n * 12]; var nm = new string[n];
            for (int i = 0; i < n; i++) { nm[i] = Str(r); bone[i] = sk.Bone(nm[i]); var e = Floats(r, 16); for (int q = 0; q < 3; q++) for (int c = 0; c < 4; c++) mat[i * 12 + q * 4 + c] = e[c * 4 + q] * ((q == 0) != (c == 0) ? -1 : 1); }
            parts = new string[r.ReadInt32()]; for (int i = 0; i < parts.Length; i++) parts[i] = Str(r);
            verts = r.ReadInt32(); pos = Floats(r, verts * 3); nor = Floats(r, verts * 3); uv = Floats(r, verts * 2); bi = Floats(r, verts * 4); bw = Floats(r, verts * 4); glow = Floats(r, verts); part = Floats(r, verts);
            tris = new int[r.ReadInt32()]; for (int i = 0; i < tris.Length; i++) tris[i] = r.ReadInt32();
            for (int i = 0; i < verts * 3; i += 3) { pos[i] = -pos[i]; nor[i] = -nor[i]; }
            for (int i = 0; i < verts; i++) uv[i * 2 + 1] = 1 - uv[i * 2 + 1];
            for (int i = 0; i < tris.Length; i += 3) (tris[i + 1], tris[i + 2]) = (tris[i + 2], tris[i + 1]);
            // keep only the slots that move a vertex
            var map = new int[n]; for (int i = 0; i < n; i++) map[i] = -1; var used = new List<int>();
            for (int i = 0; i < verts * 4; i++) { if (bw[i] <= 0) { bi[i] = -1; continue; } int s = (int)bi[i]; if (map[s] < 0) { map[s] = used.Count; used.Add(s); } bi[i] = map[s]; }
            for (int i = 0; i < verts * 4; i++) if (bi[i] < 0) bi[i] = 0;
            slots = used.Count; slotBone = new int[slots]; slotMat = new float[slots * 12];
            for (int i = 0; i < slots; i++) { if (bone[used[i]] < 0) throw new Exception("bone missing: " + nm[used[i]]); slotBone[i] = bone[used[i]]; Array.Copy(mat, used[i] * 12, slotMat, i * 12, 12); }
        }
        /// <summary>One row of the bone texture: 12 floats per slot.</summary>
        public void Row(float[] world, float[] o, int at) { for (int i = 0; i < slots; i++) Skel.Mul(world, slotBone[i] * 12, slotMat, i * 12, o, at + i * 12); }
    }
}
