using System;
using System.Collections.Generic;

namespace Spellgrave
{
    // Pure game data: no Unity types, so the rules can also run in the balance test.
    public enum Cls { Mage, Knight, Rogue, Warlock, Barbarian, Ranger, Necromancer, Paladin, Druid, Monk, Engineer, Bard }
    /// <summary>Six skills per hero, in the order of Cls: owner = index / 6.</summary>
    public enum Sk
    {
        Fire, Frost, Chain, Orbs, Meteor, Rift, Sword, Toss, Blades, Slam, Banner, Lance, Daggers, Smoke, Twin, Caltrops, Star, Backstab, Curse, Drain, Flame, Hex, Imps, Dread,
        Axes, Split, Boulder, Cyclone, Cry, Hooks, Bolts, Rain, Traps, Ballista, Splinter, Hawk, Bones, Ring, Burst, Spirits, Mist, Golem, Hammers, Hallow, SkyHammer, SunShield, SunLance, Feathers,
        Whip, Roots, Flower, Bees, Tree, Shower, Fists, Kick, FarFist, Bell, Steps, Breath, Rivets, Tower, Mines, Coil, Saw, Steam, Notes, Chord, Drums, Dance, Lullaby, Song, Count
    }
    /// <summary>Three fusions per hero: owner = index / 3.</summary>
    public enum Fu { Sunfire, Shatter, Comet, Tempest, Rebound, Cavalry, Venom, Cuts, Vanish, Hellfire, Harvest, Gate, StormAxes, Earth, Escape, Storm, Minefield, Hunt, Prison, Haunt, Legion, Dawnfall, SunHammer, Archangel, Garden, Nest, Thorns, FistStorm, Struck, OneBreath, Fortress, RivetRain, SteamSaw, Ball, Band, Dreams, Count }
    public enum Ty { Minion, Rogue, Warrior, Wraith, Caller, Archer, Caster, Raider, Cinder, King, Forge, Thief, Imp, Yeti, Cultist, Drake, Breaker, Shade, Fang, Thane, Mother, Mask, First, Ghost, Armour, Teacher, Captain, Runaway, Sailor, Crab, Fog, Master, Beacon, Ferry, Count }
    public enum Cl { Walk, Rise, Die, Hit, Atk, Idle, Cast, Long, Summon, Count }
    public enum Look { Fire, Shard, Shield, Dagger, Star, Skull, Axe, Boulder, Hook, Bolt, Splinter, Hawk, Spirit, Hammer, Feather, Rider, Blade, Shard2, Bee, Fist, Mirror, Rivet, Saw, Note, Chord }

    public class Stats
    {
        public float power = 1, haste = 1, speed = 1, hp, taken = 1, crit, critD = 2, area = 1, magnet, regen, dash = 1, leech, summon = 1, dur = 1, xp = 1, souls = 1, knock = 1, echo, big, hpK = 1, eventK, strength = 1, form = 1, dead = 1; public int revive, rerolls, startLevel, dashes;
        // per skill: extra damage, cooldown factor, chance to come again at once
        public float[] skD = new float[(int)Sk.Count], skC = new float[(int)Sk.Count], skE = new float[(int)Sk.Count]; public byte[] boost = new byte[(int)Sk.Count]; public bool[] fl = new bool[(int)Fl.Count]; public List<Power> powers = new List<Power>(); public List<Fu> freeFu = new List<Fu>(); public List<(Sk, int)> known = new List<(Sk, int)>();
        public Stats() { for (int i = 0; i < skC.Length; i++) skC[i] = 1; }
    }
    public class ClassDef
    {
        public string name, role, strength, dash, model, tex, skel = "kay"; public float hp, speed, crit = .08f, taken = 1, might = 1; public int color, dashes = 1; public const int Price = 15000; public Sk start => (Sk)(System.Array.IndexOf(All, this) * 6);
        public static readonly ClassDef[] All =
        {
            new ClassDef { name = "Mage", role = "Blasts crowds from a distance", strength = "Fuses spells at level 2 instead of 3", dash = "Blink: jumps ahead and leaves fire behind", model = "mage", tex = "mage", might = 2.25f, hp = 150, speed = 6.3f, color = 0x9a7cff },
            new ClassDef { name = "Knight", role = "Stands his ground up close", strength = "Takes 20% less damage and blocks a hit every 6 seconds", dash = "Shield charge: knocks everyone away", model = "knight", tex = "knight", might = 1.17f, hp = 125, speed = 5.9f, taken = .8f, color = 0x8fb8e8 },
            new ClassDef { name = "Rogue", role = "Fast, with poison and tricks", strength = "25% critical hits and faster feet", dash = "Two dashes in a row", model = "rogue", tex = "rogue", might = 2.02f, hp = 138, speed = 7f, crit = .25f, dashes = 2, color = 0x6fdc8c },
            new ClassDef { name = "Warlock", role = "Spreads curses and drains life", strength = "A demon fights for you. Spells hit 30% harder but cost health", dash = "Shadow Walk: curses everyone you pass through", model = "warlock", tex = "warlock", might = .92f, hp = 122, speed = 6.1f, color = 0xe0457a },
            new ClassDef { name = "Barbarian", role = "Throws axes and never backs off", strength = "Up to 70% more damage the lower your health is", dash = "Leap: slams the ground where you land", model = "barbarian", tex = "barbarian", might = 1.27f, hp = 125, speed = 6.2f, crit = .1f, color = 0xff9a4a },
            new ClassDef { name = "Ranger", role = "Longest range, always moving", strength = "25% more damage while you are moving", dash = "Roll: drops an exploding trap", model = "ranger", tex = "rogue", might = 1.42f, hp = 126, speed = 6.6f, crit = .12f, color = 0xa8d850 },
            new ClassDef { name = "Necromancer", role = "Raises an army of the fallen", strength = "Some enemies you kill rise and fight for you", dash = "Grave Swap: trade places with a skeleton", model = "skelmage", tex = "necro", might = 1.9f, hp = 165, taken = .9f, speed = 6f, color = 0x5fe0d8 },
            new ClassDef { name = "Paladin", role = "Holy light, hammer and shield", strength = "Hits big enemies twice as hard, and heals with every 12 defeated", dash = "Radiant Step: burns enemies and heals you", model = "paladin", tex = "paladin", might = .9f, hp = 120, speed = 5.9f, taken = .88f, color = 0xffd45a },
            new ClassDef { name = "Druid", role = "Thorns, roots and two wild shapes", strength = "Thorny skin: whoever hits you gets hurt", dash = "Wild Shape: first a wolf, next time a bear, 6 seconds each", model = "druid", tex = "druid", might = 1.45f, hp = 120, speed = 6.1f, color = 0x7ac84a },
            new ClassDef { name = "Monk", role = "Fast fists, very close", strength = "Every hit in a row makes you stronger, up to 60% more damage", dash = "Flying Kick: hits everyone in your way", model = "monk", tex = "monk", might = 1.14f, hp = 135, speed = 6.6f, taken = .88f, crit = .1f, color = 0xffb030 },
            new ClassDef { name = "Engineer", role = "Builds things that fight for him", strength = "A small robot always fights at your side", dash = "Rocket Boots: flies over enemies and burns those behind", model = "engineer", tex = "engineer", might = 2.1f, taken = .82f, hp = 141, speed = 6.1f, color = 0x5ac8e8 },
            new ClassDef { name = "Bard", role = "Music is her weapon", strength = "Every fourth attack is a high note with double damage. Friends near you hit 10% harder", dash = "Encore: an echo of you plays on and draws the enemies", model = "bard", tex = "bard", might = 1.18f, hp = 128, speed = 6.4f, color = 0xff6a9a },
        };
        public static ClassDef Of(Cls c) => All[(int)c];
    }

    public class SkillDef
    {
        public string name; public int color; public string[] text; public Cls owner; float[] extra; /// <summary>Levels that only stun, slow or reach further also say "+35% damage" on their card. The card is the rule: the number is read from it.</summary>
        public float Extra(int level) { if (extra == null) { var o = new float[6]; for (int i = 1; i <= 5; i++) { o[i] = o[i - 1]; var m = System.Text.RegularExpressions.Regex.Match(text[i - 1], @"\+(\d+)% damage"); if (i > 1 && m.Success) o[i] += int.Parse(m.Groups[1].Value) / 100f; } extra = o; } return extra[Math.Max(0, Math.Min(5, level))]; }
        static SkillDef S(string n, int c, params string[] t) => new SkillDef { name = n, color = c, text = t };
        public static readonly SkillDef[] All =
        {
            // Mage
            S("Firebolt", 0xff8a3c, "A bolt that bursts and sets enemies alight", "+1 bolt", "Bigger bursts", "+1 bolt", "Bigger bursts, faster casting"),
            S("Frost Nova", 0x7fdcff, "A ring of ice that freezes everything near you", "Wider ring", "Freezes for longer, +35% damage", "Wider ring", "Casts much faster"),
            S("Chain Lightning", 0xb9b4ff, "Lightning jumps between 4 enemies", "+2 jumps", "Longer jumps, +35% damage", "+3 jumps", "Strikes twice"),
            S("Arcane Orbs", 0xe58bff, "2 orbs circle you and batter enemies", "+1 orb, +35% damage", "Wider circle, faster", "+1 orb", "+2 orbs"),
            S("Meteor", 0xff5f4a, "A burning rock lands on the thickest crowd", "Bigger impact", "+1 meteor", "Falls more often", "+1 meteor"),
            S("Arcane Rift", 0xa04aff, "A rift drags enemies in, then bursts", "Pulls from further away", "Lasts longer", "Bigger burst", "Opens a second rift"),
            // Knight
            S("Sword Sweep", 0xcfe0ff, "A wide cut at the nearest enemies", "Longer reach", "Swings faster", "A second cut behind you", "Cuts all around you"),
            S("Shield Toss", 0x9fc4ff, "Your shield bounces between 4 enemies", "+2 bounces", "Stuns for a moment", "+3 bounces", "Throws two shields"),
            S("Ring of Blades", 0xe8f0ff, "3 swords circle you", "+1 sword", "Wider circle", "+1 sword", "+2 swords"),
            S("Ground Slam", 0xffc890, "Slams the ground: stuns and throws enemies back", "Wider slam", "Longer stun", "A second shockwave", "Slams more often"),
            S("War Banner", 0xff5a5a, "Plants a banner: you hit 25% harder near it and enemies slow down", "Wider area, and you hit 32% harder", "Burns enemies near it", "You hit 40% harder", "Heals you while you stand near it"),
            S("Ghost Charge", 0xb0d8ff, "2 ghostly knights charge across the field", "+1 knight", "They hit wider", "+1 knight", "Two charges, one after the other"),
            // Rogue
            S("Poison Daggers", 0x7fe070, "A fan of 3 daggers that poison", "+1 dagger", "Daggers pass through an enemy", "+2 daggers", "Double poison"),
            S("Smoke Bomb", 0x9ab0a8, "Enemies in the smoke slow down and miss half their blows", "Bigger cloud", "Enemies in the smoke always take critical hits", "Lasts longer", "Throws two"),
            S("Shadow Twin", 0x8a7ab0, "A shadow of you fights along for a while", "Stays longer", "Attacks faster", "Two shadows", "They leave poison where they vanish"),
            S("Caltrops", 0xc8b870, "Drops spikes behind you as you run", "More spikes", "They poison", "More spikes", "They stay twice as long"),
            S("Bouncing Star", 0xd8e0e8, "A throwing star jumps between 5 enemies", "+2 jumps", "+1 star", "+3 jumps", "+1 star"),
            S("Backstab", 0xff6a6a, "You strike the strongest enemy from the shadows: always critical", "Strikes 2 enemies", "Strikes more often", "Strikes 3 enemies", "Whoever it kills throws six knives around him"),
            // Warlock
            S("Creeping Curse", 0xe0457a, "Curses 3 enemies. When one dies, the curse jumps on", "+2 enemies", "Longer jumps", "Jumps to one more enemy", "Cursed enemies are slowed"),
            S("Life Drain", 0xff6a8a, "While the beam holds an enemy you regain 1% of your health a second", "Longer reach, +35% damage", "A second beam", "Drains faster", "Heals twice as much"),
            S("Black Flame", 0xa05aff, "A burning skull hunts an enemy and explodes", "+1 skull", "Bigger explosion", "+1 skull", "Leaves fire behind"),
            S("Hex Circle", 0xc03aa0, "A circle on the ground that slows and hurts", "Bigger circle", "Curses everyone inside", "Lasts longer", "Draws two circles"),
            S("Little Demons", 0xff7a4a, "Calls 2 small demons that explode when they fall", "+1 demon", "Bigger explosions", "+1 demon", "Calls them more often"),
            S("Dread Mark", 0xff3a5a, "Marks the strongest enemy. After 2 seconds it erupts", "Bigger eruption", "Marks 2 enemies", "Erupts sooner, +35% damage", "Marks 3 enemies"),
            // Barbarian
            S("Spinning Axes", 0xffa860, "An axe flies out and comes back", "+1 axe", "Bigger axes", "+1 axe", "+1 axe"),
            S("Earthsplitter", 0xd89a5a, "Splits the ground in a long line", "Longer line", "Stuns", "A second line", "Splits in three"),
            S("Thrown Boulder", 0xb0a090, "Throws a rock that crushes a crowd", "Bigger rock", "It rolls on after landing", "+1 boulder", "Throws more often"),
            S("Cyclone", 0xffd0a0, "You spin with both axes and hit everyone close", "Spins longer", "Wider", "Spins longer", "Pulls enemies in"),
            S("War Cry", 0xff6a3a, "Throws enemies back. You hit 30% harder for 4 seconds", "Lasts longer", "Heals 8% of your health", "Louder: reaches further", "Enemies who hear it take 25% more damage"),
            S("Iron Hooks", 0xb8c0c8, "Hooks drag 3 far enemies to you", "+2 hooks", "Stuns them, +35% damage", "+2 hooks", "Hooks explode on arrival"),
            // Ranger
            S("Crossbow Bolts", 0xc8e070, "A long shot that goes through 3 enemies", "Goes through 2 more", "+1 bolt", "Shoots faster", "+1 bolt"),
            S("Arrow Rain", 0xe0d090, "Arrows rain on a crowd", "Bigger area", "Rains longer", "Slows enemies", "Rains in two places"),
            S("Explosive Traps", 0xff8a3a, "Lays a trap that explodes", "Bigger explosions", "+1 trap", "They freeze", "+1 trap"),
            S("Ballista", 0xc09060, "Builds a ballista that shoots for you", "Shoots faster", "Lasts longer", "Bolts explode", "Builds two"),
            S("Splitting Arrow", 0x90e0a0, "An arrow that splits in 4 when it hits", "Splits in 6", "+1 arrow", "Splinters go through an enemy", "+1 arrow"),
            S("Hawk", 0xf0c070, "A hawk dives at enemies near you", "Dives faster", "Hits everyone around its target", "A second hawk", "Marked enemies take 25% more damage"),
            // Necromancer
            S("Bone Spikes", 0xe6dcc0, "A line of spikes bursts from the ground", "Longer line", "Bursts more often", "+1 line", "+1 line"),
            S("Bone Circle", 0xf0ead0, "3 bones circle you and batter enemies", "+1 bone", "Wider circle, faster", "+1 bone", "+2 bones"),
            S("Bursting Corpses", 0xff8a7a, "Some enemies explode when they die", "More often", "Bigger explosions", "More often", "Every explosion heals you a little"),
            S("Wailing Spirits", 0x8af0e0, "2 spirits fly out and hunt enemies", "+1 spirit", "They pass through more enemies", "+1 spirit", "+2 spirits"),
            S("Grave Mist", 0x7ab890, "Poison mist surrounds you", "Wider mist", "Slows enemies", "Wider mist", "Poison bites twice as fast"),
            S("Bone Golem", 0xc8d0b8, "A golem of bones fights for you", "Tougher golem", "Its blows shake the ground", "Tougher golem", "Two golems"),
            // Paladin
            S("Circling Hammers", 0xffd45a, "A holy hammer spirals out from you", "+1 hammer", "Spirals further", "+1 hammer", "+1 hammer"),
            S("Hallowed Ground", 0xfff0a0, "The ground around you burns with light", "Wider", "Heals you slowly", "Wider", "Burns twice as fast"),
            S("Falling Hammer", 0xffe08a, "A great hammer falls from the sky and stuns", "Bigger impact", "Falls more often", "+1 hammer", "Longer stun, +35% damage"),
            S("Sun Shield", 0xffc85a, "Light stops one hit, then bursts", "Bigger burst", "Returns faster", "Burst heals you", "Holds two hits"),
            S("Sun Lance", 0xfff8d0, "A beam of light cuts through a whole line", "Wider beam", "Sets enemies alight", "A second beam", "Shines more often"),
            S("Seraph Feathers", 0xfff0d8, "4 golden feathers seek out enemies", "+2 feathers", "Each hit heals you a little", "+2 feathers", "+4 feathers"),
            // Druid
            S("Thorn Whip", 0x8ad84a, "A thorny vine lashes the nearest enemies in a line", "Longer vine", "The thorns poison", "A second vine behind you", "Lashes faster"),
            S("Grasping Roots", 0xb08a50, "Roots hold a crowd in place and hurt it", "Wider roots", "They hold for longer", "Roots in two places", "They hurt twice as fast"),
            S("Biting Flowers", 0xff7ab0, "A big flower grows and bites everyone near it", "Bites faster", "Bites further", "+1 flower", "Every bite heals you a little"),
            S("Bee Swarm", 0xffd040, "Bees fly from enemy to enemy and sting", "They sting 3 more enemies", "+1 swarm", "Stings slow down, +35% damage", "+1 swarm"),
            S("Falling Tree", 0x6ab86a, "A tree falls and crushes a long line", "Taller tree", "Stuns, +35% damage", "+1 tree", "Falls more often"),
            S("Warm Rain", 0x7ac8ff, "A rain cloud that heals you and your friends and slows enemies", "Rains longer", "The rain hurts enemies more", "Wider cloud", "Heals twice as much"),
            // Monk
            S("Rapid Fists", 0xffc860, "Very fast punches at the nearest enemies", "Longer reach", "Punches faster", "Hits wider", "Punches with both fists"),
            S("Whirling Kick", 0xff8a4a, "Kicks everyone around you and pushes them away", "Wider kick", "Stuns for a moment", "Wider kick", "Kicks more often"),
            S("Far Fist", 0xffe070, "A punch so strong that it flies on through a whole line", "Bigger fist", "+1 fist", "Flies further", "+1 fist"),
            S("Temple Bell", 0xe8b040, "A golden bell falls. Its ringing stuns in growing circles", "Wider circles", "Rings for longer", "+1 bell", "Rings faster"),
            S("Mirror Steps", 0xffd8a0, "You strike 5 enemies in a flash", "+2 enemies", "Stuns them, +35% damage", "+3 enemies", "Strikes more often"),
            S("Deep Breath", 0x9ae8d0, "Heals you a little, and your next 8 hits are critical", "+4 critical hits", "Heals more", "+6 critical hits", "Breathes more often"),
            // Engineer
            S("Rivet Gun", 0xffa860, "Shoots hot rivets very fast. They pass through an enemy", "+1 rivet", "They pass through 2 more enemies", "+1 rivet", "Shoots faster"),
            S("Gun Tower", 0xe06a4a, "Builds a tower that shoots", "Shoots faster", "Builds two", "Its shots go through 2 more enemies", "Builds three"),
            S("Jumping Mines", 0xff6a4a, "Lays 3 mines that jump at enemies and explode", "+1 mine", "Bigger explosions", "+1 mine", "They stun, +35% damage"),
            S("Lightning Coil", 0x7ae0ff, "A coil that shocks and slows everyone near it", "Reaches further", "Lasts longer", "Shocks more enemies at once", "Builds a second coil"),
            S("Rolling Saw", 0xc8d0d8, "A saw blade rolls through the crowd and turns back", "Bigger blade", "+1 saw", "Rolls further", "+1 saw"),
            S("Steam Blast", 0xe0e8f0, "Hot steam burns enemies close to you and throws them back", "Wider blast", "Burns hotter", "Wider blast", "Blasts more often"),
            // Bard
            S("Flying Notes", 0xffd86a, "A note flies out and bounces between 4 enemies", "+2 bounces", "+1 note", "+2 bounces", "+1 note"),
            S("Power Chord", 0xff7ab8, "A wide wave of sound that hurts and pushes", "Wider wave", "Stuns for a moment, +35% damage", "A second wave behind you", "Plays faster"),
            S("Drum Roll", 0xd88a4a, "3 great drums fall one after the other on the crowd", "Bigger drums", "+1 drum", "They stun, +35% damage", "+1 drum"),
            S("Wild Dance", 0xc08aff, "Enemies must dance and hit each other", "Infects a wider crowd", "They dance longer, +25% damage", "Dancers hit harder, +25% damage", "Calls to dance more often"),
            S("Lullaby", 0x8ab8ff, "Enemies near you fall asleep. The first hit on a sleeper hurts double, and his cry hurts those around him", "Reaches further, +35% damage", "They sleep longer, +35% damage", "The first hit hurts four times as much", "Sings more often, +35% damage"),
            S("Heroes' Song", 0x8af0b0, "You and your friends run and attack faster for 5 seconds, and heal a little", "Lasts longer, and everyone hits 10% harder", "Heals more", "Everyone hits 25% harder", "Sings more often"),
        };
        static SkillDef() { for (int i = 0; i < All.Length; i++) All[i].owner = (Cls)(i / 6); }
        public static SkillDef Of(Sk s) => All[(int)s];
    }

    public class FusionDef
    {
        public string name, text; public int color; public Sk a, b; public Cls owner;
        static FusionDef F(string n, Sk a, Sk b, int c, string t) => new FusionDef { name = n, a = a, b = b, color = c, text = t };
        public static readonly FusionDef[] All =
        {
            F("Sunfire Orbs", Sk.Fire, Sk.Orbs, 0xffc14a, "Your orbs burn. Every hit explodes in flame"), F("Shatterstorm", Sk.Frost, Sk.Chain, 0xa8f0ff, "Frozen enemies burst into flying ice when they die"), F("Comet", Sk.Frost, Sk.Meteor, 0x8fc8ff, "Meteors become ice comets that freeze everything they hit"),
            F("Steel Tempest", Sk.Sword, Sk.Blades, 0xe8f0ff, "Every cut throws your circling swords outward"), F("Rebound Quake", Sk.Toss, Sk.Slam, 0xffd0a0, "The shield shakes the ground at every bounce"), F("Last Stand", Sk.Banner, Sk.Lance, 0xc0d0ff, "Ghostly knights also charge out from your banner, in every direction"),
            F("Venom Garden", Sk.Daggers, Sk.Caltrops, 0x9fe04a, "Caltrops burst into poison clouds"), F("Thousand Cuts", Sk.Twin, Sk.Star, 0xc8b8e8, "Your shadows throw bouncing stars too"), F("Vanishing Act", Sk.Smoke, Sk.Backstab, 0xd0a0b0, "You backstab everyone standing in your smoke"),
            F("Hellfire Plague", Sk.Curse, Sk.Flame, 0xff5a3a, "Cursed enemies explode in fire when they die"), F("Soul Harvest", Sk.Drain, Sk.Dread, 0xff7a9a, "Marks heal you, and jump to a new enemy after erupting"), F("Open Gate", Sk.Hex, Sk.Imps, 0xff6a5a, "Little demons keep climbing out of your hex circles"),
            F("Storm of Axes", Sk.Axes, Sk.Cyclone, 0xffc080, "While you spin, axes fly in every direction"), F("Earthbreaker", Sk.Split, Sk.Boulder, 0xff7a3a, "Boulders split the ground four ways where they land"), F("No Escape", Sk.Cry, Sk.Hooks, 0xffa07a, "Your cry pulls everyone in and stuns them"),
            F("Storm Volley", Sk.Bolts, Sk.Splinter, 0xd0f0a0, "Crossbow bolts split too"), F("Minefield", Sk.Rain, Sk.Traps, 0xffb060, "Arrow Rain leaves traps behind"), F("Hunting Party", Sk.Ballista, Sk.Hawk, 0xf0d090, "The ballista always shoots what your hawk hit, twice as hard"),
            F("Bone Prison", Sk.Bones, Sk.Ring, 0xf0ead0, "Spikes also burst in a ring around you"), F("Haunting", Sk.Spirits, Sk.Mist, 0x8ae0c0, "Spirits keep rising out of your mist"), F("Legion of Graves", Sk.Burst, Sk.Golem, 0x5fe0d8, "Your army is twice as large, and skeletons explode when they fall"),
            F("Dawnfall", Sk.Hallow, Sk.SkyHammer, 0xfff0a0, "Falling hammers leave burning holy ground"), F("Hammer of the Sun", Sk.Hammers, Sk.SunLance, 0xffe070, "Hammers fire a ray of light at what they hit"), F("Archangel", Sk.SunShield, Sk.Feathers, 0xffffff, "When your shield bursts, 14 feathers fly out"),
            F("Hungry Garden", Sk.Roots, Sk.Flower, 0xff9ac0, "A biting flower grows from every patch of roots"), F("The Queen's Nest", Sk.Bees, Sk.Tree, 0xffd860, "Bees fly out of every fallen tree"), F("Thorn Season", Sk.Whip, Sk.Shower, 0x9af07a, "Vines lash out of the rain in every direction"),
            F("Storm of Fists", Sk.Fists, Sk.FarFist, 0xffe08a, "Every punch flies far"), F("Struck Bell", Sk.Kick, Sk.Bell, 0xffb860, "Every kick makes your bells ring again"), F("One Breath", Sk.Steps, Sk.Breath, 0xb0f0d8, "While your hits are critical, you strike twice as many enemies in a flash"),
            F("Storm Fortress", Sk.Tower, Sk.Coil, 0x8ae8ff, "Lightning runs between you and your towers and burns whoever crosses it"), F("Rivet Rain", Sk.Rivets, Sk.Mines, 0xffb070, "Every mine also shoots rivets in all directions"), F("Steam Saws", Sk.Saw, Sk.Steam, 0xe8f0f8, "Saws leave a trail of hot steam"),
            F("Grand Ball", Sk.Notes, Sk.Dance, 0xffb0e0, "Dancing enemies throw notes around them"), F("Thunder Band", Sk.Chord, Sk.Drums, 0xffa060, "Every drum sends out a Power Chord"), F("Sweet Dreams", Sk.Lullaby, Sk.Song, 0xa8d8ff, "Every sleeper you defeat heals you and your friends"),
        };
        static FusionDef() { for (int i = 0; i < All.Length; i++) All[i].owner = (Cls)(i / 3); }
    }

    /// <summary>Five talents per hero, up to rank 5.</summary>
    public class TalentDef
    {
        public string name, text, icon; public Action<Stats> add;
        static TalentDef T(string n, string t, string i, Action<Stats> a) => new TalentDef { name = n, text = t, icon = i, add = a };
        public static readonly TalentDef[][] All =
        {
            new[] { T("Deep Study", "+12% damage", "power", s => s.power += .12f), T("Quick Tongue", "Spells come 8% faster", "haste", s => s.haste *= .92f), T("Wide Magic", "+10% area", "area", s => s.area += .1f), T("Robe of Wards", "+18 health and 4% less damage taken", "heart", s => { s.hp += 18; s.taken *= .96f; }), T("Curious Mind", "+8% experience, and gems come from further away", "magnet", s => { s.xp += .08f; s.magnet += .9f; }) },
            new[] { T("Heavy Blows", "+10% damage and stronger pushes", "power", s => { s.power += .1f; s.knock += .15f; }), T("Plate Armour", "7% less damage taken", "armour", s => s.taken *= .93f), T("Oath of Steel", "+28 health", "heart", s => s.hp += 28), T("Drill", "Attacks come 7% faster", "haste", s => s.haste *= .93f), T("Forced March", "+6% speed, and dash returns 8% faster", "speed", s => { s.speed += .06f; s.dash *= .92f; }) },
            new[] { T("Sharp Edges", "+6% critical chance", "crit", s => s.crit += .06f), T("Cruel Aim", "Critical hits deal 25% more", "power", s => s.critD += .25f), T("Light Feet", "+7% speed", "speed", s => s.speed += .07f), T("Nimble Hands", "Attacks come 9% faster", "haste", s => s.haste *= .91f), T("Slippery", "Dash returns 14% faster, +10 health", "dash", s => { s.dash *= .86f; s.hp += 10; }) },
            new[] { T("Dark Bargain", "+14% damage, but -5 health", "power", s => { s.power += .14f; s.hp -= 5; }), T("Blood Tithe", "Every 100 direct hits heal 1 health", "leech", s => s.leech += .01f), T("Lasting Torment", "Effects and zones last 12% longer", "area", s => s.dur += .12f), T("Master of Demons", "Demons hit 20% harder", "summon", s => s.summon += .2f), T("Thick Skin", "+20 health", "heart", s => s.hp += 20) },
            new[] { T("Raw Strength", "+12% damage", "power", s => s.power += .12f), T("Big Bones", "+30 health", "heart", s => s.hp += 30), T("Blood Thirst", "Every 100 direct hits heal 1 health", "leech", s => s.leech += .01f), T("Restless", "Attacks come 7% faster", "haste", s => s.haste *= .93f), T("Long Arms", "+9% area", "area", s => s.area += .09f) },
            new[] { T("Steady Eye", "+11% damage", "power", s => s.power += .11f), T("Hunter's Instinct", "+5% critical chance", "crit", s => s.crit += .05f), T("Trail Boots", "+6% speed", "speed", s => s.speed += .06f), T("Quick Reload", "Attacks come 8% faster", "haste", s => s.haste *= .92f), T("Forager", "+12 health, regain 0.2 health a second", "heart", s => { s.hp += 12; s.regen += .2f; }) },
            new[] { T("Grave Lore", "+11% damage", "power", s => s.power += .11f), T("Army of One", "Raised dead hit 22% harder", "summon", s => s.summon += .22f), T("Cold Hands", "Spells come 7% faster", "haste", s => s.haste *= .93f), T("Undying", "+16 health, regain 0.25 health a second", "heart", s => { s.hp += 16; s.regen += .25f; }), T("Lingering Dead", "Effects and raised dead last 14% longer", "area", s => s.dur += .14f) },
            new[] { T("Righteous Fury", "+11% damage", "power", s => s.power += .11f), T("Blessed Armour", "6% less damage taken", "armour", s => s.taken *= .94f), T("Inner Light", "Regain 0.4 health a second", "leech", s => s.regen += .4f), T("Wide Halo", "+9% area", "area", s => s.area += .09f), T("Vow of Haste", "Attacks come 7% faster", "haste", s => s.haste *= .93f) },
            new[] { T("Green Thumb", "+11% damage", "power", s => s.power += .11f), T("Wild Heart", "Your animals hit 18% harder and stay 10% longer", "summon", s => { s.summon += .18f; s.form += .1f; }), T("Thick Bark", "+22 health and 3% less damage taken", "heart", s => { s.hp += 22; s.taken *= .97f; }), T("Quick Spring", "Attacks come 7% faster", "haste", s => s.haste *= .93f), T("Restless Paws", "Dash returns 12% faster", "dash", s => s.dash *= .88f) },
            new[] { T("Hard Knuckles", "+11% damage", "power", s => s.power += .11f), T("Sharp Eye", "+6% critical chance", "crit", s => s.crit += .06f), T("Empty Mind", "Attacks come 7% faster", "haste", s => s.haste *= .93f), T("Iron Belly", "+18 health and 4% less damage taken", "heart", s => { s.hp += 18; s.taken *= .96f; }), T("Light Sandals", "+6% speed, and dash returns 8% faster", "speed", s => { s.speed += .06f; s.dash *= .92f; }) },
            new[] { T("Better Steel", "+11% damage", "power", s => s.power += .11f), T("Fine Gears", "Your robot and towers hit 20% harder", "summon", s => s.summon += .2f), T("Oiled Hands", "Attacks come 8% faster", "haste", s => s.haste *= .92f), T("Long Fuse", "What you build lasts 12% longer", "area", s => s.dur += .12f), T("Leather Apron", "+20 health", "heart", s => s.hp += 20) },
            new[] { T("Loud Voice", "+11% damage", "power", s => s.power += .11f), T("Quick Fingers", "Attacks come 8% faster", "haste", s => s.haste *= .92f), T("Great Hall", "+10% area", "area", s => s.area += .1f), T("Stage Boots", "+7% speed", "speed", s => s.speed += .07f), T("Applause", "+16 health, regain 0.25 health a second", "heart", s => { s.hp += 16; s.regen += .25f; }) },
        };
    }

    public class EnemyDef
    {
        public string name; public float hp, sp, dmg, r, sc, reach, wind, kb, range; public int xp; public bool fly, big, boss, mini, lob, boom; public float chill, run; public int spread = 1; public string[] pool; public string skel = "kay", mesh, tex; public int glow, rim = 0x4a3a78;
        public float[] dur = new float[(int)Cl.Count], foot = new float[(int)Cl.Count]; public string[] clips;
        const string Slice = "1H_Melee_Attack_Slice_Diagonal", Chop = "1H_Melee_Attack_Chop", Chop2 = "2H_Melee_Attack_Chop", Up = "Spawn_Ground_Skeletons", Bones = "Death_C_Skeletons", I = "Idle_Combat", H = "Hit_A", D = "Death_A";
        static string[] Boss(string walk, string atk) => new[] { walk, "Spawn_Ground", D, H, atk, I, "Spellcast_Raise", "Spellcast_Long", "Spellcast_Summon" };
        public static readonly EnemyDef[] All =
        {
            new EnemyDef { name = "Skeleton", hp = 13, sp = 3.4f, dmg = 8, r = .55f, sc = .92f, xp = 1, reach = 1.7f, wind = .42f, kb = 1, mesh = "minion", tex = "skeleton", glow = 0xffc23a, clips = new[] { "Running_A", Up, Bones, H, Chop, I } },
            new EnemyDef { name = "Bone Runner", hp = 9, sp = 5.2f, dmg = 7, r = .5f, sc = .88f, xp = 1, reach = 1.7f, wind = .3f, kb = 1.2f, mesh = "skelrogue", tex = "skeleton", glow = 0xff4a3a, rim = 0x6a2a58, clips = new[] { "Running_C", Up, Bones, H, Slice, I } },
            new EnemyDef { name = "Bone Brute", hp = 80, sp = 3.4f, dmg = 20, r = .95f, sc = 1.5f, xp = 6, reach = 2.8f, wind = .62f, kb = .25f, big = true, mesh = "warrior", tex = "skeleton", glow = 0xff7a2a, clips = new[] { "Running_A", Up, D, H, Chop2, I } },
            new EnemyDef { name = "Wraith", hp = 26, sp = 4.3f, dmg = 11, r = .7f, sc = .8f, xp = 2, reach = 1.9f, wind = .35f, kb = .8f, fly = true, skel = "wraith", mesh = "wraith", tex = "atlas", glow = 0x9affc8, rim = 0x3a9a88, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle" } },
            new EnemyDef { name = "The Grave Caller", hp = 1, sp = 2.4f, dmg = 26, r = 1.8f, sc = 2.7f, reach = 4.4f, wind = .7f, boss = true, mesh = "skelmage", tex = "skeleton", glow = 0x7dff9a, rim = 0x3f9a70, clips = Boss("Walking_A", Chop2) },
            new EnemyDef { name = "Bone Archer", hp = 14, sp = 3.2f, dmg = 9, r = .55f, sc = .92f, xp = 2, reach = 1.6f, wind = .55f, kb = 1, range = 9.5f, mesh = "archer", tex = "skeleton", glow = 0x8affff, clips = new[] { "Running_A", Up, Bones, H, "1H_Ranged_Shoot", I } },
            new EnemyDef { name = "Bone Mage", hp = 34, sp = 2.8f, dmg = 15, r = .6f, sc = 1.05f, xp = 4, reach = 1.6f, wind = .8f, kb = .7f, range = 11f, mesh = "skelmage", tex = "skeleton", glow = 0xd08aff, rim = 0x7a3a98, clips = new[] { "Running_A", Up, Bones, H, "Spellcast_Raise", I } },
            new EnemyDef { name = "Frost Raider", hp = 95, sp = 3.9f, dmg = 22, r = .9f, sc = 1.42f, xp = 7, reach = 2.7f, wind = .5f, kb = .25f, big = true, mesh = "barbarian", tex = "raider", rim = 0x5a9ad8, clips = new[] { "Running_A", "Spawn_Ground", D, H, "Dualwield_Melee_Attack_Chop", I } },
            new EnemyDef { name = "Cinder Knight", hp = 120, sp = 3.6f, dmg = 25, r = .9f, sc = 1.4f, xp = 8, reach = 2.8f, wind = .55f, kb = .2f, big = true, mesh = "knight", tex = "cinder", rim = 0xc84a14, clips = new[] { "Running_A", "Spawn_Ground", D, H, "1H_Melee_Attack_Slice_Horizontal", I } },
            new EnemyDef { name = "The Winter King", hp = 1.15f, sp = 3f, dmg = 30, r = 1.7f, sc = 2.6f, reach = 4.4f, wind = .7f, boss = true, mesh = "warrior", tex = "skelice", glow = 0x7ae8ff, rim = 0x4a9ae0, clips = Boss("Walking_A", Chop2) },
            new EnemyDef { name = "The Forge Lord", hp = 1.35f, sp = 2.9f, dmg = 34, r = 1.7f, sc = 2.6f, reach = 4.6f, wind = .7f, boss = true, mesh = "forgelord", tex = "cinder", rim = 0xff5a14, clips = Boss("Walking_A", Chop2) },
            new EnemyDef { name = "Grave Robber", hp = 260, sp = 5.6f, dmg = 0, r = .6f, sc = 1.1f, xp = 25, reach = 0, wind = 1, kb = .3f, mesh = "skelrogue", tex = "skeleton", glow = 0xffd23a, rim = 0xd8a020, clips = new[] { "Running_C", Up, Bones, H, Slice, I } },
            new EnemyDef { name = "Ice Imp", hp = 11, sp = 4.6f, dmg = 7, r = .5f, sc = .42f, xp = 1, reach = 1.6f, wind = .35f, kb = 1.2f, chill = 1.3f, run = 5, skel = "imp", mesh = "imp", tex = "atlas", rim = 0x5ab8ff, clips = new[] { "Run", "Jump", "Death", "HitReact", "Punch", "Idle" } },
            new EnemyDef { name = "Yeti", hp = 105, sp = 3.1f, dmg = 20, r = .95f, sc = .95f, xp = 8, reach = 2.6f, wind = .55f, kb = .2f, range = 10, big = true, lob = true, run = 5, skel = "yeti", mesh = "yeti", tex = "atlas", rim = 0x9ad8ff, clips = new[] { "Run", "Jump", "Death", "HitReact", "Weapon", "Idle" } },
            new EnemyDef { name = "Fire Cultist", hp = 16, sp = 5, dmg = 20, r = .5f, sc = .46f, xp = 2, reach = 1.9f, wind = .55f, kb = 1, boom = true, run = 5, skel = "tribal", mesh = "tribal", tex = "atlas", rim = 0xff6a1a, clips = new[] { "Run", "Jump", "Death", "HitReact", "Jump", "Idle" } },
            new EnemyDef { name = "Ember Drake", hp = 40, sp = 3.9f, dmg = 12, r = .75f, sc = .62f, xp = 4, reach = 1.9f, wind = .5f, kb = .7f, range = 10, spread = 3, fly = true, skel = "drake", mesh = "drake", tex = "atlas", rim = 0xff8a30, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Headbutt", "Flying_Idle" } },
            new EnemyDef { name = "Old Bonebreaker", hp = 1500, sp = 3, dmg = 22, r = 1.4f, sc = 2.1f, reach = 3.6f, wind = .7f, boss = true, mini = true, pool = new[] { "charge", "wave", "lines" }, mesh = "warrior", tex = "skeleton", glow = 0xff5a2a, rim = 0xc88a3a, clips = Boss("Walking_A", Chop2) },
            new EnemyDef { name = "The Howling Shade", hp = 1400, sp = 3.6f, dmg = 22, r = 1.3f, sc = 1.75f, reach = 3.6f, wind = .6f, boss = true, mini = true, fly = true, pool = new[] { "bullets", "ring", "charge" }, skel = "wraith", mesh = "wraith", tex = "atlas", glow = 0x9affc8, rim = 0x4ac0a0, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle", "Punch", "Punch", "Punch" } },
            new EnemyDef { name = "Hoarfang", hp = 1600, sp = 3.2f, dmg = 24, r = 1.5f, sc = 1.7f, reach = 3.6f, wind = .6f, boss = true, mini = true, run = 5, pool = new[] { "rain", "charge", "wave" }, skel = "yeti", mesh = "yeti", tex = "atlas", rim = 0x9ad8ff, clips = new[] { "Run", "Jump", "Death", "HitReact", "Weapon", "Idle", "Wave", "Wave", "Wave" } },
            new EnemyDef { name = "The Frost Thane", hp = 1650, sp = 3.2f, dmg = 24, r = 1.3f, sc = 2.1f, reach = 3.6f, wind = .6f, boss = true, mini = true, pool = new[] { "lines", "charge", "ring" }, mesh = "barbarian", tex = "raider", rim = 0x5ab0ff, clips = Boss("Walking_A", "Dualwield_Melee_Attack_Chop") },
            new EnemyDef { name = "Mother of Cinders", hp = 1700, sp = 3.4f, dmg = 25, r = 1.4f, sc = 1.55f, reach = 3.6f, wind = .6f, boss = true, mini = true, fly = true, pool = new[] { "bullets", "lava", "charge" }, skel = "drake", mesh = "drake", tex = "atlas", rim = 0xff7a20, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Headbutt", "Flying_Idle", "Headbutt", "Headbutt", "Headbutt" } },
            new EnemyDef { name = "Ironmask", hp = 1750, sp = 3.1f, dmg = 26, r = 1.3f, sc = 2.1f, reach = 3.6f, wind = .6f, boss = true, mini = true, pool = new[] { "cross", "charge", "wave" }, mesh = "knight", tex = "cinder", rim = 0xff5a14, clips = Boss("Walking_A", Chop2) },
            new EnemyDef { name = "The First Mage", hp = 1.7f, sp = 2.8f, dmg = 34, r = 1.5f, sc = 2, reach = 4.4f, wind = .7f, boss = true, mesh = "mage", tex = "first", rim = 0xb48aff, clips = Boss("Walking_A", "2H_Melee_Attack_Slice") },
            // the tower. New enemies only at the end: saved numbers know them by their place, and there is room for 127
            new EnemyDef { name = "Ghost Apprentice", hp = 13, sp = 4.6f, dmg = 8, r = .55f, sc = .74f, xp = 1, reach = 1.8f, wind = .38f, kb = 1.2f, fly = true, skel = "ghost", mesh = "ghost", tex = "ghost0", glow = 0x8ac4ff, rim = 0x4a7ad0, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle" } },
            new EnemyDef { name = "Empty Armour", hp = 145, sp = 3.7f, dmg = 27, r = .9f, sc = 1.42f, xp = 9, reach = 2.8f, wind = .55f, kb = .2f, big = true, mesh = "hollow", tex = "hollow", glow = 0x5ac0ff, rim = 0x4a5ad8, clips = new[] { "Running_A", "Spawn_Ground", D, H, "1H_Melee_Attack_Slice_Horizontal", I } },
            new EnemyDef { name = "The Dark Teacher", hp = 1800, sp = 3.5f, dmg = 26, r = 1.3f, sc = 1.5f, reach = 3.6f, wind = .6f, boss = true, mini = true, fly = true, pool = new[] { "vanish", "point", "class", "pages" }, skel = "teacher", mesh = "teacher", tex = "teacher", glow = 0xff5a86, rim = 0xa070ff, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle", "Cast", "Vanish", "Point" } },
            new EnemyDef { name = "The Hollow Captain", hp = 1850, sp = 3.2f, dmg = 27, r = 1.35f, sc = 2.15f, reach = 3.6f, wind = .6f, boss = true, mini = true, pool = new[] { "sweep", "flame", "rally", "wave" }, mesh = "captain", tex = "captain", glow = 0x3a9aff, rim = 0x3a6aff, clips = Boss("Walking_A", "2H_Melee_Attack_Slice") },
            new EnemyDef { name = "The Runaway", hp = 1.5f, sp = 3, dmg = 36, r = 1.6f, sc = 2.45f, reach = 4.6f, wind = .7f, boss = true, mesh = "runaway", tex = "runaway", glow = 0xffd070, rim = 0x6a8aff, clips = Boss("Walking_A", "Spellcast_Shoot") },
            // the harbour
            new EnemyDef { name = "Drowned Sailor", hp = 165, sp = 3.8f, dmg = 29, r = .9f, sc = 1.42f, xp = 10, reach = 2.8f, wind = .55f, kb = .2f, big = true, mesh = "sailor", tex = "sailor", glow = 0x7af4ff, rim = 0x2f8a80, clips = new[] { "Running_A", Up, D, H, "1H_Melee_Attack_Slice_Horizontal", I } },
            new EnemyDef { name = "Lantern Crab", hp = 14, sp = 4.7f, dmg = 8, r = .55f, sc = .66f, xp = 1, reach = 1.7f, wind = .4f, kb = 1.1f, run = 6.5f, skel = "crab", mesh = "crab", tex = "props6", glow = 0xffb040, rim = 0x8a4a2a, clips = new[] { "Scuttle", "Dig", "Flip", "HitReact", "Snap", "Idle" } },
            new EnemyDef { name = "Fog Ghost", hp = 46, sp = 3.6f, dmg = 14, r = .7f, sc = .8f, xp = 4, reach = 1.9f, wind = .5f, kb = .8f, range = 10.5f, fly = true, skel = "wraith", mesh = "fog", tex = "sailor", glow = 0x9ae4ff, rim = 0x4a9ac0, clips = new[] { "Fast_Flying", "Flying_Idle", "Death", "HitReact", "Punch", "Flying_Idle" } },
            new EnemyDef { name = "The Harbour Master", hp = 1950, sp = 3.2f, dmg = 28, r = 1.35f, sc = 2.1f, reach = 3.6f, wind = .6f, boss = true, mini = true, pool = new[] { "anchor", "throw", "crew", "wave" }, mesh = "master", tex = "master", glow = 0x7af4ff, rim = 0x3a9aa0, clips = Boss("Walking_A", "2H_Melee_Attack_Slice") },
            new EnemyDef { name = "Old Lanternback", hp = 2000, sp = 3.6f, dmg = 28, r = 1.6f, sc = 2, reach = 3.8f, wind = .6f, boss = true, mini = true, run = 6.5f, pool = new[] { "beam", "bubbles", "charge", "pinch" }, skel = "crab", mesh = "lanternback", tex = "props6", glow = 0xffd070, rim = 0x3a9ab0, clips = new[] { "Scuttle", "Dig", "Flip", "HitReact", "Snap", "Idle", "Raise", "Shine", "Raise" } },
            new EnemyDef { name = "The Ferrywoman", hp = 1.65f, sp = 3, dmg = 38, r = 1.6f, sc = 2.4f, reach = 4.6f, wind = .7f, boss = true, mesh = "ferry", tex = "ferry", glow = 0x8af4ff, rim = 0x3ac0d0, clips = Boss("Walking_A", "2H_Melee_Attack_Slice") },
        };
        public static EnemyDef Of(Ty t) => All[(int)t];
    }

    public class MapDef
    {
        public string name, text; public Ty boss, elite; public Ty[] minis; public string tex; public float hp = 1, dmg = 1, souls = 1; public int glow;
        public static readonly MapDef[] All =
        {
            new MapDef { name = "The Old Graveyard", text = "Where the dead first woke. Home of the Grave Caller.", boss = Ty.Caller, elite = Ty.Warrior, minis = new[] { Ty.Breaker, Ty.Shade }, tex = "skeleton", glow = 0xffc23a },
            new MapDef { name = "Frosthollow Village", text = "Snowed in and silent. Frost Raiders, yetis and ice imps roam here.", boss = Ty.King, elite = Ty.Raider, minis = new[] { Ty.Fang, Ty.Thane }, tex = "skeleton", hp = 1.22f, dmg = 1.1f, souls = 1.35f, glow = 0x7ae8ff },
            new MapDef { name = "The Ember Forge", text = "The fires never went out. Cinder Knights, fire cultists and drakes live here.", boss = Ty.Forge, elite = Ty.Cinder, minis = new[] { Ty.Mask, Ty.Mother }, tex = "skeleton", hp = 1.45f, dmg = 1.2f, souls = 1.75f, glow = 0xff7a2a },
            new MapDef { name = "The First Mage's Tower", text = "Here the lessons never ended. Ghost apprentices and empty armour fill the halls.", boss = Ty.Runaway, elite = Ty.Armour, minis = new[] { Ty.Teacher, Ty.Captain }, tex = "skeleton", hp = 1.7f, dmg = 1.3f, souls = 2.2f, glow = 0x8ad0ff },
            new MapDef { name = "The Last Ferry", text = "The dead wait on the old piers for a boat that does not come. Drowned sailors, lantern crabs and fog ghosts.", boss = Ty.Ferry, elite = Ty.Sailor, minis = new[] { Ty.Master, Ty.Beacon }, tex = "skeleton", hp = 1.95f, dmg = 1.38f, souls = 2.7f, glow = 0x5affe0 },
        };
    }

    public class LevelDef
    {
        public string name, text; public float hp, dmg, speed, count, souls; public int color;
        public static readonly LevelDef[] All =
        {
            new LevelDef { name = "Grim", text = "Hard from the start", hp = 1, dmg = 1, speed = 1, count = 1, souls = 1, color = 0x9fd08a },
            new LevelDef { name = "Cruel", text = "Tougher and faster", hp = 1.35f, dmg = 1.2f, speed = 1.04f, count = 1.1f, souls = 1.6f, color = 0xf0c85a },
            new LevelDef { name = "Nightmare", text = "Bosses barely rest between attacks", hp = 1.85f, dmg = 1.42f, speed = 1.08f, count = 1.15f, souls = 2.4f, color = 0xff8a4a },
            new LevelDef { name = "Torment", text = "Every mistake hurts", hp = 2.5f, dmg = 1.7f, speed = 1.12f, count = 1.2f, souls = 3.6f, color = 0xff4a4a },
            new LevelDef { name = "Oblivion", text = "Nobody is meant to win this", hp = 3.5f, dmg = 2f, speed = 1.16f, count = 1.25f, souls = 5.5f, color = 0xc05aff },
        };
    }

    public static class Abyss
    {
        public static readonly string[] Rules = { "Mini-bosses come in pairs", "Big enemies explode when they die", "The boss has a third phase", "You heal only half as much", "Twice as many archers and mages", "They surround you more often" };
        /// <summary>The five difficulties, then Abyss 1, 2, 3 and on without end.</summary>
        public static LevelDef Level(int d) { if (d < 5) return LevelDef.All[d]; int n = d - 4; var o = LevelDef.All[4]; return new LevelDef { name = "Abyss " + n, text = Rule(n), hp = o.hp * (float)Math.Pow(1.15, n), dmg = o.dmg * (float)Math.Pow(1.08, n), speed = Math.Min(1.35f, o.speed + n * .01f), count = o.count, souls = o.souls * (float)Math.Pow(1.1, n), color = 0xff3a7a }; }
        public static string Rule(int n) { int k = n / 5; return k == 0 ? "No end from here on" : k <= Rules.Length && n % 5 == 0 ? "New: " + Rules[k - 1] : k >= Rules.Length ? "All six dark rules" : k == 1 ? "1 dark rule: " + Rules[0] : k + " dark rules, latest: " + Rules[k - 1]; }
    }

    public class UpgradeDef
    {
        public string name, text, icon; public int max, cost; public float grow; public Action<Stats> add;
        static UpgradeDef U(string n, string t, string i, int m, int c, float g, Action<Stats> a) => new UpgradeDef { name = n, text = t, icon = i, max = m, cost = c, grow = g, add = a };
        public static readonly UpgradeDef[] All =
        {
            U("Might", "+5% damage", "power", 10, 40, 2.0984f, s => s.power += .05f), U("Vigour", "+8 health", "heart", 10, 30, 2.0984f, s => s.hp += 8), U("Warding", "3% less damage taken", "armour", 8, 45, 2.4740f, s => s.taken *= .97f), U("Haste", "Attacks come 3% faster", "haste", 8, 50, 2.5026f, s => s.haste *= .97f),
            U("Swiftness", "+2% speed", "speed", 5, 40, 4.2383f, s => s.speed += .02f), U("Precision", "+2% critical chance", "crit", 6, 45, 3.2836f, s => s.crit += .02f), U("Reach", "+3% area, and orbs fly to you from 8% further", "area", 6, 45, 3.2836f, s => { s.area += .03f; s.magnet += Sim.Pull * .5f / 6; }), U("Mending", "Regain 0.12 health a second", "leech", 6, 45, 3.2836f, s => s.regen += .12f),
            U("Wisdom", "+4% experience", "magnet", 6, 45, 3.2836f, s => s.xp += .04f), U("Greed", "+8% souls", "souls", 8, 40, 2.5315f, s => s.souls += .08f), U("Second Thoughts", "+1 reroll of the cards in every run", "reroll", 5, 60, 4.6667f, s => s.rerolls++), U("Second Life", "Rise again once, with half your health", "revive", 1, 28800, 1, s => s.revive++),
        };
        /// <summary>What a level cost before 0.5. Players who bought then get back what they paid.</summary>
        static readonly (int c, float g)[] Before = { (40, 1.32f), (30, 1.32f), (45, 1.36f), (50, 1.38f), (40, 1.5f), (45, 1.42f), (45, 1.42f), (45, 1.42f), (45, 1.42f), (40, 1.4f), (60, 1.7f), (900, 1) }; public static int Old(int i, int level) => (int)Math.Round(Before[i].c * Math.Pow(Before[i].g, level) / 5) * 5;
        public int Price(int level) => (int)Math.Round(cost * Math.Pow(grow, level) / 5) * 5;
    }

    public class CharmDef
    {
        public string id, name, text, icon; public Action<Stats> add;
        static CharmDef C(string i, string n, string t, string ic, Action<Stats> a) => new CharmDef { id = i, name = n, text = t, icon = ic, add = a };
        public static readonly CharmDef[] All =
        {
            C("none", "No charm", "Achievements unlock charms", "none", s => { }), C("tooth", "Lucky Tooth", "+6% critical chance, +1 reroll", "c_tooth", s => { s.crit += .06f; s.rerolls++; }), C("candle", "Grave Candle", "Start at level 4", "c_candle", s => s.startLevel += 3), C("ring", "Iron Ring", "10% less damage taken", "c_ring", s => s.taken *= .9f),
            C("feather", "Swift Feather", "+8% speed, dash returns 15% faster", "c_feather", s => { s.speed += .08f; s.dash *= .85f; }), C("vial", "Blood Vial", "Every 100 direct hits heal 3 health", "c_vial", s => s.leech += .03f), C("coin", "Old Coin", "+30% souls", "c_coin", s => s.souls += .3f), C("glass", "Hourglass", "Attacks come 10% faster", "c_glass", s => s.haste *= .9f),
            C("crown", "Cracked Crown", "+30% damage, but you take 25% more", "c_crown", s => { s.power += .3f; s.taken *= 1.25f; }), C("ash", "Phoenix Ash", "Rise again once more", "c_ash", s => s.revive++),
        };
    }

    /// <summary>What is counted for each player during a night, for the achievements: critical hits, the hardest hit, blows stopped, health won back, dashes, the longest time unhurt, the most enemies within five seconds, seconds of the boss fight, big enemies, how close to falling (1001 less the health left, of 1000), metres run, hits in a row, enemies defeated in a dash, own kills, champions, mini-bosses.</summary>
    public enum Ta { Crits, Hard, Stopped, Healed, Dashes, Calm, Spree, Boss, Big, Low, Run, Row, DashKills, Kills, Champs, Minis, Count }
    /// <summary>What a run did, for achievements.</summary>
    public class RunInfo { /// <summary>How much health each kind of enemy took from the hero. The last place is for everything without a name.</summary>
        public float[] hurt = new float[(int)Ty.Count + 1]; public int last = -1; public int[] by = new int[(int)Ty.Count]; public HashSet<int> relics = new HashSet<int>(); public Cls cls; public int map, diff, kills, level, fusions, souls, events; public float time, hp; public bool win, untouched, opened, ended; public int players = 1; public HashSet<int> kinds = new HashSet<int>(); public int allies; public string charm; public float[] tally = new float[(int)Ta.Count]; public float this[Ta k] => tally[(int)k]; }
    public class FeatDef
    {
        public string name, text, charm; public int souls; public Func<RunInfo, bool> test;
        static FeatDef F(string n, string t, int s, string c, Func<RunInfo, bool> f) => new FeatDef { name = n, text = t, souls = s, charm = c, test = f };
        public static readonly FeatDef[] All =
        {
            F("First Blood", "Defeat 300 enemies in one run", 30, null, r => r.kills >= 300), F("Night Shift", "Survive 5 minutes", 40, "tooth", r => r.time >= 300), F("Almost Dawn", "Survive 10 minutes", 80, "candle", r => r.time >= 600), F("Two Become One", "Make a fusion", 40, null, r => r.fusions >= 1), F("Grand Design", "Have all 3 fusions in one run", 120, "glass", r => r.fusions >= 3),
            F("Helping Hand", "Finish 3 events in one run", 50, "feather", r => r.events >= 3), F("Busy Night", "Finish 8 events in one run", 120, null, r => r.events >= 8), F("Seen It All", "Finish 5 different kinds of events in one run", 100, "coin", r => r.kinds.Count >= 5), F("Bone Collector", "Defeat 5,000 enemies in one run", 100, null, r => r.kills >= 5000), F("One Against All", "Defeat 10,000 enemies in one run", 200, "crown", r => r.kills >= 10000), F("Old Hand", "Reach level 30", 100, null, r => r.level >= 30),
            F("Silence the Caller", "Defeat the Grave Caller", 200, "ring", r => r.win && r.map == 0), F("Thaw", "Defeat the Winter King", 250, "vial", r => r.win && r.map == 1), F("Cold Iron", "Defeat the Forge Lord", 300, "ash", r => r.win && r.map == 2),
            F("Cruel Victory", "Win on Cruel", 300, null, r => r.win && r.diff >= 1), F("Wide Awake", "Win on Nightmare", 500, null, r => r.win && r.diff >= 2), F("Beyond Pain", "Win on Torment", 800, null, r => r.win && r.diff >= 3), F("Nobody Told You", "Win on Oblivion", 1500, null, r => r.win && r.diff >= 4), F("Into the Abyss", "Win on Abyss 1", 2000, null, r => r.win && r.diff >= 5), F("Rock Bottom", "Win on Abyss 10", 10000, null, r => r.win && r.diff >= 14),
            F("Close Call", "Win with 10 health or less", 150, null, r => r.win && r.hp <= 10), F("No Lucky Charms", "Win without a charm", 150, null, r => r.win && r.charm == "none"), F("Full House", "Have 12 allies at the same time", 100, null, r => r.allies >= 12), F("Greedy", "Bring home 400 souls from one run", 100, null, r => r.souls >= 400),
            F("Class Dismissed", "Defeat the Runaway", 400, null, r => r.win && r.map == 3), F("Quiet Please", "Defeat 1,500 Ghost Apprentices in one run", 200, null, r => r.by[(int)Ty.Ghost] >= 1500), F("Nobody Home", "Defeat 400 Empty Armours in one run", 200, null, r => r.by[(int)Ty.Armour] >= 400),
            F("Safe Crossing", "Defeat the Ferrywoman", 500, null, r => r.win && r.map == 4), F("Crab Season", "Defeat 1,500 Lantern Crabs in one run", 200, null, r => r.by[(int)Ty.Crab] >= 1500), F("Man Overboard", "Defeat 400 Drowned Sailors in one run", 200, null, r => r.by[(int)Ty.Sailor] >= 400),
            F("Not a Scratch", HeroFeat.Say(Ta.Calm, 180), 200, null, r => r[Ta.Calm] >= 180), F("Nobody Saw Me", HeroFeat.Say(Ta.Calm, 300), 600, null, r => r[Ta.Calm] >= 300), F("Clean Sweep", HeroFeat.Say(Ta.Spree, 200), 200, null, r => r[Ta.Spree] >= 200),
            F("The Big Bang", HeroFeat.Say(Ta.Spree, 350), 800, null, r => r[Ta.Spree] >= 350), F("That Hurt", HeroFeat.Say(Ta.Hard, 1000), 100, null, r => r[Ta.Hard] >= 1000), F("Overkill", HeroFeat.Say(Ta.Hard, 50000), 800, null, r => r[Ta.Hard] >= 50000),
            F("Right on Target", HeroFeat.Say(Ta.Crits, 10000), 150, null, r => r[Ta.Crits] >= 10000), F("Every Time", HeroFeat.Say(Ta.Crits, 60000), 800, null, r => r[Ta.Crits] >= 60000), F("Still Standing", HeroFeat.Say(Ta.Healed, 5000), 300, null, r => r[Ta.Healed] >= 5000),
            F("Dancing Feet", HeroFeat.Say(Ta.Dashes, 100), 200, null, r => r[Ta.Dashes] >= 100), F("Both Feet on the Ground", "Survive 10 minutes without a dash", 300, null, r => r.time >= 600 && r[Ta.Dashes] == 0), F("Champion of Champions", HeroFeat.Say(Ta.Champs, 20), 250, null, r => r[Ta.Champs] >= 20),
            F("Double Trouble", "Defeat both mini-bosses in one run", 200, null, r => r[Ta.Minis] >= 2), F("Giant Slayer", HeroFeat.Say(Ta.Big, 1400), 300, null, r => r[Ta.Big] >= 1400), F("Short Goodbye", "Defeat the boss within 20 seconds", 1000, null, r => r.win && r[Ta.Boss] > 0 && r[Ta.Boss] <= 20),
            F("Long Way Up", "Reach level 40", 300, null, r => r.level >= 40), F("Nothing Left to Learn", "Reach level 45", 800, null, r => r.level >= 45), F("Empty Graveyard", "Defeat 18,000 enemies in one run", 500, null, r => r.kills >= 18000),
            F("Never Sits Down", "Finish 14 events in one run", 400, null, r => r.events >= 14), F("Old School", "Win without a fusion", 1200, null, r => r.win && r.fusions == 0), F("Better Together", "Win together with a friend", 500, null, r => r.win && r.players >= 2),
            F("Four of a Kind", "Win as a group of four", 1000, null, r => r.win && r.players >= 4), F("Long Arm of the Law", "Catch 3 thieves in one run", 300, null, r => r.by[(int)Ty.Thief] >= 3), F("Heavy Pockets", "Bring home 5,000 souls from one run", 500, null, r => r.souls >= 5000),
            F("The Price of Night", "Bring home 15,000 souls from one run", 1500, null, r => r.souls >= 15000), F("Wanderer", HeroFeat.Say(Ta.Run, 5000), 200, null, r => r[Ta.Run] >= 5000), F("The Last Word", "Free the First Mage", 3000, null, r => r.ended),
            F("Halfway Down", "Win on Abyss 5", 4000, null, r => r.win && r.diff >= 9), F("Where Light Ends", "Win on Abyss 15", 15000, null, r => r.win && r.diff >= 19), F("So Close", "Fall in the fight with the boss", 100, null, r => !r.win && r[Ta.Boss] > 0),
        };
    }

    public class Loadout { public List<int> relics = new List<int>(); public int mastery; /// <summary>All three seals are broken: the grave opens after the Grave Caller.</summary>
        public bool last, yard; public Item[] gear = new Item[7]; public int map, diff; public int[] ups = new int[UpgradeDef.All.Length]; public int charm; }

    /// <summary>Everything the rules want shown or heard. The balance test uses NoFx.</summary>
    /// <summary>What flies: an arrow that sticks in the ground, a rain drop, a hook on its chain, a cursed soul, a quick step from one place to the next, a cut through the air.</summary>
    public enum Go : byte { Arrow, Drop, Chain, Curse, Step, Cut }
    public interface IFx
    {
        void Part(float x, float y, float z, float vx, float vy, float vz, float life, float size, int col, float bright = 1, float grow = 0, float grav = 0, float alpha = 1, bool solid = false);
        void Burst(float x, float y, float z, int n, int col, int col2, float speed, float life, float size, float bright = 1, float grow = 0, float grav = 0, bool solid = false);
        void Smoke(float x, float z, int n, float r, int col = 0x4a3a50, float a = .35f);
        void Ring(float x, float z, float r0, float r1, float life, int col, float bright = 1, bool even = false);
        void Pool(float x, float z, float r, float life, int col, float a);
        void Scorch(float x, float z, float r, float life, int col, float a);
        void Bolt(float x0, float y0, float z0, float x1, float y1, float z1, int col, float w = .075f, float life = .2f);
        void Ray(float x0, float z0, float x1, float z1, float w, int col, float life);
        void Arc(float x, float z, float yaw, float r, float half, int col);
        void Light(float x, float z, int col, float power);
        void Spike(float x, float z, int col);
        /// <summary>Something that goes from one place to another. See Go.</summary>
        void Fly(Go k, float x0, float y0, float z0, float x1, float y1, float z1, float life, int col, float size = 1, float stay = 0);
        void Num(float x, float y, float z, float v, int col, bool big);
        void Shake(float v);
        void Snd(string name, float vol = 1);
        void Say(string a, string b = "");
    }
    public class NoFx : IFx
    {
        public void Part(float x, float y, float z, float vx, float vy, float vz, float life, float size, int col, float bright, float grow, float grav, float alpha, bool solid) { }
        public void Burst(float x, float y, float z, int n, int col, int col2, float speed, float life, float size, float bright, float grow, float grav, bool solid) { }
        public void Smoke(float x, float z, int n, float r, int col, float a) { } public void Ring(float x, float z, float r0, float r1, float life, int col, float bright, bool even) { }
        public void Pool(float x, float z, float r, float life, int col, float a) { } public void Scorch(float x, float z, float r, float life, int col, float a) { }
        public void Bolt(float x0, float y0, float z0, float x1, float y1, float z1, int col, float w, float life) { } public void Ray(float x0, float z0, float x1, float z1, float w, int col, float life) { }
        public void Arc(float x, float z, float yaw, float r, float half, int col) { } public void Light(float x, float z, int col, float power) { } public void Spike(float x, float z, int col) { } public void Fly(Go k, float x0, float y0, float z0, float x1, float y1, float z1, float life, int col, float size, float stay) { }
        public void Num(float x, float y, float z, float v, int col, bool big) { } public void Shake(float v) { } public void Snd(string name, float vol) { } public void Say(string a, string b) { }
    }
}
