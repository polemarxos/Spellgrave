using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>Champions that turn up during the night, and the last fight: the grave opens and the First Mage rises.</summary>
    public partial class Sim
    {
        // ---------- champions: an ordinary enemy grown big, with one power and a reward ----------
        public static readonly string[] ChampName = { "", "Swift", "Armoured", "Splitting", "Burning" }; public static readonly int[] ChampCol = { 0, 0x6affd0, 0x8ab8ff, 0xd08aff, 0xff7a2a }; float champAt = 62; public int champsDown;
        void Champions(float dt)
        {
            if (boss == null && won <= 0 && !AllDown && t > champAt && t < BossAt - 30) { champAt += R(38, 58); int m = Minute; Ty[] who = load.map == 1 ? new[] { Ty.Minion, Ty.Rogue, Ty.Imp } : load.map == 2 ? new[] { Ty.Minion, Ty.Rogue, Ty.Caster } : load.map == 3 ? new[] { Ty.Minion, Ty.Rogue, Ty.Ghost } : load.map == 4 ? new[] { Ty.Minion, Ty.Rogue, Ty.Crab } : new[] { Ty.Minion, Ty.Rogue, Ty.Archer }; Champion(who[rng.Next(who.Length)], 1 + rng.Next(4)); if (m >= 9) Champion(Ty.Minion, 1 + rng.Next(4)); }
            foreach (var e in en) { if (e.champ == 0 || e.Dead) continue; if (e.champ != 4 || e.st == St.Rise) continue; if ((e.ct2 -= dt) > 0) continue; e.ct2 = .7f; AddZone(Zk.Lava, e.x, e.z, 1.2f, 2.6f, e.dmg * .3f, "Burning champion"); }
        }
        public Enemy Champion(Ty ty, int power) { var (x, z) = RingPos(); var e = Spawn(ty, x, z); if (e == null) return null; e.champ = power; e.sc *= 1.75f; e.hp = e.max *= power == 3 ? 11 : 16; e.dmg *= 1.35f; if (power == 1) e.sp *= 1.45f; fx.Ring(x, z, .5f, 5, .6f, ChampCol[power], 2); return e; }
        void ChampDown(Enemy e)
        {
            champsDown++; int c = ChampCol[e.champ]; fx.Burst(e.x, 1.4f, e.z, 40, c, 0xffffff, 9, .8f, .45f, 1.6f); fx.Ring(e.x, e.z, .5f, 6, .5f, c, 2); fx.Snd("chime", .35f); for (int i = 0; i < 2; i++) gems.Add(new Gem { x = e.x + R(-1, 1), z = e.z + R(-1, 1), v = 1 + Minute / 5, kind = 2, vy = 5 }); for (int i = 0; i < 5; i++) gems.Add(new Gem { x = e.x + R(-1.4f, 1.4f), z = e.z + R(-1.4f, 1.4f), v = 3 + Minute, vy = 4, a = R(Tau) }); if (R() < .3f) gems.Add(new Gem { x = e.x, z = e.z + .6f, v = 20, kind = 1, vy = 5 });
            if (e.champ == 3) for (int i = 0; i < 6; i++) { float a = i / 6f * Tau; var q = Spawn(e.ty, e.x + Sin(a) * 1.4f, e.z + Cos(a) * 1.4f); if (q != null) { q.st = St.Move; q.Play(Cl.Walk); Push(q, 6, e.x, e.z); } }
        }

        // ---------- the last fight ----------
        public float grave; int firstAt; int FirstCol => firstAt == 1 ? 0x4ab0ff : firstAt == 2 ? 0xff6a1a : 0xb06aff;
        static readonly string[][] FirstPool = { new[] { "sign", "bullets", "rain", "ring", "summon" }, new[] { "wave", "lines", "sign", "charge", "ring" }, new[] { "lava", "cross", "sign", "bullets", "charge" }, new[] { "sign", "cross", "wave", "bullets", "lava" } };
        /// <summary>The Grave Caller was only the last guard.</summary>
        void OpenGrave(Enemy e)
        {
            Each(() => { info.opened = true; info.untouched = untouched; loot.Add(0); loot.Add(0); Souls(120); if (H.dead > 0) StandUp(.5f); }); grave = 5.5f; stop = .25f; fx.Shake(1.4f); foes.Clear(); warns.Clear(); waves.Clear(); foreach (var q in en.ToArray()) if (q != e) Kill(q); foreach (var g in gems) if (g.pull <= 0 && g.kind != 3) g.pull = 1;
            fx.Burst(e.x, 3, e.z, 120, e.T.glow, 0xfff0d0, 15, 1.4f, .6f, 2); fx.Snd("boom", 1); fx.Say("The last seal breaks", "The grave opens");
        }
        void StepGrave(float dt)
        {
            if (grave <= 0 || AllDown) return; grave -= dt; Each(() => { if (H.dead <= 0) Heal(H.max * .12f * dt); }); if (R() < dt * 14) { float a = R(Tau), r = R(1, 9); fx.Part(gx + Sin(a) * r, .2f, gz + Cos(a) * r, 0, R(2, 6), 0, R(.6f, 1.3f), .5f, R() < .5f ? 0xb06aff : 0xffffff, 1.6f, -1); } if (R() < dt * 3) fx.Shake(.35f);
            if (grave > 0) { if (grave > 5) { float b = Math.Abs(H.x) + Math.Abs(H.z) > .1f ? Atan(-H.x, -H.z) : 0; gx = Clamp(H.x + Sin(b) * 9, -30, 30); gz = Clamp(H.z + Cos(b) * 9, -30, 30); } return; }
            foreach (var g in gems) if (g.kind == 3) g.gone = true; boss = Spawn(Ty.First, gx, gz); boss.cd = 1.6f; Each(() => H.charges = MaxDash); fx.Ring(gx, gz, 1, 20, 1.2f, 0xb06aff, 2); fx.Burst(gx, 1, gz, 140, 0xb06aff, 0xffffff, 16, 1.4f, .6f, 2); fx.Shake(1.4f); fx.Snd("roar", 1); fx.Snd("boom", .9f); fx.Say("The First Mage", "He will not let the night end");
        }
        float gx, gz;
        /// <summary>He borrows the magic of his three pupils, one after the other, and then uses all of it.</summary>
        void FirstAI(Enemy e, float dt)
        {
            e.ct2 = Math.Max(0, e.ct2 - e.max * dt / 75); // hits that come too fast lose most of their force, so the fight lasts
            float k = e.hp / e.max; int want = k > .7f ? 0 : k > .42f ? 1 : k > .16f ? 2 : 3; if (want <= firstAt) return; firstAt = want; if (want > 0) e.p2 = true; string[] say = { "", "The Winter King's cold", "The Forge Lord's fire", "The unfinished spell" }, sub = { "", "He learned it from his pupil", "The ground burns", "He says the last words" }; fx.Say(say[want], sub[want]); fx.Snd("roar", .9f); fx.Shake(1); e.job = null; e.cd = .5f; e.next = want == 3 ? "sign" : "summon"; fx.Ring(e.x, e.z, 1, 16, .9f, FirstCol, 2); if (want == 3) p3 = true;
        }
    }
}
