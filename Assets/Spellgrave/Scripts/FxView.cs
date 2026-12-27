using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Spellgrave
{
    /// <summary>Particles, ground marks, lightning, flashes, damage numbers and spikes.</summary>
    public class FxView : IFx
    {
        struct P { public float x, y, z, vx, vy, vz, l, L, s, e, g, a; public Color c; public bool solid; }
        class D { public int kind; public float x, y, z, r0, r1, l, L, a, k, w; public Color c; public bool even; }
        class B { public List<Vector3> p = new List<Vector3>(); public float l, L, w; public Color c; }
        public class N { public Vector3 p; public string v; public float l, sum, age; public Color c; public bool big; }
        public class Sp { public float x, z, l = .9f, r, s; public Color c; }
        public class Trip { public Go k; public Vector3 a, b; public float t, life, stay, size; public int col; public bool down; } public readonly List<Trip> flies = new List<Trip>();
        const int PN = 4200, DN = 260, BN = 1400; readonly P[] ps = new P[PN]; int pi; readonly List<D> ds = new List<D>(); readonly List<B> bs = new List<B>(); public readonly List<N> nums = new List<N>(); public readonly List<Sp> spikes = new List<Sp>();
        readonly Quads part, dec; public float shake, dim = 1; public System.Action<string, string> onSay; public System.Action<string, float> onSnd; readonly Vector4[] lp = new Vector4[4], lc = new Vector4[4]; readonly float[] li = new float[4]; int ln; public bool showNums = true;
        static float R(float a, float b) => Random.Range(a, b);

        /// <summary>A dynamic mesh of quads, uploaded once a frame.</summary>
        class Quads
        {
            readonly Mesh m; readonly Material mat; struct V { public Vector3 p; public Vector4 u, c, k; } readonly V[] v; readonly int max; public int n;
            public Quads(int max, string shader) { this.max = max; v = new V[max * 4]; m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.MarkDynamic(); mat = Art.Mat(shader); mat.enableInstancing = false; var t = new int[max * 6]; for (int i = 0; i < max; i++) { int a = i * 4, b = i * 6; t[b] = a; t[b + 1] = a + 1; t[b + 2] = a + 2; t[b + 3] = a; t[b + 4] = a + 2; t[b + 5] = a + 3; } m.SetVertexBufferParams(max * 4, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4)); m.SetVertexBufferData(v, 0, 0, max * 4); m.triangles = t; m.bounds = new Bounds(Vector3.zero, Vector3.one * 400); }
            public bool Full => n >= max;
            public void Add(Vector3 a, Vector3 b, Vector3 d, Vector3 e, float z, Color col, Vector4 kk = default) { int i = n++ * 4; Vector4 w = col; v[i] = new V { p = a, u = new Vector4(-1, -1, z), c = w, k = kk }; v[i + 1] = new V { p = b, u = new Vector4(-1, 1, z), c = w, k = kk }; v[i + 2] = new V { p = d, u = new Vector4(1, 1, z), c = w, k = kk }; v[i + 3] = new V { p = e, u = new Vector4(1, -1, z), c = w, k = kk }; }
            public void Draw(int queue) { if (n > 0 && !Art.Mute) { m.SetVertexBufferData(v, 0, 0, n * 4, 0, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); m.SetSubMesh(0, new SubMeshDescriptor(0, n * 6), MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); mat.renderQueue = queue; Graphics.DrawMesh(m, Matrix4x4.identity, mat, 0, null, 0, null, false, false); } n = 0; }
        }
        public FxView() { part = new Quads(PN + BN, "Fx"); dec = new Quads(DN + 120, "Decal"); }
        public void Clear() { for (int i = 0; i < PN; i++) ps[i].l = 0; ds.Clear(); bs.Clear(); nums.Clear(); spikes.Clear(); flies.Clear(); shake = 0; for (int i = 0; i < 4; i++) li[i] = 0; }

        /// <summary>How many of the sparks are drawn. It goes down by itself when a device cannot keep up, and slowly comes back.</summary>
        public static float Keep = 1; static float slowT; public static void Pace(float dt, float goal) { float top = Pref.Less ? .4f : 1; slowT = Mathf.Lerp(slowT, dt > goal * 1.35f ? 1 : 0, .04f); if (slowT > .5f) Keep -= dt * .3f; else if (slowT < .1f) Keep += dt * .04f; Keep = Mathf.Clamp(Keep, .35f, top); }
        public void Part(float x, float y, float z, float vx, float vy, float vz, float life, float size, int col, float bright, float grow, float grav, float alpha, bool solid) { if (Keep < 1 && Random.value > Keep) return; pi = (pi + 1) % PN; ps[pi] = new P { x = x, y = y, z = z, vx = vx, vy = vy, vz = vz, l = life, L = life, s = size * .5f, e = grow, g = grav, a = alpha, c = Art.Hex(col, solid ? bright : bright * dim), solid = solid }; }
        public void Burst(float x, float y, float z, int n, int col, int col2, float speed, float life, float size, float bright, float grow, float grav, bool solid) { for (int i = 0; i < n; i++) { float a = R(0, 6.283f), u = R(.25f, 1), v = speed * R(.35f, 1); Part(x, y, z, Mathf.Cos(a) * v * u, v * R(.1f, .9f), Mathf.Sin(a) * v * u, life * R(.5f, 1.15f), size * R(.5f, 1.2f), i % 2 == 0 ? col : col2, bright, grow, grav, 1, solid); } }
        public void Smoke(float x, float z, int n, float r, int col, float a) { for (int i = 0; i < n; i++) { float t = R(0, 6.283f), q = R(0, r); Part(x + Mathf.Cos(t) * q, R(.2f, .9f), z + Mathf.Sin(t) * q, Mathf.Cos(t) * 1.6f, R(.5f, 1.7f), Mathf.Sin(t) * 1.6f, R(.6f, 1.2f), R(1.1f, 2.2f), col, 1, 1.4f, 0, a, true); } }
        void Dec(D d) { if (ds.Count >= DN) ds.RemoveAt(0); d.L = d.l; ds.Add(d); }
        public void Ring(float x, float z, float r0, float r1, float life, int col, float bright, bool even) => Dec(new D { kind = 0, x = x, z = z, r0 = r0, r1 = r1, l = life, c = Art.Hex(col, bright * .6f * dim), a = 1, even = even });
        public void Pool(float x, float z, float r, float life, int col, float a) => Dec(new D { kind = 3, x = x, z = z, r0 = r, r1 = r, l = life, c = Art.Hex(col, dim), a = a * .7f });
        public void Scorch(float x, float z, float r, float life, int col, float a) => Dec(new D { kind = 2, x = x, z = z, r0 = r, r1 = r, l = life, c = Art.Hex(col), a = a });
        public void Arc(float x, float z, float yaw, float r, float half, int col) => Dec(new D { kind = 5, x = x, y = 1.05f, z = z, r0 = r * 1.08f, r1 = r * 1.08f, l = .3f, c = Art.Hex(col, .9f * dim), a = 1, k = Mathf.Min(half, 3.13f), w = yaw });
        public void Bolt(float x0, float y0, float z0, float x1, float y1, float z1, int col, float w, float life) { var b = new B { l = life, L = life, w = w, c = Art.Hex(col) }; int n = Mathf.Max(4, Mathf.CeilToInt(Mathf.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0) + (y1 - y0) * (y1 - y0) * .5f) / .55f)); for (int i = 0; i <= n; i++) { float t = i / (float)n, j = i > 0 && i < n ? .34f : 0; b.p.Add(new Vector3(Mathf.Lerp(x0, x1, t) + R(-j, j), Mathf.Lerp(y0, y1, t) + R(-j, j) * .7f + Mathf.Sin(t * Mathf.PI) * .35f, Mathf.Lerp(z0, z1, t) + R(-j, j))); } bs.Add(b); }
        /// <summary>A smooth beam for this frame only (life drain).</summary>
        public void Beam(Vector3 a, Vector3 d, int col, float t) { var b = new B { l = .0001f, L = .0001f, w = .13f, c = Art.Hex(col, 1.1f) }; var side = Vector3.Cross(d - a, Vector3.up).normalized; for (int i = 0; i <= 14; i++) { float u = i / 14f, s = Mathf.Sin(u * Mathf.PI); b.p.Add(Vector3.Lerp(a, d, u) + side * Mathf.Sin(u * 9 - t * 13) * .28f * s + Vector3.up * (s * .5f)); } bs.Add(b); }
        /// <summary>A straight ray of light close to the ground.</summary>
        public void Ray(float x0, float z0, float x1, float z1, float w, int col, float life) { for (int k = 0; k < 2; k++) { var b = new B { l = life, L = life, w = k == 0 ? w * .4f : w * .09f, c = Art.Hex(k == 0 ? col : 0xfff0c0, k == 0 ? .28f : .7f) }; for (int i = 0; i <= 6; i++) b.p.Add(Vector3.Lerp(new Vector3(x0, 1.1f, z0), new Vector3(x1, 1.1f, z1), i / 6f)); bs.Add(b); } for (int i = 0; i < 12; i++) { float u = i / 11f; Part(Mathf.Lerp(x0, x1, u), 1.1f, Mathf.Lerp(z0, z1, u), R(-1, 1), R(0, 2), R(-1, 1), .5f, R(.3f, .6f), col, 1.4f, -.8f, 0, 1, false); } Light(Mathf.Lerp(x0, x1, .4f), Mathf.Lerp(z0, z1, .4f), col, 1.1f); }
        public void Light(float x, float z, int col, float power) { ln = (ln + 1) % 3; lp[1 + ln] = new Vector4(x, 2.2f, z, 13); lc[1 + ln] = Art.Hex(col); li[1 + ln] = power * 1.1f * dim; }
        public void Spike(float x, float z, int col) { if (spikes.Count < 240) spikes.Add(new Sp { x = x, z = z, r = R(0, 6.283f), s = R(.8f, 1.25f), c = Art.Hex(col) }); }
        public void Fly(Go k, float x0, float y0, float z0, float x1, float y1, float z1, float life, int col, float size, float stay) { if (flies.Count > 380) flies.RemoveAt(0); flies.Add(new Trip { k = k, a = new Vector3(x0, y0, z0), b = new Vector3(x1, y1, z1), life = Mathf.Max(.02f, life), stay = stay, col = col, size = size }); }
        /// <summary>A straight, smooth streak: wa and wb are its widths at both ends.</summary>
        void Streak(Vector3 a, Vector3 b, float wa, float wb, Vector3 eye, Color c, float br) { if (part.Full) return; var side = Vector3.Cross(b - a, eye - a).normalized; part.Add(a - side * wa, b - side * wb, b + side * wb, a + side * wa, 2, new Color(c.r * br, c.g * br, c.b * br, 1)); }
        void Trips(float dt, Vector3 eye)
        {
            foreach (var f in flies)
            {
                f.t += dt; float u = Mathf.Clamp01(f.t / f.life), left = 1 - u; var p = Vector3.Lerp(f.a, f.b, u); var c = Art.Hex(f.col); var d = (f.b - f.a).normalized; switch (f.k)
                {
                    case Go.Arrow: if (u < 1) { Streak(p - d * 2.4f * Mathf.Min(1.6f, f.size), p, 0, .07f * f.size, eye, f.size > 2 ? c : Art.Hex(0xfff0d0), f.size > 2 ? 2.2f : .8f); break; } if (!f.down) { f.down = true; bool big = f.size > 2; for (int i = 0; i < (big ? 10 : 3); i++) Part(f.b.x, .15f, f.b.z, R(-2.4f, 2.4f), R(1.5f, 3.5f), R(-2.4f, 2.4f), .4f, big ? .34f : .2f, i % 2 == 0 ? 0xb08a5a : 0x7a5a3a, 1, 0, 11, 1, true); if (big) Ring(f.b.x, f.b.z, .3f, 2.2f, .3f, f.col, 1.6f, false); } break;
                    case Go.Drop: if (u < 1) Streak(p - d * 1.1f, p, .012f, .05f, eye, c, 1.5f); else if (!f.down) { f.down = true; Ring(f.b.x, f.b.z, .05f, .42f, .3f, f.col, 1.1f, false); for (int i = 0; i < 2; i++) Part(f.b.x, .1f, f.b.z, R(-1.2f, 1.2f), R(1, 2.2f), R(-1.2f, 1.2f), .22f, .13f, f.col, 1.3f, 0, 9, 1, false); } break;
                    case Go.Curse: { var q = p + Vector3.up * Mathf.Sin(u * Mathf.PI) * .7f; for (int i = 0; i < 2; i++) Part(q.x + R(-.12f, .12f), q.y + R(-.1f, .15f), q.z + R(-.12f, .12f), 0, .5f, 0, .32f, R(.45f, .8f), i == 0 ? f.col : 0x8a2aff, 1.3f, -1, 0, 1, false); break; }
                    case Go.Step: { float k = left * left; var tail = Vector3.Lerp(f.a, f.b, Mathf.Clamp01(u * 1.3f - .3f)); Streak(tail, f.b, .05f * f.size, .62f * f.size * k, eye, c, 1.3f); Streak(tail, f.b, .02f, .2f * f.size * k, eye, Art.Hex(0xfff4f0), 1.4f * k); break; }
                    case Go.Cut: { float go = Mathf.Clamp01(f.t / .09f), k = f.t < .09f ? 1 : left; var tip = Vector3.Lerp(f.a, f.b, go); var m = Vector3.Lerp(f.a, tip, .55f); foreach (var (w, col, br) in new[] { (.34f, c, 1.5f), (.07f, Art.Hex(0xffd0d0), 1.4f) }) { Streak(f.a, m, 0, w * k * f.size, eye, col, br); Streak(m, tip, w * k * f.size, 0, eye, col, br); } break; }
                }
            }
            flies.RemoveAll(f => f.t >= f.life + f.stay);
        }
        /// <summary>Self-test: damage numbers so far.</summary>
        public int shown; public void Num(float x, float y, float z, float v, int col, bool big) { if (v > 0) shown++; if (!showNums) return; if (v > 0) foreach (var n in nums) if (n.big == big && n.sum > 0 && n.age < (nums.Count > 24 ? .45f : .3f)) { float dx = n.p.x - x, dz = n.p.z - z, m = nums.Count > 24 ? 3.2f : 1.3f; if (dx * dx + dz * dz > m) continue; n.sum += v; n.v = Mathf.RoundToInt(n.sum).ToString(); n.l = Mathf.Max(n.l, .55f); return; } if (nums.Count > 42) { if (!big) return; nums.RemoveAt(0); } nums.Add(new N { p = new Vector3(x + R(-.4f, .4f), y, z), sum = v, v = v <= 0 ? "Blocked" : Mathf.Max(1, Mathf.RoundToInt(v)).ToString(), l = .7f, c = Art.Ui(col), big = big }); }
        public void Shake(float v) => shake = Mathf.Max(shake, v);
        public void Snd(string name, float vol) => onSnd?.Invoke(name, vol);
        public void Say(string a, string b) => onSay?.Invoke(a, b);

        // marks that belong to the state of the game, added every frame
        public void Mark(int kind, float x, float z, float r, Color c, float a, float p = 0, float y = .04f) { if (dec.Full) return; Quad(kind, x, y, z, r, new Color(c.r, c.g, c.b, kind == 3 || kind == 4 ? a * dim : a), p, r, 0); }
        void Quad(int kind, float x, float y, float z, float r, Color c, float p, float k, float w) => dec.Add(new Vector3(x - r, y, z - r), new Vector3(x - r, y, z + r), new Vector3(x + r, y, z + r), new Vector3(x + r, y, z - r), 0, c, new Vector4(kind, p, k, w));

        public void Tick(float dt, Camera cam)
        {
            shake = Mathf.Max(0, shake - dt * 1.9f); Vector3 rt = cam.transform.right, up = cam.transform.up, eye = cam.transform.position; float drag = Mathf.Exp(-1.5f * dt);
            for (int i = 0; i < PN; i++)
            {
                if (ps[i].l <= 0) continue; ref var p = ref ps[i]; p.l -= dt; if (p.l <= 0) continue; p.vx *= drag; p.vz *= drag; p.vy = p.vy * drag - p.g * dt; p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt; if (p.y < .05f && p.g > 0) { p.y = .05f; p.vy *= -.35f; }
                float u = p.l / p.L, s = p.s * Mathf.Max(0, 1 + p.e * (1 - u) * .7f), a = p.a * (p.solid ? Mathf.Min(1, u * 1.8f) * Mathf.Min(1, (1 - u) * 8 + .2f) : u); if (part.Full) break; var o = new Vector3(p.x, p.y, p.z); part.Add(o - (rt + up) * s, o + (up - rt) * s, o + (rt + up) * s, o + (rt - up) * s, p.solid ? 1 : 0, new Color(p.c.r, p.c.g, p.c.b, a));
            }
            Trips(dt, eye); foreach (var b in bs) { float k = Mathf.Max(0, b.l / b.L), w0 = b.w * k; for (int q = 0; q < 2; q++) { float w = q == 0 ? w0 * 4f : w0, br = q == 0 ? .4f : 2.2f; for (int i = 1; i < b.p.Count && !part.Full; i++) { Vector3 a = b.p[i - 1], c = b.p[i], side = Vector3.Cross(c - a, eye - a).normalized * w; part.Add(a - side, c - side, c + side, a + side, 2, new Color(b.c.r * br, b.c.g * br, b.c.b * br, 1)); } } b.l -= dt; }
            bs.RemoveAll(b => b.l <= 0);
            foreach (var d in ds) { d.l -= dt; float u = Mathf.Clamp01(1 - d.l / d.L), e = d.even ? u : 1 - Mathf.Pow(1 - u, 3), r = Mathf.Lerp(d.r0, d.r1, e), a = d.a * (d.kind == 2 ? Mathf.Min(1, (1 - u) * 2) : d.kind == 5 ? 1 : 1 - u); if (dec.Full) break; Quad(d.kind, d.x, d.y > 0 ? d.y : d.kind == 2 ? .03f : .05f, d.z, r, new Color(d.c.r, d.c.g, d.c.b, a), u, d.kind == 5 ? d.k : r, d.w); } ds.RemoveAll(d => d.l <= 0);
            for (int i = 1; i < 4; i++) { li[i] *= Mathf.Exp(-dt * 9); lc[i].w = 0; } for (int i = spikes.Count - 1; i >= 0; i--) if ((spikes[i].l -= dt) <= 0) spikes.RemoveAt(i);
            for (int i = nums.Count - 1; i >= 0; i--) { nums[i].l -= dt; nums[i].age += dt; nums[i].p.y += dt * 1.9f; if (nums[i].l <= 0) nums.RemoveAt(i); }
        }
        public void Draw(Vector3 hero) { lp[0] = new Vector4(hero.x, 3, hero.z + .3f, 11); lc[0] = new Vector4(1, .55f, .2f, 0) * .75f; var c = new Vector4[4]; c[0] = lc[0]; for (int i = 1; i < 4; i++) c[i] = lc[i] * li[i]; Shader.SetGlobalVectorArray("_PLP", lp); Shader.SetGlobalVectorArray("_PLC", c); dec.Draw(2990); part.Draw(3010); }
    }
}
