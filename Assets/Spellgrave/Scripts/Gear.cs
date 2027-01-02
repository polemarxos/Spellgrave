using System;
using System.Collections.Generic;
using System.Globalization;

namespace Spellgrave
{
    // Gear, sets and relics. Pure data and rules, no Unity types.
    public enum Slot { Weapon, Helmet, Armour, Gloves, Boots, Ring, Amulet }
    public enum Q { Common, Rare, Epic, Legendary }
    /// <summary>What sets a power off.</summary>
    public enum Tr { Cast, Kill, Dash, Hurt, Time, Crit, Event, Level }
    /// <summary>What a power does.</summary>
    public enum Ef { Nova, Chain, Freeze, Heal, Ward, Haste, Might, Venom, Ready, Meteor, Curse, Quake, Blades, Skeleton, Knights, Traps, Feathers, Slow, Souls, Fire }
    /// <summary>Rules changed by set bonuses that need their own code.</summary>
    public enum Fl { None, CurseJump, DrainReach, DreadTwice, Overheal, HexLong, TwoDemons, CheapSpells, DashMight, DemonForm, Contract, FuseEarly, FastBlock, BlockNova, AlwaysMoving, RageAlways, MoreDead, KillHeal, DashHeal, DashReset, CritPoison, NoFear, CurseLong, Count }

    public class Power { public Tr t; public Sk s; public float n, v; public Ef e; public string from; }
    public class Perk
    {
        public string text; public Action<Stats> add; Perk(string t, Action<Stats> a) { text = t; add = a; } static string N(Sk s) => SkillDef.Of(s).name; static string P(float v) => Math.Round(v * 100).ToString(CultureInfo.InvariantCulture) + "%";
        public static Perk Of(string t, Action<Stats> a) => new Perk(t, a); public static Perk Flag(Fl f, string t) => new Perk(t, s => s.fl[(int)f] = true);
        public static Perk Dmg(Sk k, float v) => new Perk($"{N(k)} deals {P(v)} more damage", s => s.skD[(int)k] += v); public static Perk Cd(Sk k, float v) => new Perk($"{N(k)} comes {P(v)} faster", s => s.skC[(int)k] *= 1 - v);
        public static Perk Echo(Sk k, float v) => new Perk($"{N(k)} has a {P(v)} chance to come again at once", s => s.skE[(int)k] += v);
        public static Perk Free(Fu f, float v = .1f) { var F = FusionDef.All[(int)f]; return new Perk($"{F.name} works from the start of every run, and both its skills deal {P(v)} more damage", s => { s.freeFu.Add(f); s.skD[(int)F.a] += v; s.skD[(int)F.b] += v; }); }
        public static Perk Know(Sk k, int l = 1) => new Perk($"Start every run with {N(k)}" + (l > 1 ? $" at level {l}" : ""), s => s.known.Add((k, l)));
        static string When(Tr t, Sk s, float n) => t == Tr.Cast ? (n <= 1 ? $"Every {N(s)}" : $"Every {Ord(n)} {N(s)}") : t == Tr.Kill ? $"Every {n:0} enemies defeated" : t == Tr.Dash ? "Your dash" : t == Tr.Hurt ? "Getting hit" : t == Tr.Time ? $"Every {n:0} seconds, your gear" : t == Tr.Crit ? $"Every {n:0} critical hits" : t == Tr.Event ? "Finishing an event" : "A new level";
        static string Ord(float n) => n == 2 ? "second" : n == 3 ? "third" : n == 4 ? "fourth" : n + "th"; static string Does(Ef e, float v, Sk r, bool many) { string x(string one, string all) => many ? all : one; switch (e) { case Ef.Nova: return x("bursts", "burst") + " around you"; case Ef.Chain: return x("calls", "call") + " lightning"; case Ef.Freeze: return x("freezes", "freeze") + " everyone near you"; case Ef.Heal: return x("heals", "heal") + $" {v:0.#} health"; case Ef.Ward: return x("gives", "give") + $" you a shield of {v:0}"; case Ef.Haste: return x("makes", "make") + $" your attacks 20% faster for {v:0} seconds"; case Ef.Might: return x("makes", "make") + $" you hit 20% harder for {v:0} seconds"; case Ef.Venom: return x("leaves", "leave") + " a poison cloud"; case Ef.Ready: return x("makes", "make") + $" {N(r)} ready at once"; case Ef.Meteor: return x("calls", "call") + (v < 1.5f ? " a meteor" : $" {v:0} meteors"); case Ef.Curse: return x("curses", "curse") + " 3 enemies"; case Ef.Quake: return x("splits", "split") + " the ground around you"; case Ef.Blades: return x("throws", "throw") + " 8 blades outward"; case Ef.Skeleton: return x("raises", "raise") + " a skeleton that fights for you"; case Ef.Knights: return x("calls", "call") + " 3 ghostly knights"; case Ef.Traps: return x("drops", "drop") + " 3 exploding traps"; case Ef.Feathers: return x("sends", "send") + " out 6 golden feathers"; case Ef.Slow: return x("slows", "slow") + " everyone near you by half"; case Ef.Souls: return x("gives", "give") + $" {v:0} souls"; default: return x("leaves", "leave") + " burning ground"; } }
        public static Perk When(Tr t, float n, Ef e, float v = 1, Sk k = Sk.Fire, Sk ready = Sk.Fire) => new Perk($"{When(t, k, n)} {Does(e, v, ready, t == Tr.Kill || t == Tr.Crit)}", s => s.powers.Add(new Power { t = t, n = n, e = e, v = v, s = e == Ef.Ready && t != Tr.Cast ? ready : k }));
    }

    public class AffixDef
    {
        public string text; public float lo, hi, unit; public Action<Stats, float> add; static AffixDef A(string t, float lo, float hi, float u, Action<Stats, float> a) => new AffixDef { text = t, lo = lo, hi = hi, unit = u, add = a };
        public static readonly AffixDef[] All =
        {
            A("+{0}% damage", 1.5f, 4, .1f, (s, v) => s.power += v / 100), A("Attacks come {0}% faster", 1, 2, .1f, (s, v) => s.haste *= 1 - v / 100), A("+{0}% critical chance", .8f, 2, .1f, (s, v) => s.crit += v / 100), A("Critical hits deal {0}% more", 3, 8, 1, (s, v) => s.critD += v / 100), A("+{0} health", 3, 9, 1, (s, v) => s.hp += v), A("{0}% less damage taken", .8f, 2, .1f, (s, v) => s.taken *= 1 - v / 100),
            A("+{0}% area", 1, 3, .1f, (s, v) => s.area += v / 100), A("+{0}% speed", 1, 2.5f, .1f, (s, v) => s.speed += v / 100), A("Regain {0} health a second", .04f, .14f, .01f, (s, v) => s.regen += v), A("Dash returns {0}% faster", 2, 6, 1, (s, v) => s.dash *= 1 - v / 100), A("+{0}% experience", 2, 5, .1f, (s, v) => s.xp += v / 100), A("+{0}% souls", 2, 6, 1, (s, v) => s.souls += v / 100), A("Effects last {0}% longer", 2, 6, 1, (s, v) => s.dur += v / 100), A("Every 100 direct hits heal {0} health", .1f, .3f, .01f, (s, v) => s.leech += v / 100),
        };
        public float Value(float roll) => (float)Math.Round((lo + (hi - lo) * roll) / unit) * unit; public string Show(float roll) => string.Format(text, Value(roll).ToString(unit >= 1 ? "0" : unit >= .1f ? "0.#" : "0.##", CultureInfo.InvariantCulture));
    }

    public class SetDef { public string name; public bool legend; /// <summary>A Legendary set can also make its hero stronger and tougher when all seven are worn: 0 to 3.</summary>
        public int lift; public SetDef Up(int k) { lift = k; return this; } public int color, map = -1; public Perk[] perks; public Perk[] own; /// <summary>Which skills the set boosts, and on which paths: 1, 2 or 3 for both.</summary>
        public (Sk s, byte p)[] boost = new (Sk, byte)[0]; public SetDef B(Sk s, int path) { boost = new[] { (s, (byte)path) }; return this; } public SetDef B(Sk a, Sk b) { boost = new[] { (a, (byte)3), (b, (byte)3) }; return this; }
        public int BoostAt => legend ? 7 : 4; /// <summary>One line for each boosted skill, with its picture.</summary>
        public System.Collections.Generic.IEnumerable<(string icon, string name, string text)> Boosts() { foreach (var (s, p) in boost) { var d = PathDef.All[(int)s]; var b = PathDef.Boost[(int)s]; string n = SkillDef.Of(s).name; if (p < 3) yield return (PathDef.Icon(s, p), d.name[p - 1], $"Path of {n}, +{Sim.BoostD * 100:0}% damage. {b[p - 1]}"); else yield return ("s_" + s.ToString().ToLower(), n, $"Both paths, +{Sim.BoostD * 100:0}% damage. {d.name[0]}: {Low(b[0])}. {d.name[1]}: {Low(b[1])}"); } } static string Low(string s) => s.StartsWith("You ") ? s : char.ToLowerInvariant(s[0]) + s.Substring(1); }

    /// <summary>One item a hero owns. kind: 0 common, 1 rare, 6, 7, 14 and 15 the legendary sets, every other one an epic set.</summary>
    public class Item
    {
        public Cls hero; public Slot slot; public int kind, lv = 1, rolls; public List<(int a, float r)> bonus = new List<(int, float)>();
        public static Q Quality(int kind) => kind == 0 ? Q.Common : kind == 1 ? Q.Rare : kind == 6 || kind == 7 || kind > 13 ? Q.Legendary : Q.Epic; public Q q => Quality(kind); public SetDef Set => kind < 2 ? null : Gear.Sets[(int)hero][kind - 2]; public string Name => Gear.Name(hero, slot, kind); public Perk Power => q != Q.Legendary ? null : Set.own[(int)slot];
        public static int Cost(int lv) => 50 * lv; public static int CostTo(int from, int to) { int n = 0; for (int i = from; i < to; i++) n += Cost(i); return n; }
        float K => (kind == 0 ? .55f : kind == 1 ? .75f : 1) * (.2f + .8f * lv / 50f);
        public void Add(Stats s) { Main(s, K); foreach (var b in bonus) AffixDef.All[b.a].add(s, AffixDef.All[b.a].Value(b.r)); Power?.add(s); }
        void Main(Stats s, float k) { switch (slot) { case Slot.Weapon: s.power += .28f * k; break; case Slot.Helmet: s.crit += .06f * k; s.xp += .1f * k; break; case Slot.Armour: s.hp += 35 * k; s.taken *= 1 - .09f * k; break; case Slot.Gloves: s.haste *= 1 - .1f * k; break; case Slot.Boots: s.speed += .07f * k; s.dash *= 1 - .18f * k; break; case Slot.Ring: s.power += .14f * k; s.critD += .18f * k; break; default: s.area += .1f * k; s.taken *= 1 - .06f * k; s.regen += .4f * k; break; } }
        static string F(float v, string f = "0.#") => v.ToString(f, CultureInfo.InvariantCulture);
        public string MainText(int level = 0) { int l = lv; if (level > 0) lv = level; float k = K; lv = l; switch (slot) { case Slot.Weapon: return $"+{F(28 * k)}% damage"; case Slot.Helmet: return $"+{F(6 * k)}% critical chance, +{F(10 * k)}% experience"; case Slot.Armour: return $"+{F(35 * k, "0")} health, {F(9 * k)}% less damage taken"; case Slot.Gloves: return $"Attacks come {F(10 * k)}% faster"; case Slot.Boots: return $"+{F(7 * k)}% speed, dash returns {F(18 * k)}% faster"; case Slot.Ring: return $"+{F(14 * k)}% damage, critical hits deal {F(18 * k)}% more"; default: return $"+{F(10 * k)}% area, {F(6 * k)}% less damage taken, regain {F(.4f * k, "0.##")} health a second"; } }
        public string Save() { var p = new List<string>(); foreach (var b in bonus) p.Add(b.a + "=" + b.r.ToString("0.###", CultureInfo.InvariantCulture)); return $"{(int)slot}.{kind}:{lv}:{rolls}:{string.Join(",", p)}"; }
        public static Item Load(Cls c, string t) { try { var p = t.Split(':'); int d = p[0].IndexOf('.'), id = d < 0 ? int.Parse(p[0]) : int.Parse(p[0].Substring(0, d)) * Gear.Wide + int.Parse(p[0].Substring(d + 1)); if (d < 0) id = id / 8 * Gear.Wide + id % 8; /* first test builds */ if (id < 0 || id / Gear.Wide > 6 || id % Gear.Wide >= Gear.Kinds) return null; var i = new Item { hero = c, slot = (Slot)(id / Gear.Wide), kind = id % Gear.Wide, lv = Math.Max(1, Math.Min(50, int.Parse(p[1]))), rolls = int.Parse(p[2]) }; foreach (var b in p[3].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) { var q = b.Split('='); int a = int.Parse(q[0]); if (a >= 0 && a < AffixDef.All.Length) i.bonus.Add((a, Math.Max(0, Math.Min(1, float.Parse(q[1], CultureInfo.InvariantCulture))))); } return i; } catch (Exception) { return null; } }
        /// <summary>A new random bonus, never one the item already has.</summary>
        public (int, float) Roll(Random r, int instead = -1) { int a; do a = r.Next(AffixDef.All.Length); while (bonus.Exists(b => b.a == a) && !(instead >= 0 && bonus[instead].a == a)); return (a, (float)r.NextDouble()); }
        public static Item Make(Cls c, Slot s, int kind, Random r) { var i = new Item { hero = c, slot = s, kind = kind }; for (int k = 0; k <= (int)i.q; k++) i.bonus.Add(i.Roll(r)); return i; }
    }

    public static class Gear
    {
        public const int Pity = 15, Wide = 16; /* room for 16 kinds a slot */ public static int Kinds => Sets[0].Length + 2; public static int Total => Kinds * 7; /// <summary>Order on screen: common, rare, epic, legendary.</summary>
        public static int[] Order { get { if (order == null) { var l = new List<int>(); for (int q = 0; q < 4; q++) for (int k = 0; k < Kinds; k++) if ((int)Item.Quality(k) == q) l.Add(k); order = l.ToArray(); } return order; } } static int[] order;
        public static readonly int[] QCol = { 0xc8c0cc, 0x5aa8ff, 0xc070ff, 0xffa830 }; public static readonly string[] SlotName = { "Weapon", "Helmet", "Armour", "Gloves", "Boots", "Ring", "Amulet" };
        static readonly string[][] Noun =
        {
            new[] { "Staff", "Hat", "Robe", "Gloves", "Boots", "Ring", "Amulet" }, new[] { "Sword", "Helm", "Plate", "Gauntlets", "Greaves", "Ring", "Amulet" }, new[] { "Knives", "Hood", "Jerkin", "Gloves", "Boots", "Ring", "Amulet" }, new[] { "Tome", "Hood", "Robe", "Gloves", "Boots", "Ring", "Amulet" },
            new[] { "Axes", "Bear Hood", "Harness", "Bracers", "Boots", "Ring", "Amulet" }, new[] { "Crossbow", "Hood", "Coat", "Gloves", "Boots", "Ring", "Amulet" }, new[] { "Staff", "Hat", "Shroud", "Wraps", "Boots", "Ring", "Amulet" }, new[] { "Hammer", "Helm", "Plate", "Gauntlets", "Greaves", "Ring", "Amulet" },
            new[] { "Staff", "Antlers", "Coat", "Wraps", "Boots", "Ring", "Amulet" }, new[] { "Fists", "Headband", "Robe", "Wraps", "Sandals", "Ring", "Beads" }, new[] { "Wrench", "Goggles", "Apron", "Gloves", "Boots", "Ring", "Amulet" }, new[] { "Lute", "Hat", "Coat", "Gloves", "Boots", "Ring", "Amulet" },
        };
        static readonly string[] Plain = { "Apprentice's", "Militia", "Alley", "Faded", "Rough", "Trail", "Dusty", "Pilgrim's", "Mossy", "Novice's", "Rusty", "Street" }, Fine = { "Starlit", "Tempered", "Silent", "Ashen", "Warband", "Keen", "Gravebound", "Blessed", "Blooming", "Temple", "Polished", "Festive" };
        public static string Name(Cls c, Slot s, int kind) { string n = Noun[(int)c][(int)s]; if (kind == 0) return Plain[(int)c] + " " + n; if (kind == 1) return Fine[(int)c] + " " + n; var S = Sets[(int)c][kind - 2]; return !S.legend ? S.name + " " + n : n + " of " + S.name.Replace("The ", "the "); }

        static SetDef E(string n, int col, int map, params Perk[] p) => new SetDef { name = n, color = col, map = map, perks = p }; static SetDef L(string n, int col, Perk all, params Perk[] own) => new SetDef { name = n, color = col, legend = true, perks = new[] { all }, own = own };
        static Perk W(Tr t, float n, Ef e, float v = 1, Sk k = Sk.Fire, Sk ready = Sk.Fire) => Perk.When(t, n, e, v, k, ready); static Perk D(Sk k, float v) => Perk.Dmg(k, R(v * .6f)); static Perk C(Sk k, float v) => Perk.Cd(k, R(v * .6f)); static float R(float v) => (float)Math.Round(v * 20) / 20; static Perk X(Sk k, float v) => Perk.Echo(k, R(v * .5f)); static Perk K(Sk k, int l = 1) => Perk.Know(k, l); static Perk F(Fl f, string t) => Perk.Flag(f, t); static Perk Y(Fu f) => Perk.Free(f);
        static Perk DashFast(float v) => Perk.Of($"Dash returns {v * 100:0}% faster", s => s.dash *= 1 - v); static Perk O(string t, Action<Stats> a) => Perk.Of(t, a);

        /// <summary>Fourteen sets per hero, the most that fit: ten epic, each boosting one path of a skill, and four legendary, each boosting two skills. New ones only at the end: saved items know their set by its place.</summary>
        public static readonly SetDef[][] Sets =
        {
            new[] // Mage
            {
                E("Sunkeeper", 0xffa030, 0, D(Sk.Orbs, .3f), X(Sk.Fire, .2f), Y(Fu.Sunfire)).B(Sk.Orbs, 1), E("Stormglass", 0x9fd8ff, 1, C(Sk.Frost, .2f), D(Sk.Chain, .35f), Y(Fu.Shatter)).B(Sk.Chain, 1), E("Starfall", 0x7f9cff, 2, D(Sk.Meteor, .3f), X(Sk.Meteor, .25f), Y(Fu.Comet)).B(Sk.Meteor, 2), E("Blinkweaver", 0xb07aff, 3, DashFast(.2f), F(Fl.FuseEarly, "Your spells fuse at level 1"), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")).B(Sk.Fire, 2),
                L("The Falling Sky", 0xff6a4a, W(Tr.Time, 4, Ef.Meteor, 3), X(Sk.Fire, .3f), W(Tr.Crit, 25, Ef.Chain), W(Tr.Hurt, 1, Ef.Meteor), C(Sk.Meteor, .3f), W(Tr.Dash, 1, Ef.Fire), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Rift, .8f)).B(Sk.Meteor, Sk.Fire).Up(3),
                L("The Still Winter", 0x8fe8ff, W(Tr.Time, 9, Ef.Freeze), W(Tr.Cast, 5, Ef.Freeze, 1, Sk.Fire), K(Sk.Frost, 2), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Frost, .3f), W(Tr.Dash, 1, Ef.Slow), W(Tr.Kill, 120, Ef.Ward, 14), W(Tr.Cast, 2, Ef.Ward, 4, Sk.Frost)).B(Sk.Frost, Sk.Chain).Up(1),
                E("Riftwalker", 0xc850ff, 0, D(Sk.Rift, .5f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Rift), W(Tr.Cast, 1, Ef.Meteor, 3, Sk.Rift)).B(Sk.Rift, 1),
                E("Emberheart", 0xff5a20, 4, D(Sk.Fire, .3f), W(Tr.Cast, 6, Ef.Fire, 1, Sk.Fire), W(Tr.Kill, 70, Ef.Meteor, 2)).B(Sk.Fire, 1),
                E("Frostcrown", 0xc8f4ff, 1, D(Sk.Frost, .4f), O("+25 health", s => s.hp += 25), W(Tr.Cast, 1, Ef.Ward, 9, Sk.Frost)).B(Sk.Frost, 1),
                E("Whiteout", 0x5fb0e8, 4, C(Sk.Frost, .3f), O("+8% critical chance", s => s.crit += .08f), W(Tr.Crit, 30, Ef.Freeze)).B(Sk.Frost, 2),
                E("Ringmaker", 0xe07ad8, 2, D(Sk.Orbs, .4f), O("+10% area", s => s.area += .1f), W(Tr.Time, 5, Ef.Nova)).B(Sk.Orbs, 2),
                E("Overcharged", 0xf0e860, 3, C(Sk.Chain, .25f), X(Sk.Chain, .4f), W(Tr.Crit, 20, Ef.Chain)).B(Sk.Chain, 2),
                L("The Torn Sky", 0x9a7aff, W(Tr.Time, 3, Ef.Chain), X(Sk.Chain, .35f), D(Sk.Rift, .7f), W(Tr.Hurt, 1, Ef.Chain), C(Sk.Rift, .3f), W(Tr.Dash, 1, Ef.Chain), W(Tr.Kill, 90, Ef.Haste, 5), O("Critical hits deal 40% more", s => s.critD += .4f)).B(Sk.Chain, Sk.Rift).Up(3),
                L("The Endless Noon", 0xffd050, W(Tr.Time, 4, Ef.Nova), D(Sk.Orbs, .7f), K(Sk.Orbs, 2), O("+40 health", s => s.hp += 40), X(Sk.Fire, .3f), W(Tr.Dash, 1, Ef.Nova), W(Tr.Kill, 80, Ef.Meteor, 3), W(Tr.Cast, 10, Ef.Heal, 4, Sk.Fire)).B(Sk.Orbs, Sk.Fire).Up(3),
            },
            new[] // Knight
            {
                E("Bladewarden", 0xc8d8ff, 0, D(Sk.Blades, .3f), C(Sk.Sword, .15f), Y(Fu.Tempest)).B(Sk.Blades, 2), E("Bulwark", 0xe0b080, 1, D(Sk.Toss, .3f), X(Sk.Toss, .25f), Y(Fu.Rebound)).B(Sk.Toss, 2), E("Last Standard", 0xff6a6a, 2, K(Sk.Banner), D(Sk.Lance, .4f), Y(Fu.Cavalry)).B(Sk.Banner, 1), E("Oathbound", 0x7fb0ff, 3, DashFast(.2f), F(Fl.FastBlock, "You block a hit every 3 seconds instead of 6"), F(Fl.BlockNova, "Every blocked hit bursts around you")).B(Sk.Sword, 1),
                L("The Black Charge", 0x6a8aff, W(Tr.Time, 5, Ef.Knights), X(Sk.Sword, .3f), W(Tr.Crit, 25, Ef.Blades), W(Tr.Hurt, 1, Ef.Knights), C(Sk.Sword, .2f), W(Tr.Dash, 1, Ef.Quake), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Slam, .6f)).B(Sk.Lance, Sk.Sword),
                L("The Unbroken Wall", 0xd8c890, W(Tr.Time, 10, Ef.Ward, 25), W(Tr.Cast, 6, Ef.Ward, 6, Sk.Sword), K(Sk.Toss), O("+40 health", s => s.hp += 40), W(Tr.Cast, 2, Ef.Heal, 3, Sk.Slam), W(Tr.Dash, 1, Ef.Ward, 7), W(Tr.Kill, 100, Ef.Heal, 12), W(Tr.Hurt, 1, Ef.Slow)).B(Sk.Banner, Sk.Toss),
                E("Ironquake", 0xe0884a, 1, D(Sk.Slam, .5f), C(Sk.Slam, .35f), W(Tr.Cast, 1, Ef.Quake, 1, Sk.Slam)).B(Sk.Slam, 1),
                E("Shieldbreaker", 0x8fb4c8, 0, D(Sk.Toss, .4f), C(Sk.Toss, .25f), W(Tr.Cast, 2, Ef.Quake, 1, Sk.Toss)).B(Sk.Toss, 1),
                E("Giantsword", 0xd0a0ff, 4, D(Sk.Blades, .4f), O("+10% area", s => s.area += .1f), W(Tr.Time, 7, Ef.Blades)).B(Sk.Blades, 1),
                E("Windcutter", 0x80f0e0, 2, D(Sk.Sword, .35f), X(Sk.Sword, .3f), W(Tr.Cast, 5, Ef.Blades, 1, Sk.Sword)).B(Sk.Sword, 2),
                E("Ghostmarch", 0xa8c8ff, 4, D(Sk.Lance, .4f), C(Sk.Lance, .3f), W(Tr.Kill, 60, Ef.Knights)).B(Sk.Lance, 2),
                E("Aftermath", 0xb87050, 3, C(Sk.Slam, .3f), D(Sk.Slam, .4f), W(Tr.Cast, 1, Ef.Ward, 10, Sk.Slam)).B(Sk.Slam, 2),
                L("The Fallen King", 0x9fe0d0, W(Tr.Kill, 45, Ef.Knights), D(Sk.Lance, .6f), K(Sk.Lance), O("+40 health", s => s.hp += 40), X(Sk.Slam, .35f), W(Tr.Dash, 1, Ef.Knights), W(Tr.Kill, 100, Ef.Might, 5), W(Tr.Hurt, 1, Ef.Quake)).B(Sk.Lance, Sk.Slam),
                L("The Steel Garden", 0xffc0d0, W(Tr.Time, 4, Ef.Blades), D(Sk.Blades, .7f), K(Sk.Blades, 2), W(Tr.Hurt, 1, Ef.Blades), X(Sk.Sword, .3f), W(Tr.Dash, 1, Ef.Blades), W(Tr.Crit, 40, Ef.Haste, 4), W(Tr.Kill, 120, Ef.Heal, 14)).B(Sk.Blades, Sk.Sword),
            },
            new[] // Rogue
            {
                E("Nightshade", 0x7fe050, 0, D(Sk.Daggers, .25f), D(Sk.Caltrops, .4f), Y(Fu.Venom)).B(Sk.Caltrops, 2), E("Two-Faced", 0xa890e0, 1, D(Sk.Star, .3f), C(Sk.Twin, .25f), Y(Fu.Cuts)).B(Sk.Star, 2), E("Vanisher", 0xc08090, 2, C(Sk.Smoke, .2f), X(Sk.Backstab, .3f), Y(Fu.Vanish)).B(Sk.Smoke, 1), E("Quickstep", 0x50e0a0, 3, DashFast(.2f), F(Fl.CritPoison, "Critical hits poison"), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")).B(Sk.Daggers, 2),
                L("The Thousandth Cut", 0xff5a6a, W(Tr.Crit, 45, Ef.Blades), X(Sk.Daggers, .3f), W(Tr.Crit, 55, Ef.Haste, 4), W(Tr.Hurt, 1, Ef.Blades), X(Sk.Star, .35f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Backstab), O("Critical hits deal 40% more", s => s.critD += .4f), D(Sk.Backstab, .6f)).B(Sk.Daggers, Sk.Backstab),
                L("The Empty Room", 0x8a90a8, F(Fl.DashReset, "When a hit would hurt you, a ready dash is used up instead. At most once every 5 seconds"), W(Tr.Cast, 8, Ef.Venom, 1, Sk.Daggers), K(Sk.Smoke), W(Tr.Hurt, 1, Ef.Venom), W(Tr.Cast, 1, Ef.Haste, 3, Sk.Smoke), W(Tr.Dash, 1, Ef.Slow), W(Tr.Kill, 120, Ef.Ward, 12), W(Tr.Cast, 1, Ef.Heal, 5, Sk.Smoke)).B(Sk.Smoke, Sk.Twin),
                E("Razorwind", 0x70d0e8, 2, D(Sk.Twin, .5f), X(Sk.Caltrops, .5f), W(Tr.Crit, 30, Ef.Blades)).B(Sk.Twin, 2),
                E("Viperfang", 0xb8e040, 0, D(Sk.Daggers, .3f), X(Sk.Daggers, .3f), W(Tr.Cast, 7, Ef.Venom, 1, Sk.Daggers)).B(Sk.Daggers, 1),
                E("Moonlit", 0xd8e0ff, 1, D(Sk.Star, .4f), C(Sk.Star, .25f), W(Tr.Kill, 50, Ef.Blades)).B(Sk.Star, 1),
                E("Red Thread", 0xe03050, 4, D(Sk.Backstab, .4f), O("+8% critical chance", s => s.crit += .08f), O("Critical hits deal 40% more", s => s.critD += .4f)).B(Sk.Backstab, 1),
                E("Dancing Steel", 0xf0a0c0, 4, C(Sk.Backstab, .3f), X(Sk.Backstab, .4f), W(Tr.Crit, 35, Ef.Haste, 4)).B(Sk.Backstab, 2),
                E("Smokewalker", 0x9098a0, 3, DashFast(.2f), D(Sk.Smoke, .4f), W(Tr.Dash, 1, Ef.Venom)).B(Sk.Smoke, 2),
                L("The Silent Steps", 0x60c8b0, W(Tr.Dash, 1, Ef.Blades), X(Sk.Star, .35f), D(Sk.Caltrops, .6f), W(Tr.Hurt, 1, Ef.Slow), C(Sk.Star, .25f), O("+1 dash", s => s.dashes++), W(Tr.Kill, 90, Ef.Haste, 5), W(Tr.Crit, 60, Ef.Might, 4)).B(Sk.Star, Sk.Caltrops).Up(2),
                L("The Second Face", 0xb060e0, W(Tr.Kill, 60, Ef.Might, 5), D(Sk.Twin, .7f), K(Sk.Twin), O("+35 health", s => s.hp += 35), C(Sk.Twin, .3f), W(Tr.Dash, 1, Ef.Slow), W(Tr.Crit, 30, Ef.Blades), W(Tr.Cast, 1, Ef.Ward, 12, Sk.Twin)).B(Sk.Twin, Sk.Daggers),
            },
            new[] // Warlock
            {
                E("Plague Weaver", 0xe0457a, 0, F(Fl.CurseLong, "Curses last 30% longer"), F(Fl.CurseJump, "Curses jump to 1 more enemy"), O("Every cursed enemy that dies explodes, even without Hellfire Plague", s => { s.freeFu.Add(Fu.Hellfire); s.skD[(int)Sk.Curse] += .1f; })).B(Sk.Curse, 1), E("Soul Reaper", 0xff7a9a, 1, F(Fl.DrainReach, "Life Drain reaches 25% further"), F(Fl.DreadTwice, "Dread Mark erupts twice"), F(Fl.Overheal, "Healing at full health becomes a shield")).B(Sk.Drain, 2), E("Gatekeeper", 0xff7a4a, 2, D(Sk.Imps, .25f), F(Fl.HexLong, "Hex Circles last 50% longer"), F(Fl.TwoDemons, "A second big demon fights for you")).B(Sk.Hex, 2), E("Shadow Pact", 0x9a5aff, 3, DashFast(.2f), F(Fl.CheapSpells, "Spells cost half the health"), F(Fl.DashMight, "After Shadow Walk you deal double damage for 3 seconds")).B(Sk.Flame, 1),
                L("The Last Bargain", 0xff4040, F(Fl.DemonForm, "Every minute you turn into a demon for 10 seconds: you hit 50% harder and spells cost no health"), X(Sk.Curse, .3f), W(Tr.Crit, 25, Ef.Curse), W(Tr.Hurt, 1, Ef.Curse), X(Sk.Flame, .3f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Flame), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Dread, .6f)).B(Sk.Curse, Sk.Flame).Up(3),
                L("The Undying Contract", 0x60d090, F(Fl.Contract, "When you would die, your demon dies instead and you heal to half health. Works again after 3 minutes"), W(Tr.Cast, 4, Ef.Heal, 3, Sk.Curse), K(Sk.Drain), W(Tr.Hurt, 1, Ef.Slow), D(Sk.Drain, .5f), W(Tr.Dash, 1, Ef.Heal, 3), W(Tr.Kill, 120, Ef.Ward, 14), O("Demons hit 25% harder", s => s.summon += .25f)).B(Sk.Drain, Sk.Imps).Up(3),
                E("Dreadcaller", 0xd83060, 0, D(Sk.Dread, .5f), D(Sk.Flame, .35f), W(Tr.Kill, 25, Ef.Curse)).B(Sk.Dread, 1),
                E("Dirgebound", 0x9a2040, 4, D(Sk.Curse, .35f), C(Sk.Curse, .25f), W(Tr.Kill, 80, Ef.Might, 5)).B(Sk.Curse, 2),
                E("Chainbound", 0xc0a0b0, 1, D(Sk.Drain, .4f), O("+30 health", s => s.hp += 30), W(Tr.Hurt, 1, Ef.Ward, 12)).B(Sk.Drain, 1),
                E("Skullsong", 0x70a0ff, 2, D(Sk.Flame, .35f), X(Sk.Flame, .4f), W(Tr.Cast, 4, Ef.Nova, 1, Sk.Flame)).B(Sk.Flame, 2),
                E("Circlewalker", 0xe060e0, 4, D(Sk.Hex, .4f), O("+10% area", s => s.area += .1f), W(Tr.Cast, 1, Ef.Slow, 1, Sk.Hex)).B(Sk.Hex, 1),
                E("Broodkeeper", 0xffa030, 3, C(Sk.Imps, .3f), D(Sk.Imps, .4f), W(Tr.Cast, 1, Ef.Might, 6, Sk.Imps)).B(Sk.Imps, 2),
                L("The Closed Circle", 0x7a50d0, W(Tr.Time, 6, Ef.Curse), D(Sk.Hex, .7f), K(Sk.Hex), W(Tr.Hurt, 1, Ef.Freeze), X(Sk.Dread, .35f), W(Tr.Dash, 1, Ef.Curse), W(Tr.Kill, 90, Ef.Haste, 5), O("+40 health", s => s.hp += 40)).B(Sk.Hex, Sk.Dread),
                L("The Hungry Pit", 0xff7030, W(Tr.Kill, 60, Ef.Meteor, 3), D(Sk.Imps, .7f), K(Sk.Imps, 2), O("Demons hit 25% harder", s => s.summon += .25f), C(Sk.Imps, .3f), W(Tr.Dash, 1, Ef.Fire), W(Tr.Crit, 30, Ef.Fire), W(Tr.Cast, 5, Ef.Heal, 3, Sk.Flame)).B(Sk.Imps, Sk.Flame).Up(2),
            },
            new[] // Barbarian
            {
                E("Whirlstorm", 0xffc080, 0, D(Sk.Axes, .25f), C(Sk.Cyclone, .25f), Y(Fu.StormAxes)).B(Sk.Cyclone, 1), E("Mountainheart", 0xc88a50, 1, D(Sk.Split, .3f), X(Sk.Boulder, .3f), Y(Fu.Earth)).B(Sk.Split, 1), E("Pit Fighter", 0xff7a5a, 2, D(Sk.Hooks, .4f), C(Sk.Cry, .25f), Y(Fu.Escape)).B(Sk.Hooks, 2), E("Bloodrage", 0xff3a3a, 3, DashFast(.2f), O("Low health makes you even stronger: up to 90% more damage", s => s.strength += .29f), F(Fl.RageAlways, "Your rage never falls below half, even at full health")).B(Sk.Axes, 2),
                L("The Red Winter", 0xff5a3a, W(Tr.Kill, 80, Ef.Might, 6), X(Sk.Axes, .3f), W(Tr.Crit, 20, Ef.Quake), W(Tr.Hurt, 1, Ef.Quake), X(Sk.Split, .35f), W(Tr.Dash, 1, Ef.Blades), W(Tr.Kill, 90, Ef.Haste, 5), D(Sk.Cyclone, .6f)).B(Sk.Axes, Sk.Split).Up(2),
                L("The Old Bear", 0xb08a60, F(Fl.NoFear, "Once every 3 minutes a deadly hit leaves you at a third of your health instead"), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Axes), K(Sk.Cry), O("+45 health", s => s.hp += 45), W(Tr.Cast, 1, Ef.Ward, 8, Sk.Hooks), W(Tr.Dash, 1, Ef.Heal, 4), W(Tr.Kill, 120, Ef.Ward, 15), O("Every 100 direct hits heal 2 health", s => s.leech += .02f)).B(Sk.Cry, Sk.Hooks),
                E("Warhowl", 0xffa040, 1, K(Sk.Cry), D(Sk.Boulder, .5f), W(Tr.Cast, 1, Ef.Might, 5, Sk.Cry)).B(Sk.Boulder, 1),
                E("Treefeller", 0xd8c0a0, 0, D(Sk.Axes, .4f), O("Critical hits deal 40% more", s => s.critD += .4f), W(Tr.Kill, 60, Ef.Might, 5)).B(Sk.Axes, 1),
                E("Webwalker", 0xd8d060, 4, D(Sk.Split, .35f), C(Sk.Split, .3f), W(Tr.Cast, 2, Ef.Quake, 1, Sk.Split)).B(Sk.Split, 2),
                E("Rockslider", 0x90a0a8, 2, C(Sk.Boulder, .25f), X(Sk.Boulder, .35f), W(Tr.Cast, 2, Ef.Ward, 12, Sk.Boulder)).B(Sk.Boulder, 2),
                E("Windborn", 0x70e0c0, 4, DashFast(.2f), D(Sk.Cyclone, .5f), W(Tr.Cast, 1, Ef.Blades, 1, Sk.Cyclone)).B(Sk.Cyclone, 2),
                E("Anchorhand", 0x4a90c0, 3, D(Sk.Hooks, .5f), C(Sk.Hooks, .3f), W(Tr.Cast, 1, Ef.Quake, 1, Sk.Hooks)).B(Sk.Hooks, 1),
                L("The Avalanche", 0xb0e0f0, W(Tr.Time, 5, Ef.Quake), D(Sk.Boulder, .7f), K(Sk.Boulder), O("+45 health", s => s.hp += 45), X(Sk.Boulder, .35f), W(Tr.Dash, 1, Ef.Quake), W(Tr.Kill, 100, Ef.Might, 6), W(Tr.Hurt, 1, Ef.Slow)).B(Sk.Boulder, Sk.Split).Up(2),
                L("The Long Storm", 0x8080f0, W(Tr.Kill, 70, Ef.Haste, 6), D(Sk.Cyclone, .8f), K(Sk.Cyclone, 2), W(Tr.Hurt, 1, Ef.Blades), C(Sk.Cyclone, .3f), W(Tr.Dash, 1, Ef.Haste, 3), W(Tr.Crit, 25, Ef.Blades), W(Tr.Cast, 1, Ef.Heal, 10, Sk.Cry)).B(Sk.Cyclone, Sk.Cry).Up(1),
            },
            new[] // Ranger
            {
                E("Stormstring", 0xc8f070, 0, D(Sk.Bolts, .25f), D(Sk.Splinter, .35f), Y(Fu.Storm)).B(Sk.Bolts, 2), E("Minelayer", 0xffb050, 1, D(Sk.Traps, .3f), C(Sk.Rain, .25f), Y(Fu.Minefield)).B(Sk.Traps, 2), E("Falconer", 0xf0c870, 2, D(Sk.Hawk, .3f), C(Sk.Ballista, .25f), Y(Fu.Hunt)).B(Sk.Hawk, 1), E("Wayfarer", 0x70d8a0, 3, DashFast(.2f), O("You deal 35% more damage while moving instead of 25%", s => s.strength += .4f), F(Fl.AlwaysMoving, "You always count as moving")).B(Sk.Rain, 2),
                L("The Black Arrow", 0xe0504a, W(Tr.Cast, 6, Ef.Might, 3, Sk.Bolts), X(Sk.Bolts, .3f), W(Tr.Crit, 25, Ef.Meteor), W(Tr.Hurt, 1, Ef.Traps), X(Sk.Splinter, .35f), W(Tr.Dash, 1, Ef.Haste, 3), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Ballista, .7f)).B(Sk.Bolts, Sk.Ballista).Up(2),
                L("The Quiet Forest", 0x60b070, W(Tr.Time, 7, Ef.Traps), W(Tr.Cast, 8, Ef.Slow, 1, Sk.Bolts), K(Sk.Hawk), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Traps, .3f), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Heal, 14), W(Tr.Cast, 1, Ef.Ward, 7, Sk.Ballista)).B(Sk.Traps, Sk.Hawk).Up(2),
                E("Bramblebolt", 0x98c850, 2, D(Sk.Splinter, .5f), X(Sk.Rain, .5f), W(Tr.Cast, 1, Ef.Traps, 1, Sk.Rain)).B(Sk.Splinter, 2),
                E("Gatecrasher", 0xd89060, 0, D(Sk.Bolts, .3f), O("Critical hits deal 40% more", s => s.critD += .4f), W(Tr.Crit, 20, Ef.Quake)).B(Sk.Bolts, 1),
                E("Longfall", 0x80c0f0, 1, D(Sk.Rain, .3f), C(Sk.Rain, .25f), W(Tr.Cast, 2, Ef.Meteor, 2, Sk.Rain)).B(Sk.Rain, 1),
                E("Powdermaker", 0xff5030, 4, D(Sk.Traps, .35f), O("+10% area", s => s.area += .1f), W(Tr.Kill, 70, Ef.Fire)).B(Sk.Traps, 1),
                E("Nestbuilder", 0xc8b080, 4, C(Sk.Ballista, .3f), D(Sk.Ballista, .4f), W(Tr.Cast, 1, Ef.Traps, 1, Sk.Ballista)).B(Sk.Ballista, 2),
                E("Wildwing", 0xa0f0d0, 3, D(Sk.Hawk, .35f), O("+10% speed", s => s.speed += .1f), W(Tr.Kill, 60, Ef.Feathers)).B(Sk.Hawk, 2),
                L("The Last Volley", 0xf0e070, W(Tr.Kill, 55, Ef.Meteor, 3), D(Sk.Rain, .5f), K(Sk.Rain, 2), O("+35 health", s => s.hp += 35), X(Sk.Rain, .35f), W(Tr.Dash, 1, Ef.Traps), W(Tr.Crit, 40, Ef.Might, 4), W(Tr.Hurt, 1, Ef.Freeze)).B(Sk.Rain, Sk.Splinter),
                L("The Iron Nest", 0xa8a8b8, W(Tr.Time, 6, Ef.Traps), D(Sk.Ballista, .7f), K(Sk.Ballista), W(Tr.Hurt, 1, Ef.Ward, 14), C(Sk.Ballista, .3f), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 90, Ef.Haste, 5), W(Tr.Cast, 7, Ef.Heal, 3, Sk.Bolts)).B(Sk.Ballista, Sk.Bolts),
            },
            new[] // Necromancer
            {
                E("Bonecage", 0xf0e8c8, 0, D(Sk.Bones, .25f), D(Sk.Ring, .4f), Y(Fu.Prison)).B(Sk.Ring, 2), E("Mourner", 0x80e8d0, 1, D(Sk.Spirits, .3f), D(Sk.Mist, .35f), Y(Fu.Haunt)).B(Sk.Spirits, 2), E("Gravelord", 0x60d8e0, 2, O("Raised dead hit 25% harder", s => s.summon += .25f), D(Sk.Golem, .4f), Y(Fu.Legion)).B(Sk.Golem, 2), E("Pale Shepherd", 0xa0b8ff, 3, DashFast(.2f), F(Fl.MoreDead, "Twice as many enemies rise for you"), W(Tr.Dash, 1, Ef.Skeleton)).B(Sk.Burst, 2),
                L("The Open Grave", 0xff8a70, W(Tr.Kill, 50, Ef.Skeleton), X(Sk.Bones, .3f), W(Tr.Crit, 20, Ef.Nova), W(Tr.Hurt, 1, Ef.Skeleton), X(Sk.Spirits, .35f), W(Tr.Dash, 1, Ef.Nova), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Burst, .7f)).B(Sk.Bones, Sk.Burst),
                L("The Long Sleep", 0x70b0a0, W(Tr.Time, 8, Ef.Slow), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Bones), K(Sk.Ring), W(Tr.Hurt, 1, Ef.Freeze), K(Sk.Golem), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Ward, 14), O("Raised dead last 50% longer", s => s.dead += .5f)).B(Sk.Ring, Sk.Golem).Up(1),
                E("Bonechill", 0x90d8ff, 0, D(Sk.Mist, .5f), D(Sk.Spirits, .35f), W(Tr.Time, 6, Ef.Freeze)).B(Sk.Mist, 1),
                E("Bonetower", 0xffe0a0, 4, D(Sk.Bones, .35f), C(Sk.Bones, .2f), W(Tr.Cast, 4, Ef.Quake, 1, Sk.Bones)).B(Sk.Bones, 1),
                E("Gardener of Bones", 0x90d060, 1, D(Sk.Bones, .3f), X(Sk.Bones, .35f), W(Tr.Kill, 60, Ef.Nova)).B(Sk.Bones, 2),
                E("Skullwarden", 0xb0b8d0, 2, D(Sk.Ring, .6f), O("+30 health", s => s.hp += 30), W(Tr.Hurt, 1, Ef.Ward, 14)).B(Sk.Ring, 1),
                E("Wailing", 0xc090ff, 4, D(Sk.Spirits, .4f), C(Sk.Spirits, .25f), W(Tr.Cast, 4, Ef.Slow, 1, Sk.Spirits)).B(Sk.Spirits, 1),
                E("Giantraiser", 0x50b0a0, 3, D(Sk.Golem, .5f), O("Raised dead hit 25% harder", s => s.summon += .25f), W(Tr.Time, 9, Ef.Ward, 18)).B(Sk.Golem, 1),
                L("The Crowded Grave", 0xe0a0a0, W(Tr.Kill, 60, Ef.Nova), D(Sk.Burst, .8f), K(Sk.Burst, 2), O("+40 health", s => s.hp += 40), O("Raised dead hit 25% harder", s => s.summon += .25f), W(Tr.Dash, 1, Ef.Skeleton), W(Tr.Kill, 100, Ef.Haste, 5), W(Tr.Hurt, 1, Ef.Nova)).B(Sk.Burst, Sk.Golem),
                L("The Drowned Choir", 0x5090d0, W(Tr.Time, 5, Ef.Feathers), D(Sk.Spirits, .6f), K(Sk.Spirits, 2), W(Tr.Hurt, 1, Ef.Slow), D(Sk.Mist, .6f), W(Tr.Dash, 1, Ef.Slow), W(Tr.Crit, 30, Ef.Freeze), W(Tr.Cast, 5, Ef.Heal, 3, Sk.Spirits)).B(Sk.Spirits, Sk.Mist).Up(1),
            },
            new[] // Paladin
            {
                E("Dawnbringer", 0xffe890, 0, D(Sk.Hallow, .3f), D(Sk.SkyHammer, .3f), Y(Fu.Dawnfall)).B(Sk.Hallow, 1), E("Sunforged", 0xffc040, 1, D(Sk.Hammers, .25f), C(Sk.SunLance, .2f), Y(Fu.SunHammer)).B(Sk.Hammers, 2), E("Seraphic", 0xfff4e0, 2, D(Sk.Feathers, .3f), K(Sk.SunShield), Y(Fu.Archangel)).B(Sk.Feathers, 2), E("Merciful", 0x80d8ff, 3, DashFast(.2f), F(Fl.KillHeal, "You heal with every 6 enemies defeated instead of 12"), F(Fl.DashHeal, "Radiant Step heals three times as much and gives a shield")).B(Sk.Hallow, 2),
                L("The Judgement", 0xffa040, W(Tr.Time, 5, Ef.Nova), X(Sk.Hammers, .3f), W(Tr.Crit, 25, Ef.Feathers), W(Tr.Hurt, 1, Ef.Nova), X(Sk.SkyHammer, .3f), W(Tr.Dash, 1, Ef.Feathers), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.SunLance, .6f)).B(Sk.Hammers, Sk.SkyHammer).Up(2),
                L("The Eternal Light", 0xfff0a0, W(Tr.Time, 12, Ef.Heal, 15), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Hammers), K(Sk.Hallow), O("+40 health", s => s.hp += 40), W(Tr.Cast, 1, Ef.Ward, 3, Sk.Feathers), W(Tr.Dash, 1, Ef.Ward, 7), W(Tr.Kill, 120, Ef.Ward, 15), W(Tr.Level, 1, Ef.Heal, 20)).B(Sk.Hallow, Sk.SunShield).Up(3),
                E("Sunspear", 0xffd880, 1, D(Sk.SunLance, .5f), C(Sk.SkyHammer, .35f), W(Tr.Cast, 2, Ef.Feathers, 1, Sk.SunLance)).B(Sk.SunLance, 1),
                E("Heavenfall", 0xc8a0ff, 0, D(Sk.SkyHammer, .4f), C(Sk.SkyHammer, .25f), W(Tr.Cast, 2, Ef.Quake, 1, Sk.SkyHammer)).B(Sk.SkyHammer, 1),
                E("Hammerstorm", 0xff9060, 4, D(Sk.SkyHammer, .35f), X(Sk.SkyHammer, .35f), W(Tr.Kill, 70, Ef.Meteor, 2)).B(Sk.SkyHammer, 2),
                E("Giantforge", 0xb0b8c8, 2, D(Sk.Hammers, .35f), O("+10% area", s => s.area += .1f), W(Tr.Cast, 6, Ef.Might, 4, Sk.Hammers)).B(Sk.Hammers, 1),
                E("Lightwall", 0x90f0c0, 4, K(Sk.SunShield), D(Sk.SunShield, .8f), W(Tr.Hurt, 1, Ef.Ward, 14)).B(Sk.SunShield, 1),
                E("Whitewing", 0xd0e8ff, 3, D(Sk.Feathers, .35f), C(Sk.Feathers, .25f), W(Tr.Cast, 3, Ef.Ward, 8, Sk.Feathers)).B(Sk.Feathers, 1),
                L("The First Dawn", 0xffb0a0, W(Tr.Kill, 50, Ef.Nova), D(Sk.SunLance, .6f), K(Sk.SunLance, 2), O("+40 health", s => s.hp += 40), X(Sk.SunLance, .35f), W(Tr.Dash, 1, Ef.Nova), W(Tr.Crit, 30, Ef.Might, 4), W(Tr.Hurt, 1, Ef.Feathers)).B(Sk.SunLance, Sk.Hallow).Up(3),
                L("The Open Wings", 0xa0c0ff, W(Tr.Time, 4, Ef.Feathers), D(Sk.Feathers, .7f), K(Sk.Feathers, 2), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Feathers, .25f), W(Tr.Dash, 1, Ef.Haste, 3), W(Tr.Kill, 80, Ef.Feathers), W(Tr.Level, 1, Ef.Ward, 30)).B(Sk.Feathers, Sk.Hammers),
            },
            new[] // Druid
            {
                E("Mossmother", 0x8ac850, 0, D(Sk.Roots, .4f), C(Sk.Flower, .25f), Y(Fu.Garden)).B(Sk.Flower, 2), E("Hivekeeper", 0xffd040, 1, D(Sk.Bees, .3f), X(Sk.Tree, .3f), Y(Fu.Nest)).B(Sk.Bees, 2), E("Greenlash", 0x50d870, 2, D(Sk.Whip, .3f), C(Sk.Shower, .25f), Y(Fu.Thorns)).B(Sk.Whip, 2), E("Skinchanger", 0xc89060, 3, DashFast(.2f), O("Your animals hit 40% harder", s => s.summon += .4f), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")).B(Sk.Shower, 2),
                L("The Oldest Tree", 0xd8a050, W(Tr.Time, 5, Ef.Quake), X(Sk.Tree, .35f), W(Tr.Crit, 25, Ef.Quake), W(Tr.Hurt, 1, Ef.Slow), C(Sk.Tree, .25f), W(Tr.Dash, 1, Ef.Quake), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Roots, .7f)).B(Sk.Tree, Sk.Roots),
                L("The First Spring", 0xffa0c8, W(Tr.Time, 10, Ef.Heal, 15), W(Tr.Cast, 6, Ef.Heal, 2, Sk.Whip), K(Sk.Shower), O("+40 health", s => s.hp += 40), W(Tr.Cast, 1, Ef.Ward, 9, Sk.Shower), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Heal, 14), W(Tr.Hurt, 1, Ef.Ward, 12)).B(Sk.Shower, Sk.Flower),
                E("Thornwood", 0x709040, 0, D(Sk.Whip, .35f), X(Sk.Whip, .3f), W(Tr.Hurt, 1, Ef.Blades)).B(Sk.Whip, 1),
                E("Deeproot", 0xa06a40, 1, D(Sk.Roots, .45f), O("+10% area", s => s.area += .1f), W(Tr.Cast, 1, Ef.Quake, 1, Sk.Roots)).B(Sk.Roots, 1),
                E("Rosemaw", 0xe04880, 2, D(Sk.Flower, .45f), O("+25 health", s => s.hp += 25), W(Tr.Kill, 60, Ef.Venom)).B(Sk.Flower, 1),
                E("Honeystorm", 0xffa820, 4, D(Sk.Bees, .35f), C(Sk.Bees, .25f), W(Tr.Cast, 6, Ef.Haste, 3, Sk.Bees)).B(Sk.Bees, 1),
                E("Logfall", 0xc0a080, 4, D(Sk.Tree, .35f), C(Sk.Tree, .25f), W(Tr.Cast, 2, Ef.Ward, 12, Sk.Tree)).B(Sk.Tree, 1),
                E("Thundercap", 0x80a0ff, 3, K(Sk.Shower), D(Sk.Shower, .8f), W(Tr.Crit, 25, Ef.Chain)).B(Sk.Shower, 1),
                L("The Hungry Meadow", 0xb060d0, W(Tr.Kill, 50, Ef.Venom), D(Sk.Flower, .7f), K(Sk.Flower, 2), W(Tr.Hurt, 1, Ef.Venom), D(Sk.Bees, .6f), W(Tr.Dash, 1, Ef.Slow), W(Tr.Kill, 90, Ef.Haste, 5), O("+35 health", s => s.hp += 35)).B(Sk.Flower, Sk.Bees),
                L("The Two Beasts", 0xff7040, O("Your animals hit 60% harder", s => s.summon += .6f), X(Sk.Whip, .3f), W(Tr.Kill, 90, Ef.Might, 6), O("+45 health", s => s.hp += 45), O("Your animals stay 30% longer", s => s.form += .3f), O("+1 dash", s => s.dashes++), W(Tr.Crit, 40, Ef.Haste, 4), W(Tr.Dash, 1, Ef.Nova)).B(Sk.Whip, Sk.Tree),
            },
            new[] // Monk
            {
                E("Hundredfold", 0xffc850, 0, D(Sk.Fists, .25f), D(Sk.FarFist, .3f), Y(Fu.FistStorm)).B(Sk.FarFist, 2), E("Bellringer", 0xe0a030, 1, D(Sk.Bell, .35f), C(Sk.Kick, .2f), Y(Fu.Struck)).B(Sk.Bell, 2), E("Stillwater", 0x80e0d0, 2, C(Sk.Breath, .25f), D(Sk.Steps, .35f), Y(Fu.OneBreath)).B(Sk.Steps, 2), E("Highstep", 0xff8a50, 3, DashFast(.2f), O("+10% speed", s => s.speed += .1f), W(Tr.Dash, 1, Ef.Quake)).B(Sk.Kick, 2),
                L("The Last Lesson", 0xff5040, W(Tr.Crit, 30, Ef.Quake), X(Sk.Fists, .3f), W(Tr.Crit, 50, Ef.Might, 4), W(Tr.Hurt, 1, Ef.Nova), X(Sk.Steps, .35f), W(Tr.Dash, 1, Ef.Might, 3), O("Critical hits deal 40% more", s => s.critD += .4f), D(Sk.Steps, .6f)).B(Sk.Fists, Sk.Steps).Up(2),
                L("The Quiet Bell", 0xd8c070, W(Tr.Time, 9, Ef.Ward, 24), W(Tr.Cast, 14, Ef.Heal, 3, Sk.Fists), K(Sk.Bell), O("+45 health", s => s.hp += 45), W(Tr.Cast, 1, Ef.Heal, 6, Sk.Bell), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Ward, 15), W(Tr.Hurt, 1, Ef.Slow)).B(Sk.Bell, Sk.Breath),
                E("Thunderhand", 0x90a0ff, 0, D(Sk.Fists, .3f), X(Sk.Fists, .25f), W(Tr.Cast, 16, Ef.Chain, 1, Sk.Fists)).B(Sk.Fists, 1),
                E("Many Hands", 0xffb0a0, 1, D(Sk.Fists, .3f), O("+10% area", s => s.area += .1f), W(Tr.Kill, 60, Ef.Haste, 4)).B(Sk.Fists, 2),
                E("Typhoon", 0x60c0e0, 2, D(Sk.Kick, .4f), C(Sk.Kick, .25f), W(Tr.Cast, 3, Ef.Blades, 1, Sk.Kick)).B(Sk.Kick, 1),
                E("Mountainfist", 0xc0a090, 4, D(Sk.FarFist, .35f), O("Critical hits deal 40% more", s => s.critD += .4f), W(Tr.Cast, 4, Ef.Quake, 1, Sk.FarFist)).B(Sk.FarFist, 1),
                E("Deadly Calm", 0xe04060, 4, D(Sk.Steps, .4f), O("+8% critical chance", s => s.crit += .08f), W(Tr.Crit, 45, Ef.Might, 4)).B(Sk.Steps, 1),
                E("Ironskin", 0xa0b0c0, 3, C(Sk.Breath, .25f), O("+30 health", s => s.hp += 30), W(Tr.Hurt, 1, Ef.Ward, 14)).B(Sk.Breath, 1),
                L("The Rising Wind", 0x90f0b0, W(Tr.Kill, 60, Ef.Haste, 6), D(Sk.Kick, .7f), K(Sk.Kick, 2), W(Tr.Hurt, 1, Ef.Blades), C(Sk.Kick, .25f), O("+1 dash", s => s.dashes++), W(Tr.Kill, 100, Ef.Heal, 12), W(Tr.Dash, 1, Ef.Blades)).B(Sk.Kick, Sk.FarFist),
                L("The Inner Sun", 0xffa830, W(Tr.Time, 4, Ef.Nova), D(Sk.Breath, .8f), K(Sk.Breath, 2), O("+40 health", s => s.hp += 40), X(Sk.FarFist, .35f), W(Tr.Dash, 1, Ef.Fire), W(Tr.Crit, 40, Ef.Fire), W(Tr.Cast, 1, Ef.Might, 5, Sk.Breath)).B(Sk.Breath, Sk.Fists).Up(1),
            },
            new[] // Engineer
            {
                E("Stormwright", 0x70d8ff, 0, D(Sk.Tower, .3f), D(Sk.Coil, .35f), Y(Fu.Fortress)).B(Sk.Coil, 2), E("Rivethead", 0xffa050, 1, D(Sk.Rivets, .25f), D(Sk.Mines, .35f), Y(Fu.RivetRain)).B(Sk.Rivets, 2), E("Steamworks", 0xe0e8f0, 2, D(Sk.Saw, .3f), C(Sk.Steam, .25f), Y(Fu.SteamSaw)).B(Sk.Saw, 2), E("Skyrunner", 0xff6a40, 3, DashFast(.2f), W(Tr.Dash, 1, Ef.Traps), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")).B(Sk.Mines, 2),
                L("The Clockwork Heart", 0xe0b050, O("Your robot and towers hit 45% harder", s => s.summon += .45f), X(Sk.Rivets, .3f), W(Tr.Crit, 25, Ef.Traps), W(Tr.Hurt, 1, Ef.Ward, 14), X(Sk.Tower, .35f), W(Tr.Dash, 1, Ef.Haste, 3), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Tower, .6f)).B(Sk.Tower, Sk.Rivets),
                L("The Caged Storm", 0x7080ff, W(Tr.Time, 4, Ef.Chain), W(Tr.Cast, 9, Ef.Chain, 1, Sk.Rivets), K(Sk.Coil), W(Tr.Hurt, 1, Ef.Chain), C(Sk.Coil, .3f), W(Tr.Dash, 1, Ef.Chain), W(Tr.Kill, 100, Ef.Haste, 5), W(Tr.Cast, 1, Ef.Ward, 12, Sk.Coil)).B(Sk.Coil, Sk.Steam),
                E("Hotmetal", 0xff5030, 0, D(Sk.Rivets, .3f), X(Sk.Rivets, .25f), W(Tr.Cast, 12, Ef.Fire, 1, Sk.Rivets)).B(Sk.Rivets, 1),
                E("Longbarrel", 0x909cb0, 1, D(Sk.Tower, .4f), O("Critical hits deal 40% more", s => s.critD += .4f), W(Tr.Cast, 1, Ef.Might, 6, Sk.Tower)).B(Sk.Tower, 1),
                E("Smallworks", 0xd0c060, 2, C(Sk.Tower, .25f), O("Your robot and towers hit 25% harder", s => s.summon += .25f), W(Tr.Kill, 60, Ef.Traps)).B(Sk.Tower, 2),
                E("Groundbreaker", 0xc04a30, 4, D(Sk.Mines, .4f), O("+10% area", s => s.area += .1f), W(Tr.Cast, 2, Ef.Quake, 1, Sk.Mines)).B(Sk.Mines, 1),
                E("Millwright", 0xb0d0e0, 4, D(Sk.Saw, .4f), C(Sk.Saw, .2f), W(Tr.Crit, 30, Ef.Blades)).B(Sk.Saw, 1),
                E("Kettleback", 0x80c0b0, 3, D(Sk.Steam, .5f), O("+30 health", s => s.hp += 30), W(Tr.Hurt, 1, Ef.Slow)).B(Sk.Steam, 2),
                L("The Loud Garden", 0xff8060, W(Tr.Time, 6, Ef.Traps), D(Sk.Mines, .7f), K(Sk.Mines, 2), O("+40 health", s => s.hp += 40), C(Sk.Mines, .25f), W(Tr.Dash, 1, Ef.Meteor, 2), W(Tr.Kill, 70, Ef.Meteor, 3), W(Tr.Hurt, 1, Ef.Traps)).B(Sk.Mines, Sk.Tower).Up(1),
                L("The Iron Harvest", 0xc0c8d8, W(Tr.Kill, 50, Ef.Blades), D(Sk.Saw, .7f), K(Sk.Saw, 2), W(Tr.Hurt, 1, Ef.Blades), X(Sk.Saw, .3f), W(Tr.Dash, 1, Ef.Blades), W(Tr.Crit, 40, Ef.Haste, 4), D(Sk.Steam, .7f)).B(Sk.Saw, Sk.Rivets),
            },
            new[] // Bard
            {
                E("Merrymaker", 0xff90d0, 0, D(Sk.Notes, .25f), C(Sk.Dance, .25f), Y(Fu.Ball)).B(Sk.Dance, 2), E("Thunderclap", 0xff8a40, 1, D(Sk.Chord, .3f), D(Sk.Drums, .3f), Y(Fu.Band)).B(Sk.Drums, 2), E("Moonsinger", 0x90b8ff, 2, C(Sk.Lullaby, .25f), C(Sk.Song, .25f), Y(Fu.Dreams)).B(Sk.Lullaby, 2), E("Wandering Star", 0xf0e070, 3, DashFast(.2f), O("+10% speed", s => s.speed += .1f), W(Tr.Dash, 1, Ef.Haste, 4)).B(Sk.Notes, 2),
                L("The Last Dance", 0xe050a0, W(Tr.Kill, 60, Ef.Slow), X(Sk.Notes, .3f), W(Tr.Crit, 25, Ef.Nova), W(Tr.Hurt, 1, Ef.Slow), C(Sk.Dance, .3f), W(Tr.Dash, 1, Ef.Nova), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Dance, .7f)).B(Sk.Dance, Sk.Notes).Up(2),
                L("The Silent Hall", 0x7090c0, W(Tr.Time, 9, Ef.Freeze), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Notes), K(Sk.Lullaby), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Lullaby, .3f), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Ward, 14), W(Tr.Cast, 1, Ef.Ward, 12, Sk.Song)).B(Sk.Lullaby, Sk.Song),
                E("Golden Voice", 0xffc840, 0, D(Sk.Notes, .35f), O("+8% critical chance", s => s.crit += .08f), W(Tr.Cast, 6, Ef.Feathers, 1, Sk.Notes)).B(Sk.Notes, 1),
                E("Wallshaker", 0xd05060, 1, D(Sk.Chord, .4f), O("+10% area", s => s.area += .1f), W(Tr.Cast, 3, Ef.Quake, 1, Sk.Chord)).B(Sk.Chord, 1),
                E("Ringdancer", 0xb080ff, 2, D(Sk.Chord, .3f), C(Sk.Chord, .25f), W(Tr.Kill, 70, Ef.Nova)).B(Sk.Chord, 2),
                E("Heartbeat", 0xc07040, 4, D(Sk.Drums, .4f), O("Critical hits deal 40% more", s => s.critD += .4f), W(Tr.Cast, 2, Ef.Might, 4, Sk.Drums)).B(Sk.Drums, 1),
                E("Masquerade", 0xa04ac0, 4, D(Sk.Dance, .45f), X(Sk.Dance, .35f), W(Tr.Cast, 1, Ef.Slow, 1, Sk.Dance)).B(Sk.Dance, 1),
                E("Homecoming", 0x80e0a0, 3, C(Sk.Song, .3f), O("+30 health", s => s.hp += 30), W(Tr.Cast, 1, Ef.Heal, 10, Sk.Song)).B(Sk.Song, 1),
                L("The Great Storm Song", 0xff6a30, W(Tr.Time, 5, Ef.Quake), D(Sk.Drums, .7f), K(Sk.Drums, 2), W(Tr.Hurt, 1, Ef.Nova), X(Sk.Chord, .35f), W(Tr.Dash, 1, Ef.Quake), W(Tr.Crit, 30, Ef.Chain), D(Sk.Chord, .6f)).B(Sk.Drums, Sk.Chord).Up(1),
                L("The Long Way Home", 0xf0d090, W(Tr.Time, 8, Ef.Haste, 4), X(Sk.Notes, .3f), K(Sk.Song, 2), O("+40 health", s => s.hp += 40), W(Tr.Cast, 7, Ef.Haste, 3, Sk.Notes), O("+1 dash", s => s.dashes++), W(Tr.Kill, 100, Ef.Heal, 14), W(Tr.Level, 1, Ef.Ward, 30)).B(Sk.Song, Sk.Notes),
            },
        };
        /// <summary>Everything the worn items give, set bonuses included.</summary>
        public static void Add(Stats s, Item[] worn) { var n = new int[Wide]; Cls c = 0; Item leg = null; foreach (var i in worn) if (i != null) { i.Add(s); n[i.kind]++; c = i.hero; if (i.q == Q.Legendary) leg = i; } for (int k = 2; k < Kinds; k++) { var S = Sets[(int)c][k - 2]; if (!S.legend && n[k] >= 7) { s.power += FullP; s.taken *= 1 - FullT; } if (S.lift > 0 && n[k] >= 7) { s.power += LiftP[S.lift]; s.taken *= 1 - LiftT[S.lift]; } if (!S.legend && n[k] >= 6 && leg != null) { leg.Power.add(s); s.power += BondP; s.taken *= 1 - BondT; } if (n[k] >= S.BoostAt) foreach (var (bs, bp) in S.boost) s.boost[(int)bs] |= bp; if (n[k] > 0) for (int p = 0; p < S.perks.Length; p++) if (n[k] >= Needs(S, p)) S.perks[p].add(s); } }
        /// <summary>Six pieces of an Epic set and one Legendary: worth as much as a full Legendary set.</summary>
        public static readonly float[] LiftP = { 0, .15f, .3f, .45f }, LiftT = { 0, .15f, .25f, .35f }; public static string Lift(SetDef s) => s.lift == 0 ? null : $"+{LiftP[s.lift] * 100:0}% damage and {LiftT[s.lift] * 100:0}% less damage taken"; public const float FullP = .35f, FullT = .2f; public static readonly string Full = $"+{FullP * 100:0}% damage and {FullT * 100:0}% less damage taken"; public const float BondP = .25f, BondT = .12f; public static readonly string Bond = $"The Legendary's own power counts twice, +{BondP * 100:0}% damage and {BondT * 100:0}% less damage taken";
        public static int Needs(SetDef s, int perk) => s.legend ? 7 : 2 + perk * 2;
        /// <summary>Which quality drops. src: 0 boss, 1 mini-boss, 2 chest.</summary>
        public static Q Quality(Random r, int src, int diff) { var (leg, ep, ra) = Chance(src, diff); float v = (float)r.NextDouble() * 100; return v < leg ? Q.Legendary : v < leg + ep ? Q.Epic : v < leg + ep + ra ? Q.Rare : Q.Common; }
        /// <summary>Legendary items drop from this difficulty on (Oblivion). Wins below it do not count for the certain one either.</summary>
        public const int Golden = 4; static readonly float[,] Odds = { { 0, 5, 38 }, { 0, 20, 41 }, { 0, 28, 43 }, { 0, 35, 43 }, { 8, 42, 34 }, { 13, 51, 26 }, { 18, 60, 18 } };
        /// <summary>The chances in percent for Legendary, Epic and Rare. The five difficulties, then Abyss 5 and Abyss 10, and a straight line between them. Mini-bosses and chests give about half as much.</summary>
        public static (float leg, float ep, float ra) Chance(int src, int diff) { float d = Math.Max(0, Math.Min(diff, 14)), at = d <= 4 ? d : 4 + (d - 4) / 5; int i = Math.Min(5, (int)at); float k = at - i; float O(int c) => Odds[i, c] + (Odds[i + 1, c] - Odds[i, c]) * k; if (src == 0) return (O(0), O(1), O(2)); float leg = O(0) * .45f, ep = O(1) * .6f; return (leg, ep, 100 - leg - ep - Math.Min(62, (100 - O(0) - O(1) - O(2)) * 1.5f)); }
        /// <summary>Picks slot and kind: items not owned yet come more often, and so do the sets of this map.</summary>
        /// <summary>The first set of a hero that is found more often on this map.</summary>
        public static SetDef Local(int c, int map) { foreach (var s in Sets[c]) if (!s.legend && s.map == map) return s; return Sets[c][0]; }
        public static (Slot, int) Pick(Random r, Cls c, Q q, int map, Func<int, bool> owned) { float sum = 0; var w = new float[7 * Wide]; for (int s = 0; s < 7; s++) for (int k = 0; k < Kinds; k++) { if (Item.Quality(k) != q) continue; float v = owned(s * Wide + k) ? 1 : 2.6f; if (q == Q.Epic && Sets[(int)c][k - 2].map == map) v *= 2.6f; w[s * Wide + k] = v; sum += v; } float t = (float)r.NextDouble() * sum; for (int i = 0; i < w.Length; i++) { if (w[i] <= 0) continue; t -= w[i]; if (t <= 0) return ((Slot)(i / Wide), i % Wide); } return (Slot.Weapon, q == Q.Epic ? 2 : q == Q.Legendary ? 6 : (int)q); }
    }

    /// <summary>Relics: strong powers for one run, from the chests of mini-bosses.</summary>
    public class RelicDef
    {
        public string name, icon; public int color; public Perk perk; static RelicDef R(string n, string i, int c, Perk p) => new RelicDef { name = n, icon = i, color = c, perk = p }; static Perk W(Tr t, float n, Ef e, float v = 1) => Perk.When(t, n, e, v); static Perk O(string t, Action<Stats> a) => Perk.Of(t, a);
        public static readonly RelicDef[] All =
        {
            R("Storm Bell", "r_0", 0xa8b4ff, W(Tr.Kill, 10, Ef.Chain)), R("Falling Star", "r_1", 0xff8a5a, W(Tr.Time, 5, Ef.Meteor, 2)), R("Frozen Tear", "r_2", 0x8fe0ff, W(Tr.Hurt, 1, Ef.Freeze)), R("Restless Skull", "r_3", 0x80f0e0, W(Tr.Time, 7, Ef.Skeleton)), R("Ghost Horn", "r_4", 0xb0d8ff, W(Tr.Dash, 1, Ef.Knights)), R("Rot Lantern", "r_5", 0x90e060, W(Tr.Dash, 1, Ef.Venom)),
            R("Blade Crown", "r_6", 0xe8e0f0, W(Tr.Crit, 12, Ef.Blades)), R("Turtle Shell", "r_7", 0x8ac890, W(Tr.Time, 12, Ef.Ward, 35)), R("Blood Chalice", "r_8", 0xff6070, O("Every 100 direct hits heal 3 health", s => s.leech += .03f)), R("Giant's Thumb", "r_9", 0xffd080, O("+30% area", s => s.area += .3f)), R("Echo Stone", "r_10", 0xd0a0ff, O("Every skill has a 12% chance to come again at once", s => s.echo += .12f)), R("Second Shadow", "r_11", 0x9a90c8, O("+1 dash", s => s.dashes++)),
            R("Executioner's Hood", "r_12", 0xff5050, O("+50% damage to big enemies and bosses", s => s.big += .5f)), R("Glass Heart", "r_13", 0xffa0c0, O("+45% damage, but 20% less health", s => { s.power += .45f; s.hpK *= .8f; })), R("Hourglass of Sand", "r_14", 0xffe080, O("Attacks come 15% faster", s => s.haste *= .85f)), R("Lucky Finger", "r_15", 0xffe8a0, O("+15% critical chance", s => s.crit += .15f)), R("Grave Moss", "r_16", 0x70d880, O("Regain 1.2 health a second", s => s.regen += 1.2f)), R("Cartographer's Eye", "r_17", 0xf0c060, O("Events pay double souls and heal you 30 health", s => s.eventK += 1)),
            R("War Drum", "r_18", 0xff9040, W(Tr.Kill, 60, Ef.Might, 6)), R("Miser's Purse", "r_19", 0xffd040, O("+60% souls", s => s.souls += .6f)),
        };
    }
}
