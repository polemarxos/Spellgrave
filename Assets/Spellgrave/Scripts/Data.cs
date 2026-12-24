using System;
using System.Collections.Generic;

namespace Spellgrave
{
    // Pure game data: no Unity types, so the rules can also run in the balance test.
    public enum Cls { Mage, Knight, Rogue, Warlock, Barbarian, Ranger, Necromancer }
    public enum Sk { Fire, Frost, Chain, Orbs, Meteor, Sword, Daggers, Curse, Drain, Axes, Bolts, Bones, Count }
    public enum Fu { Sun, Shatter, Comet, Thunder, Winter, Earth, Storm, Legion, Hellfire, Count }
    public enum Pa { Power, Haste, Speed, Heart, Dash, Magnet, Count }
    public enum Ty { Minion, Rogue, Warrior, Wraith, Boss, Count }
    public enum Cl { Walk, Rise, Die, Hit, Atk, Idle, Cast, Long, Summon, Count }

    public class ClassDef
    {
        public string name, role, strength, dash, fusion, model, tex, icon; public Sk start; public float hp, speed, crit, taken = 1; public int color; public int dashes = 1;
        public static readonly ClassDef[] All =
        {
            new ClassDef { name = "Mage", role = "Blasts crowds from a distance", strength = "Fuses spells at level 2 instead of 3", dash = "Blink: jumps ahead and leaves fire behind", fusion = "Sunfire Orbs", model = "mage", tex = "mage", start = Sk.Fire, hp = 110, speed = 6.3f, crit = .08f, color = 0x9a7cff },
            new ClassDef { name = "Knight", role = "Stands his ground up close", strength = "Takes 20% less damage and blocks a hit every 6 seconds", dash = "Shield charge: knocks everyone away", fusion = "Thunderblade", model = "knight", tex = "knight", start = Sk.Sword, hp = 125, speed = 5.9f, crit = .08f, taken = .8f, color = 0x8fb8e8 },
            new ClassDef { name = "Rogue", role = "Fast, with poisoned daggers", strength = "25% critical hits and faster feet", dash = "Two dashes in a row", fusion = "Winter's Bite", model = "rogue", tex = "rogue", start = Sk.Daggers, hp = 90, speed = 7f, crit = .25f, dashes = 2, color = 0x6fdc8c },
            new ClassDef { name = "Warlock", role = "Spreads curses and drains life", strength = "A demon fights for you. Spells hit 30% harder but cost health", dash = "Shadow Walk: curses everyone you pass through", fusion = "Hellfire Plague", model = "warlock", tex = "warlock", start = Sk.Curse, hp = 110, speed = 6.1f, crit = .08f, color = 0xe0457a },
            new ClassDef { name = "Barbarian", role = "Throws axes and never backs off", strength = "Up to 70% more damage the lower your health is", dash = "Leap: slams the ground where you land", fusion = "Earthbreaker", model = "barbarian", tex = "barbarian", start = Sk.Axes, hp = 115, speed = 6.2f, crit = .1f, color = 0xff9a4a },
            new ClassDef { name = "Ranger", role = "Longest range, always moving", strength = "25% more damage while you are moving", dash = "Roll: drops an exploding trap", fusion = "Storm Volley", model = "ranger", tex = "rogue", start = Sk.Bolts, hp = 95, speed = 6.6f, crit = .12f, color = 0xa8d850 },
            new ClassDef { name = "Necromancer", role = "Raises an army of the fallen", strength = "Some enemies you kill rise and fight for you", dash = "Grave Swap: trade places with a skeleton", fusion = "Frozen Legion", model = "skelmage", tex = "necro", start = Sk.Bones, hp = 95, speed = 6f, crit = .08f, color = 0x5fe0d8 },
        };
        public static ClassDef Of(Cls c) => All[(int)c];
    }

    public class SkillDef
    {
        public string name; public int color; public string[] text; public Cls? only;
        public static readonly SkillDef[] All =
        {
            new SkillDef { name = "Firebolt", color = 0xff8a3c, text = new[] { "A bolt that bursts and sets enemies alight", "+1 bolt", "Bigger bursts", "+1 bolt", "Bigger bursts, more damage" } },
            new SkillDef { name = "Frost Nova", color = 0x7fdcff, text = new[] { "A ring of ice that freezes everything near you", "Wider ring", "Freezes for longer", "Wider ring, more damage", "Casts much faster" } },
            new SkillDef { name = "Chain Lightning", color = 0xb9b4ff, text = new[] { "Lightning jumps between 4 enemies", "+2 jumps", "More damage", "+3 jumps", "Strikes twice" } },
            new SkillDef { name = "Arcane Orbs", color = 0xe58bff, text = new[] { "2 orbs circle you and batter enemies", "+1 orb", "Wider circle, faster", "+1 orb", "+2 orbs" } },
            new SkillDef { name = "Meteor", color = 0xff5f4a, text = new[] { "A burning rock lands on the thickest crowd", "Bigger impact", "+1 meteor", "More damage", "+1 meteor" } },
            new SkillDef { name = "Sword Sweep", only = Cls.Knight, color = 0xcfe0ff, text = new[] { "A wide cut at the nearest enemies", "Longer reach", "More damage", "A second cut behind you", "Cuts all around you" } },
            new SkillDef { name = "Poison Daggers", only = Cls.Rogue, color = 0x7fe070, text = new[] { "A fan of 3 daggers that poison", "+1 dagger", "Daggers pass through an enemy", "+2 daggers", "Double poison" } },
            new SkillDef { name = "Creeping Curse", only = Cls.Warlock, color = 0xe0457a, text = new[] { "Curses 3 enemies. When one dies, the curse jumps on", "+2 enemies", "More damage", "Jumps to one more enemy", "Cursed enemies are slowed" } },
            new SkillDef { name = "Life Drain", only = Cls.Warlock, color = 0xff6a8a, text = new[] { "A beam that turns damage into health", "Longer reach", "A second beam", "More damage", "Heals twice as much" } },
            new SkillDef { name = "Spinning Axes", only = Cls.Barbarian, color = 0xffa860, text = new[] { "An axe flies out and comes back", "+1 axe", "Bigger axes", "+1 axe", "+1 axe, more damage" } },
            new SkillDef { name = "Crossbow Bolts", only = Cls.Ranger, color = 0xc8e070, text = new[] { "A long shot that goes through 3 enemies", "Goes through 2 more", "+1 bolt", "More damage", "+1 bolt" } },
            new SkillDef { name = "Bone Spikes", only = Cls.Necromancer, color = 0xe6dcc0, text = new[] { "A line of spikes bursts from the ground", "Longer line", "More damage", "+1 line", "+1 line" } },
        };
        public static SkillDef Of(Sk s) => All[(int)s];
    }

    public class FusionDef
    {
        public string name, text; public int color; public Sk a, b; public Cls? only;
        public static readonly FusionDef[] All =
        {
            new FusionDef { name = "Sunfire Orbs", only = Cls.Mage, a = Sk.Fire, b = Sk.Orbs, color = 0xffc14a, text = "Your orbs burn. Every hit explodes in flame" },
            new FusionDef { name = "Shatterstorm", a = Sk.Frost, b = Sk.Chain, color = 0xa8f0ff, text = "Frozen enemies burst into flying ice when they die" },
            new FusionDef { name = "Comet", a = Sk.Frost, b = Sk.Meteor, color = 0x8fc8ff, text = "Meteors become ice comets that freeze everything they hit" },
            new FusionDef { name = "Thunderblade", only = Cls.Knight, a = Sk.Sword, b = Sk.Chain, color = 0xbfd4ff, text = "Every cut calls lightning on the enemies it hits" },
            new FusionDef { name = "Winter's Bite", only = Cls.Rogue, a = Sk.Daggers, b = Sk.Frost, color = 0x9ff0d8, text = "Daggers freeze poisoned enemies" },
            new FusionDef { name = "Earthbreaker", only = Cls.Barbarian, a = Sk.Axes, b = Sk.Meteor, color = 0xff7a3a, text = "Axes smash the ground at the end of their flight" },
            new FusionDef { name = "Storm Volley", only = Cls.Ranger, a = Sk.Bolts, b = Sk.Chain, color = 0xd0e0ff, text = "Bolts throw lightning at enemies beside their path" },
            new FusionDef { name = "Frozen Legion", only = Cls.Necromancer, a = Sk.Bones, b = Sk.Frost, color = 0x9fe8ff, text = "Spikes and skeletons freeze, and your army grows" },
            new FusionDef { name = "Hellfire Plague", only = Cls.Warlock, a = Sk.Curse, b = Sk.Fire, color = 0xff5a3a, text = "Cursed enemies explode in fire when they die" },
        };
    }

    public class PassiveDef
    {
        public string name, text; public int color;
        public static readonly PassiveDef[] All =
        {
            new PassiveDef { name = "Power", color = 0xffd76a, text = "+15% damage" },
            new PassiveDef { name = "Quick Casting", color = 0x9ff0b0, text = "Attacks come 10% faster" },
            new PassiveDef { name = "Swift Boots", color = 0x8fe0d0, text = "+8% movement speed" },
            new PassiveDef { name = "Vitality", color = 0xff7a86, text = "+25 health, and heal 40" },
            new PassiveDef { name = "Dash Mastery", color = 0xf3e6d0, text = "Dash recharges 20% faster and hits harder" },
            new PassiveDef { name = "Magnet", color = 0x8fb8ff, text = "Collect gems from much further away" },
        };
    }

    public class EnemyDef
    {
        public float hp, sp, dmg, r, sc, reach, wind, kb; public int xp; public bool fly; public string skel, mesh, tex; public int glow, rim;
        public float[] dur = new float[(int)Cl.Count], foot = new float[(int)Cl.Count];
        public string[] clips;
        const string Slice = "1H_Melee_Attack_Slice_Diagonal", Chop2 = "2H_Melee_Attack_Chop";
        public static readonly EnemyDef[] All =
        {
            new EnemyDef { hp = 13, sp = 3.3f, dmg = 6, r = .55f, sc = .92f, xp = 1, reach = 1.7f, wind = .42f, kb = 1, skel = "kay", mesh = "minion", tex = "skeleton", glow = 0xffc23a, rim = 0x4a3a78, clips = new[] { "Running_A", "Spawn_Ground_Skeletons", "Death_C_Skeletons", "Hit_A", "1H_Melee_Attack_Chop", "Idle_Combat" } },
            new EnemyDef { hp = 9, sp = 5f, dmg = 5, r = .5f, sc = .88f, xp = 1, reach = 1.7f, wind = .3f, kb = 1.2f, skel = "kay", mesh = "skelrogue", tex = "skeleton", glow = 0xff4a3a, rim = 0x6a2a58, clips = new[] { "Running_C", "Spawn_Ground_Skeletons", "Death_C_Skeletons", "Hit_A", Slice, "Idle_Combat" } },
            new EnemyDef { hp = 75, sp = 3.3f, dmg = 17, r = .95f, sc = 1.5f, xp = 6, reach = 2.8f, wind = .62f, kb = .25f, skel = "kay", mesh = "warrior", tex = "skeleton", glow = 0xff7a2a, rim = 0x4a3a78, clips = new[] { "Running_A", "Spawn_Ground_Skeletons", "Death_A", "Hit_A", Chop2, "Idle_Combat" } },
            new EnemyDef { hp = 26, sp = 4.1f, dmg = 9, r = .7f, sc = .8f, xp = 2, reach = 1.9f, wind = .35f, kb = .8f, fly = true, skel = "wraith", mesh = "wraith", tex = "atlas", glow = 0x9affc8, rim = 0x3a9a88, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle" } },
            new EnemyDef { hp = 6500, sp = 2.4f, dmg = 26, r = 1.8f, sc = 2.7f, xp = 0, reach = 4.4f, wind = .7f, kb = 0, skel = "kay", mesh = "skelmage", tex = "skeleton", glow = 0x7dff9a, rim = 0x3f9a70, clips = new[] { "Walking_A", "Spawn_Ground", "Death_A", "Hit_A", Chop2, "Idle_Combat", "Spellcast_Raise", "Spellcast_Long", "Spellcast_Summon" } },
        };
        public static EnemyDef Of(Ty t) => All[(int)t];
    }

    /// <summary>Everything the rules want shown or heard. The balance test uses NoFx.</summary>
    public interface IFx
    {
        void Part(float x, float y, float z, float vx, float vy, float vz, float life, float size, int col, float bright = 1, float grow = 0, float grav = 0, float alpha = 1, bool solid = false);
        void Burst(float x, float y, float z, int n, int col, int col2, float speed, float life, float size, float bright = 1, float grow = 0, float grav = 0, bool solid = false);
        void Smoke(float x, float z, int n, float r, int col = 0x4a3a50, float a = .35f);
        void Ring(float x, float z, float r0, float r1, float life, int col, float bright = 1, bool even = false);
        void Pool(float x, float z, float r, float life, int col, float a);
        void Scorch(float x, float z, float r, float life, int col, float a);
        void Bolt(float x0, float y0, float z0, float x1, float y1, float z1, int col, float w = .075f, float life = .2f);
        void Arc(float x, float z, float yaw, float r, float half, int col);
        void Light(float x, float z, int col, float power);
        void Spike(float x, float z, int col);
        void Num(float x, float y, float z, float v, int col, bool big);
        void Shake(float v);
        void Snd(string name, float vol = 1);
        void Say(string a, string b = "");
    }
    public class NoFx : IFx
    {
        public void Part(float x, float y, float z, float vx, float vy, float vz, float life, float size, int col, float bright, float grow, float grav, float alpha, bool solid) { }
        public void Burst(float x, float y, float z, int n, int col, int col2, float speed, float life, float size, float bright, float grow, float grav, bool solid) { }
        public void Smoke(float x, float z, int n, float r, int col, float a) { }
        public void Ring(float x, float z, float r0, float r1, float life, int col, float bright, bool even) { }
        public void Pool(float x, float z, float r, float life, int col, float a) { }
        public void Scorch(float x, float z, float r, float life, int col, float a) { }
        public void Bolt(float x0, float y0, float z0, float x1, float y1, float z1, int col, float w, float life) { }
        public void Arc(float x, float z, float yaw, float r, float half, int col) { }
        public void Light(float x, float z, int col, float power) { }
        public void Spike(float x, float z, int col) { }
        public void Num(float x, float y, float z, float v, int col, bool big) { }
        public void Shake(float v) { }
        public void Snd(string name, float vol) { }
        public void Say(string a, string b) { }
    }
}
