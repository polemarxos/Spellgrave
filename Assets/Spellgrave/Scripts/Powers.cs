using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>What gear, sets and relics do during a run.</summary>
    public partial class Sim
    {
        public List<int> relics = new List<int>(), loot = new List<int>(); public int relic, picking; readonly List<float> count = new List<float>(), rest = new List<float>(); public float mightT, hasteT, dashMight, ward, wardMax, demonT; float demonIn = 60, contractIn, fearIn;
        bool On(Fl f) => S.fl[(int)f]; public int MaxDash => H.D.dashes + S.dashes;
        void Ward(float v) { ward = Math.Min(ward + v, H.max * .8f); wardMax = Math.Max(ward, 1); fx.Ring(H.x, H.z, 2, .9f, .3f, 0x9fd8ff, 1.2f); }
        void Trigger(Tr t, Sk s = Sk.Count)
        {
            if (H.dead > 0 || won > 0) return; var p = S.powers; for (int i = 0; i < p.Count; i++) { if (p[i].t != t || (t == Tr.Cast && p[i].s != s)) continue; while (count.Count <= i) { count.Add(0); rest.Add(-9); } if (++count[i] < p[i].n || clock - rest[i] < (t == Tr.Crit || t == Tr.Kill ? .5f : t == Tr.Hurt ? 1.5f : .2f)) continue; count[i] = 0; rest[i] = clock; var q = p[i]; In(.03f, () => Do(q)); }
        }
        void StepPowers(float dt)
        {
            mightT -= dt; hasteT -= dt; dashMight -= dt; demonT -= dt; contractIn -= dt; fearIn -= dt; H.chill -= dt; if (ward > 0) ward = Math.Max(0, ward - dt * .6f); if (H.dead > 0 || won > 0) return;
            var p = S.powers; for (int i = 0; i < p.Count; i++) { if (p[i].t != Tr.Time) continue; while (count.Count <= i) { count.Add(0); rest.Add(-9); } if ((count[i] += dt) < p[i].n) continue; count[i] = 0; Do(p[i]); }
            if (On(Fl.DemonForm) && (demonIn -= dt) <= 0) { demonIn = 60; demonT = 10; fx.Ring(H.x, H.z, 1, 8, .6f, 0xff3030, 2); fx.Burst(H.x, 1.2f, H.z, 50, 0xff3a2a, 0x9a1aff, 9, .8f, .6f, 1.6f); fx.Snd("roar", .4f); fx.Shake(.3f); src = "The Last Bargain"; Explode(H.x, H.z, 5, Pd(40), kb: 10, c1: 0xff5a4a, c2: 0x7a0a2a); }
            if (demonT > 0 && R() < dt * 40) fx.Part(H.x + R(-.6f, .6f), R(.2f, 2.2f), H.z + R(-.6f, .6f), 0, 2.4f, 0, .5f, .8f, R() < .6f ? 0xff2a1a : 0xa02aff, 1.4f, -1); if (dashMight > 0 && R() < dt * 26) fx.Part(H.x + R(-.5f, .5f), R(.3f, 2), H.z + R(-.5f, .5f), 0, 1.6f, 0, .4f, .5f, 0xc09aff, 1.4f, -1); if (mightT > 0 && R() < dt * 20) fx.Part(H.x + R(-.5f, .5f), R(.3f, 2), H.z + R(-.5f, .5f), 0, 1.6f, 0, .4f, .5f, 0xffa040, 1.3f, -1);
        }
        /// <summary>Damage of a gear power: grows with the hero's level.</summary>
        float Pd(float d) => d * .6f * (1 + H.lv * .055f);
        void Do(Power p)
        {
            if (H.dead > 0 || won > 0) return; src = "Gear and relics"; float v = p.v; Enemy e; switch (p.e)
            {
                case Ef.Nova: Explode(H.x, H.z, 4.6f * Ar, Pd(30), kb: 7, c1: H.D.color, c2: 0x5a3a8a); fx.Snd("boom", .3f); break;
                case Ef.Chain: e = Closest(H.x, H.z, 13); if (e != null) { Lightning(H.x, 2, H.z, e, 6, Pd(20)); fx.Snd("zap", .3f); } break;
                case Ef.Freeze: fx.Ring(H.x, H.z, .6f, 6.2f * Ar, .45f, 0x5fb8ff, 1.6f); fx.Snd("ice", .4f); Near(H.x, H.z, 5.6f * Ar, q => Hurt(q, Pd(9), 2, freeze: 1.6f, col: 0xa8e8ff)); break;
                case Ef.Heal: Heal(v); fx.Burst(H.x, 1.4f, H.z, 10, 0x8affa0, 0xd0ffd8, 3, .5f, .3f, 1.4f); break;
                case Ef.Ward: Ward(v * (1 + H.lv * .02f)); break; case Ef.Haste: hasteT = Math.Max(hasteT, v); break; case Ef.Might: mightT = Math.Max(mightT, v); break;
                case Ef.Venom: AddZone(Zk.Venom, H.x, H.z, 2.9f * Ar, 4.5f, Pd(9), "Gear and relics"); break; case Ef.Fire: AddZone(Zk.Fire, H.x, H.z, 2.3f * Ar, 3.5f, Pd(9), "Gear and relics"); break;
                case Ef.Ready: H.cd[(int)p.s] = Math.Min(H.cd[(int)p.s], .05f); break;
                case Ef.Meteor: for (int i = 0; i < v; i++) { e = Dense(13, 3); if (e == null) break; float l = .65f + i * .15f, x = e.x + (i > 0 ? R(-3, 3) : 0), z = e.z + (i > 0 ? R(-3, 3) : 0); mets.Add(new Meteor { k = Mk.Fire, src = "Gear and relics", x = x, z = z, l = l, L = l, r = 2.7f * Ar, d = Pd(34), rx = R(5) }); } break;
                case Ef.Curse: for (int i = 0; i < 3; i++) { e = Closest(H.x, H.z, 12, q => q.curse <= 0); if (e == null) break; Curse(e, Math.Max(CurseD, Pd(7))); fx.Bolt(H.x, 1.5f, H.z, e.x, 1.2f * e.sc, e.z, 0xe0306a, .05f, .3f); } break;
                case Ef.Quake: { var seen = new HashSet<Enemy>(); float a = R(Tau); for (int i = 0; i < 6; i++) Fissure(H.x, H.z, a + i * Tau / 6, 4, 1.4f, 1.1f, Pd(26), "Gear and relics", .5f, 0xc89a68, seen); fx.Snd("spikes", .35f); break; }
                case Ef.Blades: { float a = R(Tau); for (int i = 0; i < 8; i++) { var s = Shoot(Look.Blade, a + i * Tau / 8, 17, .6f, Pd(17), "Gear and relics", H.x, H.z); s.pierce = 99; s.r = .6f; s.kb = 3; s.col = 0xe8f0ff; } fx.Snd("swing", .35f); break; }
                case Ef.Skeleton: { int n = 0; foreach (var a in allies) if (a.k == Al.Skel && a.gone <= 0) n++; if (n < 10) Summon(Al.Skel, H.x + R(-2, 2), H.z + R(-2, 2)); break; }
                case Ef.Knights: { e = Dense(14, 3) ?? Closest(H.x, H.z, 14); float a = e != null ? Aim(e, 0) : H.rot; for (int i = -1; i <= 1; i++) { var s = Shoot(Look.Rider, a, 13, 1.7f, Pd(27), "Gear and relics", H.x - Sin(a) * 4 + Cos(a) * i * 2.2f, H.z - Cos(a) * 4 - Sin(a) * i * 2.2f); s.pierce = 999; s.r = 1.15f; s.kb = 7; s.col = 0xc0e0ff; } fx.Snd("whoosh_heavy", .4f); break; }
                case Ef.Traps: for (int i = 0; i < 3; i++) { var z = AddZone(Zk.Trap, H.x + Sin(i * 2.1f) * 2, H.z + Cos(i * 2.1f) * 2, 3.1f * Ar, 9, Pd(38), "Gear and relics"); z.tick = .25f; } break;
                case Ef.Feathers: for (int i = 0; i < 6; i++) { var s = Shoot(Look.Feather, i * Tau / 6 + clock, 13, 2.2f, Pd(13), "Gear and relics", H.x, H.z); s.home = 7; s.col = 0xffe8a8; } break;
                case Ef.Slow: fx.Ring(H.x, H.z, .6f, 7, .5f, 0x9aa8ff, 1.3f); Near(H.x, H.z, 6.5f, q => Slow(q, .5f, 2.5f)); break; case Ef.Souls: Souls(v); break;
            }
        }
        /// <summary>The last things that stand between a hero and death.</summary>
        bool Cheat()
        {
            if (On(Fl.Contract) && contractIn <= 0) foreach (var a in allies) if (a.k == Al.Demon && a.gone <= 0) { a.hp = 0; contractIn = 180; Rise(.5f, "The contract holds", "Your demon died for you"); return true; }
            if (On(Fl.NoFear) && fearIn <= 0) { fearIn = 180; Rise(.33f, "Not today", ""); return true; } if (H.revive > 0) { H.revive--; Rise(.5f, "Not yet", "You rise again"); return true; } return false;
        }
        void Rise(float hp, string a, string b) { H.hp = H.max * hp; H.inv = 2.5f; src = "Second Life"; fx.Ring(H.x, H.z, 1, 16, .9f, 0xffd27a, 2); fx.Say(a, b); fx.Snd("chime", 1); Explode(H.x, H.z, 9, 120, kb: 16); }

        public List<Card> RelicCards() { var r = new List<Card>(); var o = new List<int>(); for (int i = 0; i < RelicDef.All.Length; i++) if (!relics.Contains(i)) o.Add(i); while (r.Count < 3 && o.Count > 0) { int k = rng.Next(o.Count), i = o[k]; o.RemoveAt(k); var d = RelicDef.All[i]; r.Add(new Card { name = d.name, tag = "Relic, for this run", text = d.perk.text, color = d.color, icon = d.icon, go = () => { relics.Add(i); info.relics.Add(i); Calc(); if (H.charges < MaxDash && d.name == "Second Shadow") H.charges++; } }); } return r; }

        // ---------- mini-bosses ----------
        public Enemy mini, mini2; int minis;
        void Minis()
        {
            float[] at = { 300, 600 }; if (minis >= 2 || t < at[minis] || boss != null) return; int k = minis++; float b = Atan(-H.x, -H.z); for (int i = 0; i < (Abyss >= 5 ? 2 : 1); i++) { float a = b + (i == 0 ? 0 : 1.6f); var e = Spawn(map.minis[(k + i) % 2], Clamp(H.x + Sin(a) * 11, -40, 40), Clamp(H.z + Cos(a) * 11, -40, 40)); e.cd = 1.5f; if (i == 0) mini = e; else mini2 = e; } fx.Say(mini.T.name, mini2 != null && !mini2.Dead ? "They come in pairs down here" : "He carries a relic"); fx.Snd("roar", .7f); fx.Shake(.7f);
        }
        void MiniDown(Enemy e) { fx.Shake(.9f); stop = .15f; fx.Burst(e.x, 2, e.z, 90, 0xffd27a, 0xfff0d0, 13, 1.2f, .6f, 1.8f); fx.Ring(e.x, e.z, 1, 14, .8f, 0xffd27a, 2); fx.Snd("boom", .7f); gems.Add(new Gem { x = e.x, z = e.z, v = 1, kind = 3, vy = 6 }); for (int i = 0; i < 6; i++) gems.Add(new Gem { x = e.x + R(-2, 2), z = e.z + R(-2, 2), v = 2 + Minute / 3, kind = 2, vy = 5 }); if ((mini == null || mini.Dead) && (mini2 == null || mini2.Dead)) fx.Say(e.T.name + " is down", "Take the chest"); if (mini2 == e) mini2 = null; }
        void OpenChest() { relic++; loot.Add(1); Heal(H.max); fx.Snd("chain_creak", .8f); fx.Snd("chime", .8f); fx.Burst(H.x, 1.3f, H.z, 50, 0xffd27a, 0xffffff, 8, .9f, .5f, 1.7f, 0, -2); }
        /// <summary>Endless levels after the fifth difficulty.</summary>
        public int Abyss => Math.Max(0, load.diff - 4);

        /// <summary>Hundreds of small gems lying about melt together into bigger ones.</summary>
        void MeltGems() { if (gems.Count < 130) return; for (int n = 0; n < 14; n++) { var a = gems[rng.Next(gems.Count)]; if (a.kind != 0 || a.pull > 0 || a.gone) continue; foreach (var b in gems) if (b != a && b.kind == 0 && !b.gone && b.pull <= 0 && Math.Abs(b.x - a.x) < 2.6f && Math.Abs(b.z - a.z) < 2.6f) { a.v += b.v; b.gone = true; if (a.v > 60) break; } } }
    }
}
