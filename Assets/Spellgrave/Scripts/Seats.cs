using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>Between two pictures of the night a thing moves smoothly from one place to the next.</summary>
    public struct Glide { public float x0, z0, r0, x1, z1, r1; public bool on; public void To(float x, float z, float r, float nowX, float nowZ, float nowR) { bool jump = !on || (x - nowX) * (x - nowX) + (z - nowZ) * (z - nowZ) > 36; x0 = jump ? x : nowX; z0 = jump ? z : nowZ; r0 = jump ? r : nowR; x1 = x; z1 = z; r1 = r; on = true; } }

    /// <summary>Everything that belongs to one player: his hero, his numbers, his choices and what he takes home.</summary>
    public class Seat
    {
        public int id; public string name = ""; public Hero H; public Loadout load; public Stats S = new Stats(); public RunInfo info = new RunInfo(); public Dictionary<string, float> dealt = new Dictionary<string, float>(); public List<int> relics = new List<int>(), loot = new List<int>(); public readonly Queue<Sk> paths = new Queue<Sk>(); public readonly float[] every = new float[(int)Sk.Count]; public readonly List<float> count = new List<float>(), rest = new List<float>();
        public float slipAt, calm, row; public readonly Queue<float> spree = new Queue<float>(); public int queue, bless, free, relic, picking, cuts; public float ix, iz, souls, mightT, hasteT, dashMight, ward, wardMax, demonT, demonIn = 60, contractIn, fearIn, demonBack, bx, bz; public bool banner, untouched = true;
        /// <summary>Moved by another device: this one only follows.</summary>
        public Glide g; public bool far, away, left, busy; public float help, nx, nz, nvx, nvz, nT, silent; public readonly List<int> given = new List<int>(); public int dashSeen, cardNo; public byte[] slow; public List<Card> cards; public float cardT; public bool blessed; public bool Down => H.dead > 0;
    }
    /// <summary>The rules below speak of "the hero". This says which one: the seat whose turn it is.</summary>
    public partial class Sim
    {
        public readonly List<Seat> seats = new List<Seat>(); public Seat me, mine; public bool Co => seats.Count > 1;
        public Hero H => me.H; public ref Loadout load => ref me.load; public ref Stats S => ref me.S; public RunInfo info => me.info; public Dictionary<string, float> dealt => me.dealt; public List<int> relics => me.relics; public List<int> loot => me.loot; Queue<Sk> paths => me.paths; float[] every => me.every; List<float> count => me.count; List<float> rest => me.rest;
        public ref int queue => ref me.queue; public ref int bless => ref me.bless; public ref int free => ref me.free; public ref int relic => ref me.relic; public ref int picking => ref me.picking; ref int cuts => ref me.cuts; public ref float ix => ref me.ix; public ref float iz => ref me.iz; public ref float souls => ref me.souls; public ref float mightT => ref me.mightT; public ref float hasteT => ref me.hasteT; public ref float dashMight => ref me.dashMight; public ref float ward => ref me.ward; public ref float wardMax => ref me.wardMax; public ref float demonT => ref me.demonT; ref float demonIn => ref me.demonIn; ref float contractIn => ref me.contractIn; ref float fearIn => ref me.fearIn; ref float demonBack => ref me.demonBack; ref float bx => ref me.bx; ref float bz => ref me.bz; ref bool banner => ref me.banner; public ref bool untouched => ref me.untouched;
        /// <summary>The nearest hero on his feet; the first seat when all are down.</summary>
        public Seat NearSeat(float x, float z) { if (seats.Count == 1) return seats[0]; Seat b = null; float bd = 1e9f; foreach (var s in seats) { if (s.H.dead > 0 || s.away) continue; float d = Len(s.H.x - x, s.H.z - z); if (d < bd) { bd = d; b = s; } } return b ?? seats[0]; }
        /// <summary>Somebody on his feet, by chance: the night comes for everyone.</summary>
        Seat AnySeat() { if (seats.Count == 1) return seats[0]; int n = 0; Seat b = seats[0]; foreach (var s in seats) if (s.H.dead <= 0 && rng.Next(++n) == 0) b = s; return b; }
        public bool AllDown { get { foreach (var s in seats) if (s.H.dead <= 0) return false; return true; } }
        void Each(Action f) { if (seats.Count == 1) { f(); return; } var was = me; foreach (var s in seats) { me = s; f(); } me = was; }
        /// <summary>A second, third or fourth player sits down before the night begins.</summary>
        public Seat Join(Cls cls, Loadout lo, string name) { lo.map = load.map; lo.diff = load.diff; lo.last = load.last; var s = new Seat { id = seats.Count, load = lo, name = name }; seats.Add(s); var was = me; me = s; Sit(cls); H.x = s.id == 2 ? 0 : s.id == 1 ? 1.8f : -1.8f; H.z = s.id == 2 ? -1.8f : 0; if (cls == Cls.Warlock) Summon(Al.Demon, H.x + 1, H.z - 1); me = was; return s; }
        /// <summary>More players: more and tougher enemies, and a little less from each orb.</summary>
        float CoCount => 1 + .4f * (seats.Count - 1); public static float KHp = .95f, KBoss = 1.1f, KDmg = .2f; float CoHp => 1 + KHp * (seats.Count - 1); float CoBoss => 1 + KBoss * (seats.Count - 1); float CoDmg => 1 + KDmg * (seats.Count - 1); float CoXp => 1 / (1 + .3f * (seats.Count - 1));
        public const float HelpTime = 4;
        /// <summary>A fallen friend stands up when somebody stays next to him.</summary>
        void StepDown(float dt)
        {
            if (!Co || won > 0) return; foreach (var s in seats) { if (s.H.dead <= .6f || s.left) continue; int near = 0; foreach (var q in seats) if (q.H.dead <= 0 && Len(q.H.x - s.H.x, q.H.z - s.H.z) < 2.4f) near++; s.help = Clamp(s.help + (near > 0 ? near * dt / HelpTime : -dt / 6), 0, 1); if (s.help < 1) continue; me = s; StandUp(.45f); }
        }
        void StandUp(float hp) { me.help = 0; H.dead = 0; H.hp = H.max * hp; H.inv = 3; fx.Ring(H.x, H.z, .5f, 7, .6f, 0xffe0a0, 2); fx.Burst(H.x, 1.2f, H.z, 40, 0xffe0a0, 0xffffff, 6, .8f, .5f, 1.6f); fx.Snd("chime", .8f); Near(H.x, H.z, 5, e => Push(e, 14, H.x, H.z)); }
        /// <summary>Cards for one seat, made in his name.</summary>
        public bool Wants(Seat s) { var was = me; me = s; bool w = Waiting; me = was; return w; } public void Deal(Seat s) { var was = me; me = s; s.cards = Next(out s.blessed); s.cardT = 0; me = was; } public void Take(Seat s, int i) { var was = me; me = s; var c = s.cards; s.cards = null; Chosen(c != null && i >= 0 && i < c.Count ? c[i] : null); me = was; }
        public bool Redeal(Seat s) { if (s.H.rerolls <= 0 || s.picking == 3 || s.cards == null) return false; s.H.rerolls--; var was = me; me = s; s.cards = s.picking == 2 ? RelicCards() : Options(s.blessed); me = was; return true; }
    }
}
