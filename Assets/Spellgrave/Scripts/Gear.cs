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
        static string Ord(float n) => n == 2 ? "second" : n == 3 ? "third" : n == 4 ? "fourth" : n + "th"; static string Does(Ef e, float v, Sk r, bool many) { string x(string one, string all) => many ? all : one; switch (e) { case Ef.Nova: return x("bursts", "burst") + " around you"; case Ef.Chain: return x("calls", "call") + " lightning"; case Ef.Freeze: return x("freezes", "freeze") + " everyone near you"; case Ef.Heal: return x("heals", "heal") + $" {v:0.#} health"; case Ef.Ward: return x("gives", "give") + $" you a shield of {v:0}"; case Ef.Haste: return x("makes", "make") + $" your attacks 20% faster for {v:0} seconds"; case Ef.Might: return x("makes", "make") + $" you hit 20% harder for {v:0} seconds"; case Ef.Venom: return x("leaves", "leave") + " a poison cloud"; case Ef.Ready: return x("makes", "make") + $" {N(r)} ready at once"; case Ef.Meteor: return x("calls", "call") + " a meteor"; case Ef.Curse: return x("curses", "curse") + " 3 enemies"; case Ef.Quake: return x("splits", "split") + " the ground around you"; case Ef.Blades: return x("throws", "throw") + " 8 blades outward"; case Ef.Skeleton: return x("raises", "raise") + " a skeleton that fights for you"; case Ef.Knights: return x("calls", "call") + " 3 ghostly knights"; case Ef.Traps: return x("drops", "drop") + " 3 exploding traps"; case Ef.Feathers: return x("sends", "send") + " out 6 golden feathers"; case Ef.Slow: return x("slows", "slow") + " everyone near you by half"; case Ef.Souls: return x("gives", "give") + $" {v:0} souls"; default: return x("leaves", "leave") + " burning ground"; } }
        public static Perk When(Tr t, float n, Ef e, float v = 1, Sk k = Sk.Fire, Sk ready = Sk.Fire) => new Perk($"{When(t, k, n)} {Does(e, v, ready, t == Tr.Kill || t == Tr.Crit)}", s => s.powers.Add(new Power { t = t, n = n, e = e, v = v, s = e == Ef.Ready && t != Tr.Cast ? ready : k }));
    }

    public class AffixDef
    {
        public string text; public float lo, hi, unit; public Action<Stats, float> add; static AffixDef A(string t, float lo, float hi, float u, Action<Stats, float> a) => new AffixDef { text = t, lo = lo, hi = hi, unit = u, add = a };
        public static readonly AffixDef[] All =
        {
            A("+{0}% damage", 1.5f, 4, .1f, (s, v) => s.power += v / 100), A("Attacks come {0}% faster", 1, 2, .1f, (s, v) => s.haste *= 1 - v / 100), A("+{0}% critical chance", .8f, 2, .1f, (s, v) => s.crit += v / 100), A("Critical hits deal {0}% more", 3, 8, 1, (s, v) => s.critD += v / 100), A("+{0} health", 3, 9, 1, (s, v) => s.hp += v), A("{0}% less damage taken", .8f, 2, .1f, (s, v) => s.taken *= 1 - v / 100),
            A("+{0}% area", 1, 3, .1f, (s, v) => s.area += v / 100), A("+{0}% speed", 1, 2.5f, .1f, (s, v) => s.speed += v / 100), A("Regain {0} health a second", .04f, .14f, .01f, (s, v) => s.regen += v), A("Dash returns {0}% faster", 2, 6, 1, (s, v) => s.dash *= 1 - v / 100), A("+{0}% experience", 2, 5, .1f, (s, v) => s.xp += v / 100), A("+{0}% souls", 2, 6, 1, (s, v) => s.souls += v / 100), A("Effects last {0}% longer", 2, 6, 1, (s, v) => s.dur += v / 100), A("Heal for {0}% of damage dealt", .02f, .07f, .01f, (s, v) => s.leech += v / 100),
        };
        public float Value(float roll) => (float)Math.Round((lo + (hi - lo) * roll) / unit) * unit; public string Show(float roll) => string.Format(text, Value(roll).ToString(unit >= 1 ? "0" : unit >= .1f ? "0.#" : "0.##", CultureInfo.InvariantCulture));
    }

    public class SetDef { public string name; public bool legend; public int color, map = -1; public Perk[] perks; public Perk[] own; }

    /// <summary>One item a hero owns. kind: 0 common, 1 rare, 6-7 the two legendary sets, every other one an epic set.</summary>
    public class Item
    {
        public Cls hero; public Slot slot; public int kind, lv = 1, rolls; public List<(int a, float r)> bonus = new List<(int, float)>();
        public static Q Quality(int kind) => kind == 0 ? Q.Common : kind == 1 ? Q.Rare : kind == 6 || kind == 7 ? Q.Legendary : Q.Epic; public Q q => Quality(kind); public SetDef Set => kind < 2 ? null : Gear.Sets[(int)hero][kind - 2]; public string Name => Gear.Name(hero, slot, kind); public Perk Power => q != Q.Legendary ? null : Set.own[(int)slot];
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
        };
        static readonly string[] Plain = { "Apprentice's", "Militia", "Alley", "Faded", "Rough", "Trail", "Dusty", "Pilgrim's" }, Fine = { "Starlit", "Tempered", "Silent", "Ashen", "Warband", "Keen", "Gravebound", "Blessed" };
        public static string Name(Cls c, Slot s, int kind) { string n = Noun[(int)c][(int)s]; if (kind == 0) return Plain[(int)c] + " " + n; if (kind == 1) return Fine[(int)c] + " " + n; var S = Sets[(int)c][kind - 2]; return !S.legend ? S.name + " " + n : n + " of " + S.name.Replace("The ", "the "); }

        static SetDef E(string n, int col, int map, params Perk[] p) => new SetDef { name = n, color = col, map = map, perks = p }; static SetDef L(string n, int col, Perk all, params Perk[] own) => new SetDef { name = n, color = col, legend = true, perks = new[] { all }, own = own };
        static Perk W(Tr t, float n, Ef e, float v = 1, Sk k = Sk.Fire, Sk ready = Sk.Fire) => Perk.When(t, n, e, v, k, ready); static Perk D(Sk k, float v) => Perk.Dmg(k, R(v * .6f)); static Perk C(Sk k, float v) => Perk.Cd(k, R(v * .6f)); static float R(float v) => (float)Math.Round(v * 20) / 20; static Perk X(Sk k, float v) => Perk.Echo(k, R(v * .5f)); static Perk K(Sk k, int l = 1) => Perk.Know(k, l); static Perk F(Fl f, string t) => Perk.Flag(f, t); static Perk Y(Fu f) => Perk.Free(f);
        static Perk DashFast(float v) => Perk.Of($"Dash returns {v * 100:0}% faster", s => s.dash *= 1 - v); static Perk O(string t, Action<Stats> a) => Perk.Of(t, a);

        /// <summary>Six sets per hero: one around each fusion, one around his strength and dash, then two legendary sets.</summary>
        public static readonly SetDef[][] Sets =
        {
            new[] // Mage
            {
                E("Sunkeeper", 0xffa030, 0, D(Sk.Orbs, .3f), X(Sk.Fire, .2f), Y(Fu.Sunfire)), E("Stormglass", 0x9fd8ff, 1, C(Sk.Frost, .2f), D(Sk.Chain, .35f), Y(Fu.Shatter)), E("Starfall", 0x7f9cff, 2, D(Sk.Meteor, .3f), X(Sk.Meteor, .25f), Y(Fu.Comet)), E("Blinkweaver", 0xb07aff, -1, DashFast(.2f), F(Fl.FuseEarly, "Your spells fuse at level 1"), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")),
                L("The Falling Sky", 0xff6a4a, W(Tr.Time, 4, Ef.Meteor, 3), X(Sk.Fire, .3f), W(Tr.Crit, 25, Ef.Chain), W(Tr.Hurt, 1, Ef.Meteor), C(Sk.Meteor, .3f), W(Tr.Dash, 1, Ef.Fire), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Rift, .8f)),
                L("The Still Winter", 0x8fe8ff, W(Tr.Time, 9, Ef.Freeze), W(Tr.Cast, 5, Ef.Freeze, 1, Sk.Fire), K(Sk.Frost, 2), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Frost, .3f), W(Tr.Dash, 1, Ef.Slow), W(Tr.Kill, 120, Ef.Ward, 14), W(Tr.Cast, 2, Ef.Ward, 4, Sk.Frost)),
                E("Riftwalker", 0xc850ff, 0, D(Sk.Rift, .5f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Rift), W(Tr.Cast, 1, Ef.Meteor, 3, Sk.Rift)),
            },
            new[] // Knight
            {
                E("Bladewarden", 0xc8d8ff, 0, D(Sk.Blades, .3f), C(Sk.Sword, .15f), Y(Fu.Tempest)), E("Bulwark", 0xe0b080, 1, D(Sk.Toss, .3f), X(Sk.Toss, .25f), Y(Fu.Rebound)), E("Last Standard", 0xff6a6a, 2, K(Sk.Banner), D(Sk.Lance, .4f), Y(Fu.Cavalry)), E("Oathbound", 0x7fb0ff, -1, DashFast(.2f), F(Fl.FastBlock, "You block a hit every 3 seconds instead of 6"), F(Fl.BlockNova, "Every blocked hit bursts around you")),
                L("The Black Charge", 0x6a8aff, W(Tr.Time, 5, Ef.Knights), X(Sk.Sword, .3f), W(Tr.Crit, 25, Ef.Blades), W(Tr.Hurt, 1, Ef.Knights), C(Sk.Sword, .2f), W(Tr.Dash, 1, Ef.Quake), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Slam, .6f)),
                L("The Unbroken Wall", 0xd8c890, W(Tr.Time, 10, Ef.Ward, 25), W(Tr.Cast, 6, Ef.Ward, 6, Sk.Sword), K(Sk.Toss), O("+40 health", s => s.hp += 40), W(Tr.Cast, 2, Ef.Heal, 3, Sk.Slam), W(Tr.Dash, 1, Ef.Ward, 7), W(Tr.Kill, 100, Ef.Heal, 12), W(Tr.Hurt, 1, Ef.Slow)),
                E("Ironquake", 0xe0884a, 1, D(Sk.Slam, .5f), C(Sk.Slam, .35f), W(Tr.Cast, 1, Ef.Quake, 1, Sk.Slam)),
            },
            new[] // Rogue
            {
                E("Nightshade", 0x7fe050, 0, D(Sk.Daggers, .25f), D(Sk.Caltrops, .4f), Y(Fu.Venom)), E("Two-Faced", 0xa890e0, 1, D(Sk.Star, .3f), C(Sk.Twin, .25f), Y(Fu.Cuts)), E("Vanisher", 0xc08090, 2, C(Sk.Smoke, .2f), X(Sk.Backstab, .3f), Y(Fu.Vanish)), E("Quickstep", 0x50e0a0, -1, DashFast(.2f), F(Fl.CritPoison, "Critical hits poison"), F(Fl.DashMight, "After your dash you deal double damage for 3 seconds")),
                L("The Thousandth Cut", 0xff5a6a, W(Tr.Crit, 45, Ef.Blades), X(Sk.Daggers, .3f), W(Tr.Crit, 55, Ef.Haste, 4), W(Tr.Hurt, 1, Ef.Blades), X(Sk.Star, .35f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Backstab), O("Critical hits deal 40% more", s => s.critD += .4f), D(Sk.Backstab, .6f)),
                L("The Empty Room", 0x8a90a8, F(Fl.DashReset, "When a hit would hurt you, a ready dash is used up instead"), W(Tr.Cast, 8, Ef.Venom, 1, Sk.Daggers), K(Sk.Smoke), W(Tr.Hurt, 1, Ef.Venom), W(Tr.Cast, 1, Ef.Haste, 3, Sk.Smoke), W(Tr.Dash, 1, Ef.Slow), W(Tr.Kill, 120, Ef.Ward, 12), W(Tr.Cast, 1, Ef.Heal, 5, Sk.Smoke)),
                E("Razorwind", 0x70d0e8, 2, D(Sk.Twin, .5f), X(Sk.Caltrops, .5f), W(Tr.Crit, 30, Ef.Blades)),
            },
            new[] // Warlock
            {
                E("Plague Weaver", 0xe0457a, 0, F(Fl.CurseLong, "Curses last 30% longer"), F(Fl.CurseJump, "Curses jump to 1 more enemy"), O("Every cursed enemy that dies explodes, even without Hellfire Plague", s => { s.freeFu.Add(Fu.Hellfire); s.skD[(int)Sk.Curse] += .1f; })), E("Soul Reaper", 0xff7a9a, 1, F(Fl.DrainReach, "Life Drain reaches 25% further"), F(Fl.DreadTwice, "Dread Mark erupts twice"), F(Fl.Overheal, "Healing at full health becomes a shield")), E("Gatekeeper", 0xff7a4a, 2, D(Sk.Imps, .25f), F(Fl.HexLong, "Hex Circles last 50% longer"), F(Fl.TwoDemons, "A second big demon fights for you")), E("Shadow Pact", 0x9a5aff, -1, DashFast(.2f), F(Fl.CheapSpells, "Spells cost half the health"), F(Fl.DashMight, "After Shadow Walk you deal double damage for 3 seconds")),
                L("The Last Bargain", 0xff4040, F(Fl.DemonForm, "Every minute you turn into a demon for 10 seconds: you hit 50% harder and spells cost no health"), X(Sk.Curse, .3f), W(Tr.Crit, 25, Ef.Curse), W(Tr.Hurt, 1, Ef.Curse), X(Sk.Flame, .3f), W(Tr.Dash, 1, Ef.Ready, 1, Sk.Fire, Sk.Flame), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Dread, .6f)),
                L("The Undying Contract", 0x60d090, F(Fl.Contract, "When you would die, your demon dies instead and you heal to half health. Works again after 3 minutes"), W(Tr.Cast, 4, Ef.Heal, 3, Sk.Curse), K(Sk.Drain), W(Tr.Hurt, 1, Ef.Slow), D(Sk.Drain, .5f), W(Tr.Dash, 1, Ef.Heal, 3), W(Tr.Kill, 120, Ef.Ward, 14), O("Demons hit 25% harder", s => s.summon += .25f)),
                E("Dreadcaller", 0xd83060, 0, D(Sk.Dread, .5f), D(Sk.Flame, .35f), W(Tr.Kill, 25, Ef.Curse)),
            },
            new[] // Barbarian
            {
                E("Whirlstorm", 0xffc080, 0, D(Sk.Axes, .25f), C(Sk.Cyclone, .25f), Y(Fu.StormAxes)), E("Mountainheart", 0xc88a50, 1, D(Sk.Split, .3f), X(Sk.Boulder, .3f), Y(Fu.Earth)), E("Pit Fighter", 0xff7a5a, 2, D(Sk.Hooks, .4f), C(Sk.Cry, .25f), Y(Fu.Escape)), E("Bloodrage", 0xff3a3a, -1, DashFast(.2f), O("Low health makes you even stronger: up to 90% more damage", s => s.strength += .29f), F(Fl.RageAlways, "Your rage never falls below half, even at full health")),
                L("The Red Winter", 0xff5a3a, W(Tr.Kill, 80, Ef.Might, 6), X(Sk.Axes, .3f), W(Tr.Crit, 20, Ef.Quake), W(Tr.Hurt, 1, Ef.Quake), X(Sk.Split, .35f), W(Tr.Dash, 1, Ef.Blades), W(Tr.Kill, 90, Ef.Haste, 5), D(Sk.Cyclone, .6f)),
                L("The Old Bear", 0xb08a60, F(Fl.NoFear, "Once every 3 minutes a deadly hit leaves you at a third of your health instead"), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Axes), K(Sk.Cry), O("+45 health", s => s.hp += 45), W(Tr.Cast, 1, Ef.Ward, 8, Sk.Hooks), W(Tr.Dash, 1, Ef.Heal, 4), W(Tr.Kill, 120, Ef.Ward, 15), O("Heal for 0.2% of damage dealt", s => s.leech += .002f)),
                E("Warhowl", 0xffa040, 1, K(Sk.Cry), D(Sk.Boulder, .5f), W(Tr.Cast, 1, Ef.Might, 5, Sk.Cry)),
            },
            new[] // Ranger
            {
                E("Stormstring", 0xc8f070, 0, D(Sk.Bolts, .25f), D(Sk.Splinter, .35f), Y(Fu.Storm)), E("Minelayer", 0xffb050, 1, D(Sk.Traps, .3f), C(Sk.Rain, .25f), Y(Fu.Minefield)), E("Falconer", 0xf0c870, 2, D(Sk.Hawk, .3f), C(Sk.Ballista, .25f), Y(Fu.Hunt)), E("Wayfarer", 0x70d8a0, -1, DashFast(.2f), O("You deal 35% more damage while moving instead of 25%", s => s.strength += .4f), F(Fl.AlwaysMoving, "You always count as moving")),
                L("The Black Arrow", 0xe0504a, W(Tr.Cast, 6, Ef.Might, 3, Sk.Bolts), X(Sk.Bolts, .3f), W(Tr.Crit, 25, Ef.Meteor), W(Tr.Hurt, 1, Ef.Traps), X(Sk.Splinter, .35f), W(Tr.Dash, 1, Ef.Haste, 3), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Ballista, .7f)),
                L("The Quiet Forest", 0x60b070, W(Tr.Time, 7, Ef.Traps), W(Tr.Cast, 8, Ef.Slow, 1, Sk.Bolts), K(Sk.Hawk), W(Tr.Hurt, 1, Ef.Freeze), C(Sk.Traps, .3f), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Heal, 14), W(Tr.Cast, 1, Ef.Ward, 7, Sk.Ballista)),
                E("Bramblebolt", 0x98c850, 2, D(Sk.Splinter, .5f), X(Sk.Rain, .5f), W(Tr.Cast, 1, Ef.Traps, 1, Sk.Rain)),
            },
            new[] // Necromancer
            {
                E("Bonecage", 0xf0e8c8, 0, D(Sk.Bones, .25f), D(Sk.Ring, .4f), Y(Fu.Prison)), E("Mourner", 0x80e8d0, 1, D(Sk.Spirits, .3f), D(Sk.Mist, .35f), Y(Fu.Haunt)), E("Gravelord", 0x60d8e0, 2, O("Raised dead hit 25% harder", s => s.summon += .25f), D(Sk.Golem, .4f), Y(Fu.Legion)), E("Pale Shepherd", 0xa0b8ff, -1, DashFast(.2f), F(Fl.MoreDead, "Twice as many enemies rise for you"), W(Tr.Dash, 1, Ef.Skeleton)),
                L("The Open Grave", 0xff8a70, W(Tr.Kill, 50, Ef.Skeleton), X(Sk.Bones, .3f), W(Tr.Crit, 20, Ef.Nova), W(Tr.Hurt, 1, Ef.Skeleton), X(Sk.Spirits, .35f), W(Tr.Dash, 1, Ef.Nova), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.Burst, .7f)),
                L("The Long Sleep", 0x70b0a0, W(Tr.Time, 8, Ef.Slow), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Bones), K(Sk.Ring), W(Tr.Hurt, 1, Ef.Freeze), K(Sk.Golem), W(Tr.Dash, 1, Ef.Ward, 6), W(Tr.Kill, 120, Ef.Ward, 14), O("Raised dead last 50% longer", s => s.dur += .15f)),
                E("Bonechill", 0x90d8ff, 0, D(Sk.Mist, .5f), D(Sk.Spirits, .35f), W(Tr.Time, 6, Ef.Freeze)),
            },
            new[] // Paladin
            {
                E("Dawnbringer", 0xffe890, 0, D(Sk.Hallow, .3f), D(Sk.SkyHammer, .3f), Y(Fu.Dawnfall)), E("Sunforged", 0xffc040, 1, D(Sk.Hammers, .25f), C(Sk.SunLance, .2f), Y(Fu.SunHammer)), E("Seraphic", 0xfff4e0, 2, D(Sk.Feathers, .3f), K(Sk.SunShield), Y(Fu.Archangel)), E("Merciful", 0x80d8ff, -1, DashFast(.2f), F(Fl.KillHeal, "You heal with every 6 enemies defeated instead of 12"), F(Fl.DashHeal, "Radiant Step heals three times as much and gives a shield")),
                L("The Judgement", 0xffa040, W(Tr.Time, 5, Ef.Nova), X(Sk.Hammers, .3f), W(Tr.Crit, 25, Ef.Feathers), W(Tr.Hurt, 1, Ef.Nova), X(Sk.SkyHammer, .3f), W(Tr.Dash, 1, Ef.Feathers), W(Tr.Kill, 90, Ef.Might, 5), D(Sk.SunLance, .6f)),
                L("The Eternal Light", 0xfff0a0, W(Tr.Time, 12, Ef.Heal, 15), W(Tr.Cast, 5, Ef.Heal, 2, Sk.Hammers), K(Sk.Hallow), O("+40 health", s => s.hp += 40), W(Tr.Cast, 1, Ef.Ward, 3, Sk.Feathers), W(Tr.Dash, 1, Ef.Ward, 7), W(Tr.Kill, 120, Ef.Ward, 15), W(Tr.Level, 1, Ef.Heal, 20)),
                E("Sunspear", 0xffd880, 1, D(Sk.SunLance, .5f), C(Sk.SkyHammer, .35f), W(Tr.Cast, 2, Ef.Feathers, 1, Sk.SunLance)),
            },
        };
        /// <summary>Everything the worn items give, set bonuses included.</summary>
        public static void Add(Stats s, Item[] worn) { var n = new int[Wide]; Cls c = 0; Item leg = null; foreach (var i in worn) if (i != null) { i.Add(s); n[i.kind]++; c = i.hero; if (i.q == Q.Legendary) leg = i; } for (int k = 2; k < Kinds; k++) { var S = Sets[(int)c][k - 2]; if (!S.legend && n[k] >= 7) { s.power += FullP; s.taken *= 1 - FullT; } if (!S.legend && n[k] >= 6 && leg != null) { leg.Power.add(s); s.power += BondP; s.taken *= 1 - BondT; } if (n[k] > 0) for (int p = 0; p < S.perks.Length; p++) if (n[k] >= Needs(S, p)) S.perks[p].add(s); } }
        /// <summary>Six pieces of an Epic set and one Legendary: worth as much as a full Legendary set.</summary>
        public const float FullP = .35f, FullT = .2f; public static readonly string Full = $"+{FullP * 100:0}% damage and {FullT * 100:0}% less damage taken"; public const float BondP = .25f, BondT = .12f; public static readonly string Bond = $"The Legendary's own power counts twice, +{BondP * 100:0}% damage and {BondT * 100:0}% less damage taken";
        public static int Needs(SetDef s, int perk) => s.legend ? 7 : 2 + perk * 2;
        /// <summary>Which quality drops. src: 0 boss, 1 mini-boss, 2 chest.</summary>
        public static Q Quality(Random r, int src, int diff) { float d = Math.Min(diff, 14), leg = (src == 0 ? 3 : src == 1 ? 1.2f : .8f) + d * (src == 0 ? .75f : .45f), ep = (src == 0 ? 20 : 13) + d * 2.6f, ra = 35 + d * .8f, v = (float)r.NextDouble() * 100; return v < leg ? Q.Legendary : v < leg + ep ? Q.Epic : v < leg + ep + ra ? Q.Rare : Q.Common; }
        /// <summary>Picks slot and kind: items not owned yet come more often, and so do the sets of this map.</summary>
        public static (Slot, int) Pick(Random r, Cls c, Q q, int map, Func<int, bool> owned) { float sum = 0; var w = new float[7 * Wide]; for (int s = 0; s < 7; s++) for (int k = 0; k < Kinds; k++) { if (Item.Quality(k) != q) continue; float v = owned(s * Wide + k) ? 1 : 2.6f; if (q == Q.Epic && Sets[(int)c][k - 2].map == map) v *= 2.6f; w[s * Wide + k] = v; sum += v; } float t = (float)r.NextDouble() * sum; for (int i = 0; i < w.Length; i++) { if (w[i] <= 0) continue; t -= w[i]; if (t <= 0) return ((Slot)(i / Wide), i % Wide); } return (Slot.Weapon, q == Q.Epic ? 2 : q == Q.Legendary ? 6 : (int)q); }
    }

    /// <summary>Relics: strong powers for one run, from the chests of mini-bosses.</summary>
    public class RelicDef
    {
        public string name, icon; public int color; public Perk perk; static RelicDef R(string n, string i, int c, Perk p) => new RelicDef { name = n, icon = i, color = c, perk = p }; static Perk W(Tr t, float n, Ef e, float v = 1) => Perk.When(t, n, e, v); static Perk O(string t, Action<Stats> a) => Perk.Of(t, a);
        public static readonly RelicDef[] All =
        {
            R("Storm Bell", "r_0", 0xa8b4ff, W(Tr.Kill, 10, Ef.Chain)), R("Falling Star", "r_1", 0xff8a5a, W(Tr.Time, 5, Ef.Meteor, 2)), R("Frozen Tear", "r_2", 0x8fe0ff, W(Tr.Hurt, 1, Ef.Freeze)), R("Restless Skull", "r_3", 0x80f0e0, W(Tr.Time, 7, Ef.Skeleton)), R("Ghost Horn", "r_4", 0xb0d8ff, W(Tr.Dash, 1, Ef.Knights)), R("Rot Lantern", "r_5", 0x90e060, W(Tr.Dash, 1, Ef.Venom)),
            R("Blade Crown", "r_6", 0xe8e0f0, W(Tr.Crit, 12, Ef.Blades)), R("Turtle Shell", "r_7", 0x8ac890, W(Tr.Time, 12, Ef.Ward, 35)), R("Blood Chalice", "r_8", 0xff6070, O("Heal for 0.8% of damage dealt", s => s.leech += .008f)), R("Giant's Thumb", "r_9", 0xffd080, O("+30% area", s => s.area += .3f)), R("Echo Stone", "r_10", 0xd0a0ff, O("Every skill has a 12% chance to come again at once", s => s.echo += .12f)), R("Second Shadow", "r_11", 0x9a90c8, O("+1 dash", s => s.dashes++)),
            R("Executioner's Hood", "r_12", 0xff5050, O("+50% damage to big enemies and bosses", s => s.big += .5f)), R("Glass Heart", "r_13", 0xffa0c0, O("+45% damage, but 20% less health", s => { s.power += .45f; s.hpK *= .8f; })), R("Hourglass of Sand", "r_14", 0xffe080, O("Attacks come 15% faster", s => s.haste *= .85f)), R("Lucky Finger", "r_15", 0xffe8a0, O("+15% critical chance", s => s.crit += .15f)), R("Grave Moss", "r_16", 0x70d880, O("Regain 1.2 health a second", s => s.regen += 1.2f)), R("Cartographer's Eye", "r_17", 0xf0c060, O("Events pay double souls and heal you 30 health", s => s.eventK += 1)),
            R("War Drum", "r_18", 0xff9040, W(Tr.Kill, 60, Ef.Might, 6)), R("Miser's Purse", "r_19", 0xffd040, O("+60% souls", s => s.souls += .6f)),
        };
    }
}
