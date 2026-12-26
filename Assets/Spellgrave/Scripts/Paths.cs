using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>At level 5 every skill takes one of two paths: one big and heavy, one quick, many or clever.</summary>
    public class PathDef
    {
        public string[] name, text; static PathDef P(string a, string at, string b, string bt) => new PathDef { name = new[] { a, b }, text = new[] { at, bt } }; public static string Icon(Sk s, int path) => "p_" + s.ToString().ToLower() + (path == 1 ? "_a" : "_b");
        public static readonly PathDef[] All =
        {
            P("Great Fireball", "One huge ball that sets the ground on fire", "Ember Swarm", "Seven sparks that find their own targets"),
            P("Winter's Heart", "Between novas the cold around you hurts and slows without a pause", "Absolute Zero", "Rarer, but it freezes everything you can see"),
            P("Thundercloud", "A storm cloud follows you and strikes on its own", "Overload", "Every jump hits harder, and the last one explodes"),
            P("Giant Orb", "One giant orb that crushes everything it touches", "Star Ring", "A second ring of orbs turns the other way, further out"),
            P("Worldbreaker", "One giant rock that shakes half the screen", "Meteor Shower", "Nine small rocks, one after the other"),
            P("Black Hole", "It hunts the crowd, and its centre tears enemies apart", "Twin Gates", "Whoever falls into the first gate is thrown out of the second"),
            P("Executioner's Cut", "Every third cut is a giant one, all around you", "Cutting Wind", "Every cut also sends three blades of wind forward"),
            P("Tower Shield", "One huge shield that hits much harder and stuns longer", "Shield Flock", "Five smaller shields, in every direction"),
            P("Colossal Blades", "Three giant swords that hit far harder", "Wall of Knives", "Thirteen quick blades. Hardly anything gets through"),
            P("Earthquake", "A much wider, heavier slam with a long stun", "Aftershocks", "Three more shockwaves follow, each one wider"),
            P("Royal Standard", "Near it you hit 70% harder and take 30% less damage", "Marching Banners", "Three banners walk with you"),
            P("Ghost King", "One giant ghost king rides down everything in his way", "Endless Cavalry", "Two more waves of knights follow"),
            P("Serpent's Fang", "One great dagger with five times the poison. It passes through enemies", "Knife Storm", "Sixteen daggers, all around you"),
            P("Choking Cloud", "The smoke itself deals four times the damage", "Smoke Trail", "Every dash leaves a trail of smoke"),
            P("Dark Double", "One big shadow that stays longer and hits a whole group", "Four Shadows", "Four shadows at once, each a little weaker"),
            P("Bear Trap", "Traps that snap shut again and again: heavy damage and a long stun", "Carpet of Thorns", "Twice as many spikes, covering more ground"),
            P("Moon Blade", "One giant star that hits much harder", "Star Shower", "Nine small stars, in every direction"),
            P("Assassination", "One terrible blow. Enemies below 30% health die at once", "Dance of Knives", "You strike up to nine enemies at once"),
            P("Plague", "The curse also spreads by touch", "Doom", "Cursed enemies die at once below 20% health"),
            P("Soul Chains", "Everyone near the target feels almost half of the pain", "Blood Pact", "One thick beam. Healing you do not need becomes a shield"),
            P("Great Skull", "One giant skull that flies through everyone and explodes at each", "Skull Swarm", "Seven small skulls that hunt on their own"),
            P("Walking Hex", "The circle moves with you", "Sealed Hex", "Nobody can leave the circle, and it erupts at the end"),
            P("Demon Brute", "One big demon who hits everyone around him", "Hellish Crowd", "Eight tiny demons every time"),
            P("Grand Execution", "One mark with a far bigger eruption", "Spreading Dread", "When it erupts, three enemies nearby are marked too"),
            P("Headsman's Axe", "One giant axe that hits much harder", "Flying Arsenal", "Nine axes, in every direction"),
            P("Canyon", "One wide crack that keeps burning", "Spiderweb", "The ground cracks in eight directions"),
            P("Falling Mountain", "One enormous rock with a long stun", "Rockslide", "Seven rocks roll over the field"),
            P("Tornado", "A tornado leaves you, hunts the crowd and pulls it in", "Little Whirlwinds", "While you spin, small whirlwinds fly off"),
            P("Roar of Fury", "You hit 75% harder instead of 30%", "Battle Song", "Lasts twice as long and heals you all the while"),
            P("The Anchor", "One anchor for the strongest enemy. The impact hits everyone near you", "Net of Chains", "Sixteen hooks, reaching further"),
            P("Siege Bolt", "One huge bolt that goes through everything", "Bolt Fan", "Nine lighter bolts in a wide fan"),
            P("Falling Spears", "Heavy spears that stun where they land", "Endless Rain", "The rain follows you"),
            P("Powder Keg", "One barrel of powder with a gigantic explosion", "Trap Nest", "Seven smaller traps around you"),
            P("Great Ballista", "One huge ballista. Its bolts go through everything", "Crossbow Nest", "Four small ones at once"),
            P("Bursting Arrow", "It also explodes where it hits", "Living Branches", "Every splinter splits once more"),
            P("Great Eagle", "One giant eagle that hits a whole crowd", "The Flock", "Six hawks hunt for you"),
            P("Bone Tower", "A tower of bone breaks out under the crowd and stuns it", "Bone Garden", "Spikes burst out all around you, in three rings"),
            P("Skull Ward", "Every blow it stops strikes back with an explosion", "Bone Whirl", "The bones fly much faster and wider, and hit harder"),
            P("Grand Burst", "Fewer enemies explode, but the explosions are huge", "Chain of Corpses", "Those killed by an explosion mostly explode as well"),
            P("The Wailing Lady", "One great spirit that flies through everyone and stuns", "Wandering Souls", "Thirteen small spirits"),
            P("Rotting Fog", "Closer around you, but it hurts almost three times as much", "Creeping Fog", "You leave poison pools behind"),
            P("Bone Colossus", "One giant golem, far stronger and tougher", "Golem Guard", "Five smaller golems"),
            P("The Great Hammer", "One giant hammer that hits much harder", "Ring of Hammers", "Nine lighter hammers at once"),
            P("The Sanctuary", "Every eight seconds holy ground opens under you that burns and heals", "Burning Steps", "Your steps leave burning light behind"),
            P("Heaven's Anvil", "One enormous hammer with a very long stun", "Hammer Rain", "Eight smaller hammers"),
            P("Fortress of Light", "Holds up to four hits and returns much faster", "Mirror of the Sun", "When it breaks, it sends out eight beams and wipes away shots"),
            P("High Noon", "One enormous beam", "Rays of Dawn", "Eight beams, in every direction"),
            P("Wings of Light", "Bigger feathers, and each time you get a small shield", "Feather Storm", "Twice as many feathers, each a little lighter"),
            P("The Giant Vine", "One giant vine that strikes much harder and throws enemies aside", "Dance of Vines", "Five vines, in every direction"),
            P("The Deep Roots", "A much wider patch of roots that hurts far more", "Wandering Roots", "The roots crawl after the crowd"),
            P("The Queen Flower", "One huge flower. It swallows enemies below 20% health", "Flower Bed", "Five small flowers at once"),
            P("The Great Swarm", "One huge swarm that stings much harder", "Seven Swarms", "Seven small swarms that hunt on their own"),
            P("The Old Oak", "One giant tree with a long stun", "Falling Forest", "Six trees fall around you, in every direction"),
            P("Thunderstorm", "Lightning strikes inside the rain, again and again", "The Faithful Cloud", "The cloud follows you and rains for longer"),
            P("Thunder Fist", "Every fifth punch is an explosion", "Hundred Hands", "Your fists hit everyone around you"),
            P("Hurricane Kick", "One huge kick that hits far harder", "Endless Kicks", "Three more kicks follow at once"),
            P("The Giant's Fist", "One giant fist that hits much harder", "Eight Winds", "Eight fists, in every direction"),
            P("The Great Bell", "One giant bell with a very long stun", "Little Bells", "Five small bells"),
            P("The One Strike", "One terrible blow at the strongest enemy. It hits everyone around him too", "Fifteen Steps", "You strike up to fifteen enemies"),
            P("Iron Body", "For 4 seconds you also take only half the damage", "Inner Fire", "Your breath bursts out as fire"),
            P("Red-Hot Bolts", "Heavy glowing bolts that go through everything", "Rivet Spray", "Seven lighter rivets in a wide spray"),
            P("The Big Gun", "One huge tower. Its shells explode", "Small Guns", "Five small towers at once"),
            P("The Mother Mine", "One giant mine with a gigantic explosion", "Frog Mines", "Six small mines that jump at once"),
            P("The High Coil", "A tall coil that reaches much further and stuns", "Back Coil", "You carry the coil on your back"),
            P("The Mill Saw", "One giant saw that hits much harder", "Ring of Saws", "Eight saws, in every direction"),
            P("The Boiler", "One huge blast that hits far harder and stuns", "Steam Cloud", "The steam stays around you all the time"),
            P("The Grand Note", "One giant note that hits much harder", "Chorus", "Nine small notes that find their own targets"),
            P("Wall of Sound", "One huge wave that hits much harder", "Ring of Sound", "Six waves, in every direction"),
            P("The Great Drum", "One giant drum that shakes half the screen", "Marching Drums", "Nine small drums all around you"),
            P("The Long Ball", "A much bigger crowd dances, and for longer", "Dance Fever", "The dance also spreads by touch"),
            P("Stone Sleep", "The first hit on a sleeper hurts five times as much", "Bad Dreams", "Sleepers are hurt by their dreams"),
            P("Battle Hymn", "Everyone hits 40% harder while the song lasts", "Endless Song", "You never stop singing")
        };
        /// <summary>What a set adds to each path.</summary>
        public static readonly string[][] Boost =
        {
            new[] { "The crater is wider and burns longer", "Three more sparks" }, new[] { "The cold reaches 40% further and freezes some of them solid", "It comes much sooner, and the frozen take 25% more damage" }, new[] { "The cloud strikes faster, and every bolt stuns", "Five more jumps and a much bigger explosion at the end" }, new[] { "A second giant orb", "A third ring of orbs, further out" }, new[] { "A second giant rock follows", "Four more rocks, and each one leaves fire behind" }, new[] { "It lasts longer and bursts twice as hard", "Bigger gates that swallow more and stun whoever comes out" },
            new[] { "Every second cut is a giant one", "Seven blades of wind that fly further" }, new[] { "The ground quakes wherever the shield hits", "Eight shields" }, new[] { "Five giant swords", "Nineteen blades that turn even faster" }, new[] { "Six cracks run through the ground", "Three more shockwaves" }, new[] { "Near it you hit twice as hard and heal all the while", "The banners reach further and burn hotter" }, new[] { "A second ghost king follows", "Two more waves of knights" },
            new[] { "Poison clouds wherever it hits", "A second round of daggers follows" }, new[] { "A bigger, thicker cloud", "The trail is wider, lasts longer and hurts far more" }, new[] { "Two dark doubles", "Seven shadows" }, new[] { "Bigger jaws that snap twice as often", "The thorns are longer and cover far more ground" }, new[] { "Four small stars burst out of every hit", "Fifteen stars" }, new[] { "Two blows, and enemies below 45% health die at once", "You strike up to sixteen enemies" },
            new[] { "It jumps twice as far and to many more at once", "Cursed enemies die at once below 35% health" }, new[] { "More enemies feel it, and they feel most of the pain", "The beam burns everyone it passes through" }, new[] { "Two giant skulls", "Eleven skulls" }, new[] { "A far bigger circle", "A wider circle that erupts three times" }, new[] { "Two demon brutes", "Thirteen tiny demons, and more of them at the same time" }, new[] { "Two marks", "Seven enemies nearby are marked too" },
            new[] { "Two giant axes", "Fifteen axes" }, new[] { "The crack runs both ways", "Fourteen cracks" }, new[] { "Six boulders roll away from where it lands", "A second wave of rocks follows" }, new[] { "Two tornadoes", "Almost twice as many whirlwinds" }, new[] { "You hit twice as hard, and the roar itself wounds", "It heals more, and you attack 20% faster while it lasts" }, new[] { "Two anchors", "Twenty-six hooks, and every one ends in an explosion" },
            new[] { "It explodes at everyone it hits", "Fifteen bolts" }, new[] { "The spears fall almost twice as fast", "The rain falls much wider" }, new[] { "It leaves a sea of fire", "A second ring of six traps" }, new[] { "It shoots much faster", "Seven ballistas" }, new[] { "A far bigger explosion", "Every splinter splits into six" }, new[] { "Two giant eagles", "Ten hawks" },
            new[] { "A second tower", "A fourth ring of spikes" }, new[] { "Two more bones that return sooner, and a blast twice as strong", "Five more bones" }, new[] { "Many more enemies explode", "Bigger explosions, and the chain hardly ever ends" }, new[] { "Two wailing ladies", "Twenty-one spirits" }, new[] { "The fog reaches further and hurts more", "The pools are wider and stronger" }, new[] { "Bigger, tougher and stronger", "Eight golems" },
            new[] { "Two giant hammers", "Fifteen hammers" }, new[] { "Every five seconds, and wider", "The light is wider and burns hotter" }, new[] { "Six beams of light burst from it", "Fourteen hammers" }, new[] { "Holds six hits, and each one strikes back hard", "Sixteen beams, and it returns sooner" }, new[] { "A second beam behind you", "Fourteen beams" }, new[] { "Half as many feathers again, and a stronger shield", "Three times as many feathers" },
            new[] { "A second giant vine behind you", "Nine vines" }, new[] { "When they let go, the ground bursts", "Two patches crawl through the crowd" }, new[] { "It swallows enemies below 40% health", "Eight flowers" }, new[] { "Two huge swarms", "Eleven swarms" }, new[] { "A second old oak falls", "Ten trees" }, new[] { "Lightning strikes almost twice as often", "You attack 20% faster under the cloud" },
            new[] { "Every third punch explodes", "Your fists reach further and hit harder" }, new[] { "A whirlwind stays behind", "Five more kicks" }, new[] { "The fist flies back to you", "Fourteen fists" }, new[] { "Two giant bells", "Eight bells" }, new[] { "Two terrible blows", "You strike up to twenty-four enemies" }, new[] { "It lasts 7 seconds and burns those near you", "A wider fire, and twice as many critical hits" },
            new[] { "The bolts explode at everyone they hit", "Eleven rivets" }, new[] { "It shoots much faster", "Eight towers" }, new[] { "It leaves a sea of fire", "Ten mines" }, new[] { "It shocks twice as often", "It reaches further and stuns" }, new[] { "Two giant saws", "Thirteen saws" }, new[] { "A second blast follows", "The cloud is wider and hotter" },
            new[] { "It bursts at everyone it hits", "Fourteen notes" }, new[] { "A second huge wave follows", "Ten waves" }, new[] { "Two giant drums", "Fourteen drums" }, new[] { "They hit each other twice as hard", "It spreads further and lasts longer" }, new[] { "Reaches much further, and they sleep longer", "The dreams hurt twice as much" }, new[] { "Everyone also takes 25% less damage", "The song heals all the while" }
        };
    }
    public partial class Sim
    {
        
        /// <summary>The heavy path, or the clever one.</summary>
        bool PA(Sk s) => H.path[(int)s] == 1; bool PB(Sk s) => H.path[(int)s] == 2; float Pick2(Sk s, float a, float b, float none = 1) => PA(s) ? a : PB(s) ? b : none; int Count2(Sk s, int a, int b, int none) => PA(s) ? a : PB(s) ? b : none;
        /// <summary>Extra damage of a path that a worn set boosts, next to its new effect.</summary>
        public static float BoostD = .25f; bool Boosted(Sk s) => H.path[(int)s] > 0 && (S.boost[(int)s] & H.path[(int)s]) != 0; bool BA(Sk s) => PA(s) && (S.boost[(int)s] & 1) != 0; bool BB(Sk s) => PB(s) && (S.boost[(int)s] & 2) != 0;
        bool Every(Sk s, float t, float dt) { if ((every[(int)s] -= dt) > 0) return false; every[(int)s] = t; return true; }
        void Learn(int k, int level) { H.sk[k] = level; if (level >= 5 && H.path[k] == 0 && !paths.Contains((Sk)k)) paths.Enqueue((Sk)k); }
        List<Card> PathCards(Sk s) { var o = new List<Card>(); var d = SkillDef.Of(s); var q = PathDef.All[(int)s]; for (int i = 0; i < 2; i++) { int k = i + 1; o.Add(new Card { name = q.name[i], tag = "Path of " + d.name + ((S.boost[(int)s] & k) != 0 ? "\n" + BoostTag : ""), text = q.text[i], color = d.color, icon = PathDef.Icon(s, k), go = () => { H.path[(int)s] = k; H.cd[(int)s] = Math.Min(H.cd[(int)s], .3f); if (s == Sk.Hawk) H.hawks.Clear(); if (s == Sk.Golem) allies.RemoveAll(a => a.k == Al.Golem && a.o == me); if (s == Sk.SunShield) H.shieldT = 0; } }); } return o; }
        public const string BoostTag = "Boosted by your gear"; /// <summary>What the chosen path does, with what the worn sets add.</summary>
        public string PathText(int i) { int k = H.path[i]; return PathDef.All[i].text[k - 1] + ((S.boost[i] & k) != 0 ? ". Your set: " + PathDef.Boost[i][k - 1] : ""); }
        /// <summary>0: the bot mixes paths. 1 and 2: always the first or the second, for tests.</summary>
        public static int BotPath;

        /// <summary>Paths that work all the time, next to the skill itself.</summary>
        void PathStep(float dt)
        {
            if (H.dead > 0 || won > 0) return; switch (H.cls)
            {
                case Cls.Mage:
                    if (PA(Sk.Frost)) { bool deep = BA(Sk.Frost); float r = 4.4f * Ar * (deep ? 1.4f : 1); for (int i = 0; i < 2; i++) { float a = R(Tau), q = r * (float)Math.Sqrt(R()); fx.Part(H.x + Sin(a) * q, R(.2f, 1.6f), H.z + Cos(a) * q, Cos(a) * 1.4f, -.2f, -Sin(a) * 1.4f, .8f, R(.2f, .5f), 0xbfeaff, 1.1f, -.2f); } if (Every(Sk.Frost, .4f, dt)) Near(H.x, H.z, r, e => { Slow(e, .55f, .7f); Hurt(e, Dm(Sk.Frost, 8), quiet: true, freeze: deep && R() < .06f ? 1 : 0, by: "Frost Nova"); }); }
                    if (PA(Sk.Chain)) { if (R() < dt * 22) fx.Part(H.x + R(-1.5f, 1.5f), 4.6f + R(-.3f, .3f), H.z + R(-.9f, .9f), R(-.3f, .3f), 0, 0, .9f, R(1.2f, 2), R() < .5f ? 0x4a4688 : 0x6a66b0, .9f, .2f, 0, .5f, true); if (Every(Sk.Chain, (BA(Sk.Chain) ? .32f : .5f) * S.haste, dt)) { Enemy t = null; int n = 0; foreach (var e in en) if (e.Solid && Len(e.x - H.x, e.z - H.z) < 9 && rng.Next(++n) == 0) t = e; if (t != null) { src = "Chain Lightning"; fx.Bolt(H.x + R(-.8f, .8f), 4.6f, H.z, t.x, .4f, t.z, 0xa8b4ff, .1f, .25f); Explode(t.x, t.z, 1.6f * Ar, Dm(Sk.Chain, 26), c1: 0xc8d0ff, c2: 0x5a60ff, kb: 2, stun: BA(Sk.Chain) ? .4f : 0); fx.Snd("zap", .16f); } } }
                    break;
                case Cls.Warlock:
                    if (PA(Sk.Curse) && Every(Sk.Curse, .5f, dt)) { int left = BA(Sk.Curse) ? 16 : 7; foreach (var e in en.ToArray()) { if (left <= 0) break; if (e.Dead || e.curse <= 0) continue; var q = Closest(e.x, e.z, BA(Sk.Curse) ? 3 : 1.5f, w => w.curse <= 0); if (q == null) continue; left--; Curse(q, e.curseD); } } break;
                case Cls.Knight: if (BA(Sk.Banner) && banner) Heal(H.max * .01f * dt); break;
                case Cls.Barbarian: if (PB(Sk.Cry) && H.cry > 0) { Heal(H.max * (BB(Sk.Cry) ? .025f : .015f) * dt); if (BB(Sk.Cry)) hasteT = Math.Max(hasteT, .1f); } break;
                case Cls.Necromancer: if (PB(Sk.Mist) && Every(Sk.Mist, .8f, dt)) AddZone(Zk.Venom, H.x, H.z, (BB(Sk.Mist) ? 3.2f : 2.3f) * Ar, 5, Dm(Sk.Mist, BB(Sk.Mist) ? 6 : 3), "Grave Mist"); break;
                case Cls.Paladin:
                    if (PA(Sk.Hallow) && Every(Sk.Hallow, BA(Sk.Hallow) ? 5 : 8, dt)) { AddZone(Zk.Holy, H.x, H.z, (BA(Sk.Hallow) ? 5.4f : 4.4f) * Ar, 7, Dm(Sk.Hallow, 9), "Hallowed Ground"); fx.Ring(H.x, H.z, .5f, 6, .6f, 0xffd45a, 2); fx.Snd("chime", .4f); }
                    if (PB(Sk.Hallow) && Len(H.vx, H.vz) > 2 && Every(Sk.Hallow, .42f, dt)) AddZone(Zk.Holy, H.x, H.z, (BB(Sk.Hallow) ? 2.2f : 1.5f) * Ar, 3.2f, Dm(Sk.Hallow, BB(Sk.Hallow) ? 9 : 6.5f), "Hallowed Ground").p = 2; break;
            }
        }
        /// <summary>Zones that walk with the hero, hunt a crowd or fly off.</summary>
        void Drift(Zone q, float dt)
        {
            if (q.follow) { float k = 1 - Exp(-dt * 7); q.x += (H.x + q.ox - q.x) * k; q.z += (H.z + q.oz - q.z) * k; } if (q.hunt > 0) { if ((q.huntT -= dt) <= 0) { q.huntT = .5f; q.prey = Dense(14, 3); } if (q.prey != null && !q.prey.Dead) { float dx = q.prey.x - q.x, dz = q.prey.z - q.z, d = Math.Max(Len(dx, dz), .01f), v = Math.Min(q.hunt * dt, d); q.x += dx / d * v; q.z += dz / d * v; } } q.x += q.vx * dt; q.z += q.vz * dt;
            if (q.seal) Near(q.x, q.z, q.r, e => { if (e.Boss) return; float dx = e.x - q.x, dz = e.z - q.z, d = Len(dx, dz), m = q.r - .5f; if (d > m && d > .01f) { e.x = q.x + dx / d * m; e.z = q.z + dz / d * m; } });
        }
        void Tornado(float x, float z, float r, float life, float d, float vx, float vz, float hunt) { var q = AddZone(Zk.Tornado, x, z, r, life, d, "Cyclone"); q.vx = vx; q.vz = vz; q.hunt = hunt; }
        void TornadoStep(Zone q, bool tick) { for (int i = 0; i < 3; i++) { float u = R(), a = clock * 9 + R(Tau), w = q.r * (.2f + .7f * u); fx.Part(q.x + Sin(a) * w, u * 4, q.z + Cos(a) * w, Cos(a) * 7, 1.5f, -Sin(a) * 7, .35f, .3f + u * .7f, R() < .5f ? 0xa8845c : 0x7a5c40, .8f, 0, 0, .7f, true); } Near(q.x, q.z, q.r * 1.6f, e => { if (e.Boss) return; float dx = e.x - q.x, dz = e.z - q.z, d = Len(dx, dz); if (d < .5f) return; e.kx -= dx / d * 20 * PathDt * e.T.kb; e.kz -= dz / d * 20 * PathDt * e.T.kb; }); if (tick) { q.tick = .3f; Near(q.x, q.z, q.r, e => Hurt(e, q.d, quiet: true, by: q.src)); } }
        float PathDt;
    }
}
