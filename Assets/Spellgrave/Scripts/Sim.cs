using System;
using System.Collections.Generic;

namespace Spellgrave
{
    public enum St { Rise, Move, Atk, Hit, Boss, Die }

    public class Enemy
    {
        public Ty ty; public EnemyDef T; public float x, y, z, vx, vz, kx, kz, hp, max, rot, sc, sp; public St st = St.Rise; public float tm, fl;
        public Cl c = Cl.Rise, p = Cl.Rise; public float ct, pt, mix = 1, fade = .16f, rate = 1, pr = 1; public int side = 1;
        public float freeze, burn, burnD, burnT, poison, poisonD, curse, curseD, dotT, orbT = -9; public bool hit, p2; public float wx, wz;
        public string job, next; public float jt, cd; public int jn;
        public bool Dead => st == St.Die;
        public void Play(Cl k, float f = .16f) { if (c == k) return; p = c; pt = ct; pr = rate; c = k; ct = 0; mix = 0; fade = f; }
    }
    public class Ally
    {
        public bool demon; public float x, z, vx, vz, rot, hp, max, life, tm, fl, sc = 1, gone; public string clip = "Idle", prev = "Idle"; public float ct, pt, mix = 1, rate = 1; public bool atk, hit; public Enemy target;
        public void Play(string k) { if (clip == k) return; prev = clip; pt = ct; clip = k; ct = 0; mix = 0; }
    }
    public class Shot { public Sk k; public bool shard, back, done; public float x, y, z, vx, vz, l, d, r = .35f, spin; public int pierce; public HashSet<Enemy> hit; public float ox, oz; }
    public class Meteor { public float x, z, l, L, r, d, rx; public bool ice; }
    public class Warn { public float x, z, r, l, L, dmg; public bool slam; public float P => Math.Max(0, Math.Min(1, 1 - l / L)); }
    public class Wave { public float x, z, r = 1; public bool hit; }
    public class Gem { public float x, y = .5f, z, vy = 3, a, pull; public int v; public bool gone; }
    public class Zone { public float x, z, r, l, d, tick; public bool trap; }
    public class Later { public float t; public Action go; }
    public class Shrine { public float x, z, p; public bool done, on; }
    public class Placed { public string name; public float x, z, ry, s; }
    public struct Col { public float x, z, r; }
    public class Card { public string name, tag, text, icon; public int color; public float w; public Action go; }

    public class Hero
    {
        public Cls cls; public ClassDef D; public float x, z, vx, vz, rot = 2.6f, hp, max, xp, inv, dash, dcd, dx, dz = 1, flash, dead, block, orbA, mx, mz; public int need = 5, lv = 1, charges = 1;
        public int[] sk = new int[(int)Sk.Count], pa = new int[(int)Pa.Count]; public bool[] fu = new bool[(int)Fu.Count]; public float[] cd = new float[(int)Sk.Count];
        public HashSet<Enemy> dashHit = new HashSet<Enemy>(); public List<(float x, float z)> orbs = new List<(float, float)>(); public List<(Enemy e, float l)> beams = new List<(Enemy, float)>();
        public string cast; public float castSpeed; public int castN; public float hx, hy = 1.6f, hz; public bool leap;
    }

    /// <summary>All rules of a run. No Unity types: effects go through IFx.</summary>
    public class Sim
    {
        public const float Arena = 46, BossAt = 240; public const int MaxE = 340;
        public IFx fx = new NoFx(); public Random rng; public Hero H; public float t, stop; public int kills; public Enemy boss; public float won; public bool over, god;
        public List<Enemy> en = new List<Enemy>(); public List<Ally> allies = new List<Ally>(); public List<Shot> shots = new List<Shot>(); public List<Meteor> mets = new List<Meteor>(); public List<Warn> warns = new List<Warn>(); public List<Wave> waves = new List<Wave>(); public List<Gem> gems = new List<Gem>(); public List<Zone> zones = new List<Zone>(); readonly List<Later> later = new List<Later>();
        public Shrine[] shrines = { new Shrine { x = 24, z = 17 }, new Shrine { x = -27, z = 9 }, new Shrine { x = 5, z = -29 } };
        public List<Placed> props = new List<Placed>(); public List<Col> cols = new List<Col>(); public List<(float x, float z, float r)> lamps = new List<(float, float, float)>();
        public int queue, bless; float spawnAcc, demonBack; public float ix, iz; public Dictionary<string, float> dealt = new Dictionary<string, float>(); string src = "";
        const int G = 52; readonly List<Enemy>[] grid = new List<Enemy>[G * G];

        static float Sin(float a) => (float)Math.Sin(a); static float Cos(float a) => (float)Math.Cos(a); static float Len(float a, float b) => (float)Math.Sqrt(a * a + b * b); static float Atan(float a, float b) => (float)Math.Atan2(a, b); static float Exp(float a) => (float)Math.Exp(a);
        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; const float Tau = (float)Math.PI * 2;
        public float R(float a = 1) => (float)rng.NextDouble() * a; public float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        public static float Turn(float a, float b) { float d = (b - a) % Tau; if (d > Math.PI) d -= Tau; if (d < -Math.PI) d += Tau; return d; }

        public Sim(Cls cls, int seed)
        {
            rng = new Random(seed); for (int i = 0; i < grid.Length; i++) grid[i] = new List<Enemy>(); var d = ClassDef.Of(cls);
            H = new Hero { cls = cls, D = d, hp = d.hp, max = d.hp, charges = d.dashes }; H.sk[(int)d.start] = 1; if (cls == Cls.Warlock) H.sk[(int)Sk.Drain] = 1;
            H.cd[(int)Sk.Fire] = .6f; H.cd[(int)Sk.Frost] = 1; H.cd[(int)Sk.Chain] = 1; H.cd[(int)Sk.Meteor] = 1.5f; Build(); if (cls == Cls.Warlock) Summon(true, 1.5f, -1);
        }

        // ---------- graveyard ----------
        float PathD(float x, float z) { float m = Len(x, z) - 4; foreach (var s in shrines) { float k = Clamp((x * s.x + z * s.z) / (s.x * s.x + s.z * s.z), 0, 1); m = Math.Min(m, Math.Min(Len(x - s.x * k, z - s.z * k) - 1.5f, Len(x - s.x, z - s.z) - 5)); } return m; }
        public float Path(float x, float z) => PathD(x, z);
        void Put(string n, float x, float z, float ry, float s, float r = 0) { props.Add(new Placed { name = n, x = x, z = z, ry = ry, s = s }); if (r > 0) cols.Add(new Col { x = x, z = z, r = r }); }
        bool Free(float x, float z, float d) { if (PathD(x, z) <= d) return false; foreach (var c in cols) if (Len(c.x - x, c.z - z) < c.r + d) return false; return true; }
        void Build()
        {
            const float S = 1.35f; Put("crypt", -2, 34, (float)Math.PI, S * 1.25f, 4.6f);
            float[,] plots = { { 12, -11, -.3f }, { -13, -12, .35f }, { -10, 20, -.1f }, { 25, -7, .2f }, { -28, -11, -.4f }, { 16, 30, -.15f }, { -26, 27, .3f } };
            for (int q = 0; q < 7; q++) for (int i = -1; i <= 1; i++) for (int j = 0; j < 2; j++)
            {
                float ry = plots[q, 2], lx = i * 4.3f, lz = j * 6 - 3, x = plots[q, 0] + lx * Cos(ry) + lz * Sin(ry), z = plots[q, 1] - lx * Sin(ry) + lz * Cos(ry); if (!Free(x, z, 1.1f)) continue; float k = R();
                Put(k < .3f ? "grave_A" : k < .55f ? "grave_B" : k < .68f ? "grave_A_destroyed" : k < .85f ? "gravemarker_A" : "gravestone", x, z, (float)Math.PI + ry + R(-.08f, .08f), S, .95f);
            }
            for (int i = 0; i < 34; i++) { float a = R(Tau), r = R(9, Arena - 4), x = Cos(a) * r, z = Sin(a) * r; if (Free(x, z, 1.8f)) Put(R() < .3f ? "tree_dead_medium" : R() < .5f ? "tree_pine_orange_small" : "tree_pine_orange_medium", x, z, R(Tau), R(.75f, 1), .75f); }
            string[] bits = { "pumpkin_orange_jackolantern", "pumpkin_orange_small", "ribcage", "bone_A", "bone_B", "skull", "pumpkin_orange_small" };
            for (int i = 0; i < 26; i++) { float a = R(Tau), r = R(7, Arena - 3), x = Cos(a) * r, z = Sin(a) * r; if (Free(x, z, .9f)) Put(bits[i % 7], x, z, R(Tau), S, i % 7 == 0 ? .6f : 0); }
            foreach (var s in shrines)
            {
                for (int i = 0; i < 4; i++) { float a = i / 4f * Tau + .78f, x = s.x + Cos(a) * 5.4f, z = s.z + Sin(a) * 5.4f; Put("post_lantern", x, z, (float)Math.PI - a, S, .4f); lamps.Add((x, z, 5.5f)); }
                float l = Len(s.x, s.z); for (int i = 0; i < 2; i++) { float k = i == 0 ? .38f : .7f, g = i == 0 ? -2.9f : 2.9f, x = s.x * k - s.z / l * g, z = s.z * k + s.x / l * g; Put("lantern_standing", x, z, 0, S * 1.2f, .35f); lamps.Add((x, z, 3.6f)); }
            }
            string[] tr = { "tree_pine_orange_large", "tree_pine_yellow_large", "tree_pine_orange_medium", "tree_dead_large", "tree_pine_yellow_medium", "tree_pine_orange_large" };
            for (int i = 0; i < 270; i++) { float a = R(Tau), r = Arena + 4 + (float)Math.Pow(R(), .8) * 24; Put(tr[i % 6], Cos(a) * r, Sin(a) * r, R(Tau), R(1.1f, 1.9f)); }
        }

        // ---------- numbers ----------
        public int Lv(Sk s) => H.sk[(int)s]; public bool Has(Fu f) => H.fu[(int)f]; int Pas(Pa p) => H.pa[(int)p];
        float Power() { float p = 1 + Pas(Pa.Power) * .15f; if (H.cls == Cls.Warlock) p *= 1.3f; if (H.cls == Cls.Barbarian) p *= 1 + .7f * (1 - H.hp / H.max); if (H.cls == Cls.Ranger && Len(H.vx, H.vz) > 2) p *= 1.25f; return p; }
        float Haste() => (float)Math.Pow(.9, Pas(Pa.Haste)); public float DashMax => 2.2f * (float)Math.Pow(.8, Pas(Pa.Dash));
        public float Speed => H.D.speed * (1 + Pas(Pa.Speed) * .08f);
        bool Ready(Sk s) => H.sk[(int)s] > 0 && H.cd[(int)s] <= 0; void Cool(Sk s, float v) => H.cd[(int)s] = v * Haste();
        void Pay(float v) { if (H.cls != Cls.Warlock || god) return; H.hp = Math.Max(Math.Min(H.hp, 12), H.hp - v); }
        void Cast(string clip, float speed) { H.cast = clip; H.castSpeed = speed; H.castN++; }
        void Heal(float v) { H.hp = Math.Min(H.max, H.hp + v); }

        // ---------- enemies ----------
        public Enemy Spawn(Ty ty, float x, float z)
        {
            if (en.Count >= MaxE) return null; var T = EnemyDef.Of(ty); float k = ty == Ty.Boss ? 1 : 1 + t / 60 * .42f;
            var e = new Enemy { ty = ty, T = T, x = x, z = z, hp = T.hp * k, max = T.hp * k, rot = Atan(H.x - x, H.z - z), sc = T.sc * R(.94f, 1.06f), sp = T.sp * R(.9f, 1.1f), side = R() < .5f ? -1 : 1 }; en.Add(e);
            if (ty != Ty.Wraith) fx.Smoke(x, z, ty == Ty.Boss ? 22 : 3, ty == Ty.Boss ? 3 : .6f, 0x5a4034, .3f); return e;
        }
        public void Hurt(Enemy e, float d, float kb = 0, float fromX = float.NaN, float fromZ = 0, float freeze = 0, float burn = 0, int col = 0xffffff, bool quiet = false, string by = null)
        {
            if (e.Dead || (e.ty == Ty.Boss && e.st == St.Rise)) return; bool crit = R() < H.D.crit; d *= Power() * (crit ? 2 : 1) * R(.9f, 1.1f); e.hp -= d; e.fl = 1; by = by ?? src; dealt[by] = (dealt.TryGetValue(by, out var o) ? o : 0) + d;
            if (kb > 0) { if (float.IsNaN(fromX)) { fromX = H.x; fromZ = H.z; } float a = Atan(e.x - fromX, e.z - fromZ); kb *= e.T.kb; e.kx += Sin(a) * kb; e.kz += Cos(a) * kb; }
            if (freeze > 0 && e.ty != Ty.Boss) e.freeze = Math.Max(e.freeze, freeze * (e.ty == Ty.Warrior ? .5f : 1)); if (burn > 0) { e.burn = 3; e.burnD = burn; }
            if (!quiet) { fx.Num(e.x, 2.3f * e.sc, e.z, d, crit ? 0xffe08a : col, crit); fx.Snd("hit_bone", .35f); }
            if (e.hp <= 0) Kill(e); else if (kb > 3 && e.st == St.Move && e.ty != Ty.Boss && e.freeze <= 0) { e.st = St.Hit; e.tm = .28f; e.Play(Cl.Hit, .06f); }
        }
        public void Kill(Enemy e)
        {
            if (e.Dead) return; bool fz = e.freeze > 0, cursed = e.curse > 0; e.st = St.Die; e.tm = 0; e.burn = e.poison = e.curse = 0; kills++; e.Play(Cl.Die, .08f); fx.Snd("enemy_death", .16f); fx.Burst(e.x, 1, e.z, 6, 0xfff0d0, 0xd8c8a8, 5, .5f, .28f, .9f, 0, 12, true);
            if (fz) { fx.Burst(e.x, 1, e.z, 12, 0x9fe0ff, 0x4fa8ff, 7, .5f, .34f, 1.1f, 0, 8); if (Has(Fu.Shatter)) { fx.Snd("ice", .5f); for (int i = 0; i < 5; i++) { float a = R(Tau); shots.Add(new Shot { shard = true, x = e.x, y = 1, z = e.z, vx = Sin(a) * 17, vz = Cos(a) * 17, l = .5f, d = 13, hit = new HashSet<Enemy> { e } }); } } e.freeze = 0; }
            if (cursed)
            {
                float d = e.curseD; int n = 2 + (Lv(Sk.Curse) > 3 ? 1 : 0); bool boom = Has(Fu.Hellfire); float ex = e.x, ez = e.z, esc = e.sc;
                later.Add(new Later { t = .09f, go = () => { int left = n; Near(ex, ez, 4.4f, q => { if (left > 0 && q.curse <= 0) { left--; Curse(q, d); fx.Bolt(ex, 1, ez, q.x, 1.2f * q.sc, q.z, 0xe0306a, .05f, .3f); } }); if (boom) { src = "Hellfire Plague"; Explode(ex, ez, 2.2f, 24, burn: 5, kb: 3); } } });
            }
            if (e.ty == Ty.Boss) { won = .01f; stop = .25f; fx.Shake(1.4f); foreach (var q in en.ToArray()) if (q != e) Kill(q); fx.Burst(e.x, 3, e.z, 160, 0x9affb0, 0x3fe08a, 17, 1.6f, .7f, 2); fx.Ring(e.x, e.z, 1, 22, 1.2f, 0x3fe07a, 1.4f); fx.Snd("boom", 1); fx.Snd("roar", 1); return; }
            if (gems.Count < 690) gems.Add(new Gem { x = e.x, z = e.z, v = e.T.xp, a = R(Tau) }); if (R() < .009f) gems.Add(new Gem { x = e.x + .5f, z = e.z, v = -20, vy = 4 });
            if (H.cls == Cls.Necromancer && won <= 0 && e.ty != Ty.Wraith) { int cap = 3 + Lv(Sk.Bones) + H.lv / 5 + (Has(Fu.Legion) ? 4 : 0), n = 0; foreach (var a in allies) if (!a.demon) n++; if (n < cap && R() < .2f + (n == 0 ? .3f : 0)) Summon(false, e.x, e.z); }
        }
        void Curse(Enemy e, float d) { e.curse = 6; e.curseD = d; fx.Burst(e.x, 1.4f * e.sc, e.z, 5, 0xe0306a, 0x8a2aff, 2.4f, .45f, .4f, 1.3f, -.5f); }
        int Cell(float x, float z) { int i = (int)Clamp((x + 52) / 2, 0, G - 1), j = (int)Clamp((z + 52) / 2, 0, G - 1); return i * G + j; }
        public void Near(float x, float z, float r, Action<Enemy> f)
        {
            int a = (int)Clamp((x - r - 1 + 52) / 2, 0, G - 1), b = (int)Clamp((x + r + 1 + 52) / 2, 0, G - 1), c = (int)Clamp((z - r - 1 + 52) / 2, 0, G - 1), d = (int)Clamp((z + r + 1 + 52) / 2, 0, G - 1);
            for (int i = a; i <= b; i++) for (int j = c; j <= d; j++) { var l = grid[i * G + j]; for (int k = 0; k < l.Count; k++) { var e = l[k]; if (!e.Dead && Len(e.x - x, e.z - z) < r + e.T.r) f(e); } }
        }
        public Enemy Closest(float x, float z, float max, Func<Enemy, bool> ok = null) { Enemy b = null; foreach (var e in en) { if (e.Dead || (e.ty == Ty.Boss && e.st == St.Rise)) continue; float d = Len(e.x - x, e.z - z) - e.T.r; if (d < max && (ok == null || ok(e))) { max = d; b = e; } } return b; }
        public void HeroHit(float d)
        {
            if (god || H.inv > 0 || H.dash > 0 || H.dead > 0 || won > 0) return;
            if (H.cls == Cls.Knight && H.block <= 0) { H.block = 6; H.inv = .35f; fx.Snd("hit_metal", .8f); fx.Ring(H.x, H.z, .5f, 2.6f, .3f, 0xbfd8ff, 1.6f); fx.Num(H.x, 3, H.z, 0, 0xbfd8ff, true); Near(H.x, H.z, 2.6f, e => { float a = Atan(e.x - H.x, e.z - H.z); e.kx += Sin(a) * 6 * e.T.kb; e.kz += Cos(a) * 6 * e.T.kb; }); return; }
            H.hp -= d * H.D.taken; H.inv = .35f; H.flash = 1; fx.Shake(.35f); fx.Snd("pain", .6f); fx.Burst(H.x, 1.3f, H.z, 9, 0xff5a5a, 0xffb0a0, 5, .4f, .25f, 1.4f); if (H.hp <= 0) { H.hp = 0; H.dead = .01f; fx.Say("You have fallen"); fx.Snd("death", .8f); }
        }
        void StepEnemies(float dt)
        {
            foreach (var l in grid) l.Clear(); foreach (var e in en) if (!e.Dead) grid[Cell(e.x, e.z)].Add(e);
            for (int n = 0; n < en.Count; n++)
            {
                var e = en[n]; var T = e.T; e.tm += dt; e.fl = Math.Max(0, e.fl - dt * 6); float rate = 1; bool fr = e.freeze > 0; if (fr) e.freeze -= dt; Dots(e, dt);
                float tx = H.x, tz = H.z, wx = 0, wz = 0; Ally ta = null; if (allies.Count > 0 && e.ty != Ty.Boss) { float bd = Len(H.x - e.x, H.z - e.z); foreach (var a in allies) { if (a.gone > 0) continue; float q = Len(a.x - e.x, a.z - e.z) + (a.demon ? -1.5f : .5f); if (q < bd && q < 7) { bd = q; ta = a; tx = a.x; tz = a.z; } } }
                float dx = tx - e.x, dz = tz - e.z, d = Math.Max(Len(dx, dz), .01f), aim = Atan(dx, dz), slow = e.curse > 0 && Lv(Sk.Curse) > 4 ? .7f : 1;
                if (e.st == St.Rise) { float rd = T.dur[(int)Cl.Rise]; if (e.tm > Math.Min(rd, T.fly ? .6f : 1.5f) - (e.ty == Ty.Boss ? 0 : .1f)) { e.st = e.ty == Ty.Boss ? St.Boss : St.Move; e.Play(Cl.Walk, .2f); } if (e.ty != Ty.Boss) rate = rd > 1.5f ? rd / 1.5f : 1; }
                else if (e.Dead) { }
                else if (fr) rate = 0;
                else if (e.st == St.Hit) { if (e.tm > .56f) { e.st = St.Move; e.Play(Cl.Walk); } }
                else if (e.ty == Ty.Boss) BossAI(e, dt, d, aim);
                else if (e.st == St.Move)
                {
                    e.Play(Cl.Walk); float s = Sin(aim), c = Cos(aim), sx = 0, sz = 0;
                    Near(e.x, e.z, 1.7f, q => { if (q == e) return; float ax = e.x - q.x, az = e.z - q.z, m = Math.Max(Len(ax, az), .01f), w = (T.r + q.T.r) * 1.15f - m; if (w > -.4f) { float f = (w + .4f) / m; sx += ax * f; sz += az * f; } });
                    // spread round the target instead of queueing behind the first row
                    float cr = Clamp(Len(sx, sz) * .9f, 0, 1.1f), sp = e.sp * slow; wx = s * sp + (c * e.side * .9f + sx * 1.7f) * cr; wz = c * sp + (-s * e.side * .9f + sz * 1.7f) * cr; float v = Len(wx, wz); if (v > sp) { wx *= sp / v; wz *= sp / v; }
                    if (d < T.reach && H.dead <= 0) { e.st = St.Atk; e.tm = 0; e.hit = false; e.Play(Cl.Atk, .12f); }
                }
                else if (e.st == St.Atk)
                {
                    if (e.tm < T.wind * .8f) e.rot += Clamp(Turn(e.rot, aim), -6 * dt, 6 * dt);
                    if (!e.hit && e.tm > T.wind) { e.hit = true; if (d < T.reach + .55f) { float dm = T.dmg * (1 + t / 600); if (ta != null) { ta.hp -= dm; ta.fl = 1; } else HeroHit(dm); } if (e.ty == Ty.Warrior) { fx.Smoke(e.x + Sin(e.rot) * 2, e.z + Cos(e.rot) * 2, 5, .8f); fx.Shake(.15f); } }
                    if (e.tm > Math.Min(T.dur[(int)Cl.Atk], 1.25f)) { e.st = St.Move; e.Play(Cl.Walk, .2f); }
                }
                if (e.st == St.Boss) { wx = e.wx; wz = e.wz; }
                float ac = 1 - Exp(-dt * (e.st == St.Move || e.st == St.Boss ? 9 : 14)); e.vx += (wx - e.vx) * ac; e.vz += (wz - e.vz) * ac; float kd = Exp(-dt * 7); e.kx *= kd; e.kz *= kd; if (!e.Dead || e.tm < .5f) { e.x += (e.vx + e.kx) * dt; e.z += (e.vz + e.kz) * dt; }
                if (!e.Dead && !T.fly && e.ty != Ty.Boss) foreach (var c in cols) { float ax = e.x - c.x, az = e.z - c.z, rr = c.r + T.r * .7f; if (ax > rr || ax < -rr || az > rr || az < -rr) continue; float m = Math.Max(Len(ax, az), .01f), w = rr - m; if (w > 0) { float nx = ax / m, nz = az / m, s = nx * dz - nz * dx >= 0 ? 1 : -1; e.x += nx * w + nz * s * e.sp * dt * .7f; e.z += nz * w - nx * s * e.sp * dt * .7f; } }
                float ar = Len(e.x, e.z); if (ar > Arena) { e.x *= Arena / ar; e.z *= Arena / ar; }
                float spd = Len(e.vx, e.vz); if (e.c == Cl.Walk) { if (spd > .35f) e.rot += Clamp(Turn(e.rot, Atan(e.vx, e.vz)) * Math.Min(1, dt * 9), -9 * dt, 9 * dt); float fs = T.foot[(int)Cl.Walk]; rate = T.fly || fs <= 0 ? 1 : Clamp(spd / (fs * e.sc), .45f, 2); }
                if (fr) rate = 0; e.rate = rate; e.ct += dt * rate; if (e.mix < 1) { e.mix = Math.Min(1, e.mix + dt / e.fade); e.pt += dt * e.pr; }
                if (e.st == St.Move && e.ty != Ty.Boss && Len(H.x - e.x, H.z - e.z) > 38) { var (x, z) = RingPos(); e.x = x; e.z = z; e.st = St.Rise; e.tm = 0; e.Play(Cl.Rise, .01f); }
                if (T.fly) e.y = .5f + Sin(t * 2 + e.side * 3 + e.x) * .18f;
            }
            en.RemoveAll(e => e.Dead && e.tm > (e.ty == Ty.Boss ? 9 : 2.3f));
        }
        void Dots(Enemy e, float dt)
        {
            if (e.Dead || (e.burn <= 0 && e.poison <= 0 && e.curse <= 0)) return; if (e.burn > 0) e.burn -= dt; if (e.poison > 0) e.poison -= dt; if (e.curse > 0) e.curse -= dt;
            if (e.burn > 0 && R() < dt * 9) fx.Part(e.x + R(-.4f, .4f), R(.4f, 2) * e.sc, e.z + R(-.4f, .4f), 0, 2.4f, 0, .5f, .6f, R() < .5f ? 0xff7a1c : 0xffc04a, 1.5f, -1); if (e.poison > 0 && R() < dt * 6) fx.Part(e.x + R(-.4f, .4f), R(.6f, 2) * e.sc, e.z, 0, 1, 0, .6f, .4f, 0x6fe03a, 1.1f, -.5f); if (e.curse > 0 && R() < dt * 10) fx.Part(e.x + R(-.5f, .5f), R(.3f, 2.2f) * e.sc, e.z + R(-.5f, .5f), 0, 1.6f, 0, .55f, .5f, R() < .5f ? 0xe0306a : 0x7a2aff, 1.2f, -1);
            if ((e.dotT -= dt) <= 0) { e.dotT = .5f; if (e.poison > 0) Hurt(e, e.poisonD * .5f, quiet: true, by: "Poison Daggers"); if (e.curse > 0 && !e.Dead) Hurt(e, e.curseD * .5f, quiet: true, by: "Creeping Curse"); if (e.burn > 0 && !e.Dead) Hurt(e, e.burnD, quiet: true, by: "Burning"); }
        }
        (float, float) RingPos() { for (int i = 0; i < 12; i++) { float a = R(Tau), r = R(15, 20), x = H.x + Sin(a) * r * 1.15f, z = H.z + Cos(a) * r; if (Len(x, z) > Arena - 1) continue; bool ok = true; foreach (var c in cols) if (Len(c.x - x, c.z - z) < c.r + .8f) { ok = false; break; } if (ok) return (x, z); } float b = Atan(-H.x, -H.z); return (H.x + Sin(b) * 15, H.z + Cos(b) * 15); }
        void Director(float dt)
        {
            if (boss != null || won > 0 || H.dead > 0) return; int alive = 0; foreach (var e in en) if (!e.Dead) alive++; float want = Math.Min(285, 12 + t * .62f + (t / 60) * (t / 60) * 9); spawnAcc += dt * (alive < want ? 3 + t * .09f : 0);
            while (spawnAcc > 1) { spawnAcc--; float r = R(); var (x, z) = RingPos(); Spawn(t > 45 && r < .05f + t / 4500 ? Ty.Warrior : t > 22 && r < .33f ? Ty.Rogue : t > 100 && r > .93f ? Ty.Wraith : Ty.Minion, x, z); }
            if (t >= BossAt) { foreach (var e in en.ToArray()) Kill(e); float a = Math.Abs(H.x) + Math.Abs(H.z) > .1f ? Atan(-H.x, -H.z) : 0; boss = Spawn(Ty.Boss, H.x + Sin(a) * 9, H.z + Cos(a) * 9); boss.cd = 1.2f; fx.Say("The Grave Caller", "Watch the marks on the ground, and dash"); fx.Shake(1); fx.Snd("roar", 1); fx.Snd("boom", .8f); }
        }

        // ---------- boss ----------
        void AddWarn(float x, float z, float r, float delay, float dmg, bool slam = false) => warns.Add(new Warn { x = x, z = z, r = r, l = delay, L = delay, dmg = dmg, slam = slam });
        void BossAI(Enemy e, float dt, float d, float aim)
        {
            e.wx = e.wz = 0; bool p2 = e.hp < e.max * .5f; if (p2 && !e.p2) { e.p2 = true; fx.Say("The graves answer"); fx.Snd("roar", .9f); e.job = null; e.cd = .4f; e.next = "summon"; fx.Shake(.8f); }
            if (e.job == null)
            {
                e.Play(d > 4 ? Cl.Walk : Cl.Idle, .25f); if (d > 4) { float s = e.sp * (p2 ? 1.25f : 1); e.wx = Sin(aim) * s; e.wz = Cos(aim) * s; } e.rot += Clamp(Turn(e.rot, aim), -3 * dt, 3 * dt); e.cd -= dt * (p2 ? 1.4f : 1);
                if (e.cd <= 0) { string[] pool = { "rain", "lines", "wave", "rain", "summon" }; string k = e.next ?? (d < 5.5f && R() < .55f ? "atk" : pool[rng.Next(5)]); e.next = null; e.job = k; e.jt = 0; e.jn = 0; e.Play(k == "atk" ? Cl.Atk : k == "lines" ? Cl.Long : k == "summon" ? Cl.Summon : Cl.Cast, .2f); if (R() < .5f) fx.Snd("growl", .7f); }
                return;
            }
            e.jt += dt; var j = e.job; if (e.jt < .4f) e.rot += Clamp(Turn(e.rot, aim), -4 * dt, 4 * dt);
            if (j == "atk" && e.jn == 0) { e.jn = 1; AddWarn(e.x + Sin(e.rot) * 3.4f, e.z + Cos(e.rot) * 3.4f, 3.7f, .75f, 28, true); }
            if (j == "rain" && e.jn < (p2 ? 11 : 7) && e.jt > .35f + e.jn * .13f) { e.jn++; bool f = e.jn % 3 == 1; AddWarn(H.x + (f ? H.vx * .35f : R(-6, 6)), H.z + (f ? H.vz * .35f : R(-6, 6)), 2.1f, .95f, 20); }
            if (j == "lines" && e.jn == 0) { e.jn = 1; int w = p2 ? 2 : 1; for (int a = -w; a <= w; a++) for (int i = 1; i < 10; i++) { float b = aim + a * .42f; AddWarn(e.x + Sin(b) * i * 2.3f, e.z + Cos(b) * i * 2.3f, 1.35f, .65f + i * .07f, 18); } }
            if (j == "wave" && e.jn < (p2 ? 3 : 2) && e.jt > .55f + e.jn * .75f) { e.jn++; waves.Add(new Wave { x = e.x, z = e.z }); fx.Ring(e.x, e.z, 1, 19, 1.8f, 0x3fe07a, 2, true); fx.Shake(.4f); fx.Snd("boom", .6f); }
            if (j == "summon" && e.jt > .5f && e.jn < (p2 ? 22 : 14)) { e.jn++; float a = e.jn * 2.4f, r = 4 + e.jn * .35f; Spawn(e.jn % 7 == 0 ? Ty.Wraith : e.jn % 3 == 0 ? Ty.Rogue : Ty.Minion, Clamp(e.x + Sin(a) * r, -40, 40), Clamp(e.z + Cos(a) * r, -40, 40)); }
            float end = j == "atk" ? 1.35f : j == "rain" ? 2.1f : j == "lines" ? 1.9f : j == "wave" ? (p2 ? 2.6f : 1.9f) : 1.6f; if (e.jt > .9f && e.c != Cl.Idle && e.ct > e.T.dur[(int)e.c] - .05f) e.Play(Cl.Idle, .25f); if (e.jt > end) { e.job = null; e.cd = R(.9f, 1.7f); }
        }

        // ---------- allies ----------
        void Summon(bool demon, float x, float z) { float hp = demon ? 160 + H.lv * 18 : 26 + H.lv * 3; allies.Add(new Ally { demon = demon, x = x, z = z, hp = hp, max = hp, life = demon ? 1e9f : 26, rot = H.rot, sc = demon ? 1 : .92f, clip = demon ? "Idle" : "Spawn_Ground_Skeletons", prev = demon ? "Idle" : "Spawn_Ground_Skeletons", tm = -1.1f }); if (demon) { fx.Burst(x, 1.4f, z, 50, 0xff4a2a, 0xa02aff, 8, .8f, .6f, 1.5f); fx.Ring(x, z, .5f, 4, .5f, 0xd0306a, 1.6f); fx.Snd("growl", .8f); } else { fx.Burst(x, .5f, z, 12, 0x5fe0d8, 0xbffff8, 4, .6f, .4f, 1.4f, 0, -2); fx.Snd("chime", .25f); } }
        void StepAllies(float dt)
        {
            if (H.cls == Cls.Warlock && (demonBack -= dt) <= 0) { bool any = false; foreach (var a in allies) any |= a.demon; if (!any) Summon(true, H.x + R(-1.5f, 1.5f), H.z + 1.5f); }
            for (int ai = 0; ai < allies.Count; ai++)
            {
                var a = allies[ai]; a.tm += dt; a.fl = Math.Max(0, a.fl - dt * 6); a.life -= dt; if (a.demon) { a.sc = Math.Min(1.45f, .85f + H.lv * .025f); float m = 160 + H.lv * 18; a.hp = Math.Min(m, a.hp + (m - a.max) + dt * 5); a.max = m; }
                a.ct += dt * a.rate; if (a.mix < 1) { a.mix = Math.Min(1, a.mix + dt / .15f); a.pt += dt * a.rate; }
                if (a.gone > 0) { a.gone += dt; continue; } if (a.hp <= 0 || a.life <= 0) { a.gone = .01f; a.rate = 1; a.Play(a.demon ? "Death" : "Death_C_Skeletons"); if (a.demon) demonBack = 12; continue; }
                if (!a.demon && a.tm < 0) { a.rate = 2.6f; continue; }
                float dmg = a.demon ? 15 + H.lv * 1.5f : 12 + H.lv * .7f, reach = a.demon ? 2.3f * a.sc : 1.6f; if (a.target == null || a.target.Dead || a.tm > 1.2f) { a.target = Closest(a.x, a.z, 9, q => Len(q.x - H.x, q.z - H.z) < 12); if (!a.atk) a.tm = 0; }
                float gx, gz, stopAt; var T = a.target; if (T != null) { gx = T.x; gz = T.z; stopAt = reach + T.T.r - .3f; } else { int i = allies.IndexOf(a); float an = i * 2.4f + H.rot; gx = H.x + Sin(an) * (2.4f + i * .22f); gz = H.z + Cos(an) * (2.4f + i * .22f); stopAt = .7f; }
                float dx = gx - a.x, dz = gz - a.z, d = Math.Max(Len(dx, dz), .01f), hd = Len(a.x - H.x, a.z - H.z), sp = hd > 11 ? 9 : a.demon ? 5.8f : 5.2f, wx = 0, wz = 0; if (hd > 24) { a.x = H.x + R(-2, 2); a.z = H.z + R(-2, 2); fx.Burst(a.x, 1, a.z, 10, 0xffffff, 0x9a7cff, 3, .4f, .4f); }
                if (a.atk) { a.rate = a.demon ? 1.1f : 1.3f; if (!a.hit && a.ct > (a.demon ? .4f : .5f)) { a.hit = true; src = a.demon ? "Demon" : "Skeletons"; bool cold = !a.demon && Has(Fu.Legion); float fxx = a.x + Sin(a.rot) * reach * .6f, fz = a.z + Cos(a.rot) * reach * .6f; if (a.demon) { fx.Ring(fxx, fz, .4f, 2.2f, .25f, 0xff5a2a, 1.3f); Near(fxx, fz, 1.7f * a.sc, q => Hurt(q, dmg, 4, a.x, a.z, col: 0xffa0b0)); } else if (T != null && !T.Dead && Len(T.x - a.x, T.z - a.z) < reach + T.T.r + .6f) Hurt(T, dmg, 2, a.x, a.z, cold ? 1.1f : 0, col: 0xb0fff4); } if (a.ct > (a.demon ? .85f : 1f)) { a.atk = false; a.tm = 0; } }
                else if (T != null && d < stopAt) { a.atk = true; a.hit = false; a.rot = Atan(dx, dz); a.Play(a.demon ? "Punch" : "1H_Melee_Attack_Chop"); a.ct = 0; }
                else if (d > stopAt) { wx = dx / d * sp; wz = dz / d * sp; }
                foreach (var b in allies) if (b != a) { float ax = a.x - b.x, az = a.z - b.z, m = Math.Max(Len(ax, az), .01f); if (m < 1.1f) { wx += ax / m * 2; wz += az / m * 2; } }
                float ac = 1 - Exp(-dt * 10); a.vx += (wx - a.vx) * ac; a.vz += (wz - a.vz) * ac; a.x += a.vx * dt; a.z += a.vz * dt; Block(ref a.x, ref a.z, .5f); float v = Len(a.vx, a.vz); if (!a.atk) { if (v > .7f) { a.rot += Turn(a.rot, Atan(a.vx, a.vz)) * Math.Min(1, dt * 11); a.Play(a.demon ? "Run" : "Running_A"); a.rate = a.demon ? Clamp(v / 5, .5f, 1.6f) : Clamp(v / (4.45f * a.sc), .45f, 2); } else { a.Play(a.demon ? "Idle" : "Idle_Combat"); a.rate = 1; } }
            }
            allies.RemoveAll(a => a.gone > (a.demon ? 1.6f : 2.2f));
        }
        void Block(ref float x, ref float z, float r) { foreach (var c in cols) { float ax = x - c.x, az = z - c.z, q = c.r + r; if (ax > q || ax < -q || az > q || az < -q) continue; float d = Math.Max(Len(ax, az), .01f), w = q - d; if (w > 0) { x += ax / d * w; z += az / d * w; } } float ar = Len(x, z); if (ar > Arena - .5f) { x *= (Arena - .5f) / ar; z *= (Arena - .5f) / ar; } }

        // ---------- attacks ----------
        void Explode(float x, float z, float r, float d, bool ice = false, float burn = 0, float kb = 3.5f)
        {
            fx.Ring(x, z, r * .3f, r * 1.35f, .38f, ice ? 0x5fb8ff : 0xff6a18, 1.5f); fx.Pool(x, z, r * 1.7f, .3f, ice ? 0x4a90ff : 0xff4a10, .5f); int n = Math.Min(46, (int)(9 + r * 6));
            fx.Burst(x, .7f, z, n, ice ? 0x9fdcff : 0xffa040, ice ? 0x3a80ff : 0xe04008, 3 + r * 2.1f, .5f, .42f + r * .13f, ice ? 1f : 1.5f, -.8f, ice ? 7 : -1); if (r > 1.6f) { fx.Smoke(x, z, (int)(r * 3), r * .7f, ice ? 0x4a6a90 : 0x3a2a30); fx.Scorch(x, z, r, 5, ice ? 0x8fb8d0 : 0x0a0506, ice ? .2f : .6f); fx.Light(x, z, ice ? 0x7fc8ff : 0xff8a3a, .9f + r * .32f); }
            Near(x, z, r, e => Hurt(e, d, kb, x, z, ice ? 2 : 0, ice ? 0 : burn, ice ? 0xa8e8ff : 0xffb46a));
        }
        void Lightning(float x, float y, float z, Enemy e, int jumps, float d) { var hit = new HashSet<Enemy>(); while (e != null && jumps-- > 0) { float ey = 1.2f * e.sc + e.y; fx.Bolt(x, y, z, e.x, ey, e.z, 0xa8b4ff); fx.Burst(e.x, ey, e.z, 4, 0xc8d0ff, 0xffffff, 4, .22f, .32f, 2); x = e.x; y = ey; z = e.z; hit.Add(e); Hurt(e, d, 1.5f, col: 0xc8c4ff); e = Closest(x, z, 6.5f, q => !hit.Contains(q)); } fx.Light(x, z, 0x8088ff, 1.4f); }
        void Sweep(float yaw, float r, float half, float d) { fx.Arc(H.x, H.z, yaw, r, half, Has(Fu.Thunder) ? 0x9fb4ff : 0xe8f0ff); int zap = 3; Near(H.x, H.z, r, e => { if (Math.Abs(Turn(yaw, Atan(e.x - H.x, e.z - H.z))) > half + .15f && Len(e.x - H.x, e.z - H.z) > 1.2f) return; Hurt(e, d, 5, col: 0xe8f0ff); if (Has(Fu.Thunder) && zap-- > 0) { fx.Bolt(e.x + R(-1, 1), 9, e.z + R(-1, 1), e.x, .5f, e.z, 0xa8b8ff, .1f); fx.Light(e.x, e.z, 0x8088ff, 1.2f); Near(e.x, e.z, 1.7f, q => Hurt(q, 16, 1, col: 0xc8c4ff, by: "Thunderblade")); } }); }
        void Attacks(float dt)
        {
            for (int i = 0; i < H.cd.Length; i++) H.cd[i] -= dt; H.beams.Clear(); if (H.dead > 0 || won > 0) return; float hx = H.x + (H.hx - H.x) * .7f, hz = H.z + (H.hz - H.z) * .7f, hy = Clamp(H.hy, 1.1f, 2.4f); int L; Enemy e;
            if (Ready(Sk.Fire) && (e = Closest(H.x, H.z, 16)) != null) { L = Lv(Sk.Fire); Cool(Sk.Fire, H.cls == Cls.Mage ? .64f : .95f); Pay(.4f); Cast("Spellcast_Shoot", 1.9f); fx.Snd("fire", .3f); int n = 1 + (L > 1 ? 1 : 0) + (L > 3 ? 1 : 0); float a0 = Atan(e.x + e.vx * .25f - H.x, e.z + e.vz * .25f - H.z); for (int i = 0; i < n; i++) { float a = a0 + (i - (n - 1) / 2f) * .22f; shots.Add(new Shot { k = Sk.Fire, x = hx, y = hy, z = hz, vx = Sin(a) * 19, vz = Cos(a) * 19, l = 1.1f }); } fx.Burst(hx, hy, hz, 5, 0xffb04a, 0xff7a1c, 2.5f, .25f, .4f, 1.5f); }
            if (Ready(Sk.Frost) && Closest(H.x, H.z, 5) != null) { L = Lv(Sk.Frost); src = "Frost Nova"; Cool(Sk.Frost, L > 4 ? 2.4f : 3.6f); Pay(1); float r = 4.6f + (L > 1 ? 1.1f : 0) + (L > 3 ? 1.4f : 0); Cast("Spellcast_Raise", 1.6f); fx.Snd("ice", .7f); fx.Ring(H.x, H.z, .6f, r * 1.1f, .45f, 0x3f9fff, 1.6f); fx.Pool(H.x, H.z, r * 1.2f, .5f, 0x2f7fff, .4f); fx.Scorch(H.x, H.z, r, 1.6f, 0x6fb0dc, .22f); fx.Light(H.x, H.z, 0x3f8fff, 1.1f); for (int i = 0; i < 60; i++) { float a = i / 60f * Tau; fx.Part(H.x, .4f, H.z, Sin(a) * r * 2.6f, R(.5f, 3), Cos(a) * r * 2.6f, .42f, R(.35f, .7f), i % 2 == 0 ? 0x9fdcff : 0x3f9fff, 1f, 0, 4); } Near(H.x, H.z, r, q => Hurt(q, L > 3 ? 16 : 9, 2, freeze: L > 2 ? 2.3f : 1.4f, col: 0xa8e8ff)); }
            if (Ready(Sk.Chain) && (e = Closest(H.x, H.z, 13)) != null) { L = Lv(Sk.Chain); src = "Chain Lightning"; Cool(Sk.Chain, 1.55f); Pay(.6f); Cast("Spellcast_Shoot", 1.9f); fx.Snd("zap", .4f); for (int v = 0; v < (L > 4 ? 2 : 1); v++) { var first = e; if (v == 1) e = Closest(H.x, H.z, 13, q => q != first); if (e != null) Lightning(hx, hy, hz, e, 4 + (L > 1 ? 2 : 0) + (L > 3 ? 3 : 0), L > 2 ? 22 : 14); } }
            if (Ready(Sk.Meteor) && en.Count > 0)
            {
                L = Lv(Sk.Meteor); Enemy best = null; int bn = 0; for (int i = 0; i < 9; i++) { var q = en[rng.Next(en.Count)]; if (q.Dead || Len(q.x - H.x, q.z - H.z) > 13) continue; int n = 0; Near(q.x, q.z, 3, _ => n++); if (q.ty == Ty.Boss) n += 6; if (n > bn) { bn = n; best = q; } }
                if (best != null) { Cool(Sk.Meteor, 3.4f); Pay(1.4f); Cast("Spellcast_Raise", 1.6f); bool ice = Has(Fu.Comet); int n = 1 + (L > 2 ? 1 : 0) + (L > 4 ? 1 : 0); for (int i = 0; i < n; i++) { float x = best.x + (i > 0 ? R(-5, 5) : 0), z = best.z + (i > 0 ? R(-5, 5) : 0), l = .75f + i * .16f; mets.Add(new Meteor { x = x, z = z, l = l, L = l, r = L > 1 ? 3.7f : 2.9f, d = L > 3 ? 70 : 42, rx = R(5), ice = ice }); fx.Pool(x, z, 3, l, ice ? 0x5fa8ff : 0xff4a1a, .55f); } }
            }
            H.orbs.Clear(); L = Lv(Sk.Orbs); if (L > 0) { src = Has(Fu.Sun) ? "Sunfire Orbs" : "Arcane Orbs"; int n = 2 + (L > 1 ? 1 : 0) + (L > 3 ? 1 : 0) + (L > 4 ? 2 : 0); float r = L > 2 ? 3.7f : 2.9f; H.orbA += dt * (L > 2 ? 3.5f : 2.8f); bool sun = Has(Fu.Sun); for (int i = 0; i < n; i++) { float a = H.orbA + i / (float)n * Tau, x = H.x + Sin(a) * r, z = H.z + Cos(a) * r; H.orbs.Add((x, z)); fx.Part(x, 1.1f, z, 0, .2f, 0, .28f, .85f, sun ? 0xff9a2a : 0xc86aff, 1.1f, -1); Near(x, z, .5f, q => { if (t - q.orbT < .42f) return; q.orbT = t; if (sun) Explode(x, z, 1.5f, 17, burn: 5, kb: 3); else Hurt(q, 11, 3.4f, col: 0xeeb0ff); }); } }
            // class weapons
            if (Ready(Sk.Sword) && (e = Closest(H.x, H.z, 3.6f)) != null) { L = Lv(Sk.Sword); src = "Sword Sweep"; Cool(Sk.Sword, .85f); float yaw = Atan(e.x - H.x, e.z - H.z), r = 3.5f + (L > 1 ? .8f : 0), d = L > 2 ? 27 : 18; Cast(H.castN % 2 == 0 ? "1H_Melee_Attack_Slice_Horizontal" : "1H_Melee_Attack_Slice_Diagonal", 1.9f); fx.Snd("swing", .5f); if (L > 4) Sweep(yaw, r, (float)Math.PI, d); else { Sweep(yaw, r, 1.35f, d); if (L > 3) later.Add(new Later { t = .16f, go = () => { src = "Sword Sweep"; Sweep(yaw + (float)Math.PI, r, 1.35f, d); } }); } }
            if (Ready(Sk.Daggers) && (e = Closest(H.x, H.z, 13)) != null) { L = Lv(Sk.Daggers); Cool(Sk.Daggers, .55f); Cast("Dualwield_Melee_Attack_Slice", 2.3f); fx.Snd("whoosh_light", .4f); int n = 3 + (L > 1 ? 1 : 0) + (L > 3 ? 2 : 0); float a0 = Atan(e.x + e.vx * .2f - H.x, e.z + e.vz * .2f - H.z); for (int i = 0; i < n; i++) { float a = a0 + (i - (n - 1) / 2f) * .17f; shots.Add(new Shot { k = Sk.Daggers, x = hx, y = 1.2f, z = hz, vx = Sin(a) * 22, vz = Cos(a) * 22, l = .65f, d = 11, pierce = L > 2 ? 1 : 0, hit = new HashSet<Enemy>() }); } }
            if (Ready(Sk.Curse)) { L = Lv(Sk.Curse); int n = 3 + (L > 1 ? 2 : 0), c = 0; for (int i = 0; i < n; i++) { e = Closest(H.x, H.z, 11, q => q.curse <= 0); if (e == null) break; Curse(e, L > 2 ? 11 : 7); fx.Bolt(hx, hy, hz, e.x, 1.2f * e.sc, e.z, 0xe0306a, .05f, .3f); c++; } if (c > 0) { Cool(Sk.Curse, 1.35f); Pay(1.2f); Cast("Spellcast_Shoot", 1.7f); fx.Snd("whoosh_heavy", .35f); } }
            L = Lv(Sk.Drain); if (L > 0) { src = "Life Drain"; float reach = L > 1 ? 9.5f : 7; int n = L > 2 ? 2 : 1; var used = new List<Enemy>(); for (int i = 0; i < n; i++) { Enemy b = null; foreach (var q in en) if (!q.Dead && q.st != St.Rise && !used.Contains(q) && Len(q.x - H.x, q.z - H.z) - q.T.r < reach && (b == null || q.hp > b.hp)) b = q; if (b == null) break; used.Add(b); H.beams.Add((b, 0)); if (H.cd[(int)Sk.Drain] <= 0) { float d = L > 3 ? 7.5f : 4.5f; Hurt(b, d, quiet: true); Heal(d * Power() * (L > 4 ? .24f : .12f)); } } if (H.cd[(int)Sk.Drain] <= 0) H.cd[(int)Sk.Drain] = .25f; }
            if (Ready(Sk.Axes) && (e = Closest(H.x, H.z, 9)) != null) { L = Lv(Sk.Axes); Cool(Sk.Axes, 1.15f); Cast("Dualwield_Melee_Attack_Chop", 2.2f); fx.Snd("whoosh_heavy", .5f); int n = 1 + (L > 1 ? 1 : 0) + (L > 3 ? 1 : 0) + (L > 4 ? 1 : 0); float a0 = Atan(e.x - H.x, e.z - H.z); for (int i = 0; i < n; i++) { float a = a0 + i / (float)n * Tau; if (n < 3) a = a0 + (i == 0 ? 0 : (float)Math.PI); shots.Add(new Shot { k = Sk.Axes, x = hx, y = 1.2f, z = hz, vx = Sin(a) * 17, vz = Cos(a) * 17, l = .5f, d = L > 4 ? 27 : 18, r = L > 2 ? 1.15f : .8f, pierce = 99, hit = new HashSet<Enemy>() }); } }
            if (Ready(Sk.Bolts) && (e = Closest(H.x, H.z, 20)) != null) { L = Lv(Sk.Bolts); Cool(Sk.Bolts, .7f); Cast("2H_Ranged_Shoot", 2f); fx.Snd("swing", .4f); int n = 1 + (L > 2 ? 1 : 0) + (L > 4 ? 1 : 0); float a0 = Atan(e.x + e.vx * .2f - H.x, e.z + e.vz * .2f - H.z); for (int i = 0; i < n; i++) { float a = a0 + (i - (n - 1) / 2f) * .13f; shots.Add(new Shot { k = Sk.Bolts, x = hx, y = 1.3f, z = hz, vx = Sin(a) * 32, vz = Cos(a) * 32, l = .7f, d = L > 3 ? 28 : 18, pierce = 2 + (L > 1 ? 2 : 0), hit = new HashSet<Enemy>() }); } }
            if (Ready(Sk.Bones) && (e = Closest(H.x, H.z, 10)) != null)
            {
                L = Lv(Sk.Bones); Cool(Sk.Bones, 1.3f); Cast("Spellcast_Raise", 1.9f); fx.Snd("spikes", .5f); int lines = 1 + (L > 3 ? 1 : 0) + (L > 4 ? 1 : 0), len = L > 1 ? 8 : 6; float a0 = Atan(e.x - H.x, e.z - H.z), sx = H.x, sz = H.z, d = L > 2 ? 27 : 18; var seen = new HashSet<Enemy>();
                for (int q = 0; q < lines; q++) for (int i = 1; i <= len; i++) { float a = a0 + (q - (lines - 1) / 2f) * .55f, x = sx + Sin(a) * i * 1.45f, z = sz + Cos(a) * i * 1.45f; bool cold = Has(Fu.Legion); later.Add(new Later { t = i * .035f, go = () => { fx.Spike(x, z, cold ? 0x9fe0ff : 0xe6dcc0); fx.Burst(x, .2f, z, 3, 0xd8c8a8, cold ? 0x9fe8ff : 0x8a7a60, 4, .35f, .3f, .9f, 0, 9, !cold); src = "Bone Spikes"; Near(x, z, .95f, w => { if (seen.Add(w)) Hurt(w, d, 3, x, z, cold ? 1.3f : 0, col: 0xf0e6cc); }); } }); }
            }
        }
        void StepShots(float dt)
        {
            for (int i = 0; i < later.Count; i++) later[i].t -= dt; for (int i = 0; i < later.Count; i++) if (later[i].t <= 0) { var g = later[i].go; later.RemoveAt(i--); if (won <= 0) g(); }
            for (int n = 0; n < shots.Count; n++)
            {
                var s = shots[n]; s.l -= dt; s.x += s.vx * dt; s.z += s.vz * dt; s.spin += dt * 22;
                if (s.shard) { src = "Shatterstorm"; fx.Part(s.x, 1, s.z, 0, 0, 0, .16f, .45f, 0x5fb8ff, 1.2f); Near(s.x, s.z, .3f, e => { if (s.hit.Add(e)) Hurt(e, s.d, 1, freeze: .5f, col: 0xa8f0ff); }); }
                else if (s.k == Sk.Fire) { src = "Firebolt"; int L = Lv(Sk.Fire); s.y += (1.1f - s.y) * dt * 6; for (int i = 0; i < 2; i++) fx.Part(s.x + R(-.12f, .12f), s.y + R(-.12f, .12f), s.z + R(-.12f, .12f), -s.vx * .08f, R(.6f), -s.vz * .08f, .28f, R(.5f, 1), i == 0 ? 0xffb04a : 0xff6a14, 1.4f, -1.5f); bool h = false; Near(s.x, s.z, .35f, e => h = true); if (h) { s.l = 0; Explode(s.x, s.z, 1.25f + (L > 2 ? .55f : 0) + (L > 4 ? .6f : 0), 12 + (L > 4 ? 9 : 0), burn: 3); } }
                else if (s.k == Sk.Axes)
                {
                    src = "Spinning Axes"; if (!s.back && s.l <= 0) { s.back = true; s.l = 1.6f; s.hit.Clear(); if (Has(Fu.Earth)) { src = "Earthbreaker"; Explode(s.x, s.z, 2.5f, 26, burn: 4, kb: 8); fx.Shake(.2f); fx.Snd("boom", .3f); } }
                    if (s.back) { float dx = H.x - s.x, dz = H.z - s.z, d = Math.Max(Len(dx, dz), .01f); s.vx = dx / d * 19; s.vz = dz / d * 19; if (d < 1) s.l = 0; }
                    fx.Part(s.x, 1.2f, s.z, 0, 0, 0, .14f, 1.1f * s.r, 0xffa050, .5f, -.5f); src = "Spinning Axes"; Near(s.x, s.z, s.r, e => { if (s.hit.Add(e)) Hurt(e, s.d, 4, s.x, s.z, col: 0xffd0a0); }); if (!s.back) continue;
                }
                else
                {
                    bool dag = s.k == Sk.Daggers; src = dag ? "Poison Daggers" : "Crossbow Bolts"; fx.Part(s.x, s.y, s.z, 0, 0, 0, .13f, dag ? .35f : .45f, dag ? 0x8fe86a : 0xf0f0b0, 1, -.6f);
                    Near(s.x, s.z, s.r, e => { if (s.l <= 0 || !s.hit.Add(e)) return; bool cold = dag && Has(Fu.Winter) && e.poison > 0; if (dag) { e.poison = 3; e.poisonD = Lv(Sk.Daggers) > 4 ? 10 : 5; } Hurt(e, s.d + (cold ? 6 : 0), dag ? 1.2f : 2.5f, s.x, s.z, cold ? 1.2f : 0, col: dag ? 0xb0f090 : 0xf0f0c0); if (!dag && Has(Fu.Storm)) { int left = 2; float bx = e.x, bz = e.z; Near(bx, bz, 4, q => { if (left > 0 && q != e && !s.hit.Contains(q)) { left--; fx.Bolt(bx, 1.2f, bz, q.x, 1.2f, q.z, 0xa8b8ff); Hurt(q, 11, 1, col: 0xc8c4ff, by: "Storm Volley"); } }); } if (s.pierce-- <= 0) s.l = 0; });
                }
            }
            shots.RemoveAll(s => s.l <= 0);
            foreach (var m in mets) { m.l -= dt; float k = m.l / m.L, x = m.x + k * 7, y = k * 22, z = m.z + k * 7; for (int i = 0; i < 4; i++) fx.Part(x + R(-.5f, .5f), y + R(-.5f, .5f), z + R(-.5f, .5f), R(-1, 1), R(2), R(-1, 1), .5f, R(1, 2), m.ice ? (i % 2 == 0 ? 0xdff6ff : 0x6fb8ff) : (i % 2 == 0 ? 0xff8a24 : 0xe03a08), .8f, -1); if (m.l <= 0) { src = m.ice ? "Comet" : "Meteor"; Explode(m.x, m.z, m.r, m.d, m.ice, 6, 9); fx.Shake(.5f); stop = Math.Max(stop, .035f); fx.Snd("boom", .6f); } }
            mets.RemoveAll(m => m.l <= 0);
            foreach (var w in warns) { w.l -= dt; if (w.l > 0) continue; if (Len(H.x - w.x, H.z - w.z) < w.r + .1f) HeroHit(w.dmg); foreach (var a in allies) if (Len(a.x - w.x, a.z - w.z) < w.r) a.hp -= w.dmg; fx.Smoke(w.x, w.z, 3, w.r * .6f, 0x4a4038); if (!w.slam) { for (int i = 0; i < 3; i++) fx.Spike(w.x + R(-.7f, .7f), w.z + R(-.7f, .7f), 0xe6dcc0); fx.Burst(w.x, .3f, w.z, 6, 0x9affb0, 0x4ae08a, 5, .4f, .35f, 1.4f); fx.Snd("spikes", .3f); } else { fx.Ring(w.x, w.z, 1, w.r * 1.3f, .4f, 0x7dffa0, 1.6f); fx.Scorch(w.x, w.z, w.r, 4, 0x0a0506, .5f); fx.Burst(w.x, .4f, w.z, 26, 0x9affb0, 0xd8c8a8, 9, .5f, .4f); fx.Shake(.6f); fx.Snd("boom", .7f); } }
            warns.RemoveAll(w => w.l <= 0);
            foreach (var w in waves) { w.r += dt * 10; if (!w.hit && Math.Abs(Len(H.x - w.x, H.z - w.z) - w.r) < .6f && H.dash <= 0) { w.hit = true; HeroHit(18); } for (int i = 0; i < 5; i++) { float a = R(Tau); fx.Part(w.x + Sin(a) * w.r, .2f, w.z + Cos(a) * w.r, 0, R(1, 3.5f), 0, .4f, .6f, 0x7dffa0, 1.4f); } } waves.RemoveAll(w => w.r > 19);
            foreach (var q in zones) { q.l -= dt; q.tick -= dt; if (q.trap) { bool go = q.l <= 0; if (q.tick < 0) Near(q.x, q.z, 1.1f, e => go = true); if (go) { q.l = 0; src = "Trap"; Explode(q.x, q.z, 3.1f, 42 * (1 + Pas(Pa.Dash) * .5f), burn: 3, kb: 7); fx.Snd("boom", .4f); } } else { for (int i = 0; i < 2; i++) { float a = R(Tau), r = R(q.r); fx.Part(q.x + Sin(a) * r, .1f, q.z + Cos(a) * r, 0, R(1.5f, 3.5f), 0, .5f, R(.5f, 1), R() < .5f ? 0xff6a14 : 0xffb04a, 1.3f, -1); } if (q.tick <= 0) { q.tick = .4f; src = "Blink fire"; Near(q.x, q.z, q.r, e => Hurt(e, q.d, burn: 4, quiet: true)); } } }
            zones.RemoveAll(q => q.l <= 0);
        }

        // ---------- hero ----------
        void StepHero(float dt)
        {
            float x = ix, z = iz; if (H.dead > 0 || won > 0) x = z = 0; float m = Len(x, z); if (m > 1) { x /= m; z /= m; m = 1; } float sp = Speed; H.inv -= dt; H.block -= dt; H.flash = Math.Max(0, H.flash - dt * 4);
            if (H.charges < H.D.dashes) { H.dcd -= dt; if (H.dcd <= 0) { H.charges++; H.dcd = H.charges < H.D.dashes ? DashMax : 0; } }
            if (H.dash > 0)
            {
                H.dash -= dt; float ds = H.cls == Cls.Knight ? 23 : H.cls == Cls.Barbarian ? 19 : 21; H.vx = H.dx * ds; H.vz = H.dz * ds; int c = H.D.color; for (int i = 0; i < 3; i++) fx.Part(H.x + R(-.4f, .4f), R(.2f, 1.9f), H.z + R(-.4f, .4f), 0, .4f, 0, .35f, R(.5f, 1), i % 2 == 0 ? c : 0xffe6c0, 1.1f, -1);
                if (!H.leap) { src = "Dash"; Near(H.x, H.z, H.cls == Cls.Knight ? 1.7f : 1.1f, e => { if (!H.dashHit.Add(e)) return; if (H.cls == Cls.Warlock) Curse(e, Lv(Sk.Curse) > 2 ? 11 : 7); Hurt(e, (H.cls == Cls.Knight ? 26 : 16) * (1 + Pas(Pa.Dash) * .5f), H.cls == Cls.Knight ? 14 : 9, col: 0xffe6b0); }); }
                if (H.dash <= 0) { H.inv = .15f; H.vx = x * sp; H.vz = z * sp; if (H.leap) { H.leap = false; src = "Leap"; fx.Shake(.45f); fx.Snd("boom", .5f); fx.Smoke(H.x, H.z, 9, 2); fx.Scorch(H.x, H.z, 3.2f, 4, 0x0a0506, .5f); fx.Ring(H.x, H.z, .6f, 4.2f, .4f, 0xffb060, 1.5f); Near(H.x, H.z, 3.6f, e => Hurt(e, 30 * (1 + Pas(Pa.Dash) * .5f), 10, col: 0xffd0a0)); } }
            }
            else { float k = 1 - Exp(-dt * (m > 0 ? 16 : 20)); H.vx += (x * sp - H.vx) * k; H.vz += (z * sp - H.vz) * k; if (m > .1f) { H.dx = x / m; H.dz = z / m; } }
            H.x += H.vx * dt; H.z += H.vz * dt; Block(ref H.x, ref H.z, .5f); float v = Len(H.vx, H.vz); if (v > .6f) H.rot += Turn(H.rot, Atan(H.vx, H.vz)) * (1 - Exp(-dt * 15));
            if (H.dead > 0) { H.dead += dt; if (H.dead > 2.6f) over = true; } if (won > 0) { won += dt; if (won > 3.8f) over = true; }
            if (v > 4 && R() < dt * 9) fx.Part(H.x, .1f, H.z, R(-.5f, .5f), .6f, R(-.5f, .5f), .5f, .7f, 0x6a5444, 1, 1, 0, .3f, true);
        }
        public void Dash()
        {
            if (H.dead > 0 || H.charges <= 0 || H.dash > 0 || won > 0) return; if (H.charges == H.D.dashes) H.dcd = DashMax; H.charges--; H.dashHit.Clear(); H.rot = Atan(H.dx, H.dz); fx.Snd("whoosh_heavy", .6f); fx.Ring(H.x, H.z, .3f, 2, .3f, H.D.color, 1.4f); float sx = H.x, sz = H.z;
            switch (H.cls)
            {
                case Cls.Mage: fx.Burst(sx, 1.2f, sz, 26, 0x9a7cff, 0xffb04a, 6, .5f, .5f, 1.5f); for (int i = 0; i < 4; i++) zones.Add(new Zone { x = sx + H.dx * i * 1.5f, z = sz + H.dz * i * 1.5f, r = 1.5f, l = 2.6f, d = 5 * (1 + Pas(Pa.Dash) * .5f) }); H.dash = .1f; H.x += H.dx * 3.4f; H.z += H.dz * 3.4f; Block(ref H.x, ref H.z, .5f); fx.Burst(H.x, 1.2f, H.z, 26, 0x9a7cff, 0xe0d0ff, 6, .5f, .5f, 1.5f); break;
                case Cls.Barbarian: H.dash = .34f; H.leap = true; break;
                case Cls.Knight: H.dash = .27f; break;
                case Cls.Ranger: H.dash = .22f; zones.Add(new Zone { trap = true, x = sx, z = sz, r = 1, l = 7, tick = .25f }); break;
                case Cls.Necromancer: { Ally best = null; float bd = 1.5f; foreach (var a in allies) if (a.gone <= 0 && a.tm > 0) { float k = (a.x - sx) * H.dx + (a.z - sz) * H.dz + Len(a.x - sx, a.z - sz) * .4f; if (k > bd) { bd = k; best = a; } } H.dash = .2f; if (best != null) { fx.Burst(sx, 1.2f, sz, 24, 0x5fe0d8, 0xffffff, 5, .5f, .5f, 1.5f); H.x = best.x; H.z = best.z; best.x = sx; best.z = sz; best.target = null; H.dash = .08f; H.inv = .4f; fx.Burst(H.x, 1.2f, H.z, 24, 0x5fe0d8, 0xffffff, 5, .5f, .5f, 1.5f); fx.Ring(H.x, H.z, .4f, 3.6f, .35f, 0x5fe0d8, 1.6f); src = "Grave Swap"; Near(H.x, H.z, 3, e => Hurt(e, 18, 9, col: 0xb0fff4)); } break; }
                default: H.dash = .22f; break;
            }
        }
        void StepGems(float dt)
        {
            float mr = 2.6f + Pas(Pa.Magnet) * 2.2f; foreach (var g in gems) { g.a += dt * 3; g.vy -= 14 * dt; g.y += g.vy * dt; if (g.y < .45f) { g.y = .45f; g.vy = 0; } float dx = H.x - g.x, dz = H.z - g.z, d = Len(dx, dz); if (d < mr || g.pull > 0 || won > 0) { g.pull = (g.pull > 0 ? g.pull : 5) + dt * 34; float s = Math.Min(g.pull * dt, d); if (d > 0) { g.x += dx / d * s; g.z += dz / d * s; } if (d < .8f) { g.gone = true; if (g.v < 0) { Heal(-g.v); fx.Burst(H.x, 1.5f, H.z, 14, 0x8affa0, 0xd0ffd8, 4, .5f, .3f, 1.5f); fx.Snd("heal", .6f); } else { Gain(g.v); fx.Snd("gem", .3f); } } } }
            gems.RemoveAll(g => g.gone);
        }
        void Gain(int v) { H.xp += v; while (H.xp >= H.need) { H.xp -= H.need; H.lv++; H.need = (int)Math.Round(4 + H.lv * 4 + H.lv * H.lv * .68); queue++; } }
        void StepShrines(float dt)
        {
            foreach (var s in shrines)
            {
                if (s.done) continue; bool inn = Len(H.x - s.x, H.z - s.z) < 4.4f && H.dead <= 0; if (inn && boss == null && t < BossAt)
                {
                    if (!s.on) { s.on = true; fx.Say("Hold the shrine", "Stay in the circle"); fx.Snd("chain_creak", .8f); for (int i = 0; i < 16 + t / 12; i++) { float a = R(Tau), r = R(8, 11); Spawn(i % 5 == 4 ? Ty.Wraith : i % 3 != 0 ? Ty.Minion : Ty.Rogue, s.x + Sin(a) * r, s.z + Cos(a) * r); } }
                    s.p += dt / 7; if (R() < dt * 30) { float a = R(Tau); fx.Part(s.x + Sin(a) * 4.2f, .1f, s.z + Cos(a) * 4.2f, 0, R(1.5f, 4), 0, .9f, .5f, 0xffb45a, 1.5f); }
                    if (s.p >= 1) { s.p = 1; s.done = true; bless++; Heal(30); src = "Shrine"; Explode(s.x, s.z, 7, 60, kb: 12); fx.Ring(s.x, s.z, 1, 14, .8f, 0xffd27a, 2); fx.Snd("chime", .9f); }
                }
                else s.p = Math.Max(0, s.p - dt / 14);
            }
        }

        // ---------- choices ----------
        public List<Card> Options(bool blessed)
        {
            var o = new List<Card>(); int need = H.cls == Cls.Mage ? 2 : 3, have = 0; foreach (var l in H.sk) if (l > 0) have++;
            for (int i = 0; i < FusionDef.All.Length; i++) { var f = FusionDef.All[i]; int k = i; if (H.fu[i] || (f.only != null && f.only != H.cls) || Lv(f.a) < need || Lv(f.b) < need) continue; o.Add(new Card { w = 9, name = f.name, tag = $"Fusion: {SkillDef.Of(f.a).name} + {SkillDef.Of(f.b).name}", text = f.text, color = f.color, icon = "f_" + ((Fu)i).ToString().ToLower(), go = () => H.fu[k] = true }); }
            for (int i = 0; i < (int)Sk.Count; i++) { var s = SkillDef.All[i]; int l = H.sk[i], k = i; if (l >= 5 || (s.only != null && s.only != H.cls)) continue; int n = Math.Min(5, l == 0 ? 1 : l + (blessed ? 2 : 1)); o.Add(new Card { w = l > 0 ? (s.only != null ? 3 : 2.2f) : have < 5 ? 2.2f : .5f, name = s.name, tag = l > 0 ? $"Level {l} to {n}" : "New spell", text = s.text[l] + (n > l + 1 ? ". " + s.text[l + 1] : ""), color = s.color, icon = "s_" + ((Sk)i).ToString().ToLower(), go = () => H.sk[k] = n }); }
            for (int i = 0; i < (int)Pa.Count; i++) { var p = PassiveDef.All[i]; int k = i, n = blessed ? 2 : 1; if (H.pa[i] >= 5) continue; o.Add(new Card { w = 1, name = p.name, tag = blessed ? "Counts twice" : $"Rank {H.pa[i] + 1}", text = p.text, color = p.color, icon = "p_" + ((Pa)i).ToString().ToLower(), go = () => { H.pa[k] += n; if (k == (int)Pa.Heart) { H.max += 25 * n; Heal(40 * n); } } }); }
            var r = new List<Card>(); while (r.Count < 3 && o.Count > 0) { float s = 0; foreach (var c in o) s += c.w; s = R(s); int i = 0; while ((s -= o[i].w) > 0 && i < o.Count - 1) i++; r.Add(o[i]); o.RemoveAt(i); } return r;
        }
        public bool Waiting => (queue > 0 || bless > 0) && H.dead <= 0 && won <= 0;
        public List<Card> Next(out bool blessed) { blessed = bless > 0; if (blessed) bless--; else queue--; return Options(blessed); }
        public void Chosen(Card c) { c?.go(); H.inv = Math.Max(H.inv, .5f); fx.Ring(H.x, H.z, .5f, 7, .5f, 0xffe0a0, 1.6f); Near(H.x, H.z, 6, e => { float a = Atan(e.x - H.x, e.z - H.z), k = 8 * e.T.kb; e.kx += Sin(a) * k; e.kz += Cos(a) * k; }); }

        public void Step(float dt)
        {
            if (stop > 0) { stop -= dt; dt *= .08f; } if (boss == null) t += dt; StepHero(dt); StepEnemies(dt); StepAllies(dt); Director(dt); Attacks(dt); StepShots(dt); StepGems(dt); StepShrines(dt);
        }

        // ---------- bot, for the balance test and the screenshot tour ----------
        float bx, bz;
        public void Bot()
        {
            float x = 0, z = 0; int n = 0; bool melee = H.cls == Cls.Knight || H.cls == Cls.Barbarian; float care = melee ? (H.hp < H.max * .5f ? 1f : .45f) : 1;
            foreach (var e in en) { if (e.Dead) continue; float dx = H.x - e.x, dz = H.z - e.z, d = Math.Max(Len(dx, dz), .05f); if (d < 8) { float w = (e.ty == Ty.Boss ? 6 : 1) / (d * d + .3f) * 3 * care; x += dx / d * w; z += dz / d * w; if (d < 2.6f) n++; } }
            if (melee) { var e = Closest(H.x, H.z, 14); if (e != null) { float d = Math.Max(Len(e.x - H.x, e.z - H.z), .1f); if (d > 2.6f + e.T.r) { x += (e.x - H.x) / d * 1.2f; z += (e.z - H.z) / d * 1.2f; } } }
            foreach (var w in warns) { float dx = H.x - w.x, dz = H.z - w.z, d = Math.Max(Len(dx, dz), .1f); if (d < w.r + 1.2f) { x += dx / d * 3; z += dz / d * 3; } }
            Gem g = null; float gd = 9; foreach (var q in gems) { float d = Len(q.x - H.x, q.z - H.z); if (d < gd) { gd = d; g = q; } } if (g != null) { gd = Math.Max(gd, .1f); x += (g.x - H.x) / gd * .9f; z += (g.z - H.z) / gd * .9f; }
            if (t > 30 && boss == null) foreach (var s in shrines) if (!s.done) { float dx = s.x - H.x, dz = s.z - H.z, d = Len(dx, dz), k = d < 4 ? .5f : 1.1f; x += dx / (d + .1f) * k; z += dz / (d + .1f) * k; break; }
            float r = Len(H.x, H.z); if (r > 36) { x -= H.x / r * 2; z -= H.z / r * 2; }
            foreach (var w in waves) if (Math.Abs(Len(H.x - w.x, H.z - w.z) - w.r) < 1.3f && H.charges > 0) { float l = Math.Max(Len(w.x - H.x, w.z - H.z), .1f); H.dx = (w.x - H.x) / l; H.dz = (w.z - H.z) / l; Dash(); }
            if (n > 4) Dash(); float m = Len(x, z); bx = bx * .85f + (m > .25f ? x / m : 0) * .15f; bz = bz * .85f + (m > .25f ? z / m : 0) * .15f; ix = bx; iz = bz;
        }
        public static Card BotPick(List<Card> c) { foreach (var k in c) if (k.tag.StartsWith("Fusion")) return k; Card best = null; foreach (var k in c) if (k.tag.StartsWith("Level") && (best == null || k.w > best.w)) best = k; if (best != null) return best; foreach (var k in c) if (k.tag.StartsWith("New")) return k; return c.Count > 0 ? c[0] : null; }
    }
}
