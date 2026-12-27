using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>The practice yard: the same rules, but no clock, no drops and nothing to lose. Every skill can be switched on and off.</summary>
    public partial class Sim
    {
        public class Yard { /// <summary>0 straw men, 1 crowd, 2 mini-boss, 3 boss.</summary>
            public int kind; public bool hurts; public int fresh; public float wait; public readonly List<(Enemy e, float x, float z)> straw = new List<(Enemy, float, float)>(); }
        public Yard yard; public const float YardTime = 420, StrawHp = 1e6f;
        public void OpenYard() { yard = new Yard(); t = YardTime; minis = 2; nextEv = 1e9f; eliteAt = 1e9f; surge = 99; Against(0); }
        /// <summary>Clears the field and brings other enemies.</summary>
        public void Against(int kind)
        {
            yard.kind = kind; yard.wait = .4f; yard.straw.Clear(); foreach (var e in en) fx.Smoke(e.x, e.z, 3, .6f, 0x5a4034, .3f); en.Clear(); boss = mini = mini2 = null; foes.Clear(); warns.Clear(); waves.Clear(); zones.RemoveAll(q => q.k == Zk.Lava); Again();
        }
        /// <summary>The damage list starts again from nothing.</summary>
        public void Again() { dealt.Clear(); yard.fresh++; }
        /// <summary>Skill states in order: off, level 1 to 4, level 5 on the first path, level 5 on the second path.</summary>
        public int YardAt(int i) => H.sk[i] < 5 ? H.sk[i] : 4 + Math.Max(1, (int)H.path[i]);
        public void YardSet(int i, int at) { at = (at % 7 + 7) % 7; H.sk[i] = at > 4 ? 5 : at; H.path[i] = at > 4 ? at - 4 : 0; Tidy(); }
        public void YardFuse(int i) { H.fu[i] = !H.fu[i]; if (H.fu[i]) foreach (var s in new[] { FusionDef.All[i].a, FusionDef.All[i].b }) if (H.sk[(int)s] < FuseAt) H.sk[(int)s] = FuseAt; Tidy(); }
        public void YardAll(bool on) { int c = (int)H.cls; for (int i = c * 6; i < c * 6 + 6; i++) { H.sk[i] = on ? 5 : 0; H.path[i] = on ? 1 : 0; } for (int i = c * 3; i < c * 3 + 3; i++) H.fu[i] = on; Tidy(); }
        void Tidy() { shots.Clear(); zones.RemoveAll(q => q.k != Zk.Lava); allies.Clear(); banner = false; Again(); }
        void StepYard(float dt)
        {
            var y = yard; me = mine; god = !y.hurts; queue = free = bless = relic = 0; paths.Clear(); loot.Clear(); gems.Clear(); H.xp = 0; if (H.dead > 0) { H.dead = 0; H.hp = H.max; H.inv = 1.5f; Tell("You would have fallen", "Here you just stand up again"); fx.Burst(H.x, 1.3f, H.z, 30, 0xffd27a, 0xffffff, 6, .8f, .4f, 1.6f, 0, -2); }
            foreach (var (e, x, z) in y.straw) { e.hp = e.max; e.x = x; e.z = z; e.kx = e.kz = e.vx = e.vz = 0; e.rot = Atan(H.x - x, H.z - z); }
            if ((y.wait -= dt) > 0) return; y.wait = .25f; int live = 0; foreach (var e in en) if (!e.Dead) live++;
            if (y.kind == 0) { if (y.straw.Count > 0) return; for (int i = 0; i < 5; i++) { float a = i / 5f * Tau, x = Clamp(H.x + Sin(a) * 4.6f, -36, 36), z = Clamp(H.z + Cos(a) * 4.6f, -36, 36); Block(ref x, ref z, 1); var e = Spawn(Ty.Warrior, x, z); if (e == null) continue; e.straw = true; e.hp = e.max = StrawHp; y.straw.Add((e, x, z)); } }
            else if (y.kind == 1) { for (int i = 0; i < 5 && live < 60; i++, live++) { var (x, z) = RingPos(); Spawn(Roll(t / 60), x, z); } }
            else if (live == 0) { float b = Math.Abs(H.x) + Math.Abs(H.z) > .1f ? Atan(-H.x, -H.z) : 0; var e = Spawn(y.kind == 2 ? map.minis[rng.Next(2)] : map.boss, H.x + Sin(b) * 9, H.z + Cos(b) * 9); e.cd = 1.2f; if (y.kind == 2) mini = e; else boss = e; fx.Say(e.T.name, "Watch the marks on the ground, and dash"); fx.Snd("roar", .7f); }
        }
        /// <summary>A boss who falls here comes back a moment later.</summary>
        void YardDown(Enemy e) { boss = mini = null; yard.wait = 3; foes.Clear(); warns.Clear(); waves.Clear(); stop = .15f; int c = e.T.glow != 0 ? e.T.glow : 0xffd27a; fx.Shake(.9f); fx.Burst(e.x, 2, e.z, 90, c, 0xfff0d0, 13, 1.2f, .6f, 1.8f); fx.Ring(e.x, e.z, 1, 14, .8f, c, 2); fx.Snd("boom", .7f); fx.Say(e.T.name + " is down", "The next one is on the way"); }
    }
}
