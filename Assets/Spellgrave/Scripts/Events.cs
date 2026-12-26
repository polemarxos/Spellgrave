using System;
using System.Collections.Generic;

namespace Spellgrave
{
    public partial class Sim
    {
        // ---------- waves ----------
        int surge; float SurgeT => Abyss >= 30 ? 100 : 150; float eliteAt = 75;
        public int Minute => (int)(t / 60);
        Ty Roll(float m)
        {
            bool big = m > 1.2f && R() < .022f + m * .0055f; if (load.map == 3 && !big && m > .6f && R() < .17f) return Ty.Ghost; if (big) return load.map == 1 && R() < .4f ? Ty.Yeti : load.map > 0 && R() < .65f ? map.elite : Ty.Warrior; float r = R(); if (load.map == 1 && m > .8f && R() < .2f) return Ty.Imp; if (load.map == 2 && m > 1.6f && R() < .1f) return Ty.Cultist; if (load.map == 2 && m > 3 && R() < .055f) return Ty.Drake;
            float caster = m < (load.map > 1 ? 3.5f : 6) ? 0 : load.map > 1 ? .05f : .035f, archer = m < (load.map == 1 ? 2 : 3.5f) ? 0 : load.map == 1 ? .1f : .06f, wraith = m < 2 ? 0 : Math.Min(.16f, .04f + m * .012f), runner = m < .4f ? 0 : .26f;
            if (Abyss >= 25) { caster *= 2; archer *= 2; } return (r -= caster) < 0 ? Ty.Caster : (r -= archer) < 0 ? Ty.Archer : (r -= wraith) < 0 ? Ty.Wraith : (r -= runner) < 0 ? Ty.Rogue : Ty.Minion;
        }
        void Director(float dt)
        {
            if (boss != null || won > 0 || AllDown) return; float m = t / 60; int alive = 0; foreach (var e in en) if (!e.Dead && e.tag == null) alive++; float want = Math.Min(300, (13 + m * 17 + m * m * .5f) * level.count * CoCount), lull = m % 2.5f < .35f && m > 1 ? .5f : 1; spawnAcc += dt * (alive < want * lull ? 2.6f + m * 2.4f : 0);
            while (spawnAcc > 1) { spawnAcc--; var (x, z) = RingPos(); Spawn(Roll(m), x, z); }
            if (t > eliteAt) { eliteAt += Math.Max(24, 58 - m * 2.6f); for (int i = 0; i < 1 + (int)(m / 5); i++) { var (x, z) = RingPos(); Spawn(load.map > 0 ? map.elite : Ty.Warrior, x, z); } }
            // every two and a half minutes the dead come from all sides at once
            if ((int)((t + 60) / SurgeT) > surge && t < BossAt - 20) { surge = (int)((t + 60) / SurgeT); string[] say = { "They come from all sides", "The ground opens", "No way out", "The night thickens", "They smell the dawn" }; fx.Say(say[(surge - 1) % 5], "Break through the ring"); fx.Snd("roar", .5f); fx.Shake(.5f); int n = 34 + surge * 9; var around = AnySeat(); me = around; for (int i = 0; i < n; i++) { float a = i / (float)n * Tau, r = 13.5f, x = H.x + Sin(a) * r, z = H.z + Cos(a) * r; if (Len(x, z) < Arena - 1) Spawn(i % 11 == 0 ? (load.map > 0 ? map.elite : Ty.Warrior) : i % 3 == 0 ? Ty.Rogue : Ty.Minion, x, z); } }
            if (t < BossAt) return; foreach (var e in en.ToArray()) { if (e.T.mini && !e.Dead) { gems.Add(new Gem { x = e.x, z = e.z, v = 1, kind = 3 }); en.Remove(e); continue; } Kill(e); } if (ev != null) EndEvent(false); foes.Clear(); foreach (var g in gems) if (g.pull <= 0 && g.kind != 3) g.pull = 1; // the field is cleared for the fight
            float b = Math.Abs(H.x) + Math.Abs(H.z) > .1f ? Atan(-H.x, -H.z) : 0; boss = Spawn(map.boss, H.x + Sin(b) * 9, H.z + Cos(b) * 9); boss.cd = 1.2f; mini = mini2 = null; fx.Say(boss.T.name, "Watch the marks on the ground, and dash"); fx.Shake(1); fx.Snd("roar", .9f); fx.Snd("boom", .7f);
        }

        // ---------- map events ----------
        public MapEvent ev; float nextEv = 32; int lastEv = -1, lastPl = -1;
        static readonly string[] EvName = { "The old shrine", "A cursed chest", "A grave robber", "The dead lanterns", "A dark ritual", "A trapped soul" }, EvTip = { "Stand in the circle until it wakes", "Open it, then survive the ambush", "Catch him before he gets away", "Light all four lanterns", "Break it: defeat all three mages", "Keep it safe until it is free" };
        public static readonly string[] EvPrize = { "Double upgrade", "Free upgrade and souls", "Souls", "Full heal and souls", "Free upgrade", "Free upgrade and souls" };
        /// <summary>Put an event on the map. The kind can be forced by the self-test.</summary>
        public void StartEvent(int kind = -1)
        {
            int k = kind; if (k < 0) do k = rng.Next((int)Ev.Count); while (k == lastEv || (k == (int)Ev.Ritual && t < 100)); lastEv = k; float x = 0, z = 0; int p; do p = rng.Next(3); while (p == lastPl); lastPl = p;
            if (k == (int)Ev.Shrine || k == (int)Ev.Ritual) (x, z) = plazas[p]; else { bool ok = false; for (int i = 0; i < 40 && !ok; i++) { float a = R(Tau), r = R(13, 24); x = H.x + Sin(a) * r; z = H.z + Cos(a) * r; ok = Len(x, z) < Arena - 7; if (ok) foreach (var c in cols) if (Len(c.x - x, c.z - z) < c.r + 2.2f) { ok = false; break; } } if (!ok) (x, z) = plazas[p]; }
            ev = new MapEvent { k = (Ev)k, x = x, z = z, name = EvName[k], tip = EvTip[k], left = k == (int)Ev.Thief ? 32 : 55 }; ev.L = ev.left;
            if (ev.k == Ev.Thief) { ev.thief = Spawn(Ty.Thief, x, z); if (ev.thief == null) { ev = null; return; } ev.thief.tag = ev; ev.on = true; }
            if (ev.k == Ev.Lanterns) { ev.spots = new List<(float, float, bool)>(); for (int i = 0; i < 4; i++) { float a = i / 4f * Tau + .6f, r = R(7, 9.5f), lx = x + Sin(a) * r, lz = z + Cos(a) * r; float o = Len(lx, lz); if (o > Arena - 3) { lx *= (Arena - 3) / o; lz *= (Arena - 3) / o; } Block(ref lx, ref lz, 1.2f); ev.spots.Add((lx, lz, false)); } }
            fx.Say(ev.name, ev.tip); fx.Snd("chime", .5f); fx.Ring(x, z, 1, 9, .9f, 0xffd27a, 1.8f);
        }
        void Ambush(int n, float r0, float r1, object tag, bool elite) { for (int i = 0; i < n; i++) { float a = i / (float)n * Tau, r = R(r0, r1); var e = Spawn(elite && i % 9 == 0 ? (load.map > 0 ? map.elite : Ty.Warrior) : i % 5 == 4 && t > 90 ? Ty.Wraith : i % 3 != 0 ? Ty.Minion : Ty.Rogue, Clamp(ev.x + Sin(a) * r, -43, 43), Clamp(ev.z + Cos(a) * r, -43, 43)); if (e != null) e.tag = tag; } }
        int Tagged() { int n = 0; foreach (var e in en) if (!e.Dead && e.tag == ev) n++; return n; }
        void EndEvent(bool good)
        {
            var q = ev; ev = null; nextEv = t + R(34, 50); foreach (var e in en) if (e.tag == q) { e.tag = null; e.still = false; } if (q.soul != null && !good) q.soul.hp = 0;
            if (!good) { if (boss == null && t < BossAt) fx.Say(q.k == Ev.Thief ? "He got away" : q.k == Ev.Soul && q.on ? "The soul is lost" : q.k == Ev.Ritual ? "The ritual is complete" : "Too late", q.k == Ev.Ritual ? "Something big climbs out" : ""); if (q.k == Ev.Ritual && t < BossAt) for (int i = 0; i < 2 + Minute / 4; i++) Spawn(load.map > 0 ? map.elite : Ty.Warrior, q.x + R(-3, 3), q.z + R(-3, 3)); if (q.thief != null && !q.thief.Dead) { fx.Smoke(q.thief.x, q.thief.z, 14, 1.4f); en.Remove(q.thief); } return; }
            bool gift = q.k == Ev.Chest && R() < .3f; Each(() => { info.events++; Trigger(Tr.Event); if (S.eventK > 0) Heal(30); if (gift) loot.Add(2); info.kinds.Add((int)q.k); Reward(q.k, (6 + Minute * .8f) * (1 + S.eventK)); }); src = "Events"; fx.Snd("chime", .9f); fx.Ring(H.x, H.z, 1, 14, .8f, 0xffd27a, 2); switch (q.k)
            {
                case Ev.Shrine: Explode(q.x, q.z, 7, 60 + Minute * 12, kb: 12); break;
                case Ev.Lanterns: foreach (var s in q.spots) Explode(s.x, s.z, 5, 50 + Minute * 10, burn: 6); break;
                case Ev.Ritual: Explode(q.x, q.z, 6, 60 + Minute * 12, kb: 10); break;
                case Ev.Soul: q.soul.life = 0; fx.Burst(q.soul.x, 1.5f, q.soul.z, 60, 0x8af0ff, 0xffffff, 9, 1, .5f, 1.6f, 0, -4); break;
            }
            fx.Say(q.k == Ev.Thief ? "Got him" : "Well done", EvPrize[(int)q.k]);
        }
        void Reward(Ev k, float v) { switch (k) { case Ev.Shrine: bless++; Souls(v * .5f); Heal(20); break; case Ev.Chest: free++; Souls(v * 1.4f); break; case Ev.Thief: Souls(v * 2.4f); break; case Ev.Lanterns: Heal(H.max); Souls(v); break; case Ev.Ritual: free++; Souls(v * .5f); break; case Ev.Soul: free++; Souls(v); break; } }
        void StepEvents(float dt)
        {
            if (boss != null || won > 0 || AllDown) return; if (ev != null) me = NearSeat(ev.x, ev.z); if (ev == null) { if (t > nextEv && t < BossAt - 40) StartEvent(); return; }
            var q = ev; q.left -= dt; float d = Len(H.x - q.x, H.z - q.z); bool inn = d < q.r;
            switch (q.k)
            {
                case Ev.Shrine: if (inn) { if (!q.on) { q.on = true; fx.Snd("chain_creak", .7f); Ambush(14 + Minute * 3, 8, 11, null, t > 120); } q.p += dt / 9; q.left = Math.Max(q.left, 12); if (R() < dt * 30) { float a = R(Tau); fx.Part(q.x + Sin(a) * 4.2f, .1f, q.z + Cos(a) * 4.2f, 0, R(1.5f, 4), 0, .9f, .5f, 0xffb45a, 1.5f); } } else q.p = Math.Max(0, q.p - dt / 16); if (q.p >= 1) { EndEvent(true); return; } break;
                case Ev.Chest: if (!q.on) { if (d < 1.9f) { q.on = true; q.left = 45; q.waves = 16 + Minute * 3; fx.Say("It was a trap", "Defeat them all to open it"); fx.Snd("chain_creak", 1); fx.Shake(.4f); Ambush(q.waves, 7, 10, q, t > 60); } } else { int n = Tagged(); q.p = 1 - n / (float)q.waves; if (n == 0) { EndEvent(true); return; } } break;
                case Ev.Thief: q.x = q.thief.x; q.z = q.thief.z; q.p = 1 - q.thief.hp / q.thief.max; if (q.thief.Dead) { EndEvent(true); return; } break;
                case Ev.Lanterns: { int lit = 0; for (int i = 0; i < 4; i++) { var s = q.spots[i]; me = NearSeat(s.x, s.z); if (!s.lit && Len(H.x - s.x, H.z - s.z) < 1.8f) { s.lit = true; q.spots[i] = s; if (!q.on) { q.on = true; q.left = 26; } fx.Snd("fire", .6f); fx.Burst(s.x, 2, s.z, 24, 0xffb04a, 0xffe09a, 5, .7f, .5f, 1.5f); fx.Light(s.x, s.z, 0xffa03a, 1.4f); var o = (q.x, q.z); q.x = s.x; q.z = s.z; Ambush(5 + Minute, 7, 9, null, false); (q.x, q.z) = o; } if (s.lit) lit++; } q.p = lit / 4f; if (lit == 4) { EndEvent(true); return; } break; }
                case Ev.Ritual: if (!q.on) { q.on = true; q.left = 42; q.L = 42; for (int i = 0; i < 3; i++) { float a = i / 3f * Tau; var e = Spawn(Ty.Caster, q.x + Sin(a) * 3.2f, q.z + Cos(a) * 3.2f); if (e == null) continue; e.tag = q; e.still = true; e.jx = a + Pi; e.hp = e.max = e.max * 4; } } else { int n = Tagged(); q.p = 1 - n / 3f; if (R() < dt * 30) fx.Part(q.x + R(-.6f, .6f), .2f, q.z + R(-.6f, .6f), 0, R(2, 6), 0, 1, .6f, 0xc86aff, 1.4f, -.8f); if (n == 0) { EndEvent(true); return; } } break;
                case Ev.Soul: if (!q.on) { if (d < 3.5f) { q.on = true; q.left = 60; Summon(Al.Soul, q.x, q.z); q.soul = allies[allies.Count - 1]; q.soul.hp = q.soul.max *= level.dmg * map.dmg * (1 + Minute * .08f); fx.Snd("chain_creak", .8f); } } else { q.p += dt / 22; if ((q.spawn -= dt) <= 0) { q.spawn = 3; Ambush(5 + Minute, 9, 12, null, false); } if (q.soul.hp <= 0) { EndEvent(false); return; } if (q.p >= 1) { EndEvent(true); return; } } break;
            }
            if (q.left <= 0) EndEvent(false);
        }

        // ---------- bosses ----------
        float BossDmg => 1.35f * (boss != null && boss.ty == Ty.First ? 1.3f : 1) * level.dmg * map.dmg; int BossCol => boss != null && boss.ty == Ty.First ? FirstCol : load.map == 0 ? 0x3fe07a : load.map == 1 ? 0x4ab0ff : load.map == 2 ? 0xff6a1a : boss != null ? PageCol : 0x5ac0ff; public const int PageCol = 0xffd272;
        void AddWarn(float x, float z, float r, float delay, float dmg, bool slam = false, bool lava = false) => warns.Add(new Warn { x = x, z = z, r = r, l = delay, L = delay, dmg = dmg * BossDmg, slam = slam, lava = lava, col = BossCol });
        void Bullets(float x, float z, float a0, int n, float spread, float speed, float dmg, bool orb) { for (int i = 0; i < n; i++) { float a = a0 + (n > 1 ? (i - (n - 1) / 2f) * spread : 0); foes.Add(new Foe { x = x + Sin(a) * 1.5f, z = z + Cos(a) * 1.5f, vx = Sin(a) * speed, vz = Cos(a) * speed, l = 24 / speed, dmg = dmg * BossDmg, orb = orb, col = BossCol }); } }
        static readonly string[][] Pool = { new[] { "rain", "lines", "wave", "summon", "bullets" }, new[] { "charge", "bullets", "wave", "lines", "ring", "summon" }, new[] { "lava", "cross", "bullets", "charge", "wave", "summon" }, new[] { "verse", "words", "pages", "rain", "summon" } };
        static Cl Clip(string k) => k == "atk" || k == "charge" || k == "cross" || k == "sweep" || k == "flame" ? Cl.Atk : k == "lines" || k == "verse" || k == "vanish" ? Cl.Long : k == "summon" || k == "point" ? Cl.Summon : Cl.Cast;
        bool p3; void BossAI(Enemy e, float dt, float d, float aim)
        {
            if (e.ty == Ty.First) FirstAI(e, dt);
            e.wx = e.wz = 0; bool mb = e.T.mini, p2 = e.hp < e.max * .5f && !mb; if (!mb && e.ty != Ty.First && Abyss >= 15 && !p3 && e.hp < e.max * .22f) { p3 = true; fx.Say("It will not die quietly"); fx.Snd("roar", .9f); e.job = null; e.cd = .2f; e.next = "summon"; fx.Shake(1); } float hurry = p3 ? 3.2f : load.diff == 0 ? 1 : load.diff >= 2 ? 2 : 1.3f; if (p2 && !e.p2 && e.ty != Ty.First) { e.p2 = true; fx.Say(load.map == 0 ? "The graves answer" : load.map == 1 ? "The cold bites deeper" : load.map == 2 ? "The forge roars" : "He turns the page", load.map == 3 ? "Two lines at once" : ""); fx.Snd("roar", .8f); e.job = null; e.cd = .4f; e.next = "summon"; fx.Shake(.8f); }
            if (e.job == null)
            {
                e.Play(d > 4 ? Cl.Walk : Cl.Idle, .25f); if (d > 4) { float s = e.sp * (p2 ? 1.25f : 1); e.wx = Sin(aim) * s; e.wz = Cos(aim) * s; } e.rot += Clamp(Turn(e.rot, aim), -3 * dt, 3 * dt); e.cd -= dt * ((p2 ? 1.4f : 1) * hurry - 1);
                if (e.cd <= 0) { var pool = e.T.pool ?? (e.ty == Ty.First ? FirstPool[firstAt] : Pool[load.map]); string k = e.next; if (k == null) { if (d < 5.5f && R() < .5f) k = "atk"; else do k = pool[rng.Next(pool.Length)]; while (k == e.last); } if (mb && k == "summon") k = "wave"; e.last = k; e.next = null; e.job = k; e.jt = 0; e.jn = 0; e.Play(Clip(k), .2f); if (R() < .3f) fx.Snd("growl", .5f); }
                return;
            }
            e.jt += dt; var j = e.job; if (e.jt < .4f) e.rot += Clamp(Turn(e.rot, aim), -4 * dt, 4 * dt); float end = 1.6f;
            switch (j)
            {
                case "atk": end = 1.35f; if (e.jn == 0) { e.jn = 1; AddWarn(e.x + Sin(e.rot) * 3.4f, e.z + Cos(e.rot) * 3.4f, 3.9f, .72f, 28, true); } break;
                case "rain": end = 2.3f; if (e.jn < (p2 ? 14 : 9) && e.jt > .35f + e.jn * .12f) { e.jn++; bool f = e.jn % 3 == 1; AddWarn(H.x + (f ? H.vx * .4f : R(-6, 6)), H.z + (f ? H.vz * .4f : R(-6, 6)), 2.2f, .9f, 20); } break;
                case "lines": end = 1.9f; if (e.jn == 0) { e.jn = 1; int w = p2 ? 2 : 1; for (int a = -w; a <= w; a++) for (int i = 1; i < 11; i++) { float b = aim + a * .42f; AddWarn(e.x + Sin(b) * i * 2.3f, e.z + Cos(b) * i * 2.3f, 1.35f, .62f + i * .06f, 18); } } break;
                case "wave": end = p2 ? 2.8f : 2; if (e.jn < (p2 ? 3 : 2) && e.jt > .55f + e.jn * .75f) { e.jn++; waves.Add(new Wave { x = e.x, z = e.z, dmg = 18 * BossDmg, col = BossCol }); fx.Ring(e.x, e.z, 1, 19, 1.8f, BossCol, 2, true); fx.Shake(.4f); fx.Snd("boom", .5f); } break;
                case "bullets": end = 2.4f; if (e.jn < (p2 ? 5 : 3) && e.jt > .5f + e.jn * .36f) { e.jn++; int n = p2 ? 20 : 14; Bullets(e.x, e.z, e.jn * .22f + e.rot, n, Tau / n, 6.4f, 15, true); fx.Snd("whoosh_heavy", .4f); } break;
                case "ring": end = 2; if (e.jn < 2 && e.jt > .3f + e.jn * .8f) { e.jn++; float r0 = e.jn == 1 ? 5.5f : 2.2f; for (int i = 0; i < 14; i++) { float a = i / 14f * Tau; AddWarn(H.x + Sin(a) * r0, H.z + Cos(a) * r0, 1.4f, .95f, 20); } } break;
                case "charge": end = 2.1f + (p2 ? 1.1f : 0); { float u = e.jt % 1.1f; int c = (int)(e.jt / 1.1f); if (e.jn == c * 2 && c < (p2 ? 2 : 1)) { e.jn++; e.rot = aim; e.jx = Sin(aim); e.jz = Cos(aim); for (int i = 0; i < 8; i++) AddWarn(e.x + e.jx * (2 + i * 2), e.z + e.jz * (2 + i * 2), 1.9f, .6f + i * .035f, 24); } if (u > .55f && u < .95f && c < (p2 ? 2 : 1)) { e.wx = e.jx * 42; e.wz = e.jz * 42; if (e.jn == c * 2 + 1) { e.jn++; fx.Snd("whoosh_heavy", .8f); fx.Shake(.4f); } } } break;
                case "cross": end = 1.9f; if (e.jn == 0) { e.jn = 1; int arms = p2 ? 8 : 4; for (int a = 0; a < arms; a++) for (int i = 1; i < 10; i++) { float b = aim + a / (float)arms * Tau; AddWarn(e.x + Sin(b) * i * 2.4f, e.z + Cos(b) * i * 2.4f, 1.5f, .7f + i * .05f, 22, false, i % 3 == 0); } } break;
                case "sign": end = 2.4f; if (e.jn < (p2 ? 2 : 1) && e.jt > .2f + e.jn * 1.1f) { e.jn++; float a0 = R(Tau), q = 8.5f; for (int i = 0; i < 5; i++) { float a = a0 + i * 2 * Tau / 5, b = a0 + (i + 1) * 2 * Tau / 5, x0 = H.x + Sin(a) * q, z0 = H.z + Cos(a) * q, x1 = H.x + Sin(b) * q, z1 = H.z + Cos(b) * q; for (int k = 0; k < 7; k++) AddWarn(x0 + (x1 - x0) * k / 7, z0 + (z1 - z0) * k / 7, 1.25f, 1.05f + k * .02f, 22); } fx.Ring(H.x, H.z, q - 1, q, .9f, FirstCol, 2); fx.Snd("chime", .4f); } break;
                case "lava": end = 2.2f; if (e.jn < (p2 ? 9 : 6) && e.jt > .3f + e.jn * .16f) { e.jn++; bool f = e.jn % 3 == 1; AddWarn(H.x + (f ? H.vx * .4f : R(-7, 7)), H.z + (f ? H.vz * .4f : R(-7, 7)), 2.5f, .95f, 22, false, true); } break;
                // ---- the tower ----
                case "verse": end = p2 ? 2.9f : 2; if (e.jn < (p2 ? 2 : 1) && e.jt > .15f + e.jn * .95f) { e.jn++; int w = p2 ? 2 : 1; float o = e.jn == 2 ? .2f : 0; for (int a = -w; a <= w; a++) for (int i = 1; i < 12; i++) { float b = aim + a * .42f + o; AddWarn(e.x + Sin(b) * i * 2.2f, e.z + Cos(b) * i * 2.2f, 1.3f, .75f + i * .055f, 19); } fx.Snd("chime", .35f); } break;
                case "words": end = p2 ? 3.4f : 2.6f; if (e.jn < (p2 ? 2 : 1) && e.jt > .35f + e.jn * 1.2f) { e.jn++; const int N = 36; float gap = R(Tau), cx = H.x, cz = H.z; for (int i = 0; i < N; i++) { float a = gap + i / (float)N * Tau; if (Math.Abs(Turn(gap, a)) < .36f) continue; foes.Add(new Foe { x = cx + Sin(a) * 11.5f, z = cz + Cos(a) * 11.5f, vx = -Sin(a) * 3.5f, vz = -Cos(a) * 3.5f, l = 3.1f, dmg = 17 * BossDmg, orb = true, col = PageCol }); } fx.Ring(cx, cz, 12, 11, .7f, PageCol, 2); fx.Snd("chime", .5f); } break;
                case "pages": end = mb ? 2.2f : 2.6f; { int arms = mb ? 2 : p2 ? 4 : 3; while (e.jn < 20 && e.jt > .45f + e.jn * .075f) { e.jn++; Bullets(e.x, e.z, e.rot + e.jn * .27f, arms, Tau / arms, 6.2f, 14, false); if (e.jn % 5 == 1) fx.Snd("whoosh_light", .4f); } } break;
                case "vanish": end = 2.7f; if (e.jn == 0 && e.jt > .55f) { e.jn = 1; float b = Len(H.vx, H.vz) > 1 ? Atan(H.vx, H.vz) : H.rot; fx.Smoke(e.x, e.z, 10, 1.4f, 0x4a2c8c, .5f); float x = H.x - Sin(b) * 3, z = H.z - Cos(b) * 3, o = Len(x, z); if (o > Arena - 2) { x *= (Arena - 2) / o; z *= (Arena - 2) / o; } e.x = x; e.z = z; e.vx = e.vz = e.kx = e.kz = 0; e.rot = Atan(H.x - x, H.z - z); AddWarn(x + Sin(e.rot) * 2.6f, z + Cos(e.rot) * 2.6f, 3.4f, 1.4f, 27, true); fx.Snd("whoosh_heavy", .6f); } if (e.jn == 1 && e.jt > 1.3f) { e.jn = 2; e.Play(Cl.Atk, .15f); fx.Snd("growl", .5f); } break;
                case "point": end = 2.3f; if (e.jn < 3 && e.jt > .35f + e.jn * .5f) { e.jn++; float a = R(Tau), cx = H.x + (e.jn > 1 ? H.vx * .4f : 0), cz = H.z + (e.jn > 1 ? H.vz * .4f : 0); for (int i = -6; i <= 6; i++) AddWarn(cx + Sin(a) * i * 2, cz + Cos(a) * i * 2, 1.15f, .85f, 19); fx.Snd("zap", .3f); } break;
                case "class": end = 1.9f; if (e.jt > .5f && e.jn < 9) { e.jn++; float a = e.jn / 9f * Tau; Spawn(Ty.Ghost, Clamp(e.x + Sin(a) * 4, -42, 42), Clamp(e.z + Cos(a) * 4, -42, 42)); if (e.jn == 1) { fx.Say("Class begins"); fx.Snd("chime", .7f); fx.Ring(e.x, e.z, 1, 6, .6f, 0x8ac4ff, 2); } } break;
                case "sweep": end = 1.7f; if (e.jn == 0) { e.jn = 1; for (int i = -2; i <= 2; i++) AddWarn(e.x + Sin(aim + i * .62f) * 2.7f, e.z + Cos(aim + i * .62f) * 2.7f, 1.6f, .78f, 25); for (int i = -4; i <= 4; i++) AddWarn(e.x + Sin(aim + i * .37f) * 5.4f, e.z + Cos(aim + i * .37f) * 5.4f, 1.6f, .84f, 25); } if (e.jn == 1 && e.jt > .74f) { e.jn = 2; fx.Arc(e.x, e.z, aim, 7, 1.6f, 0x6ab8ff); fx.Snd("swing", .7f); fx.Shake(.5f); } break;
                case "flame": end = 2.2f; { float u = e.jt; if (e.jn == 0) { e.jn = 1; e.rot = aim; e.jx = Sin(aim); e.jz = Cos(aim); for (int i = 0; i < 8; i++) AddWarn(e.x + e.jx * (2 + i * 2), e.z + e.jz * (2 + i * 2), 1.9f, .62f + i * .035f, 24, false, true); } if (u > .55f && u < .95f) { e.wx = e.jx * 42; e.wz = e.jz * 42; if (e.jn == 1) { e.jn = 2; fx.Snd("whoosh_heavy", .8f); fx.Snd("fire", .5f); fx.Shake(.4f); } } } break;
                case "rally": end = 1.8f; if (e.jn == 0) { e.jn = 1; AddWarn(e.x, e.z, 3.9f, .85f, 24, true); } if (e.jn == 1 && e.jt > .85f) { e.jn = 2; fx.Say("The armour wakes", "It runs faster for a while"); fx.Snd("clank", .9f); fx.Ring(e.x, e.z, 1, 16, .8f, 0x4aa8ff, 2); foreach (var q in en) if (q.ty == Ty.Armour && !q.Dead) q.rush = 6; for (int i = 0; i < 2; i++) { var (x, z) = RingPos(); Spawn(Ty.Armour, x, z); } } break;
                case "summon": if (e.jt > .5f && e.jn < (p2 ? 22 : 14)) { e.jn++; float a = e.jn * 2.4f, r = 4 + e.jn * .35f; Spawn(load.map == 3 && e.jn % 4 == 1 ? Ty.Ghost : e.jn % 11 == 0 && load.map > 0 ? map.elite : e.jn % 7 == 0 ? Ty.Wraith : e.jn % 5 == 0 ? Ty.Archer : e.jn % 3 == 0 ? Ty.Rogue : Ty.Minion, Clamp(e.x + Sin(a) * r, -40, 40), Clamp(e.z + Cos(a) * r, -40, 40)); } break;
            }
            if (e.jt > .9f && e.c != Cl.Idle && e.ct > e.T.dur[(int)e.c] - .05f) e.Play(Cl.Idle, .25f); if (e.jt > end) { e.job = null; e.cd = R(.8f, 1.6f); }
        }
        void StepBossStuff(float dt)
        {
            for (int k = 0; k < warns.Count; k++) { var w = warns[k]; w.l -= dt; if (w.l > 0) continue; if (w.ball) { Each(() => { if (Len(H.x - w.x, H.z - w.z) < w.r + .1f) { HeroHit(w.dmg); H.chill = 1.2f; } }); fx.Burst(w.x, .4f, w.z, 16, 0xffffff, 0x9fd8ff, 6, .5f, .4f, 1, 0, 8, true); fx.Snd("ice", .2f); continue; } Each(() => { if (Len(H.x - w.x, H.z - w.z) < w.r + .1f) HeroHit(w.dmg); }); foreach (var a in allies) if (Len(a.x - w.x, a.z - w.z) < w.r) a.hp -= w.dmg * 1.5f; fx.Smoke(w.x, w.z, 3, w.r * .6f, 0x4a4038); if (w.lava) { AddZone(Zk.Lava, w.x, w.z, w.r, 4.5f, w.dmg * .4f, "Lava"); fx.Scorch(w.x, w.z, w.r * 1.2f, 6, 0x1a0502, .7f); } if (!w.slam) { for (int i = 0; i < 3; i++) fx.Spike(w.x + R(-.7f, .7f), w.z + R(-.7f, .7f), boss != null && boss.ty == Ty.First ? FirstCol : load.map == 0 ? 0xe6dcc0 : load.map == 1 ? 0xa8e4ff : load.map == 2 ? 0x5a3228 : boss != null ? 0xffe2a0 : 0x7ab8ff); fx.Burst(w.x, .3f, w.z, 6, w.col, 0xffffff, 5, .4f, .35f, 1.4f); fx.Snd("spikes", .2f); } else { fx.Ring(w.x, w.z, 1, w.r * 1.3f, .4f, w.col, 1.6f); fx.Scorch(w.x, w.z, w.r, 4, 0x0a0506, .5f); fx.Burst(w.x, .4f, w.z, 26, w.col, 0xd8c8a8, 9, .5f, .4f); fx.Shake(.6f); fx.Snd("boom", .6f); } }
            warns.RemoveAll(w => w.l <= 0);
            foreach (var w in waves) { w.r += dt * w.sp; Each(() => { if ((w.hit & 1 << me.id) == 0 && Math.Abs(Len(H.x - w.x, H.z - w.z) - w.r) < .6f && H.dash <= 0) { w.hit |= 1 << me.id; HeroHit(w.dmg); } }); for (int i = 0; i < 5; i++) { float a = R(Tau); fx.Part(w.x + Sin(a) * w.r, .2f, w.z + Cos(a) * w.r, 0, R(1, 3.5f), 0, .4f, .6f, w.col, 1.4f); } } waves.RemoveAll(w => w.r > 19);
        }

        // ---------- bot, for the balance test and the screenshot tour ----------
        public void BotAll() { Each(Bot); }
        public void Bot()
        {
            float x = 0, z = 0; int n = 0; bool melee = H.cls == Cls.Knight || H.cls == Cls.Barbarian || H.cls == Cls.Paladin || H.cls == Cls.Monk; float care = melee ? (H.hp < H.max * .5f ? 1.1f : .5f) : 1;
            foreach (var e in en) { if (e.Dead || e.ty == Ty.Thief) continue; float dx = H.x - e.x, dz = H.z - e.z; if (dx > 8 || dx < -8 || dz > 8 || dz < -8) continue; float d = Math.Max(Len(dx, dz), .05f); if (d < 8) { float w = (e.Boss ? 6 : e.T.big ? 2 : 1) / (d * d + .3f) * 3 * care; x += dx / d * w; z += dz / d * w; if (d < 2.6f) n++; } }
            if (melee && ev == null) { var e = Closest(H.x, H.z, 14); if (e != null) { float d = Math.Max(Len(e.x - H.x, e.z - H.z), .1f); if (d > 2.6f + e.T.r) { x += (e.x - H.x) / d * 1.2f; z += (e.z - H.z) / d * 1.2f; } } }
            if (Co) foreach (var q in seats) if (q.H.dead > .6f && !q.left && H.hp > H.max * .35f) { float dx = q.H.x - H.x, dz = q.H.z - H.z, d = Len(dx, dz) + .1f; if (d > 1.6f) { x += dx / d * 3; z += dz / d * 3; } }
            foreach (var w in warns) { float dx = H.x - w.x, dz = H.z - w.z, d = Math.Max(Len(dx, dz), .1f); if (d < w.r + 1.2f) { x += dx / d * 3.5f; z += dz / d * 3.5f; } }
            foreach (var q in zones) if (q.k == Zk.Lava) { float dx = H.x - q.x, dz = H.z - q.z, d = Math.Max(Len(dx, dz), .1f); if (d < q.r + 1) { x += dx / d * 3; z += dz / d * 3; } }
            foreach (var f in foes) { float dx = H.x - f.x, dz = H.z - f.z, d = Math.Max(Len(dx, dz), .1f); if (d < 4) { float v = Math.Max(Len(f.vx, f.vz), .1f), nx = -f.vz / v, nz = f.vx / v, s = nx * dx + nz * dz >= 0 ? 1 : -1; if (f.vx * dx + f.vz * dz > 0) { x += nx * s * 2.2f; z += nz * s * 2.2f; } } }
            foreach (var q in gems) if (q.kind == 3 && H.hp > H.max * .3f) { float dx = q.x - H.x, dz = q.z - H.z, d = Len(dx, dz) + .1f; x += dx / d * 2; z += dz / d * 2; } Gem g = null; float gd = 9; foreach (var q in gems) { if (q.kind == 3) continue; float dx = q.x - H.x, dz = q.z - H.z; if (dx > gd || dx < -gd) continue; float d = Len(dx, dz) * (q.kind == 1 && H.hp < H.max * .6f ? .4f : 1); if (d < gd) { gd = d; g = q; } } if (g != null) { gd = Math.Max(Len(g.x - H.x, g.z - H.z), .1f); x += (g.x - H.x) / gd * .9f; z += (g.z - H.z) / gd * .9f; }
            if (ev != null && (H.hp > H.max * .45f || ev.k == Ev.Lanterns)) { float gx = ev.x, gz = ev.z, near = ev.k == Ev.Shrine || ev.k == Ev.Soul || (ev.k == Ev.Chest && ev.on) ? 3.2f : ev.k == Ev.Thief || ev.k == Ev.Ritual ? 4 : .8f; if (ev.k == Ev.Lanterns) { float b = 1e9f; foreach (var s in ev.spots) if (!s.lit) { float d2 = Len(s.x - H.x, s.z - H.z); if (d2 < b) { b = d2; gx = s.x; gz = s.z; } } } float dx = gx - H.x, dz = gz - H.z, d = Len(dx, dz), k = d < near ? .3f : 1.5f; x += dx / (d + .1f) * k; z += dz / (d + .1f) * k; }
            float r = Len(H.x, H.z); if (r > 36) { x -= H.x / r * 2; z -= H.z / r * 2; }
            foreach (var w in waves) if (Math.Abs(Len(H.x - w.x, H.z - w.z) - w.r) < 1.3f && H.charges > 0) { float l = Math.Max(Len(w.x - H.x, w.z - H.z), .1f); H.dx = (w.x - H.x) / l; H.dz = (w.z - H.z) / l; Dash(); }
            if (n > 4 || H.cls == Cls.Druid && H.form == 0 && n > 1) Dash(); float m = Len(x, z); bx = bx * .85f + (m > .25f ? x / m : 0) * .15f; bz = bz * .85f + (m > .25f ? z / m : 0) * .15f; ix = bx; iz = bz;
        }
        /// <summary>For the self-test: jump ahead in the night with this many levels to spend.</summary>
        public void Skip(float to, int levels) { t = Math.Max(t, to); surge = (int)((t + 60) / SurgeT); minis = t >= 600 ? 2 : t >= 300 ? 1 : 0; eliteAt = t + 20; nextEv = t + 9999; queue += levels; H.lv += levels; H.need = Need(H.lv); }
        public static Card BotPick(List<Card> c) { if (c.Count == 2 && c[0].tag.StartsWith("Path") && BotPath == 0 && c[0].tag.EndsWith(BoostTag) != c[1].tag.EndsWith(BoostTag)) return c[c[0].tag.EndsWith(BoostTag) ? 0 : 1]; if (c.Count == 2 && c[0].tag.StartsWith("Path")) return c[BotPath > 0 ? BotPath - 1 : (c[0].name.Length + c[1].text.Length) % 2]; foreach (var k in c) if (k.tag.StartsWith("Fusion")) return k; Card best = null; foreach (var k in c) if (k.tag.StartsWith("Level")) { best = k; break; } if (best != null) return best; foreach (var k in c) if (k.tag.StartsWith("New")) return k; return c.Count > 0 ? c[0] : null; }
    }
}
