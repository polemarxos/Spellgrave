using System;
using System.Collections.Generic;

namespace Spellgrave
{
    public enum St { Rise, Move, Atk, Hit, Boss, Die }
    public enum Al { Demon, Skel, Golem, Imp, Shadow, Ballista, Soul, Robot, Tower, Echo }
    public enum Zk { Fire, Trap, Rift, Banner, Smoke, Caltrop, Venom, Hex, Rain, Holy, Lava, Tornado, Vine, Roots, Flower, Tree, Shower, Bell, Mine, Coil, Steam }
    public enum Mk { Fire, Ice, Rock, Hammer, Bell, Bomb, Drum }
    public enum Ev { Shrine, Chest, Thief, Lanterns, Ritual, Soul, Count }

    public class Enemy
    {
        /// <summary>A target in the practice yard: it never moves.</summary>
        public bool straw;
        public Ty ty; public EnemyDef T; public float x, y, z, vx, vz, kx, kz, hp, max, rot, sc, sp; public St st = St.Rise; public float tm, fl;
        public Cl c = Cl.Rise, p = Cl.Rise; public float ct, pt, mix = 1, fade = .16f, rate = 1, pr = 1; public int side = 1;
        public float freeze, stun, slow, slowK = 1, vuln, smoke, burn, burnD, poison, poisonD, curse, curseD, dotT, bladeT = -9, marked, dmg; public float[] orbT; public float touch; public bool hit, p2, still; /// <summary>A champion: 1 swift, 2 armoured, 3 splitting, 4 burning.</summary>
        public int champ; public float ct2; public Seat own; public ushort id; public Glide g; public int seen, sent = -1; public float wx, wz; public object tag;
        public string job, next, last; /// <summary>Seconds left of running faster.</summary>
        /// <summary>Something stands between him and his target: walk this way instead. wayT = seconds until he looks again, wide = which map of ways.</summary>
        public bool round; public float wayX, wayZ, wayT; public float rush, lift, dance, sleep, dream, beatT, softD, softT; public Seat dancer; public float jt, cd; public int jn; public float jx, jz;
        public bool Dead => st == St.Die; public bool Boss => T.boss; public bool Solid => !Dead && !(T.boss && st == St.Rise);
        public void Play(Cl k, float f = .16f) { if (c == k) return; p = c; pt = ct; pr = rate; c = k; ct = 0; mix = 0; fade = f; }
    }
    public class AllyDef
    {
        public string skel, mesh, tex, spawn, idle, run, atk, die; public float reach, speed, hitAt, atkEnd, rate, foot, scale, mark; public int glow, rim, color; public float[] tint;
        const string I = "Idle_Combat", R = "Running_A", D = "Death_C_Skeletons";
        public static readonly AllyDef[] All =
        {
            new AllyDef { skel = "demon", mesh = "demon", tex = "demon", spawn = "Idle", idle = "Idle", run = "Run", atk = "Punch", die = "Death", reach = 2.3f, speed = 5.8f, hitAt = .4f, atkEnd = .85f, rate = 1.1f, foot = 5, scale = .95f, mark = 1.2f, rim = 0xa03060, color = 0xff4a6a },
            new AllyDef { skel = "kay", mesh = "minion", tex = "necro", spawn = "Spawn_Ground_Skeletons", idle = I, run = R, atk = "1H_Melee_Attack_Chop", die = D, reach = 1.6f, speed = 5.2f, hitAt = .5f, atkEnd = 1, rate = 1.3f, foot = 4.45f, scale = 1, mark = .75f, glow = 0x5fffe8, rim = 0x2a8a90, color = 0x5fe0d8, tint = new[] { .05f, .6f, .65f, .22f } },
            new AllyDef { skel = "kay", mesh = "warrior", tex = "necro", spawn = "Spawn_Ground_Skeletons", idle = I, run = R, atk = "2H_Melee_Attack_Chop", die = "Death_A", reach = 2.2f, speed = 5, hitAt = .75f, atkEnd = 1.5f, rate = 1.3f, foot = 4.45f, scale = 1, mark = 1, glow = 0x5fffe8, rim = 0x2a8a90, color = 0x5fe0d8, tint = new[] { .05f, .5f, .45f, .15f } },
            new AllyDef { skel = "demon", mesh = "demon", tex = "demon", spawn = "Jump", idle = "Idle", run = "Run", atk = "Punch", die = "Death", reach = 2.2f, speed = 7, hitAt = .35f, atkEnd = .7f, rate = 1.4f, foot = 5, scale = .95f, mark = 1.1f, rim = 0xff6a30, color = 0xff7a4a, tint = new[] { 1, .25f, .04f, .25f } },
            new AllyDef { skel = "kay", mesh = "rogue", tex = "rogue", spawn = "Idle_Combat", idle = I, run = R, atk = "Dualwield_Melee_Attack_Slice", die = "Death_A", reach = 1.8f, speed = 8, hitAt = .4f, atkEnd = .9f, rate = 2, foot = 4.45f, scale = 1.1f, mark = .8f, rim = 0xa88aff, color = 0x8a7ab0, tint = new[] { .02f, .01f, .06f, .88f } },
            new AllyDef { color = 0xc09060, mark = 1.1f, scale = 1 }, new AllyDef { color = 0x8af0ff, mark = 1.3f, scale = 1, speed = 0 },
            new AllyDef { color = 0x5ac8e8, mark = .8f, scale = 1, idle = "idle", run = "run", atk = "atk", die = "die", spawn = "idle", reach = 1.7f, speed = 7.2f, hitAt = .25f, atkEnd = .55f, rate = 1, foot = 4 }, new AllyDef { color = 0x5ac8e8, mark = 1, scale = 1 },
            new AllyDef { skel = "kay", mesh = "b_bard", tex = "bard", spawn = "Idle", idle = "Idle", run = "Idle", atk = "Cheer", die = "Death_A", hitAt = 9, atkEnd = 1, rate = 1, foot = 4.45f, scale = 1.1f, mark = 1.3f, rim = 0xff8ac0, color = 0xff8ac0, tint = new[] { 1, .4f, .75f, .55f } },
        };
        public static AllyDef Of(Al k) => All[(int)k];
    }
    public class Ally
    {
        public ushort id; public Glide g; public int seen; public Seat o; public Al k; public AllyDef D; public float x, z, vx, vz, rot, hp, max, life, tm, fl, sc = 1, gone, cd, aux, str = 1; public string clip, prev; public float ct, pt, mix = 1, rate = 1; public bool atk, hit; public Enemy target;
        public void Play(string k) { if (clip == k || k == null) return; prev = clip; pt = ct; clip = k; ct = 0; mix = 0; }
    }
    public class Shot
    {
        public Seat o; public Look k; public string src; public float x, y = 1.2f, z, vx, vz, l, d, r = .35f, spin, home, kb = 1.5f, burn, poison, freeze, stun, boom, heal, spiral, sr, sa, cx, cz, tick, grow, trail, trailT; public float big = 1; public int pierce, bounce, split, col = 0xffffff; public bool back, boomerang, two; public HashSet<Enemy> hit = new HashSet<Enemy>(); public Action<Shot, Enemy> onHit; public Action<Shot> onEnd;
    }
    public class Foe { public int by = -1; public float x, z, vx, vz, l, dmg, home; public bool orb; public int col = 0xffe0a0; }
    public class Meteor { public Seat o; public float big = 1, x, z, l, L, r, d, rx, fx, fz, stun; public Mk k; public string src; public Action<Meteor> land; }
    public class Warn { public int by = -1; public float x, z, r, l, L, dmg; public bool slam, lava, ball, quiet; public float sx, sz; public int col; public float P => Math.Max(0, Math.Min(1, 1 - l / L)); }
    public class Wave { public int by = -1; public float x, z, r = 1, sp = 10, dmg = 18; public int hit; public int col; }
    public class Gem { public ushort id; public int sent, by; public float x, y = .5f, z, vy = 3, a, pull; public int v, kind; public bool gone; }
    public class Zone { public int by = -1; public ushort id; public Glide g; public int seen; public float show; public Seat o; public Zk k; public string src; public float x, z, r, l, L, d, tick, age, vx, vz, ox, oz, hunt, huntT, rot, bite = -9; public int lv, p; public bool follow, seal; public Enemy prey; public Zone mate; }
    public class Later { public Seat o; public float t; public Action go; }
    public class Hawk { public Glide g; public float y0, y1; public float x, y = 3, z, tm, rot, sx, sz, a; public Enemy target; public bool dive, hit; }
    public class Placed { public string name; public float x, z, ry, s, y; }
    public struct Col { public float x, z, r; }
    public class Card { public string name, tag, text, icon; public int color; public float w; public Action go; }
    public class Orb { public float a0, a1, d0, d1; public int kind; public float x, z, a, s = 1; }
    public class MapEvent { public Ev k; public float x, z, r = 4.4f, p, left, L; public bool on; public List<(float x, float z, bool lit)> spots; public Enemy thief; public Ally soul; public string name, tip; public int waves; public float spawn; }

    public class Hero
    {
        public Cls cls; public ClassDef D; public float x, z, vx, vz, rot = 2.6f, hp, max, xp, inv, dash, dcd, dx, dz = 1, flash, dead, block, orbA, chill, spin, spinT, cry, dropT, shieldT, kills12; public int need = 5, lv = 1, charges = 1, shield, rerolls, revive;
        public int[] path = new int[(int)Sk.Count], sk = new int[(int)Sk.Count], tal = new int[5]; public bool[] fu = new bool[(int)Fu.Count]; public float[] cd = new float[(int)Sk.Count];
        public HashSet<Enemy> dashHit = new HashSet<Enemy>(); public List<Orb> orbs = new List<Orb>(); public List<Enemy> beams = new List<Enemy>(); public List<Hawk> hawks = new List<Hawk>(); public Enemy hunted;
        public int form, next = 1, biteN, combo, focus, beat; public float formT, formAge = 9, formHit, comboT, ironT, songT, songK; public bool songSafe; public readonly bool[] loud = new bool[(int)Sk.Count]; public string cast; public float castSpeed; public int castN, dashN; public float hx, hy = 1.6f, hz; public bool leap;
    }

    /// <summary>All rules of a run. No Unity types: effects go through IFx. Skills.cs has the hero skills, Events.cs the map events, the waves and the bosses.</summary>
    public partial class Sim
    {
        public const float Arena = 46, BossAt = 900; public const int MaxE = 340;
        public IFx fx = new NoFx(); public Random rng; public MapDef map; public LevelDef level; public float t, stop, clock; public int kills; public Enemy boss; public float won; public bool over, god;
        public List<Enemy> en = new List<Enemy>(); public List<Ally> allies = new List<Ally>(); public List<Shot> shots = new List<Shot>(); public List<Foe> foes = new List<Foe>(); public List<Meteor> mets = new List<Meteor>(); public List<Warn> warns = new List<Warn>(); public List<Wave> waves = new List<Wave>(); public List<Gem> gems = new List<Gem>(); public List<Zone> zones = new List<Zone>(); readonly List<Later> later = new List<Later>();
        public (float x, float z)[] plazas = { (24, 17), (-27, 9), (5, -29) };
        public List<Placed> props = new List<Placed>(); public List<Col> cols = new List<Col>(); public List<(float x, float z, float r)> lamps = new List<(float, float, float)>();
        float spawnAcc; string src = "";
        const int G = 52; readonly List<Enemy>[] grid = new List<Enemy>[G * G];

        static float Sin(float a) => (float)Math.Sin(a); static float Cos(float a) => (float)Math.Cos(a); static float Len(float a, float b) => (float)Math.Sqrt(a * a + b * b); static float Atan(float a, float b) => (float)Math.Atan2(a, b); static float Exp(float a) => (float)Math.Exp(a);
        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; const float Pi = (float)Math.PI, Tau = Pi * 2;
        public float R(float a = 1) => (float)rng.NextDouble() * a; public float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        public static float Turn(float a, float b) { float d = (b - a) % Tau; if (d > Math.PI) d -= Tau; if (d < -Math.PI) d += Tau; return d; }

        public Sim(Cls cls, int seed, Loadout lo = null)
        {
            me = mine = new Seat { load = lo ?? new Loadout() }; seats.Add(me); map = MapDef.All[load.map]; level = Spellgrave.Abyss.Level(load.diff); rng = new Random(seed); for (int i = 0; i < grid.Length; i++) grid[i] = new List<Enemy>(); Sit(cls); Build(); if (cls == Cls.Warlock) Summon(Al.Demon, 1.5f, -1);
        }
        void Sit(Cls cls)
        {
            var d = ClassDef.Of(cls); me.H = new Hero { cls = cls, D = d, charges = d.dashes }; H.sk[(int)d.start] = 1; relics.AddRange(load.relics); Calc(); H.charges = MaxDash; foreach (var (k, l) in S.known) H.sk[(int)k] = Math.Max(H.sk[(int)k], l); foreach (var f in S.freeFu) H.fu[(int)f] = true; H.hp = H.max; H.rerolls = S.rerolls; H.revive = S.revive; for (int i = 0; i < H.cd.Length; i++) H.cd[i] = .8f; queue = S.startLevel; H.lv += S.startLevel; H.need = Need(H.lv);
            info.cls = cls; info.map = load.map; info.diff = load.diff; info.charm = CharmDef.All[load.charm].id;
        }
        /// <summary>Hero numbers from bought upgrades, the charm and the talents picked in this run.</summary>
        void Calc()
        {
            S = new Stats { crit = H.D.crit }; for (int i = 0; i < load.ups.Length; i++) for (int k = 0; k < load.ups[i]; k++) UpgradeDef.All[i].add(S); CharmDef.All[load.charm].add(S); var T = TalentDef.All[(int)H.cls]; for (int i = 0; i < 5; i++) for (int k = 0; k < H.tal[i]; k++) T[i].add(S);
            Gear.Add(S, load.gear); S.power *= 1 + load.mastery * .005f; S.hpK *= 1 + load.mastery * .005f; foreach (int i in relics) RelicDef.All[i].perk.add(S); S.haste = Math.Max(S.haste, .3f); S.regen = Math.Max(0, S.regen); S.taken = Math.Max(S.taken, .25f); float m = Math.Max(30, (H.D.hp + S.hp) * S.hpK); if (H.max > 0 && m > H.max) H.hp += m - H.max; H.max = m; H.hp = Math.Min(H.hp, H.max);
        }

        // ---------- maps ----------
        float PathD(float x, float z) { float m = Len(x, z) - 4; foreach (var s in plazas) { float k = Clamp((x * s.x + z * s.z) / (s.x * s.x + s.z * s.z), 0, 1); m = Math.Min(m, Math.Min(Len(x - s.x * k, z - s.z * k) - 1.5f, Len(x - s.x, z - s.z) - 5)); } return m; }
        public float Path(float x, float z) => PathD(x, z);
        void Put(string n, float x, float z, float ry, float s, float r = 0, float y = 0) { props.Add(new Placed { name = n, x = x, z = z, ry = ry, s = s, y = y }); if (r > 0) cols.Add(new Col { x = x, z = z, r = r }); }
        bool Free(float x, float z, float d) { if (PathD(x, z) <= d) return false; foreach (var c in cols) if (Len(c.x - x, c.z - z) < c.r + d) return false; return true; }
        void Scatter(int n, float from, float gap, Action<float, float, int> put) { for (int i = 0; i < n; i++) { float a = R(Tau), r = R(from, Arena - 4), x = Cos(a) * r, z = Sin(a) * r; if (Free(x, z, gap)) put(x, z, i); } }
        void Edge(string[] n, int count, float s0, float s1, float from = 4) { for (int i = 0; i < count; i++) { float a = R(Tau), r = Arena + from + (float)Math.Pow(R(), .8) * 24; Put(n[i % n.Length], Cos(a) * r, Sin(a) * r, R(Tau), R(s0, s1)); } }
        void Fence(string n, string alt, float share, float width, float s, float off) { int c = (int)Math.Round(Tau * (Arena + 1.5f) / width); for (int i = 0; i < c; i++) { float a = i * Tau / c; Put(R() < share ? alt : n, Cos(a) * (Arena + 1.5f), Sin(a) * (Arena + 1.5f), -a - Pi / 2 + off, s); } }
        void Build()
        {
            void Lamps(string post, float s) { foreach (var q in plazas) { for (int i = 0; i < 4; i++) { float a = i / 4f * Tau + .78f, x = q.x + Cos(a) * 5.4f, z = q.z + Sin(a) * 5.4f; Put(post, x, z, Pi - a, s, .4f); lamps.Add((x, z, 5.5f)); } float l = Len(q.x, q.z); for (int i = 0; i < 2; i++) { float k = i == 0 ? .38f : .7f, g = i == 0 ? -2.9f : 2.9f, x = q.x * k - q.z / l * g, z = q.z * k + q.x / l * g; Put("lantern_standing", x, z, 0, 1.62f, .35f); lamps.Add((x, z, 3.6f)); } } }
            const float K = 1.35f; if (load.map == 0)
            {
                Put("crypt", -2, 34, Pi, K * 1.25f, 4.6f); float[,] plots = { { 12, -11, -.3f }, { -13, -12, .35f }, { -10, 20, -.1f }, { 25, -7, .2f }, { -28, -11, -.4f }, { 16, 30, -.15f }, { -26, 27, .3f } };
                for (int q = 0; q < 7; q++) for (int i = -1; i <= 1; i++) for (int j = 0; j < 2; j++) { float ry = plots[q, 2], lx = i * 4.3f, lz = j * 6 - 3, x = plots[q, 0] + lx * Cos(ry) + lz * Sin(ry), z = plots[q, 1] - lx * Sin(ry) + lz * Cos(ry); if (!Free(x, z, 1.1f)) continue; float k = R(); Put(k < .3f ? "grave_A" : k < .55f ? "grave_B" : k < .68f ? "grave_A_destroyed" : k < .85f ? "gravemarker_A" : "gravestone", x, z, Pi + ry + R(-.08f, .08f), K, .95f); }
                Lamps("post_lantern", K); Scatter(34, 9, 1.8f, (x, z, i) => Put(R() < .3f ? "tree_dead_medium" : R() < .5f ? "tree_pine_orange_small" : "tree_pine_orange_medium", x, z, R(Tau), R(.75f, 1), .75f));
                string[] bits = { "pumpkin_orange_jackolantern", "pumpkin_orange_small", "ribcage", "bone_A", "bone_B", "skull", "pumpkin_orange_small" }; Scatter(26, 7, .9f, (x, z, i) => Put(bits[i % 7], x, z, R(Tau), K, i % 7 == 0 ? .6f : 0));
                Fence("fence", "fence_broken", .14f, 4 * K, K, 0); Edge(new[] { "tree_pine_orange_large", "tree_pine_yellow_large", "tree_pine_orange_medium", "tree_dead_large", "tree_pine_yellow_medium", "tree_pine_orange_large" }, 270, 1.1f, 1.9f);
            }
            else if (load.map == 1)
            {
                const float M = 5.2f; void House(string n, float x, float z, float r) => Put(n, x, z, Atan(-x, -z) + R(-.25f, .25f), M, r);
                House("building_church_blue", -3, 33, 3.6f); House("building_windmill_blue", -33, 25, 3.3f); House("building_tavern_blue", 17, -7, 3.3f); House("building_home_B_blue", -13, 21, 2.6f); House("building_home_A_blue", 12, 25, 2.3f); House("building_home_B_blue", -17, -9, 2.6f); House("building_home_A_blue", 25, -20, 2.3f); House("building_home_A_blue", -20, -25, 2.3f); House("building_home_B_blue", 36, 6, 2.6f); House("building_tower_A_blue", -37, -6, 2.8f); House("building_home_A_blue", -8, -37, 2.3f); House("building_home_B_blue", 21, 36, 2.6f); Put("building_well_blue", -8, 9, .5f, 3.6f, 1.4f);
                Lamps("post_lantern", K); Scatter(40, 9, 1.6f, (x, z, i) => Put(R() < .25f ? "tree_dead_medium" : R() < .5f ? "tree_single_A" : "tree_single_B", x, z, R(Tau), R(2.6f, 3.6f), .75f)); foreach (var p in props) if (p.name == "tree_dead_medium") p.s = R(.8f, 1);
                string[] bits = { "barrel", "crate_long_A", "resource_lumber", "sack", "rock_single_A", "wheelbarrow", "rock_single_C" }; Scatter(30, 7, 1.1f, (x, z, i) => Put(bits[i % 7], x, z, R(Tau), i % 7 == 4 || i % 7 == 6 ? 4 : 5, .6f));
                Fence("fence", "fence_broken", .3f, 4 * K, K, 0); Edge(new[] { "tree_single_A", "tree_single_B", "tree_single_A", "tree_dead_large", "tree_single_B" }, 230, 3.6f, 5.6f, 5); foreach (var p in props) if (p.name == "tree_dead_large") p.s = R(1.1f, 1.7f);
            }
            else if (load.map == 3) Tower();
            else if (load.map == 4) Harbour();
            else
            {
                Put("building_blacksmith_red", -3, 32, Pi, 6.4f, 4.6f); float[,] halls = { { 13, -9, .35f }, { -14, -12, -.4f }, { -12, 21, .15f }, { 27, -4, 1.3f }, { -30, -8, 1.8f }, { 15, 29, -.2f }, { -28, 26, .6f }, { -14, -32, .2f }, { 24, -25, .8f } };
                for (int q = 0; q < 9; q++) { float ry = halls[q, 2]; for (int i = -1; i <= 1; i += 2) { float x = halls[q, 0] + Cos(ry) * i * 3.6f, z = halls[q, 1] - Sin(ry) * i * 3.6f; if (Free(x, z, 1)) { Put(q % 3 == 1 ? "column" : "pillar_decorated", x, z, ry, 1.05f, .95f); if (q % 2 == 0) { Put("torch_lit", x, z + .95f, 0, 1.3f, 0, 1.6f); lamps.Add((x, z, 5)); } } } float cx = halls[q, 0], cz = halls[q, 1]; if (Free(cx, cz, 1.6f)) { if (q % 3 == 0) { Put("wall_broken", cx, cz, ry, 1, 1.5f); } else if (q % 3 == 1) Put("rubble_half", cx, cz, ry, .8f, 1.4f); else Put("wall_cracked", cx, cz, ry, 1, 1.5f); } }
                Lamps("post_lantern", K); string[] bits = { "barrel_large", "keg_decorated", "rubble_half", "crates_stacked", "coin_stack_medium", "rock_single_C", "box_stacked", "rock_single_E" }; Scatter(52, 7, 1.3f, (x, z, i) => { int b = i % 8; Put(bits[b], x, z, R(Tau), b == 2 ? .6f : b == 5 || b == 7 ? 4.5f : b == 4 ? .8f : .9f, b == 4 ? 0 : b == 2 ? 1.1f : 1); });
                Fence("wall_broken", "wall_cracked", .45f, 4.05f, 1.02f, 0); Edge(new[] { "rock_single_C", "pillar", "rubble_large", "rock_single_E", "column", "rock_single_A" }, 120, 1, 1.4f, 6); foreach (var p in props) if (Len(p.x, p.z) > Arena + 4 && p.name[0] == 'r' && p.name[1] == 'o') p.s = R(7, 14);
            }
        }

        /// <summary>The First Mage's tower: a round hall with rows of bookcases, tables to read at and a wall of books around it.</summary>
        void Tower()
        {
            void Row(float x, float z, float ry, string n, float w, int k) { for (int i = 0; i < k; i++) { float o = (i - (k - 1) / 2f) * w, px = x + Cos(ry) * o, pz = z - Sin(ry) * o; if (!Free(px, pz, 1.7f)) continue; Put(n, px, pz, ry, 1); foreach (float s in new[] { -.3f, .3f }) cols.Add(new Col { x = px + Cos(ry) * s * w, z = pz - Sin(ry) * s * w, r = w * .3f }); } }
            Row(-3, 35, Pi, "bookwall_A", 5.2f, 3); foreach (float s in new[] { -1f, 1f }) { Put("pillar_decorated", -3 + s * 9, 34, 0, 1.2f, 1); lamps.Add((-3 + s * 9, 33, 5)); } Put("lectern", -3, 30.5f, 0, 1.5f, .8f); Put("book_open", -3, 32.6f, 0, 1);
            float[,] rows = { { 13, -10, .35f, 0 }, { -14, -12, -.4f, 1 }, { -12, 22, .15f, 0 }, { 29, -5, 1.25f, 1 }, { -31, -10, 1.85f, 0 }, { 14, 31, -.2f, 1 }, { -29, 27, .7f, 0 }, { -14, -33, .2f, 1 }, { 25, -26, .8f, 0 }, { 38, 7, -1.5f, 0 }, { -38, 8, 1.45f, 1 } };
            for (int i = 0; i < rows.GetLength(0); i++) { bool a = rows[i, 3] < 1; float ry = Math.Abs(rows[i, 2]) < 1 && rows[i, 1] > 0 ? rows[i, 2] : rows[i, 2]; Row(rows[i, 0], rows[i, 1], ry, a ? "bookcase_A" : "bookcase_B", a ? 4.7f : 3.8f, 2 + i % 2); }
            foreach (var q in plazas) { for (int i = 0; i < 4; i++) { float a = i / 4f * Tau + .78f, x = q.x + Cos(a) * 5.7f, z = q.z + Sin(a) * 5.7f; Put("candles_tall", x, z, R(Tau), 2.1f, .5f); lamps.Add((x, z, 5.5f)); } float l = Len(q.x, q.z); for (int i = 0; i < 2; i++) { float k = i == 0 ? .38f : .7f, g = i == 0 ? -3.1f : 3.1f, x = q.x * k - q.z / l * g, z = q.z * k + q.x / l * g; Put("lamp_lantern", x, z, R(Tau), 1.5f, .35f); lamps.Add((x, z, 3.8f)); } }
            // places to read: a table with books and a candle, and chairs around it
            Scatter(9, 11, 3.2f, (x, z, i) => { float ry = R(Tau), c = Cos(ry), s = Sin(ry); bool lng = i % 3 != 2; Put(lng ? "table_long" : "table_medium", x, z, ry, .95f); if (lng) { cols.Add(new Col { x = x + c * .9f, z = z - s * .9f, r = 1.1f }); cols.Add(new Col { x = x - c * .9f, z = z + s * .9f, r = 1.1f }); } else cols.Add(new Col { x = x, z = z, r = 1.3f }); Put(i % 2 == 0 ? "books_A" : "book_open", x + c * .8f, z - s * .8f, ry + R(-.5f, .5f), .9f, 0, .95f); Put("candles_tall", x - c * .7f, z + s * .7f, R(Tau), .8f, 0, .95f); lamps.Add((x - c * .7f, z + s * .7f, 4)); foreach (float q in new[] { -1f, 1f }) Put("chair", x + s * q * 1.6f, z + c * q * 1.6f, ry + (q < 0 ? 0 : Pi) + R(-.4f, .4f), 1, .5f); });
            Scatter(6, 9, 2, (x, z, i) => Put("pillar_decorated", x, z, R(Tau), 1.15f, 1)); string[] bits = { "books_A", "books_B", "globe", "books_A", "lectern", "books_B", "armchair", "books_A", "candles_tall" }; Scatter(44, 7, 1.2f, (x, z, i) => { int b = i % 9; Put(bits[b], x, z, R(Tau), b == 6 ? 1.05f : b == 8 ? 1.3f : b == 2 || b == 4 ? 1.2f : 1.25f, b == 1 || b == 5 ? 0 : b == 6 ? 1 : b == 8 ? .3f : .6f); if (b == 8) lamps.Add((x, z, 3)); });
            Fence("bookwall_A", "bookwall_B", .5f, 5.25f, 1, 0); int n = 24; for (int i = 0; i < n; i++) { float a = i * Tau / n, r = Arena + 2.2f; Put("pillar_decorated", Cos(a) * r, Sin(a) * r, -a - Pi / 2, 1.6f); } n = 40; for (int i = 0; i < n; i++) { float a = i * Tau / n, r = Arena + 9; Put(i % 2 == 0 ? "bookwall_A" : "bookwall_B", Cos(a) * r, Sin(a) * r, -a - Pi / 2, 1.7f); }
        }

        /// <summary>The harbour: a stone quay with basins of black water, a lighthouse, and piers that lead out into the sea around it.</summary>
        public static readonly (float x, float z, float r)[] Pools = { (-15, -16, 5.6f), (23, -13, 6.2f), (-13, 25, 5.4f), (-36, -11, 4.4f), (17, 36, 4.6f) };
        /// <summary>What falls into a basin is washed to its edge.</summary>
        void Ashore(Gem g) { if (load.map != 4) return; foreach (var p in Pools) { float dx = g.x - p.x, dz = g.z - p.z, d = Math.Max(Len(dx, dz), .1f); if (d < p.r + .7f) { g.x = p.x + dx / d * (p.r + .8f); g.z = p.z + dz / d * (p.r + .8f); } } }
        void Harbour()
        {
            const float K = 1.2f; string[] boats = { "rowboat", "rowboat_grey" }; int b = 0; foreach (var p in Pools) { cols.Add(new Col { x = p.x, z = p.z, r = p.r }); int n = p.r > 5 ? 2 : 1; float a0 = R(Tau); for (int i = 0; i < n; i++) { float a = a0 + i * Pi, q = n > 1 ? 2.5f : .4f; Put(boats[b++ % 2], p.x + Cos(a) * q, p.z + Sin(a) * q, a + R(-.5f, .5f), 2.1f, 0, -.35f); } n = (int)(p.r * 1.3f); for (int i = 0; i < n; i++) { float a = a0 + (i + .5f) / n * Tau; Put("bollard", p.x + Cos(a) * (p.r + .1f), p.z + Sin(a) * (p.r + .1f), R(Tau), 1.1f); } }
            Put("lighthouse_lantern", 0, 38, Pi, 1.9f, 4); lamps.Add((0, 33, 9)); void Lamp(float x, float z, float ry) { Put("harbour_lantern", x, z, ry, 1.35f, .35f); lamps.Add((x + Cos(ry) * .75f, z - Sin(ry) * .75f, 5.2f)); }
            foreach (var q in plazas) { for (int i = 0; i < 4; i++) { float a = i / 4f * Tau + .78f; Lamp(q.x + Cos(a) * 5.6f, q.z + Sin(a) * 5.6f, Pi - a); } float l = Len(q.x, q.z); for (int i = 0; i < 2; i++) { float k = i == 0 ? .38f : .7f, g = i == 0 ? -3.1f : 3.1f; Lamp(q.x * k - q.z / l * g, q.z * k + q.x / l * g, R(Tau)); } }
            Scatter(5, 11, 3, (x, z, i) => { Put("fish_stall", x, z, R(Tau), 2.9f, 2.3f); Put("fish_bucket", x + 2.7f, z + .6f, R(Tau), .85f, .6f); lamps.Add((x, z, 3)); });
            Scatter(5, 10, 2.4f, (x, z, i) => Put("big_anchor", x, z, R(Tau), .85f, 1.3f)); string[] bits = { "crates_stacked", "barrel_large", "net_pile", "box_stacked", "fish_bucket", "keg_decorated", "net_pile", "bollard" };
            Scatter(48, 7, 1.3f, (x, z, i) => { int k = i % 8; Put(bits[k], x, z, R(Tau), k == 2 || k == 6 ? 1.15f : k == 7 ? 1.2f : .9f, k == 2 || k == 6 ? .65f : k == 7 ? .4f : 1); if (k == 0 && i % 16 == 0) lamps.Add((x, z, 2.5f)); });
            // out at sea
            Fence("rope_fence", "bollard", .16f, 4.05f * K, K, 0); for (int i = 0; i < 9; i++) { float a = i * Tau / 9 + .35f, c = Cos(a), s = Sin(a); int n = 2 + i % 3; for (int k = 0; k < n; k++) { float r = Arena + 5 + k * 7.1f; Put(k == n - 1 && i % 2 == 0 ? "pier_B" : "pier_A", c * r, s * r, Pi / 2 - a, 1.18f); } float e = Arena + 5 + (n - 1) * 7.1f; Put("harbour_lantern", c * e - s * 2.2f, s * e + c * 2.2f, a, 1.35f); lamps.Add((c * (Arena + 6), s * (Arena + 6), 6)); for (int k = 0; k < 2; k++) { float r = Arena + R(6, 6 + n * 5), o = (k * 2 - 1) * R(4.6f, 6); Put(boats[(i + k) % 2], c * r - s * o, s * r + c * o, R(Tau), R(2.1f, 2.6f), 0, -.4f); } }
            Put("shipwreck", -58, 33, .7f, 2.1f, 0, -3.2f); Put("shipwreck", 63, -26, -2.2f, 2.3f, 0, -4); Put("shipwreck", -48, -52, 2.6f, 1.9f, 0, -3); Put("lighthouse_lantern", 58, 48, -2.3f, 2.4f, 0, -1); Put("lighthouse_lantern", -76, -24, 1.4f, 2.2f, 0, -1);
        }

        // ---------- numbers ----------
        public int Lv(Sk s) => H.sk[(int)s]; public bool Has(Fu f) => H.fu[(int)f];
        /// <summary>The Warlock and the Necromancer live off dying enemies, so tough enemies starve them. From Torment on their damage grows with the difficulty.</summary>
        float Deep => (float)Math.Pow(Math.Max(1, level.hp / 2), .4);
        public float PowerNow => Power();
        float Power() { float p = S.power * H.D.might; if (H.cls == Cls.Warlock) p *= 1.3f; if (H.cls == Cls.Warlock || H.cls == Cls.Necromancer) p *= Deep; if (H.cls == Cls.Bard) p *= (float)Math.Pow(Deep, .75); if (H.cls == Cls.Barbarian) p *= 1 + .7f * S.strength * Math.Max(On(Fl.RageAlways) ? .5f : 0, 1 - H.hp / H.max); if (H.cls == Cls.Ranger && (Len(H.vx, H.vz) > 2 || On(Fl.AlwaysMoving))) p *= 1 + .25f * S.strength; if (banner) p *= PA(Sk.Banner) ? BA(Sk.Banner) ? 2 : 1.7f : Lv(Sk.Banner) > 3 ? 1.4f : Lv(Sk.Banner) > 1 ? 1.32f : 1.25f; if (H.cry > 0) p *= PA(Sk.Cry) ? BA(Sk.Cry) ? 2 : 1.75f : 1.3f; if (mightT > 0) p *= 1.2f; if (dashMight > 0) p *= 2; if (demonT > 0) p *= 1.5f; if (H.combo > 0) p *= 1 + .6f * H.combo / FullRow; if (H.songT > 0) p *= 1 + H.songK; if (Co) foreach (var s in seats) if (s != me && s.H.cls == Cls.Bard && s.H.dead <= 0 && Len(s.H.x - H.x, s.H.z - H.z) < 9) { p *= 1.1f; break; } return p; }
        public float DashMax => 2.4f * S.dash; public float Speed => H.D.speed * S.speed * (H.chill > 0 ? .62f : 1) * (H.form == 1 ? 1.4f : 1) * (H.songT > 0 ? 1.18f : 1);
        bool Ready(Sk s) => H.sk[(int)s] > 0 && H.cd[(int)s] <= 0; void Cool(Sk s, float v) { int i = (int)s; H.cd[i] = v * S.haste * S.skC[i] * (hasteT > 0 ? .8f : 1); if (s == Sk.Drain) return; if (H.cls == Cls.Bard) Beat(s); if (R() < Math.Min(.6f, S.echo + S.skE[i])) H.cd[i] = Math.Min(H.cd[i], .2f); Trigger(Tr.Cast, s); }
        void Pay(float v) { if (H.cls != Cls.Warlock || god || demonT > 0) return; if (On(Fl.CheapSpells)) v *= .5f; H.hp = Math.Max(Math.Min(H.hp, 20), H.hp - v * .55f); }
        void Cast(string clip, float speed) { H.cast = clip; H.castSpeed = speed; H.castN++; }
        /// <summary>For the balance tests. Life steal is a fixed amount for every hit (Stats.leech), so it does not grow with the damage; burning, poison and other lasting damage do not count as hits.</summary>
        public const float SlipPause = 5; public float stolen, wounds, healed, tries, missed; public int hits;
        void Heal(float v) { if (Abyss >= 20) v *= .5f; healed += v; Count(Ta.Healed, Math.Min(v, Math.Max(0, H.max - H.hp))); float over = H.hp + v - H.max; H.hp = Math.Min(H.max, H.hp + v); if (over > 0 && (On(Fl.Overheal) || PB(Sk.Drain))) { ward = Math.Min(ward + over, H.max * .5f); wardMax = Math.Max(ward, 1); } }
        void Souls(float v) => souls += v * S.souls * level.souls * map.souls;

        // ---------- enemies ----------
        /// <summary>How tough the night has become.</summary>
        float Grow { get { float m = Math.Min(t, BossAt) / 60; return 1 + m * .34f + m * m * .06f; } }
        /// <summary>From minute four on the night catches up with the skill paths.</summary>
        public static float Late = 1.4f, BossHp = 45000;
        /// <summary>Since 1.0.55 every night is harder: more health and damage for all enemies, longer boss fights. It fades out until Abyss 10, and the harbour gets less of it (Shore), because both were hard enough.</summary>
        public static float Tough = 1.6f, Sharp = 1.5f, BossTough = 3; public static float Shore = .25f; float Fade => Clamp((14 - load.diff) / 10f, 0, 1) * (load.map == 4 ? Shore : 1); float Harder => 1 + (Tough - 1) * Fade; float Sharper => 1 + (Sharp - 1) * Fade; float Longer => 1 + (BossTough - 1) * Fade;
        public Enemy Spawn(Ty ty, float x, float z)
        {
            var T = EnemyDef.Of(ty); if (en.Count >= MaxE && !T.boss && ty != Ty.Thief) return null; float k = (T.boss && !T.mini ? BossHp * Longer * CoBoss : (T.mini ? CoBoss : CoHp) * Grow * (1 + Late * Clamp((t - 240) / 420, 0, 1))) * level.hp * Harder * map.hp;
            var e = new Enemy { ty = ty, T = T, x = x, z = z, hp = T.hp * k, max = T.hp * k, dmg = T.dmg * (T.range > 0 && !T.boss ? Far : 1) * (1 + (T.boss && !T.mini ? .6f : t / 900 * 1.1f)) * level.dmg * Sharper * map.dmg * CoDmg, rot = Atan(H.x - x, H.z - z), sc = T.sc * R(.94f, 1.06f), sp = T.sp * R(.92f, 1.08f) * level.speed * (1 + t / 900 * .16f), side = R() < .5f ? -1 : 1, cd = R(.4f, 1.6f) }; en.Add(e);
            if (!T.fly) fx.Smoke(x, z, T.boss ? 22 : 3, T.boss ? 3 : .6f, 0x5a4034, .3f); return e;
        }
        void Stun(Enemy e, float s) { if (e.Boss) return; e.stun = Math.Max(e.stun, s * (e.T.big ? .5f : 1)); }
        void Slow(Enemy e, float k, float s) { if (e.slow > 0 && e.slowK < k) return; e.slowK = e.Boss ? 1 - (1 - k) * .4f : k; e.slow = s; }
        void Push(Enemy e, float k, float fromX, float fromZ) { float a = Atan(e.x - fromX, e.z - fromZ); k *= e.T.kb; e.kx += Sin(a) * k; e.kz += Cos(a) * k; }
        // ---- counted for the achievements ----
        void Count(Ta k, float v = 1) => info.tally[(int)k] += v; void Most(Ta k, float v) { if (v > info.tally[(int)k]) info.tally[(int)k] = v; }
        void Unhurt() { Most(Ta.Calm, me.calm); me.calm = 0; float low = 1001 - 1000 * Clamp(H.hp / H.max, 0, 1); Most(Ta.Low, low); }
        void Fallen(Enemy e) { Count(Ta.Kills); if (e.T.big) Count(Ta.Big); if (e.champ > 0) Count(Ta.Champs); if (H.dash > 0) Count(Ta.DashKills); me.spree.Enqueue(clock); while (me.spree.Count > 0 && clock - me.spree.Peek() > 5) me.spree.Dequeue(); Most(Ta.Spree, me.spree.Count); }
        public void Hurt(Enemy e, float d, float kb = 0, float fromX = float.NaN, float fromZ = 0, float freeze = 0, float burn = 0, int col = 0xffffff, bool quiet = false, string by = null, bool crit = false)
        {
            if (!e.Solid) return; e.own = me; if (H.cls == Cls.Monk) MonkHit(e, ref d, ref crit, quiet); if (e.sleep > 0 && !quiet && e.dancer != null) { var sg = e.dancer.H; d *= sg.path[(int)Sk.Lullaby] == 1 ? 5 : sg.sk[(int)Sk.Lullaby] > 3 ? 4 : 2; e.sleep = 0; e.dream = .4f; e.stun = Math.Min(e.stun, .4f); fx.Burst(e.x, 1.6f, e.z, 8, 0xa8d0ff, 0xffffff, 4, .4f, .35f, 1.6f); Woken(e); } if (e.champ == 2) d *= .5f; crit |= R() < S.crit || (e.smoke > 0 && Lv(Sk.Smoke) > 2); d *= Power() * (crit ? S.critD : 1) * (e.vuln > 0 ? 1.25f : 1) * (e.T.big || e.Boss ? 1 + S.big : 1) * (e.T.big && !e.Boss && H.cls == Cls.Paladin ? 1 + Holy : 1) * R(.9f, 1.1f); if (e.ty == Ty.First) { if (e.ct2 > e.max * .03f) d *= .3f; e.ct2 += d; } if (crit && !quiet) { Trigger(Tr.Crit); if (On(Fl.CritPoison)) { e.poison = 3 * S.dur; e.poisonD = Math.Max(e.poisonD, 7 + H.lv * .4f); } } by = by ?? src; dealt[by] = (dealt.TryGetValue(by, out var o) ? o : 0) + Math.Min(d, e.hp); if (S.leech > 0 && !quiet) { hits++; stolen += Math.Min(S.leech, H.max - H.hp); Heal(S.leech); } if (crit && !quiet) Count(Ta.Crits); if (!quiet) Most(Ta.Hard, d); e.hp -= d; e.fl = 1;
            if (kb != 0) Push(e, kb * S.knock, float.IsNaN(fromX) ? H.x : fromX, float.IsNaN(fromX) ? H.z : fromZ);
            if (freeze > 0 && !e.Boss) e.freeze = Math.Max(e.freeze, freeze * S.dur * (e.T.big ? .5f : 1)); if (burn > 0) { e.burn = 3 * S.dur; e.burnD = Math.Max(e.burn > 0 ? e.burnD : 0, burn); }
            if (!quiet) { fx.Num(e.x, 2.3f * e.sc, e.z, d, crit ? 0xffe08a : col, crit); fx.Snd("hit_bone", .22f); } else { e.softD += d; if (clock - e.softT >= .5f || e.hp <= 0) { fx.Num(e.x, 2.1f * e.sc, e.z, e.softD, col != 0xffffff ? col : SoftCol(by), false); e.softD = 0; e.softT = clock; } }
            if (e.hp <= 0) Kill(e); else if (kb > 3 && e.st == St.Move && !e.Boss && e.freeze <= 0) { e.st = St.Hit; e.tm = .28f; e.Play(Cl.Hit, .06f); }
        }
        /// <summary>Damage that comes a little at a time is added up and shown twice a second, in the colour of what does it.</summary>
        static int SoftCol(string by) { switch (by) { case "Flames": return 0xff9a50; case "Poison": case "Venom Garden": return 0xa8e060; case "Creeping Curse": case "Hex Circle": case "Life Drain": return 0xf070b0; case "Grave Mist": return 0x90e8b8; case "Hallowed Ground": case "Dawnfall": return 0xffe08a; case "Grasping Roots": return 0xc0e080; case "Warm Rain": return 0xa8dcff; case "War Banner": return 0xff9a8a; case "Smoke Bomb": return 0xc8dcd8; case "Wild Dance": return 0xf0b0ff; case "Lullaby": return 0xa8c8ff; case "Arrow Rain": return 0xf0e0b0; default: return 0xe8e4dc; } }
        float rattle; public void Kill(Enemy e)
        {
            if (e.Dead) return; bool fz = e.freeze > 0, cursed = e.curse > 0; e.st = St.Die; e.tm = 0; e.burn = e.poison = e.curse = 0; kills++; Each(() => info.by[(int)e.ty]++); if (e.own != null && won <= 0) { var sg = me; me = e.own; Fallen(e); me = sg; } e.Play(Cl.Die, .08f);
            // Only big ones have a voice. The rest fall apart with a quiet rattle now and then.
            if (e.T.big && clock - rattle > 1.2f) { rattle = clock; fx.Snd("growl", .3f); } else if (clock - rattle > .4f && R() < .35f) { rattle = clock; fx.Snd("rattle", .3f); }
            fx.Burst(e.x, 1, e.z, 6, 0xfff0d0, 0xd8c8a8, 5, .5f, .28f, .9f, 0, 12, true);
            if (fz) { fx.Burst(e.x, 1, e.z, 12, 0x9fe0ff, 0x4fa8ff, 7, .5f, .34f, 1.1f, 0, 8); if (Has(Fu.Shatter)) { fx.Snd("ice", .4f); for (int i = 0; i < 5; i++) { var s = Shoot(Look.Shard, R(Tau), 17, .5f, 16, "Shatterstorm", e.x, e.z); s.pierce = 2; s.col = 0xa8f0ff; s.hit.Add(e); } } e.freeze = 0; }
            if ((e.sleep > 0 || e.dream > 0) && e.dancer != null && e.dancer.H.fu[(int)Fu.Dreams]) { var sg = me; Each(() => Heal(.7f)); me = sg; } if (yard != null && (e.T.mini || e.Boss)) { YardDown(e); return; } if (e.T.mini) { Each(() => Count(Ta.Minis)); MiniDown(e); return; }
            if (e.champ > 0) ChampDown(e);
            if (e.Boss && load.last && !info.opened) { OpenGrave(e); return; }
            if (e.Boss) { Each(() => { if (e.ty == Ty.First) { info.ended = true; loot.Add(0); Souls(180); } loot.Add(0); loot.Add(0); Souls(120); info.untouched = untouched; }); won = .01f; stop = .25f; fx.Shake(1.4f); foes.Clear(); warns.Clear(); foreach (var q in en.ToArray()) if (q != e) Kill(q); int c = e.T.glow != 0 ? e.T.glow : 0xff7a2a; fx.Burst(e.x, 3, e.z, 160, c, 0xfff0d0, 17, 1.6f, .7f, 2); fx.Ring(e.x, e.z, 1, 22, 1.2f, c, 1.4f); fx.Snd("boom", 1); fx.Snd("roar", .8f); return; }
            if (won > 0) return; Trigger(Tr.Kill); if (e.T.boom) { float bx = e.x, bz = e.z, bd = 22 * Grow; In(.05f, () => { src = "Exploding cultists"; Explode(bx, bz, 2.4f, bd, kb: 6); fx.Snd("boom", .2f); }); } if (e.T.big && Abyss >= 10) AddWarn(e.x, e.z, 2.6f, 1, 16, true); if (cursed) CurseSpread(e); if (e.T.xp > 0) { if (gems.Count < 690) gems.Add(new Gem { x = e.x, z = e.z, v = e.T.xp, a = R(Tau) }); else { var g = gems[rng.Next(gems.Count)]; if (g.kind == 0) g.v += e.T.xp; } }
            if (R() < .0045f) gems.Add(new Gem { x = e.x + .5f, z = e.z, v = 20, kind = 1, vy = 4 }); if (R() < (e.T.big ? .16f : .0035f)) gems.Add(new Gem { x = e.x - .5f, z = e.z, v = e.T.big ? 2 : 1, kind = 2, vy = 4 }); if (magT <= 0 && t < BossAt - 15 && R() < .006f) { magT = 200; gems.Add(new Gem { x = e.x, z = e.z, v = 1, kind = 4, vy = 6 }); fx.Snd("chime", .4f); } OnKill(e);
        }
        int Cell(float x, float z) { int i = (int)Clamp((x + 52) / 2, 0, G - 1), j = (int)Clamp((z + 52) / 2, 0, G - 1); return i * G + j; }
        public void Near(float x, float z, float r, Action<Enemy> f)
        {
            int a = (int)Clamp((x - r - 1 + 52) / 2, 0, G - 1), b = (int)Clamp((x + r + 1 + 52) / 2, 0, G - 1), c = (int)Clamp((z - r - 1 + 52) / 2, 0, G - 1), d = (int)Clamp((z + r + 1 + 52) / 2, 0, G - 1);
            for (int i = a; i <= b; i++) for (int j = c; j <= d; j++) { var l = grid[i * G + j]; for (int k = 0; k < l.Count; k++) { var e = l[k]; if (!e.Dead && Len(e.x - x, e.z - z) < r + e.T.r) f(e); } }
        }
        public Enemy Closest(float x, float z, float max, Func<Enemy, bool> ok = null) { Enemy b = null; foreach (var e in en) { if (!e.Solid) continue; float dx = e.x - x, dz = e.z - z, m = max + e.T.r; if (dx > m || dx < -m || dz > m || dz < -m) continue; float d = Len(dx, dz) - e.T.r; if (d < max && (ok == null || ok(e))) { max = d; b = e; } } return b; }
        /// <summary>The enemy standing in the thickest crowd.</summary>
        Enemy Dense(float range, float r) { Enemy best = null; int bn = 0; if (en.Count == 0) return null; for (int i = 0; i < 10; i++) { var q = en[rng.Next(en.Count)]; if (!q.Solid || Len(q.x - H.x, q.z - H.z) > range) continue; int n = 0; Near(q.x, q.z, r, _ => n++); if (q.Boss) n += 6; if (n > bn) { bn = n; best = q; } } if (best == null) best = Closest(H.x, H.z, range); return best; }
        /// <summary>Enemies hurt whom they touch (share of their strength, 0 = only with a blow), and the strength of those who shoot.</summary>
        /// <summary>Holy: how much harder the Paladin hits big enemies. Drink: Life Drain heals a share of the whole health, not a fixed amount (1.3 = about 1 % a second for each beam).</summary>
        public static float Holy = 1, Drink = 1.3f; public static float Touching = 1.15f, Far = .4f; /// <summary>Heroes who fight up close are used to being touched.</summary>
        float Skin => H.cls == Cls.Knight || H.cls == Cls.Barbarian || H.cls == Cls.Paladin || H.cls == Cls.Monk ? .65f : H.cls == Cls.Ranger || H.cls == Cls.Warlock ? .75f : 1;
        int act = -1; public void HeroHit(float d, Enemy from = null, int by = -1)
        {
            if (god || me.away || H.inv > 0 || H.dash > 0 || H.dead > 0 || won > 0) return; tries++; if (from != null && from.smoke > 0 && R() < .5f) { H.inv = .1f; missed++; return; } if (Guard()) { missed++; Count(Ta.Stopped); return; } if (On(Fl.DashReset) && H.charges > 0 && clock >= me.slipAt) { me.slipAt = clock + SlipPause; missed++; Count(Ta.Stopped); H.charges--; if (H.dcd <= 0) H.dcd = DashMax; H.inv = .5f; fx.Burst(H.x, 1.2f, H.z, 24, 0x8a90a8, 0xffffff, 6, .5f, .5f, 1.2f); fx.Num(H.x, 3, H.z, 0, 0xc0c8e0, true); fx.Snd("whoosh_heavy", .4f); return; }
            if (from != null && from.T.chill > 0) H.chill = from.T.chill; Trigger(Tr.Hurt); d *= H.D.taken * S.taken * (banner && PA(Sk.Banner) ? .7f : 1) * (H.form == 2 ? .5f : 1) * (H.ironT > 0 ? .5f : 1) * (H.songT > 0 && H.songSafe ? .75f : 1); if (H.cls == Cls.Druid && from != null && !from.Dead) { Hurt(from, Pd(90), 5, col: 0xb8f08a, by: "Thorny skin"); Near(H.x, H.z, 2.2f, w => { if (w != from) Hurt(w, Pd(45), 3, col: 0xb8f08a, by: "Thorny skin"); }); } if (ward > 0) { float w = Math.Min(ward, d); ward -= w; d -= w; if (d <= .5f) { H.inv = .25f; fx.Num(H.x, 3, H.z, 0, 0x9fd8ff, true); fx.Snd("hit_metal", .3f); return; } } untouched = false; { int w = from != null ? (int)from.ty : by; if (w < 0 && boss != null) w = (int)boss.ty; if (w < 0) w = (int)Ty.Count; info.hurt[w] += Math.Min(d, H.hp); wounds += d; info.last = w; } H.hp -= d; Unhurt(); H.inv = .3f; H.flash = 1; fx.Shake(.35f); fx.Snd("pain", .45f); fx.Burst(H.x, 1.3f, H.z, 9, 0xff5a5a, 0xffb0a0, 5, .4f, .25f, 1.4f); if (H.hp > 0) return;
            if (Cheat()) return;
            H.hp = 0; H.dead = .01f; me.help = 0; Tell("You have fallen", Co ? "A friend can bring you back" : ""); fx.Snd("death", .7f);
        }
        // ---- ways round things ----
        /// <summary>Half the room an enemy needs between two things.</summary>
        static float Wide(EnemyDef T) => T.r * .7f;
        const int WN = 124; const float WC = .75f; static int WCell(float v) => Math.Max(0, Math.Min(WN - 1, (int)((v + WN * WC / 2) / WC))); static float WAt(int i) => (i + .5f) * WC - WN * WC / 2;
        /// <summary>For one player and one size of enemy: how far every place is from him, walking round trees, walls and tables. Made again a few times a second, and only when somebody asks.</summary>
        class Ways { public ushort[] far = new ushort[WN * WN]; public float at = -9, x, z; }
        readonly Dictionary<int, Ways> ways = new Dictionary<int, Ways>(); readonly bool[][] shut = new bool[2][]; int shutN = -1; int[] wq = new int[WN * WN]; static readonly float[] Sizes = { .5f, .95f };
        Ways WaysTo(int who, int big, float x, float z)
        {
            if (shutN != cols.Count) { shutN = cols.Count; ways.Clear(); for (int k = 0; k < 2; k++) { var b = shut[k] = new bool[WN * WN]; for (int i = 0; i < WN; i++) for (int j = 0; j < WN; j++) if (Len(WAt(i), WAt(j)) > Arena + .5f) b[j * WN + i] = true; foreach (var c in cols) { float q = c.r + Sizes[k]; int i0 = WCell(c.x - q), i1 = WCell(c.x + q), j0 = WCell(c.z - q), j1 = WCell(c.z + q); for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) if (Len(WAt(i) - c.x, WAt(j) - c.z) < q) b[j * WN + i] = true; } } }
            int key = who * 2 + big; if (!ways.TryGetValue(key, out var w)) ways[key] = w = new Ways(); if (clock - w.at < .3f || clock - w.at < 1 && Len(w.x - x, w.z - z) < .4f) return w; w.at = clock; w.x = x; w.z = z;
            var f = w.far; Array.Fill(f, ushort.MaxValue); var no = shut[big]; int head = 0, tail = 0, left = 0, start = WCell(z) * WN + WCell(x); f[start] = 0; wq[tail++] = start; left = 1;
            while (left > 0)
            {
                int a = wq[head]; head = (head + 1) % wq.Length; left--; int ai = a % WN, aj = a / WN, fa = f[a]; bool from = no[a]; if (fa > 400) continue; // 60 metres are enough
                for (int k = 0; k < 8; k++)
                {
                    int di = DI[k], dj = DJ[k], i = ai + di, j = aj + dj; if (i < 0 || j < 0 || i >= WN || j >= WN) continue; int b = j * WN + i, v = fa + (k < 4 ? 5 : 7); if (f[b] <= v) continue;
                    // whoever stands close to a thing himself can be reached, but nobody walks through it
                    if (no[b] && !(from && fa < 14)) continue; if (k >= 4 && !from && (no[aj * WN + i] || no[j * WN + ai])) continue; f[b] = (ushort)v; if (left < wq.Length) { wq[tail] = b; tail = (tail + 1) % wq.Length; left++; }
                }
            }
            return w;
        }
        static readonly int[] DI = { 1, -1, 0, 0, 1, 1, -1, -1 }, DJ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        readonly List<Col> by = new List<Col>(); /// <summary>Can he go this far this way without walking into something near?</summary>
        bool Past(Enemy e, float dx, float dz, float far) { float wide = Wide(e.T); foreach (var c in by) { float ax = c.x - e.x, az = c.z - e.z, on = ax * dx + az * dz, now = Len(ax, az), rr = Math.Min(c.r + wide, now) - .12f; if (on <= 0) continue; on = Math.Min(on, far); if (Len(ax - dx * on, az - dz * on) < rr) return false; } return true; }
        /// <summary>Is something between him and his target? Then where to go now: a few steps down the map of ways.</summary>
        bool Detour(Enemy e, float tx, float tz, float d, float dt)
        {
            if ((e.wayT -= dt) > 0) return e.round; e.wayT = .14f + (e.id & 7) * .012f; bool was = e.round; e.round = false; if (d < 1.2f) return false; float dx = (tx - e.x) / d, dz = (tz - e.z) / d, wide = Wide(e.T) + (was ? .4f : .06f) /* who is on his way round goes on until the road is really free */, stop = d - .3f; bool shutIn = false;
            foreach (var c in cols) { float ax = c.x - e.x, az = c.z - e.z, on = ax * dx + az * dz, rr = c.r + wide; if (on < 0 || on > stop + rr) continue; float off = ax * dz - az * dx; if (off > rr || off < -rr) continue; if (Len(c.x - tx, c.z - tz) < rr && on > stop - rr) { if (on > stop) continue; } shutIn = true; break; }
            if (!shutIn) return false; int big = Wide(e.T) > Sizes[0] ? 1 : 0; var w = WaysTo(me.id, big, H.x, H.z); int i = WCell(e.x), j = WCell(e.z), at = j * WN + i;
            if (w.far[at] == ushort.MaxValue)
            { // he leans on something: the shortest way out and on, and no turning round halfway
                by.Clear(); foreach (var c in cols) if (Len(c.x - e.x, c.z - e.z) < c.r + 4.5f) by.Add(c); int best = -1; float bs = 1e9f; for (int b = -4; b <= 4; b++) for (int a = -4; a <= 4; a++) { if (i + a < 0 || j + b < 0 || i + a >= WN || j + b >= WN) continue; int q = (j + b) * WN + i + a; if (w.far[q] == ushort.MaxValue) continue; float qx = WAt(i + a) - e.x, qz = WAt(j + b) - e.z, ql = Math.Max(Len(qx, qz), .01f), sc = w.far[q] + ql * 5 / WC - (was ? 6 * (qx * e.wayX + qz * e.wayZ) / ql : 0); if (sc < bs && Past(e, qx / ql, qz / ql, ql)) { bs = sc; best = q; } }
                if (best < 0) return false; at = best;
            }
            else for (int step = 0; step < 3; step++) { int bi = at % WN, bj = at / WN, best = at; for (int k = 0; k < 8; k++) { int ni = bi + DI[k], nj = bj + DJ[k]; if (ni < 0 || nj < 0 || ni >= WN || nj >= WN) continue; int q = nj * WN + ni; if (w.far[q] < w.far[best]) best = q; } if (best == at) break; at = best; }
            float gx = WAt(at % WN) - e.x, gz = WAt(at / WN) - e.z, m = Len(gx, gz); if (m < .05f) return false; e.wayX = gx / m; e.wayZ = gz / m; return e.round = true;
        }
        void StepEnemies(float dt)
        {
            foreach (var l in grid) l.Clear(); foreach (var e in en) if (!e.Dead) grid[Cell(e.x, e.z)].Add(e);
            for (int n = 0; n < en.Count; n++)
            {
                var e = en[n]; var T = e.T; act = (int)e.ty; e.tm += dt; e.fl = Math.Max(0, e.fl - dt * 6); float rate = 1; bool fr = e.freeze > 0, st = e.stun > 0; if (fr) e.freeze -= dt; if (st) e.stun -= dt; if (e.slow > 0) e.slow -= dt; if (e.vuln > 0) e.vuln -= dt; if (e.smoke > 0) e.smoke -= dt; if (e.marked > 0) e.marked -= dt; e.cd -= dt; if (e.own != null) me = e.own; Dots(e, dt); Spellbound(e, dt); me = NearSeat(e.x, e.z);
                float tx = H.x, tz = H.z, wx = 0, wz = 0; Ally ta = null; if (allies.Count > 0 && !e.Boss) { float bd = Len(H.x - e.x, H.z - e.z); foreach (var a in allies) { if (a.gone > 0 || a.k == Al.Tower || a.k == Al.Robot) continue; float q = Len(a.x - e.x, a.z - e.z) + (a.k == Al.Soul || a.k == Al.Echo ? -6 : a.k == Al.Demon || a.k == Al.Golem ? -1.5f : .5f); if (q < bd && q < 7) { bd = q; ta = a; tx = a.x; tz = a.z; } } }
                float dx = tx - e.x, dz = tz - e.z, d = Math.Max(Len(dx, dz), .01f), aim = Atan(dx, dz), slow = e.slow > 0 ? e.slowK : 1; bool body = Touching > 0 && ta == null && T.range <= 0 && !T.boom && !e.Boss; e.touch -= dt;
                if (Touching > 0 && e.touch <= 0 && !fr && !st && !e.Dead && !e.straw && !e.still && !T.boom && T.dmg > 0 && H.inv <= 0 && H.dash <= 0 && H.dead <= 0 && (e.st == St.Move || e.st == St.Atk || e.st == St.Boss) && Len(H.x - e.x, H.z - e.z) < T.r + .75f)
                {
                    e.touch = .8f; HeroHit(e.dmg * Touching * (load.diff > 0 ? 1.3f : 1) * (load.map == 4 ? 1.4f : 1) * Skin * (T.range > 0 && !T.boss ? 1 / Far : e.Boss ? .6f : 1), e); if (e.Dead) continue; // the Druid's thorns
                    if (body) { e.st = St.Atk; e.hit = true; e.tm = Math.Min(T.dur[(int)Cl.Atk], 1.25f) - .45f; e.Play(Cl.Atk, .1f); }
                }
                if (e.st == St.Rise) { float rd = T.dur[(int)Cl.Rise]; if (e.tm > Math.Min(rd, T.fly ? .6f : 1.5f) - (e.Boss ? 0 : .1f)) { e.st = e.Boss ? St.Boss : St.Move; e.Play(Cl.Walk, .2f); } if (!e.Boss) rate = rd > 1.5f ? rd / 1.5f : 1; }
                else if (e.Dead) { }
                else if (e.straw) { rate = 0; if (e.st == St.Hit) { rate = 1; if (e.tm > .56f) { e.st = St.Move; e.Play(Cl.Walk, .1f); } } }
                else if (fr) rate = 0;
                else if (st && e.dance > 0) { e.Play(Cl.Walk, .1f); if (e.st == St.Atk) e.st = St.Move; } else if (st) { e.Play(Cl.Hit, .08f); rate = e.ct < T.dur[(int)Cl.Hit] * .5f ? 1 : 0; if (e.st == St.Atk) e.st = St.Move; }
                else if (e.st == St.Hit) { if (e.tm > .56f) { e.st = St.Move; e.Play(Cl.Walk); } }
                else if (e.Boss) BossAI(e, dt, d, aim);
                else if (e.still) { e.Play(Cl.Atk, .2f); if (e.ct > T.dur[(int)Cl.Atk]) e.ct = 0; e.rot += Clamp(Turn(e.rot, e.jx), -4 * dt, 4 * dt); }
                else if (e.st == St.Move)
                {
                    e.Play(Cl.Walk); float s = Sin(aim), c = Cos(aim), sx = 0, sz = 0, sp = e.sp * slow; if (!T.fly && e.ty != Ty.Thief && (T.range <= 0 || d > T.range * .85f)) { if (Detour(e, tx, tz, d, dt)) { s = e.wayX; c = e.wayZ; } } else e.round = false; if (e.rush > 0) { e.rush -= dt; sp *= 1.55f; if (R() < dt * 9) fx.Part(e.x + R(-.5f, .5f), R(.4f, 2.6f), e.z + R(-.5f, .5f), 0, 1.6f, 0, .5f, .6f, 0x4aa8ff, 1.5f, -1); }
                    Near(e.x, e.z, 1.7f, q => { if (q == e) return; float ax = e.x - q.x, az = e.z - q.z, m = Math.Max(Len(ax, az), .01f), w = (T.r + q.T.r) * 1.15f - m; if (w > -.4f) { float f = (w + .4f) / m; sx += ax * f; sz += az * f; } });
                    if (e.ty == Ty.Thief) { float hd = Len(H.x - e.x, H.z - e.z), out1 = Len(e.x, e.z), a = Atan(e.x - H.x, e.z - H.z); if (out1 > 34) { float tan = Atan(e.x, e.z) + e.side * 1.75f; a = tan; } sp *= hd < 9 ? 1.12f : hd > 16 ? .25f : .8f; wx = Sin(a) * sp; wz = Cos(a) * sp; if ((e.jt -= dt) <= 0) { e.jt = .8f; gems.Add(new Gem { x = e.x, z = e.z, v = 2 + (int)(t / 200), a = R(Tau) }); } goto moved; }
                    float cr = Clamp(Len(sx, sz) * .9f, 0, 1.1f), go = body && d < T.r + .5f ? 0 : 1; if (T.range > 0) { go = d > T.range * .85f ? 1 : d < T.range * .45f ? -.7f : 0; cr = Math.Max(cr, go == 0 ? .5f : 0); }
                    // spread round the target instead of queueing behind the first row
                    wx = s * sp * go + (c * e.side * .9f * (e.round ? 0 : T.range > 0 ? 2.4f : 1) + sx * 1.7f) * cr; wz = c * sp * go + (-s * e.side * .9f * (e.round ? 0 : T.range > 0 ? 2.4f : 1) + sz * 1.7f) * cr; float v = Len(wx, wz); if (v > sp) { wx *= sp / v; wz *= sp / v; }
                    if (H.dead <= 0 && (T.range > 0 ? d < T.range && e.cd <= 0 : !body && d < T.reach)) { e.st = St.Atk; e.tm = 0; e.hit = false; e.Play(Cl.Atk, .12f); }
                }
                else if (e.st == St.Atk)
                {
                    if (e.tm < T.wind * .8f || T.range > 0) e.rot += Clamp(Turn(e.rot, aim), -6 * dt, 6 * dt);
                    if (!e.hit && e.tm > T.wind) { e.hit = true; if (T.range > 0) { bool orb = e.ty == Ty.Caster || e.ty == Ty.Fog; float a = aim, v = orb ? 5.2f : 11; if (T.lob) { float lt = .95f; warns.Add(new Warn { by = (int)e.ty, x = tx + H.vx * .35f, z = tz + H.vz * .35f, r = 1.9f, l = lt, L = lt, dmg = e.dmg, ball = true, sx = e.x, sz = e.z, col = 0xb8e4ff }); } else for (int sh = 0; sh < T.spread; sh++) foes.Add(new Foe { by = (int)e.ty, x = e.x + Sin(a = aim + (sh - (T.spread - 1) / 2f) * .3f), z = e.z + Cos(a), vx = Sin(a) * v, vz = Cos(a) * v, l = orb ? 4 : 1.4f, dmg = e.dmg, orb = orb || T.spread > 1, home = orb ? .9f : 0, col = T.spread > 1 ? 0xff7a2a : e.ty == Ty.Fog ? 0xa8ecff : orb ? 0xc86aff : 0xffb0a0 }); e.cd = orb || T.lob || T.spread > 1 ? 3.2f : 2.6f; fx.Snd(orb ? "whoosh_light" : "swing", .15f); } else if (T.boom) { Explode2(e); } else if (d < T.reach + .55f) { if (ta != null) { ta.hp -= e.dmg; ta.fl = 1; } else HeroHit(e.dmg, e); } if (T.big) { fx.Smoke(e.x + Sin(e.rot) * 2, e.z + Cos(e.rot) * 2, 5, .8f); fx.Shake(.12f); } }
                    if (e.tm > Math.Min(T.dur[(int)Cl.Atk], 1.25f)) { e.st = St.Move; e.Play(Cl.Walk, .2f); }
                }
                moved: if (e.st == St.Boss) { wx = e.wx * slow; wz = e.wz * slow; }
                float ac = 1 - Exp(-dt * (e.st == St.Move || e.st == St.Boss ? 9 : 14)); e.vx += (wx - e.vx) * ac; e.vz += (wz - e.vz) * ac; float kd = Exp(-dt * 7); e.kx *= kd; e.kz *= kd; if (!e.Dead || e.tm < .5f) { e.x += (e.vx + e.kx) * dt; e.z += (e.vz + e.kz) * dt; }
                if (!e.Dead && !T.fly && !e.Boss) foreach (var c in cols)
                    { // pushed out of things, and what is left of the step goes along the edge, the way he was already going
                        float ax = e.x - c.x, az = e.z - c.z, rr = c.r + Wide(T); if (ax > rr || ax < -rr || az > rr || az < -rr) continue; float m = Math.Max(Len(ax, az), .01f), w = rr - m; if (w <= 0) continue;
                        float nx = ax / m, nz = az / m, into = e.vx * nx + e.vz * nz; e.x += nx * w; e.z += nz * w; if (into < 0) { float along = nx * e.vz - nz * e.vx, s = along >= 0 ? 1 : -1; e.x += -nz * s * -into * dt * .8f; e.z += nx * s * -into * dt * .8f; }
                    }
                float ar = Len(e.x, e.z); if (ar > Arena) { e.x *= Arena / ar; e.z *= Arena / ar; }
                float spd = Len(e.vx, e.vz); if (e.c == Cl.Walk) { if (spd > .35f) { bool face = T.range > 0 && d < T.range; e.rot += Clamp(Turn(e.rot, face ? aim : Atan(e.vx, e.vz)) * Math.Min(1, dt * 9), -9 * dt, 9 * dt); } float fs = T.foot[(int)Cl.Walk]; rate = T.fly || fs <= 0 ? 1 : Clamp(spd / (fs * e.sc), .45f, 2); }
                if (fr) rate = 0; e.rate = rate; e.ct += dt * rate; if (e.mix < 1) { e.mix = Math.Min(1, e.mix + dt / e.fade); e.pt += dt * e.pr; }
                if (e.st == St.Move && e.tag == null && !e.Boss && Len(H.x - e.x, H.z - e.z) > 38) { var (x, z) = RingPos(); e.x = x; e.z = z; e.st = St.Rise; e.tm = 0; e.Play(Cl.Rise, .01f); }
                if (T.fly) e.y = .5f + Sin(clock * 2 + e.side * 3 + e.x) * .18f;
            }
            act = -1; en.RemoveAll(e => e.Dead && e.tm > (e.Boss ? 9 : 2.3f));
        }
        /// <summary>A cultist who reached you: he blows himself up.</summary>
        void Explode2(Enemy e) { Each(() => { if (Len(H.x - e.x, H.z - e.z) < 2.9f) HeroHit(e.dmg, e); }); foreach (var a in allies) if (Len(a.x - e.x, a.z - e.z) < 2.9f) a.hp -= e.dmg; fx.Shake(.2f); e.hp = 0; Kill(e); }
        void Dots(Enemy e, float dt)
        {
            if (e.Dead || (e.burn <= 0 && e.poison <= 0 && e.curse <= 0)) return; if (e.burn > 0) e.burn -= dt; if (e.poison > 0) e.poison -= dt; if (e.curse > 0) e.curse -= dt;
            if (e.burn > 0 && R() < dt * 9) fx.Part(e.x + R(-.4f, .4f), R(.4f, 2) * e.sc, e.z + R(-.4f, .4f), 0, 2.4f, 0, .5f, .6f, R() < .5f ? 0xff7a1c : 0xffc04a, 1.5f, -1); if (e.poison > 0 && R() < dt * 6) fx.Part(e.x + R(-.4f, .4f), R(.6f, 2) * e.sc, e.z, 0, 1, 0, .6f, .4f, 0x6fe03a, 1.1f, -.5f); if (e.curse > 0 && R() < dt * 10) fx.Part(e.x + R(-.5f, .5f), R(.3f, 2.2f) * e.sc, e.z + R(-.5f, .5f), 0, 1.6f, 0, .55f, .5f, R() < .5f ? 0xe0306a : 0x7a2aff, 1.2f, -1);
            if ((e.dotT -= dt) <= 0) { e.dotT = .5f; if (e.poison > 0) Hurt(e, e.poisonD * .5f, quiet: true, by: "Poison"); if (e.curse > 0 && !e.Dead) Hurt(e, e.curseD * .5f, quiet: true, by: "Creeping Curse"); if (e.curse > 0 && !e.Dead && !e.Boss && PB(Sk.Curse) && e.hp < e.max * (BB(Sk.Curse) ? .35f : .2f)) { fx.Burst(e.x, 1.2f, e.z, 9, 0xff2a5a, 0x5a0a2a, 5, .4f, .4f, 1.4f); Hurt(e, e.hp * 3 + 50, quiet: true, by: "Creeping Curse"); } if (e.burn > 0 && !e.Dead) Hurt(e, e.burnD * .5f, quiet: true, by: "Flames"); }
        }
        (float, float) RingPos() { var H = AnySeat().H; for (int i = 0; i < 12; i++) { float a = R(Tau), r = R(15, 20), x = H.x + Sin(a) * r * 1.15f, z = H.z + Cos(a) * r; if (Len(x, z) > Arena - 1) continue; bool ok = true; foreach (var c in cols) if (Len(c.x - x, c.z - z) < c.r + .8f) { ok = false; break; } if (ok) return (x, z); } float b = Atan(-H.x, -H.z); return (H.x + Sin(b) * 15, H.z + Cos(b) * 15); }
        void StepFoes(float dt)
        {
            for (int i = 0; i < foes.Count; i++) // a hit can end the fight and clear the list
            {
                var f = foes[i]; me = NearSeat(f.x, f.z); f.l -= dt; if (f.home > 0) { float v = Len(f.vx, f.vz), a = Atan(f.vx, f.vz), w = Atan(H.x - f.x, H.z - f.z); a += Clamp(Turn(a, w), -f.home * dt, f.home * dt); f.vx = Sin(a) * v; f.vz = Cos(a) * v; } f.x += f.vx * dt; f.z += f.vz * dt; if (f.orb && R() < dt * 20) fx.Part(f.x, 1.1f, f.z, 0, .3f, 0, .4f, .7f, f.col, 1, -1);
                if (Len(H.x - f.x, H.z - f.z) < (f.orb ? .8f : .6f) && H.dash <= 0) { HeroHit(f.dmg, null, f.by); f.l = 0; fx.Burst(f.x, 1.1f, f.z, 6, f.col, 0xffffff, 4, .3f, .3f, 1.2f); } else foreach (var a in allies) if (a.gone <= 0 && Len(a.x - f.x, a.z - f.z) < .8f) { a.hp -= f.dmg; a.fl = 1; f.l = 0; break; }
            }
            foes.RemoveAll(f => f.l <= 0);
        }

        // ---------- hero ----------
        void StepHero(float dt)
        {
            float x = ix, z = iz; if (H.dead > 0 || won > 0) x = z = 0; float m = Len(x, z); if (m > 1) { x /= m; z /= m; m = 1; } float sp = Speed; if (H.cls == Cls.Druid) FormStep(dt); H.ironT -= dt; H.songT -= dt; if (H.combo > 0 && (H.comboT -= dt) <= 0) H.combo = 0; H.inv -= dt; H.block -= dt; H.cry -= dt; H.flash = Math.Max(0, H.flash - dt * 4); if (H.dead <= 0 && won <= 0) Heal(S.regen * dt);
            if (H.charges < MaxDash) { H.dcd -= dt; if (H.dcd <= 0) { H.charges++; H.dcd = H.charges < MaxDash ? DashMax : 0; } }
            if (H.dash > 0)
            {
                H.dash -= dt; float ds = H.cls == Cls.Knight || H.cls == Cls.Monk ? 23 : H.cls == Cls.Barbarian ? 19 : 21; H.vx = H.dx * ds; H.vz = H.dz * ds; int c = H.D.color; for (int i = 0; i < 3; i++) fx.Part(H.x + R(-.4f, .4f), R(.2f, 1.9f), H.z + R(-.4f, .4f), 0, .4f, 0, .35f, R(.5f, 1), i % 2 == 0 ? c : 0xffe6c0, 1.1f, -1);
                if (!H.leap) { src = "Dash"; Near(H.x, H.z, H.cls == Cls.Knight || H.cls == Cls.Monk ? 1.7f : 1.1f, e => { if (!H.dashHit.Add(e)) return; if (H.cls == Cls.Warlock) Curse(e, CurseD); if (H.cls == Cls.Paladin) Heal(.8f); Hurt(e, H.cls == Cls.Knight ? 26 : H.cls == Cls.Monk ? 34 : 16, H.cls == Cls.Knight || H.cls == Cls.Monk ? 14 : 9, col: 0xffe6b0, burn: H.cls == Cls.Paladin ? 8 : 0); }); }
                if (H.dash <= 0) { H.inv = .15f; H.vx = x * sp; H.vz = z * sp; if (H.leap) { H.leap = false; src = "Leap"; fx.Shake(.45f); fx.Snd("boom", .5f); fx.Smoke(H.x, H.z, 9, 2); fx.Scorch(H.x, H.z, 3.2f, 4, 0x0a0506, .5f); fx.Ring(H.x, H.z, .6f, 4.2f, .4f, 0xffb060, 1.5f); Near(H.x, H.z, 3.6f, e => Hurt(e, 30, 10, col: 0xffd0a0)); } }
            }
            else { float k = 1 - Exp(-dt * (m > 0 ? 16 : 20)); H.vx += (x * sp - H.vx) * k; H.vz += (z * sp - H.vz) * k; if (m > .1f) { H.dx = x / m; H.dz = z / m; } }
            H.x += H.vx * dt; H.z += H.vz * dt; Block(ref H.x, ref H.z, .5f); float v = Len(H.vx, H.vz); if (v > .6f) H.rot += Turn(H.rot, Atan(H.vx, H.vz)) * (1 - Exp(-dt * 15));
            if (H.dead > 0) { H.dead += dt; if (H.dead > 2.6f && AllDown && !mirror) over = true; } if (won > 0 && !mirror && me == seats[0]) { won += dt; if (won > 3.8f) over = true; }
            if (v > 4 && R() < dt * 9) fx.Part(H.x, .1f, H.z, R(-.5f, .5f), .6f, R(-.5f, .5f), .5f, .7f, load.map == 1 ? 0xd8e8f8 : load.map == 3 ? 0x6a6488 : load.map == 4 ? 0x7a94a8 : 0x6a5444, 1, 1, 0, .3f, true);
        }
        void Block(ref float x, ref float z, float r) { foreach (var c in cols) { float dx = x - c.x, dz = z - c.z, rr = c.r + r; if (dx > rr || dx < -rr || dz > rr || dz < -rr) continue; float m = Math.Max(Len(dx, dz), .01f); if (m < rr) { x = c.x + dx / m * rr; z = c.z + dz / m * rr; } } float a = Len(x, z); if (a > Arena - .5f) { x *= (Arena - .5f) / a; z *= (Arena - .5f) / a; } }
        public void Dash()
        {
            if (H.dead > 0 || H.charges <= 0 || H.dash > 0 || won > 0 || frozen) return; H.dashN++; Count(Ta.Dashes); if (H.charges >= MaxDash) H.dcd = DashMax; H.charges--; H.dashHit.Clear(); if (On(Fl.DashMight)) dashMight = 3.2f; Trigger(Tr.Dash); H.rot = Atan(H.dx, H.dz); fx.Snd("whoosh_heavy", .5f); fx.Ring(H.x, H.z, .3f, 2, .3f, H.D.color, 1.4f); float sx = H.x, sz = H.z; if (PB(Sk.Smoke)) for (int i = 0; i < 4; i++) AddZone(Zk.Smoke, sx + H.dx * i * 2, sz + H.dz * i * 2, (BB(Sk.Smoke) ? 3.4f : 2.6f) * Ar, BB(Sk.Smoke) ? 5 : 3.6f, Dm(Sk.Smoke, BB(Sk.Smoke) ? 30 : 14), "Smoke Bomb");
            switch (H.cls)
            {
                case Cls.Mage: fx.Burst(sx, 1.2f, sz, 26, 0x9a7cff, 0xffb04a, 6, .5f, .5f, 1.5f); for (int i = 0; i < 4; i++) AddZone(Zk.Fire, sx + H.dx * i * 1.5f, sz + H.dz * i * 1.5f, 1.5f, 2.6f, 5, "Blink fire"); H.dash = .1f; H.x += H.dx * 3.4f; H.z += H.dz * 3.4f; Block(ref H.x, ref H.z, .5f); fx.Burst(H.x, 1.2f, H.z, 26, 0x9a7cff, 0xe0d0ff, 6, .5f, .5f, 1.5f); break;
                case Cls.Barbarian: H.dash = .34f; H.leap = true; break;
                case Cls.Knight: H.dash = .27f; break;
                case Cls.Paladin: H.dash = .24f; Heal(On(Fl.DashHeal) ? 9 : 3); if (On(Fl.DashHeal)) Ward(12); fx.Pool(sx, sz, 3, .5f, 0xffd45a, .7f); break;
                case Cls.Ranger: H.dash = .22f; Trap(sx, sz); break;
                case Cls.Necromancer: { Ally best = null; float bd = 1.5f; foreach (var a in allies) if (a.gone <= 0 && a.tm > 0 && a.k == Al.Skel) { float k = (a.x - sx) * H.dx + (a.z - sz) * H.dz + Len(a.x - sx, a.z - sz) * .4f; if (k > bd) { bd = k; best = a; } } H.dash = .2f; if (best != null) { fx.Burst(sx, 1.2f, sz, 24, 0x5fe0d8, 0xffffff, 5, .5f, .5f, 1.5f); H.x = best.x; H.z = best.z; best.x = sx; best.z = sz; best.target = null; H.dash = .08f; H.inv = .4f; fx.Burst(H.x, 1.2f, H.z, 24, 0x5fe0d8, 0xffffff, 5, .5f, .5f, 1.5f); fx.Ring(H.x, H.z, .4f, 3.6f, .35f, 0x5fe0d8, 1.6f); src = "Grave Swap"; Near(H.x, H.z, 3, e => Hurt(e, 18, 9, col: 0xb0fff4)); } break; }
                case Cls.Druid: H.dash = .24f; Shape(); break;
                case Cls.Monk: H.dash = .26f; fx.Burst(sx, 1, sz, 18, 0xffd080, 0xff8030, 5, .4f, .4f, 1.4f); break;
                case Cls.Engineer: H.dash = .32f; src = "Rocket Boots"; Explode(sx, sz, 2.6f * Ar, Pd(26), burn: 6, kb: 8); for (int i = 0; i < 4; i++) AddZone(Zk.Fire, sx + H.dx * i * 1.5f, sz + H.dz * i * 1.5f, 1.4f, 2.4f, 5, "Rocket Boots"); fx.Snd("fire", .5f); break;
                case Cls.Bard: { H.dash = .24f; if (mirror) break; foreach (var o in allies) if (o.o == me && o.k == Al.Echo) o.life = 0; var y = Summon(Al.Echo, sx, sz); y.life = 3; y.cd = .15f; break; }
                default: H.dash = .22f; break;
            }
        }
        /// <summary>How near an orb must be before it flies to the hero. The Reach upgrade adds up to half of this.</summary>
        public const float Pull = 2.6f; float magT = 150;
        /// <summary>The magnet: every orb on the map flies to the hero. Hearts only come if he can use them.</summary>
        void Magnet() { foreach (var g in gems) if (g.kind != 3 && g.kind != 4 && !g.gone && (g.kind != 1 || H.hp < H.max * .8f)) g.pull = Math.Max(g.pull, 12); fx.Ring(H.x, H.z, 1, 22, .8f, 0xff5a5a, 2); fx.Ring(H.x, H.z, 1, 14, .6f, 0x9fd8ff, 2); fx.Snd("chime", .7f); fx.Say("Magnet", "Every orb flies to you"); }
        void StepGems(float dt)
        {
            magT -= dt; Seat mag = null; foreach (var g in gems)
            {
                if (g.pull <= 0) Ashore(g); me = NearSeat(g.x, g.z); float mr = Pull + S.magnet; g.a += dt * 3; g.vy -= 14 * dt; g.y += g.vy * dt; if (g.y < .45f) { g.y = .45f; g.vy = 0; } float dx = H.x - g.x, dz = H.z - g.z, d = Len(dx, dz); if (g.kind == 3) { if (d < 1.6f) { g.gone = true; Each(OpenChest); } continue; } if (!(d < mr || g.pull > 0 || won > 0)) continue;
                g.by = me.id; g.pull = (g.pull > 0 ? g.pull : 5) + dt * 34; float s = Math.Min(g.pull * dt, d); if (d > 0) { g.x += dx / d * s; g.z += dz / d * s; } if (d >= .8f) continue; g.gone = true;
                if (g.kind == 1) { Heal(g.v); fx.Burst(H.x, 1.5f, H.z, 14, 0x8affa0, 0xd0ffd8, 4, .5f, .3f, 1.5f); fx.Snd("heal", .6f); } else if (g.kind == 4) mag = me; else if (g.kind == 2) { Each(() => Souls(g.v)); fx.Snd("gem", .3f); fx.Burst(H.x, 1.5f, H.z, 5, 0xf0e8ff, 0xb8a0ff, 3, .4f, .3f, 1.5f); } else { Gain(g.v); fx.Snd("gem", .22f); }
            }
            if (mag != null) { me = mag; Magnet(); } MeltGems(); gems.RemoveAll(g => g.gone);
        }
        static int Need(int lv) => (int)Math.Round(4 + lv * 5 + lv * lv * 1.05 + (lv > 20 ? (lv - 20) * (lv - 20) * 2.2 : 0));
        void Gain(int v) { float k = 0; foreach (var s in seats) k += s.S.xp; k *= v * CoXp / seats.Count; Each(() => Gain1(k)); }
        void Gain1(float v) { H.xp += v; while (H.xp >= H.need) { H.xp -= H.need; H.lv++; H.need = Need(H.lv); queue++; Trigger(Tr.Level); } }

        // ---------- choices ----------
        /// <summary>Set by the game once an item has dropped.</summary>
        public bool found;
        public int FuseAt => On(Fl.FuseEarly) ? 1 : H.cls == Cls.Mage ? 2 : 3; public List<Card> Options(bool blessed)
        {
            var o = new List<Card>(); int need = FuseAt, c0 = (int)H.cls, have = 0; for (int i = c0 * 6; i < c0 * 6 + 6; i++) if (H.sk[i] > 0) have++;
            for (int i = c0 * 3; i < c0 * 3 + 3; i++) { var f = FusionDef.All[i]; int k = i; if (H.fu[i] || Lv(f.a) < need || Lv(f.b) < need) continue; o.Add(new Card { w = 9, name = f.name, tag = $"Fusion: {SkillDef.Of(f.a).name} + {SkillDef.Of(f.b).name}", text = f.text, color = f.color, icon = "f_" + ((Fu)i).ToString().ToLower(), go = () => { H.fu[k] = true; info.fusions++; } }); }
            for (int i = c0 * 6; i < c0 * 6 + 6; i++) { var s = SkillDef.All[i]; int l = H.sk[i], k = i; if (l >= 5) continue; int n = Math.Min(5, l == 0 ? 1 : l + (blessed ? 2 : 1)); o.Add(new Card { w = l > 0 ? 2.4f : have < 4 ? 2.6f : 1.2f, name = s.name, tag = l > 0 ? $"Level {l} to {n}" : "New skill", text = s.text[l] + (n > l + 1 ? ". " + s.text[l + 1] : ""), color = s.color, icon = "s_" + ((Sk)i).ToString().ToLower(), go = () => { Learn(k, n); H.cd[k] = Math.Min(H.cd[k], .3f); } }); }
            var T = TalentDef.All[c0]; for (int i = 0; i < 5; i++) { var p = T[i]; int k = i, n = Math.Min(blessed ? 2 : 1, 5 - H.tal[i]); if (n <= 0) continue; o.Add(new Card { w = 1.1f, name = p.name, tag = blessed && n > 1 ? "Counts twice" : $"Talent, rank {H.tal[i] + 1}", text = p.text, color = H.D.color, icon = $"t_{c0}_{k}", go = () => { H.tal[k] += n; Calc(); } }); }
            var r = new List<Card>(); while (r.Count < 3 && o.Count > 0) { float s = 0; foreach (var c in o) s += c.w; s = R(s); int i = 0; while ((s -= o[i].w) > 0 && i < o.Count - 1) i++; r.Add(o[i]); o.RemoveAt(i); }
            if (r.Count == 0) { r.Add(new Card { name = "Rest", tag = "Everything learned", text = "Heal 40 health", color = 0x8affa0, icon = "x_heal", go = () => Heal(40) }); r.Add(new Card { name = "Pocket the souls", tag = "Everything learned", text = "+5 souls", color = 0xc8b0ff, icon = "x_souls", go = () => Souls(5) }); } return r;
        }
        public bool Waiting => (paths.Count > 0 || queue > 0 || bless > 0 || free > 0 || relic > 0) && H.dead <= 0 && won <= 0;
        public List<Card> Next(out bool blessed) { blessed = false; picking = 0; if (paths.Count > 0) { picking = 3; return PathCards(paths.Dequeue()); } if (relic > 0) { relic--; picking = 2; var rc = RelicCards(); if (rc.Count > 0) return rc; } blessed = bless > 0; if (blessed) { bless--; picking = 1; } else if (free > 0) free--; else queue--; return Options(blessed); }
        public void Chosen(Card c) { c?.go(); H.inv = Math.Max(H.inv, .5f); fx.Ring(H.x, H.z, .5f, 7, .5f, 0xffe0a0, 1.6f); Near(H.x, H.z, 5, e => Push(e, 7, H.x, H.z)); }

        /// <summary>A word for the seat whose turn it is. Only his own screen shows it.</summary>
        void Tell(string a, string b) { if (me == mine) fx.Say(a, b); else told?.Invoke(me, a, b); } public Action<Seat, string, string> told;
        public void Step(float dt)
        {
            if (stop > 0) { stop -= dt; dt *= .08f; } clock += dt; if (boss == null && !AllDown && yard == null) t += dt; foreach (var s in seats) { me = s; StepPowers(dt); echo = s.far; float wx = H.x, wz = H.z; StepHero(dt); echo = false; Follow(dt); if (H.dead <= 0 && won <= 0) { Count(Ta.Run, Math.Min(2, Len(H.x - wx, H.z - wz))); if (!frozen) me.calm += dt; if (boss != null) Count(Ta.Boss, dt); } } StepDown(dt); StepEnemies(dt); world = true; me = AnySeat(); if (yard == null) { Minis(); Champions(dt); } StepGrave(dt); world = false; StepAllies(dt); world = true; me = AnySeat(); if (yard != null) StepYard(dt); else { Director(dt); StepEvents(dt); } world = false; foreach (var s in seats) { me = s; Attacks(dt); } StepShots(dt); StepZones(dt); StepFoes(dt); world = true; StepBossStuff(dt); world = false; StepGems(dt);
            if (over) foreach (var s in seats) { me = s; if (info.time != 0) continue; info.time = t; info.kills = kills; info.level = H.lv; info.win = won > 0 || info.opened; info.hp = H.hp; info.players = seats.Count; Most(Ta.Calm, me.calm); Souls(t / 60 * 3 + kills * .004f); info.souls = (int)souls; } me = mine;
        }
    }
}
