using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>What a hero has done over all his nights: the worlds he has won (one bit each), his mastery, all enemies he has defeated.</summary>
    public struct Deeds { public int worlds, mastery, kills; }
    /// <summary>Twenty achievements for each hero, only for him: three for his fusions, six for his skills, five for the way he fights, six for the long road. Saved by their place, one bit each, so the order never changes.</summary>
    public class HeroFeat
    {
        public const int Each = 20, AllKills = 250000; public string name, text, icon; public int souls; public Func<Sim, Deeds, bool> test;
        static readonly string[][] Names =
        {
            new[] { "Noon at Midnight", "Broken Ice", "Falling Star", "Playing with Fire", "Cold Shoulder", "Out of the Blue", "Round and Round", "The Sky Is Falling", "Mind the Gap", "Now You See Me", "Hot Footprints", "A Full Classroom", "One Good Spell", "Straight to the Point", "Field Trip", "The Forbidden Page", "Deep Reading", "Dressed for the Exam", "Archmage", "Homework Done" },
            new[] { "Storm of Steel", "A Small Earthquake", "The Last Charge", "A Clean Cut", "Back to Sender", "Full Circle", "Watch Your Step", "Under One Flag", "Old Comrades", "Coming Through", "Out of My Way", "Not Today", "The Wall", "Bigger They Are", "A Knight's Errand", "Oath Remembered", "Honour Below", "Shining Armour", "Lord Commander", "The Longest Watch" },
            new[] { "Poison Ivy", "Death by Numbers", "Gone in Smoke", "Handle with Care", "No Smoking", "Twice the Fun", "Sore Feet", "Pinball", "Nothing Personal", "Never Stand Still", "Hit and Run", "Where It Hurts", "One Is Enough", "By a Thread", "Five Finger Tour", "Steal the Dark", "Pickpocket of the Deep", "Best Dressed Thief", "King of Shadows", "No Witnesses" },
            new[] { "It Spreads", "Reap What You Sow", "Leave the Gate Open", "Bad Words", "A Little Sip", "Burning Question", "Wrong Circle", "Little Helpers", "Marked for Later", "Through the Dark", "Cold Shiver", "Paid in Blood", "Best Friend", "Terms and Conditions", "House Calls", "Nameless Things", "Down Where They Live", "Dressed to Curse", "Master of the Pact", "Soul Collector" },
            new[] { "Eye of the Storm", "Moving Mountains", "Come Here", "Axe to Grind", "Groundbreaking", "Rock and Roll", "Dizzy Yet", "Use Your Inside Voice", "Gone Fishing", "Heavy Landing", "Jump First", "Only a Scratch", "Hard to Kill", "See Red", "Far from Home", "Louder Than Night", "Fight at the Bottom", "Fancy for Once", "Chief of Chiefs", "Still Angry" },
            new[] { "Arrows Like Rain", "Do Not Walk Here", "The Pack Hunts", "Straight and Far", "Bring an Umbrella", "Surprise", "Heavy Machinery", "Four for One", "Bird of Prey", "Rolling Along", "Parting Gift", "Long Legs", "Between the Eyes", "The Perfect Shot", "Off the Map", "Night Hunter", "Tracks Going Down", "Dressed for Any Weather", "Warden of the Wild", "End of the Season" },
            new[] { "Behind Bars", "Haunted House", "An Army Below", "Bone to Pick", "Bones in Orbit", "Pop Goes the Corpse", "Quiet Voices", "Bad Air", "Big Boned", "Your Place or Mine", "A Fair Trade", "Up You Get", "Family Gathering", "Large Coffins", "Graves of the World", "Late Bloomer", "Six Feet and More", "Funeral Best", "Lord of the Silent", "Full Cemetery" },
            new[] { "Early Morning", "Hammer Time", "Wings of Light", "It Comes Around", "Holy Floor", "Special Delivery", "Bright Idea", "Let There Be Light", "Light as a Feather", "Walk of Light", "Clear the Path", "Nothing Gets In", "Blessed Health", "Pick on Your Own Size", "Pilgrimage", "Faith in the Dark", "Light at the Bottom", "Sunday Clothes", "High Protector", "Endless Vigil" },
            new[] { "Do Not Feed", "Busy as a Bee", "Every Rose", "Whipping Up a Garden", "Deep Roots", "Say It with Flowers", "Do Not Bother the Bees", "Timber", "Good for the Garden", "Running Wild", "Big Bad Wolf", "Do Not Poke the Bear", "Do Not Touch", "The Forest Strikes", "Seeds in Every Land", "Flowers at Night", "Down to the Roots", "Dressed in Green", "Father of the Forest", "Good Compost" },
            new[] { "Too Many Hands", "Ring Again", "Breathe In", "Quick Hands", "Kick It", "Long Distance", "Wake-Up Call", "In Five Places", "Inner Peace", "Feet First", "Flying Lesson", "Never Lose Count", "Pressure Points", "One Punch", "The Long Path", "Calm in the Dark", "Empty Cup", "Simple Clothes", "Grandmaster", "Ten Thousand Lessons" },
            new[] { "Live Wire", "Raining Rivets", "Full Steam Ahead", "Riveting", "Home Security", "Jumpy", "High Voltage", "Sawdust", "Letting Off Steam", "Ready for Take-Off", "Hot Exhaust", "Employee of the Month", "Let the Tools Work", "Well Oiled", "On-Site Service", "Night Shift Bonus", "Deep Drilling", "Safety First", "Chief Engineer", "Mass Production" },
            new[] { "May I Have This Dance", "Greatest Hits", "Nighty Night", "On a High Note", "Turn It Up", "Drum Solo", "Dance Floor", "Shh", "Everybody Sing", "One More Song", "Stage Dive", "Broken Glass", "Sold Out", "Perfect Pitch", "World Tour", "Dark Ballad", "Bass Notes", "Stage Costume", "Living Legend", "A Tough Crowd" },
        };
        /// <summary>Damage in one run for each of the six skills, together with the fusions it is part of. 0: it does no damage. From bot games with half of the upgrades and with good gear.</summary>
        static readonly int[][] Goal =
        {
            new[] { 5000000, 15000000, 10000000, 2000000, 10000000, 2000000 },
            new[] { 3000000, 7000000, 1500000, 10000000, 3000000, 10000000 },
            new[] { 7000000, 5000000, 2000000, 5000000, 7000000, 7000000 },
            new[] { 7000000, 2000000, 7000000, 3000000, 5000000, 10000000 },
            new[] { 7000000, 10000000, 10000000, 5000000, 500000, 3000000 },
            new[] { 7000000, 7000000, 15000000, 5000000, 3000000, 3000000 },
            new[] { 1000000, 700000, 10000000, 3000000, 300000, 3000000 },
            new[] { 10000000, 10000000, 10000000, 3000000, 7000000, 2000000 },
            new[] { 5000000, 5000000, 10000000, 7000000, 3000000, 3000000 },
            new[] { 2000000, 3000000, 10000000, 15000000, 5000000, 1000000 },
            new[] { 5000000, 5000000, 5000000, 7000000, 7000000, 3000000 },
            new[] { 10000000, 15000000, 1000000, 10000000, 3000000, 0 },
        };
        /// <summary>The five for the way he fights. D dashes, K defeated while dashing, X damage of something, H one hit, C critical hits, S blows stopped, M seconds unhurt, L nearly fallen, B big enemies, R metres, W health won back, A allies, P defeated within five seconds, N hits in a row, F a win with few metres.</summary>
        static readonly string[][] Way =
        {
            new[] { "D 150", "X Blink fire 2000", "P 300", "H 5000", "C 30000" },
            new[] { "D 150", "K 200", "S 100", "M 300", "B 1200" },
            new[] { "D 250", "K 600", "C 40000", "H 100000", "L 5" },
            new[] { "D 150", "K 300", "W 2500", "X Demon 300000", "L 5" },
            new[] { "K 1200", "X Leap 100000", "L 10", "W 8000", "C 50000" },
            new[] { "D 200", "K 300", "R 5500", "C 30000", "H 5000" },
            new[] { "D 150", "X Grave Swap 2000", "X Raised skeletons 500000", "A 16", "B 1200" },
            new[] { "D 200", "K 1000", "S 350", "W 8000", "B 1400" },
            new[] { "K 500", "X Wolf 500000", "X Bear 500000", "X Thorny skin 15000", "H 100000" },
            new[] { "D 200", "K 300", "N 100000", "C 60000", "H 5000" },
            new[] { "X Rocket Boots 3000", "K 200", "X Robot 300000", "F 4000", "C 20000" },
            new[] { "X Encore 5000", "K 200", "H 25000", "P 350", "C 30000" },
        };
        public static readonly HeroFeat[][] All = Make();
        static float Dealt(Sim s, string k) => s.dealt.TryGetValue(k, out var v) ? v : 0;
        static HeroFeat[][] Make()
        {
            var all = new HeroFeat[Names.Length][];
            for (int c = 0; c < all.Length; c++)
            {
                var l = new List<HeroFeat>(); void F(string text, int souls, string icon, Func<Sim, Deeds, bool> f) => l.Add(new HeroFeat { name = Names[c][l.Count], text = text, souls = souls, icon = icon, test = f });
                for (int k = 0; k < 3; k++) { int i = c * 3 + k; F($"Win with the fusion {FusionDef.All[i].name}", 500, "f_" + ((Fu)i).ToString().ToLower(), (s, d) => s.info.win && s.H.fu[i]); }
                for (int k = 0; k < 6; k++) { var q = SkillDef.All[c * 6 + k]; int goal = Goal[c][k], id = c * 6 + k; if (goal == 0) { F($"Win with {q.name} at level 5", 400, "s_" + ((Sk)id).ToString().ToLower(), (s, d) => s.info.win && s.H.sk[id] >= 5); continue; } var by = new List<string> { q.name }; for (int i = c * 3; i < c * 3 + 3; i++) if ((int)FusionDef.All[i].a == c * 6 + k || (int)FusionDef.All[i].b == c * 6 + k) by.Add(FusionDef.All[i].name); F($"Deal {N(goal)} damage in one run with {q.name} and its fusions", 400, "s_" + ((Sk)(c * 6 + k)).ToString().ToLower(), (s, d) => { float v = 0; foreach (var n in by) v += Dealt(s, n); return v >= goal; }); }
                for (int k = 0; k < 5; k++)
                {
                    string w = Way[c][k]; char t = w[0]; int cut = w.LastIndexOf(' '), n = int.Parse(w.Substring(cut + 1)); string what = cut > 1 ? w.Substring(2, cut - 2) : ""; string icon = "t_" + c + "_" + k; int pay = 500;
                    if (t == 'X') F($"Deal {N(n)} damage in one run with: {what}", pay, icon, (s, d) => Dealt(s, what) >= n); else if (t == 'A') F($"Have {n} allies at the same time", pay, icon, (s, d) => s.info.allies >= n); else if (t == 'L') F($"Win after your health fell below {n}%", pay, icon, (s, d) => s.info.win && s.info[Ta.Low] >= 1001 - n * 10); else if (t == 'F') F($"Win after running less than {N(n)} metres", pay, icon, (s, d) => s.info.win && s.info[Ta.Run] < n);
                    else { var a = t == 'D' ? Ta.Dashes : t == 'K' ? Ta.DashKills : t == 'H' ? Ta.Hard : t == 'C' ? Ta.Crits : t == 'S' ? Ta.Stopped : t == 'M' ? Ta.Calm : t == 'B' ? Ta.Big : t == 'R' ? Ta.Run : t == 'W' ? Ta.Healed : t == 'P' ? Ta.Spree : Ta.Row; F(Say(a, n), pay, icon, (s, d) => s.info[a] >= n); }
                }
                F("Win in all five worlds", 1500, "h_0", (s, d) => d.worlds == (1 << MapDef.All.Length) - 1); F("Win on Oblivion", 2000, "h_1", (s, d) => s.info.win && s.info.diff >= 4); F("Win on Abyss 10", 4000, "h_2", (s, d) => s.info.win && s.info.diff >= 14);
                F("Win with all seven pieces of one set", 800, "h_3", (s, d) => { if (!s.info.win) return false; foreach (var g in s.load.gear) if (g == null || g.Set == null || g.kind != s.load.gear[0].kind) return false; return true; }); F("Reach mastery 20", 1500, "h_4", (s, d) => d.mastery >= 20); F($"Defeat {N(AllKills)} enemies over all runs", 1500, "h_5", (s, d) => d.kills >= AllKills); all[c] = l.ToArray();
            }
            return all;
        }
        static string N(int n) => n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>The sentence for something that is counted, for the heroes and for everybody.</summary>
        public static string Say(Ta a, int n)
        {
            switch (a)
            {
                case Ta.Dashes: return $"Dash {n} times in one run"; case Ta.DashKills: return $"Defeat {N(n)} enemies while dashing, in one run"; case Ta.Hard: return $"Deal {N(n)} damage with a single hit"; case Ta.Crits: return $"Land {N(n)} critical hits in one run"; case Ta.Stopped: return $"Block {n} hits in one run";
                case Ta.Calm: return $"Go {n / 60} minutes without being hurt"; case Ta.Big: return $"Defeat {N(n)} big enemies in one run"; case Ta.Run: return $"Run {N(n)} metres in one run"; case Ta.Healed: return $"Win back {N(n)} health in one run"; case Ta.Spree: return $"Defeat {n} enemies within 5 seconds"; case Ta.Champs: return $"Defeat {n} champions in one run"; default: return $"Land {N(n)} hits in a row";
            }
        }
    }
}
