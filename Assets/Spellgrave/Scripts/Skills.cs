using System;
using System.Collections.Generic;

namespace Spellgrave
{
    public partial class Sim
    {
        // ---------- building blocks ----------
        float hx, hy, hz; float Ar => S.area; float Dm(Sk s, float d) => d * (1 + .17f * Math.Max(0, Lv(s) - 1)) * (1 + S.skD[(int)s]); bool At(Sk s, int l) => Lv(s) >= l; int Up(Sk s, params int[] at) { int n = 0; foreach (int a in at) if (Lv(s) >= a) n++; return n; }
        float Aim(Enemy e, float lead = .22f) => Atan(e.x + e.vx * lead - H.x, e.z + e.vz * lead - H.z);
        Shot Shoot(Look k, float a, float speed, float life, float d, string name, float x = float.NaN, float z = 0) { var s = new Shot { k = k, src = name, x = float.IsNaN(x) ? hx : x, z = float.IsNaN(x) ? hz : z, vx = Sin(a) * speed, vz = Cos(a) * speed, l = life, d = d }; shots.Add(s); return s; }
        Zone AddZone(Zk k, float x, float z, float r, float l, float d, string name, int lv = 1) { var q = new Zone { k = k, x = x, z = z, r = r, l = l * (k == Zk.Trap || k == Zk.Lava ? 1 : S.dur), d = d, src = name, lv = lv }; q.L = q.l; zones.Add(q); return q; }
        void In(float s, Action go) => later.Add(new Later { t = s, go = go });
        void Explode(float x, float z, float r, float d, bool ice = false, float burn = 0, float kb = 3.5f, float stun = 0, int c1 = 0xffa040, int c2 = 0xe04008)
        {
            if (ice) { c1 = 0x9fdcff; c2 = 0x3a80ff; } fx.Ring(x, z, r * .3f, r * 1.35f, .38f, c1, 1.4f); fx.Pool(x, z, r * 1.7f, .3f, c2, .5f); int n = Math.Min(46, (int)(9 + r * 6));
            fx.Burst(x, .7f, z, n, c1, c2, 3 + r * 2.1f, .5f, .42f + r * .13f, ice ? 1f : 1.5f, -.8f, ice ? 7 : -1); if (r > 1.6f) { fx.Smoke(x, z, (int)(r * 2.4f), r * .7f, ice ? 0x4a6a90 : 0x3a2a30); fx.Scorch(x, z, r, 4, ice ? 0x8fb8d0 : 0x0a0506, ice ? .2f : .5f); fx.Light(x, z, c1, .8f + r * .28f); }
            var by = src; Near(x, z, r, e => { if (stun > 0) Stun(e, stun); Hurt(e, d, kb, x, z, ice ? 2 : 0, ice ? 0 : burn, ice ? 0xa8e8ff : 0xffd0a0, by: by); });
        }
        void Lightning(float x, float y, float z, Enemy e, int jumps, float d) { var hit = new HashSet<Enemy>(); while (e != null && jumps-- > 0) { float ey = 1.2f * e.sc + e.y; fx.Bolt(x, y, z, e.x, ey, e.z, 0xa8b4ff); fx.Burst(e.x, ey, e.z, 4, 0xc8d0ff, 0xffffff, 4, .22f, .32f, 2); x = e.x; y = ey; z = e.z; hit.Add(e); Hurt(e, d, 1.5f, col: 0xc8c4ff); e = Closest(x, z, At(Sk.Chain, 3) ? 8 : 6, q => !hit.Contains(q)); } fx.Light(x, z, 0x8088ff, 1.4f); }
        void Sweep(float yaw, float r, float half, float d) { fx.Arc(H.x, H.z, yaw, r, half, 0xe8f0ff); Near(H.x, H.z, r, e => { if (Math.Abs(Turn(yaw, Atan(e.x - H.x, e.z - H.z))) > half + .15f && Len(e.x - H.x, e.z - H.z) > 1.2f) return; Hurt(e, d, 5, col: 0xe8f0ff, by: "Sword Sweep"); }); }
        /// <summary>A line of spikes or cracked ground, one step after another.</summary>
        void Fissure(float x0, float z0, float a, int steps, float gap, float r, float d, string name, float stun, int col, HashSet<Enemy> seen)
        {
            for (int i = 1; i <= steps; i++) { float x = x0 + Sin(a) * i * gap, z = z0 + Cos(a) * i * gap; In(i * .035f, () => { fx.Spike(x, z, col); fx.Burst(x, .2f, z, 3, 0xd8c8a8, 0x8a7a60, 4, .35f, .3f, .9f, 0, 9, true); if (r > 1.1f) fx.Scorch(x, z, r, 2.5f, 0x0a0506, .5f); Near(x, z, r, w => { if (!seen.Add(w)) return; if (stun > 0) Stun(w, stun); Hurt(w, d, 3, x, z, col: 0xf0e6cc, by: name); }); }); }
        }
        /// <summary>A straight beam that hits everything on its line at once.</summary>
        void Beam(float x, float z, float a, float len, float w, float d, float burn, string name) { float s = Sin(a), c = Cos(a); fx.Ray(x, z, x + s * len, z + c * len, w, 0xffe48a, .32f); var hit = new HashSet<Enemy>(); for (float i = 0; i <= len; i += 1.2f) Near(x + s * i, z + c * i, w, e => { if (hit.Add(e)) Hurt(e, d, 2, x, z, burn: burn, col: 0xfff0b0, by: name); }); }
        float CurseD => Dm(Sk.Curse, 3.5f);
        void Curse(Enemy e, float d) { e.curse = 6 * S.dur * (On(Fl.CurseLong) ? 1.3f : 1); e.curseD = d; if (At(Sk.Curse, 5)) Slow(e, .65f, 6); fx.Burst(e.x, 1.4f * e.sc, e.z, 5, 0xe0306a, 0x8a2aff, 2.4f, .45f, .4f, 1.3f, -.5f); }
        void CurseSpread(Enemy e)
        {
            float d = Math.Max(e.curseD, 3.9f), ex = e.x, ez = e.z; int n = 2 + (At(Sk.Curse, 4) ? 1 : 0) + (On(Fl.CurseJump) ? 1 : 0); bool boom = Has(Fu.Hellfire); if (H.cls != Cls.Warlock) return;
            In(.09f, () => { int left = n; Near(ex, ez, At(Sk.Curse, 3) ? 6 : 4.4f, q => { if (left > 0 && q.curse <= 0) { left--; Curse(q, d); fx.Bolt(ex, 1, ez, q.x, 1.2f * q.sc, q.z, 0xe0306a, .05f, .3f); } }); if (boom) { src = "Hellfire Plague"; Explode(ex, ez, 2f * Ar, 8.5f, burn: 3, kb: 3); } });
        }
        void Trap(float x, float z) => AddZone(Zk.Trap, x, z, (At(Sk.Traps, 2) ? 4 : 3.1f) * Ar, 9, Dm(Sk.Traps, 54), "Explosive Traps", Lv(Sk.Traps)).tick = .25f;

        /// <summary>Things that stop a blow. True when it was stopped.</summary>
        bool Guard()
        {
            if (H.cls == Cls.Knight && H.block <= 0) { H.block = On(Fl.FastBlock) ? 3 : 6; H.inv = .35f; if (On(Fl.BlockNova)) { src = "Oathbound"; Explode(H.x, H.z, 4.4f * Ar, Pd(34), kb: 9, c1: 0xbfd8ff, c2: 0x3a5aa0); } fx.Snd("hit_metal", .7f); fx.Ring(H.x, H.z, .5f, 2.6f, .3f, 0xbfd8ff, 1.6f); fx.Num(H.x, 3, H.z, 0, 0xbfd8ff, true); Near(H.x, H.z, 2.6f, e => Push(e, 6, H.x, H.z)); return true; }
            if (H.shield > 0)
            {
                H.shield--; H.inv = .45f; src = "Sun Shield"; Explode(H.x, H.z, (At(Sk.SunShield, 2) ? 5.4f : 4) * Ar, Dm(Sk.SunShield, 42), kb: 10, c1: 0xffe08a, c2: 0xffa02a); fx.Num(H.x, 3, H.z, 0, 0xffe08a, true); fx.Snd("chime", .6f); if (At(Sk.SunShield, 4)) Heal(8); if (Has(Fu.Archangel)) for (int i = 0; i < 14; i++) Feather(i / 14f * Tau); return true;
            }
            for (int i = 0; i < H.bones.Count; i++) if (H.bones[i] <= 0) { H.bones[i] = At(Sk.Ring, 3) ? 7 : 11; H.inv = .35f; fx.Snd("hit_blunt", .7f); fx.Num(H.x, 3, H.z, 0, 0xf0ead0, true); fx.Burst(H.x, 1.2f, H.z, 14, 0xf0ead0, 0xc8c0a0, 6, .5f, .3f, 1, 0, 9, true); return true; }
            return false;
        }
        void OnKill(Enemy e)
        {
            if (H.cls == Cls.Paladin && ++H.kills12 >= (On(Fl.KillHeal) ? 6 : 12)) { H.kills12 = 0; Heal(2); }
            if (H.cls != Cls.Necromancer) return; float ex = e.x, ez = e.z; int L = Lv(Sk.Burst);
            if (L > 0 && R() < (L > 3 ? .24f : L > 1 ? .18f : .12f)) { float r = (L > 2 ? 3 : 2.3f) * Ar, d = Dm(Sk.Burst, 20); if (L > 4) Heal(.4f); In(.16f, () => { src = "Bursting Corpses"; Explode(ex, ez, r, d, kb: 4, c1: 0xff8a7a, c2: 0xa02a4a); fx.Snd("boom", .22f); }); }
            if (e.T.fly || e.T.xp <= 0) return; int cap = (3 + H.lv / 7) * (Has(Fu.Legion) ? 2 : 1), n = 0; foreach (var a in allies) if (a.k == Al.Skel && a.gone <= 0) n++; if (n < cap && R() < (.14f + (n == 0 ? .3f : 0)) * (On(Fl.MoreDead) ? 2 : 1)) Summon(Al.Skel, ex, ez);
        }
        void Feather(float a) { var s = Shoot(Look.Feather, a, 13, 2.2f, Dm(Sk.Feathers, 14), "Seraph Feathers", H.x + Sin(a), H.z + Cos(a)); s.home = 7; s.col = 0xffe8a8; s.heal = At(Sk.Feathers, 3) ? .35f : 0; }
        void Star(float x, float z, float a, float d, int bounce) { var s = Shoot(Look.Star, a, 20, 1.3f, d, "Bouncing Star", x, z); s.bounce = bounce; s.col = 0xe8f0f8; }
        void Rider(float x, float z, float a, float d) { var s = Shoot(Look.Rider, a, 13, 1.9f, d, "Ghost Charge", x, z); s.pierce = 999; s.r = At(Sk.Lance, 3) ? 1.7f : 1.15f; s.kb = 7; s.col = 0xc0e0ff; fx.Burst(x, 1, z, 14, 0xb0d8ff, 0xffffff, 4, .5f, .5f, 1.3f); }

        // ---------- the skills, called every step ----------
        void Attacks(float dt)
        {
            for (int i = 0; i < H.cd.Length; i++) H.cd[i] -= dt; H.beams.Clear(); H.orbs.Clear(); if (H.dead > 0 || won > 0) return; hx = H.x + (H.hx - H.x) * .7f; hz = H.z + (H.hz - H.z) * .7f; hy = Clamp(H.hy, 1.1f, 2.4f);
            switch (H.cls) { case Cls.Mage: Mage(dt); break; case Cls.Knight: Knight(dt); break; case Cls.Rogue: Rogue(dt); break; case Cls.Warlock: Warlock(dt); break; case Cls.Barbarian: Barbarian(dt); break; case Cls.Ranger: Ranger(dt); break; case Cls.Necromancer: Necromancer(dt); break; default: Paladin(dt); break; }
        }
        void Mage(float dt)
        {
            Enemy e; int L; if (Ready(Sk.Fire) && (e = Closest(H.x, H.z, 16)) != null)
            {
                L = Lv(Sk.Fire); Cool(Sk.Fire, L > 4 ? .52f : .66f); Cast("Spellcast_Shoot", 1.9f); fx.Snd("fire", .25f); int n = 1 + Up(Sk.Fire, 2, 4); float a0 = Aim(e), r = (1.3f + .5f * Up(Sk.Fire, 3, 5)) * Ar, d = Dm(Sk.Fire, 17);
                for (int i = 0; i < n; i++) { var s = Shoot(Look.Fire, a0 + (i - (n - 1) / 2f) * .22f, 19, 1.1f, 0, "Firebolt"); s.y = hy; s.onHit = (q, _) => { q.l = 0; Explode(q.x, q.z, r, d, burn: 4); }; } fx.Burst(hx, hy, hz, 5, 0xffb04a, 0xff7a1c, 2.5f, .25f, .4f, 1.5f);
            }
            if (Ready(Sk.Frost) && Closest(H.x, H.z, 5) != null)
            {
                src = "Frost Nova"; Cool(Sk.Frost, At(Sk.Frost, 5) ? 2.5f : 3.8f); float r = (4.6f + 1.1f * Up(Sk.Frost, 2, 4)) * Ar; Cast("Spellcast_Raise", 1.6f); fx.Snd("ice", .55f); fx.Ring(H.x, H.z, .6f, r * 1.1f, .45f, 0x3f9fff, 1.6f); fx.Pool(H.x, H.z, r * 1.2f, .5f, 0x2f7fff, .4f); fx.Scorch(H.x, H.z, r, 1.6f, 0x6fb0dc, .22f); fx.Light(H.x, H.z, 0x3f8fff, 1.1f);
                for (int i = 0; i < 60; i++) { float a = i / 60f * Tau; fx.Part(H.x, .4f, H.z, Sin(a) * r * 2.6f, R(.5f, 3), Cos(a) * r * 2.6f, .42f, R(.35f, .7f), i % 2 == 0 ? 0x9fdcff : 0x3f9fff, 1f, 0, 4); } Near(H.x, H.z, r, q => Hurt(q, Dm(Sk.Frost, 21), 2, freeze: At(Sk.Frost, 3) ? 2.2f : 1.4f, col: 0xa8e8ff));
            }
            if (Ready(Sk.Chain) && (e = Closest(H.x, H.z, 13)) != null) { src = "Chain Lightning"; Cool(Sk.Chain, 1.55f); Cast("Spellcast_Shoot", 1.9f); fx.Snd("zap", .3f); int n = 4 + 2 * Up(Sk.Chain, 2) + 3 * Up(Sk.Chain, 4); Lightning(hx, hy, hz, e, n, Dm(Sk.Chain, 24)); if (At(Sk.Chain, 5)) { var f = e; e = Closest(H.x, H.z, 13, q => q != f); if (e != null) Lightning(hx, hy, hz, e, n, Dm(Sk.Chain, 24)); } }
            if (Ready(Sk.Meteor) && (e = Dense(13, 3)) != null)
            {
                Cool(Sk.Meteor, At(Sk.Meteor, 4) ? 2.5f : 3.4f); Cast("Spellcast_Raise", 1.6f); bool ice = Has(Fu.Comet); int n = 1 + Up(Sk.Meteor, 3, 5); for (int i = 0; i < n; i++) { float x = e.x + (i > 0 ? R(-5, 5) : 0), z = e.z + (i > 0 ? R(-5, 5) : 0), l = .75f + i * .16f; mets.Add(new Meteor { k = ice ? Mk.Ice : Mk.Fire, src = ice ? "Comet" : "Meteor", x = x, z = z, l = l, L = l, r = (At(Sk.Meteor, 2) ? 3.7f : 2.9f) * Ar, d = Dm(Sk.Meteor, 64), rx = R(5) }); fx.Pool(x, z, 3, l, ice ? 0x5fa8ff : 0xff4a1a, .55f); }
            }
            if (Ready(Sk.Rift) && (e = Dense(12, 4)) != null) { Cool(Sk.Rift, 7); Cast("Spellcast_Raise", 1.5f); fx.Snd("whoosh_heavy", .4f); for (int i = 0; i <= Up(Sk.Rift, 5); i++) { AddZone(Zk.Rift, e.x, e.z, (At(Sk.Rift, 2) ? 6.2f : 4.8f) * Ar, At(Sk.Rift, 3) ? 3 : 2, Dm(Sk.Rift, At(Sk.Rift, 4) ? 80 : 50), "Arcane Rift"); var f = e; e = Closest(H.x, H.z, 14, q => Len(q.x - f.x, q.z - f.z) > 6) ?? e; } }
            L = Lv(Sk.Orbs); if (L > 0) { bool sun = Has(Fu.Sunfire); H.orbA += dt * (L > 2 ? 3.5f : 2.8f); int n = 2 + Up(Sk.Orbs, 2, 4) + 2 * Up(Sk.Orbs, 5); float r = (L > 2 ? 3.7f : 2.9f) * (.6f + .4f * Ar); for (int i = 0; i < n; i++) { float a = H.orbA + i / (float)n * Tau, x = H.x + Sin(a) * r, z = H.z + Cos(a) * r; H.orbs.Add(new Orb { kind = sun ? 1 : 0, x = x, z = z, a = a }); fx.Part(x, 1.1f, z, 0, .2f, 0, .28f, .85f, sun ? 0xff9a2a : 0xc86aff, 1.1f, -1); Near(x, z, .5f, q => { if (clock - q.orbT < .42f) return; q.orbT = clock; if (sun) { src = "Sunfire Orbs"; Explode(x, z, 1.5f * Ar, Dm(Sk.Orbs, 20), burn: 5, kb: 3); } else Hurt(q, Dm(Sk.Orbs, 19), 3.4f, col: 0xeeb0ff, by: "Arcane Orbs"); }); } }
        }
        void Knight(float dt)
        {
            Enemy e; int L; banner = false; foreach (var z in zones) if (z.k == Zk.Banner && Len(H.x - z.x, H.z - z.z) < z.r) banner = true;
            if (Ready(Sk.Sword) && (e = Closest(H.x, H.z, 3.6f)) != null)
            {
                L = Lv(Sk.Sword); Cool(Sk.Sword, L > 2 ? .66f : .85f); float yaw = Atan(e.x - H.x, e.z - H.z), r = (3.6f + (L > 1 ? .8f : 0)) * (.5f + .5f * Ar), d = Dm(Sk.Sword, 19); Cast(H.castN % 2 == 0 ? "1H_Melee_Attack_Slice_Horizontal" : "1H_Melee_Attack_Slice_Diagonal", 1.9f); fx.Snd("swing", .4f);
                if (L > 4) Sweep(yaw, r, Pi, d); else { Sweep(yaw, r, 1.35f, d); if (L > 3) In(.16f, () => Sweep(yaw + Pi, r, 1.35f, d)); }
                if (Has(Fu.Tempest)) { int n = 3 + Up(Sk.Blades, 2, 4) + 2 * Up(Sk.Blades, 5); for (int i = 0; i < n; i++) { var s = Shoot(Look.Blade, yaw + i / (float)n * Tau, 17, .5f, Dm(Sk.Blades, 11), "Steel Tempest", H.x, H.z); s.pierce = 99; s.r = .6f; s.kb = 3; s.col = 0xe8f0ff; } }
            }
            if (Ready(Sk.Toss) && (e = Closest(H.x, H.z, 12)) != null) { Cool(Sk.Toss, 2.2f); Cast("Throw", 2.2f); fx.Snd("whoosh_heavy", .4f); for (int i = 0; i <= Up(Sk.Toss, 5); i++) { var s = Shoot(Look.Shield, Aim(e) + i * .5f, 21, 1.6f, Dm(Sk.Toss, 22), "Shield Toss"); s.bounce = 3 + 2 * Up(Sk.Toss, 2) + 3 * Up(Sk.Toss, 4); s.r = .55f; s.kb = 5; s.stun = At(Sk.Toss, 3) ? .7f : 0; s.col = 0xcfe0ff; if (Has(Fu.Rebound)) s.onHit = (q, w) => { src = "Rebound Quake"; Explode(w.x, w.z, 2.2f * Ar, 16, kb: 5, stun: .3f, c1: 0xffd8a8, c2: 0x9a6a3a); }; } }
            if (Ready(Sk.Slam) && Closest(H.x, H.z, 4) != null) { Cool(Sk.Slam, At(Sk.Slam, 5) ? 3.6f : 5.2f); Cast("2H_Melee_Attack_Chop", 2.2f); float r = (At(Sk.Slam, 2) ? 5.6f : 4.3f) * Ar, st = At(Sk.Slam, 3) ? 1.5f : .8f; void Go(float q) { src = "Ground Slam"; fx.Shake(.4f); fx.Snd("boom", .4f); Explode(H.x, H.z, q, Dm(Sk.Slam, 27), kb: 9, stun: st, c1: 0xffd8a8, c2: 0x9a6a3a); } In(.18f, () => Go(r)); if (At(Sk.Slam, 4)) In(.62f, () => Go(r * 1.35f)); }
            if (Ready(Sk.Banner) && Closest(H.x, H.z, 8) != null) { Cool(Sk.Banner, 13); Cast("Spellcast_Raise", 1.8f); fx.Snd("hit_metal", .5f); fx.Ring(H.x, H.z, 1, 7, .5f, 0xff6a5a, 1.5f); AddZone(Zk.Banner, H.x, H.z, (At(Sk.Banner, 2) ? 6.6f : 5) * Ar, 8.5f, Dm(Sk.Banner, 7), "War Banner", Lv(Sk.Banner)); }
            if (Ready(Sk.Lance) && (e = Dense(14, 3)) != null) { Cool(Sk.Lance, 5.5f); Cast("1H_Melee_Attack_Chop", 1.7f); fx.Snd("whoosh_heavy", .5f); float a = Aim(e, 0); int n = 2 + Up(Sk.Lance, 2, 4); void Go() { for (int i = 0; i < n; i++) { float o = (i - (n - 1) / 2f) * 2.3f; Rider(H.x - Sin(a) * 6 + Cos(a) * o, H.z - Cos(a) * 6 - Sin(a) * o, a, Dm(Sk.Lance, 32)); } } Go(); if (At(Sk.Lance, 5)) In(.8f, Go); }
            L = Lv(Sk.Blades); if (L > 0) Orbit(dt, 3 + Up(Sk.Blades, 2, 4) + 2 * Up(Sk.Blades, 5), (L > 2 ? 3.3f : 2.5f) * (.6f + .4f * Ar), 3.4f, 2, Dm(Sk.Blades, 11), "Ring of Blades", 0xe8f0ff);
        }
        void Orbit(float dt, int n, float r, float speed, int kind, float d, string name, int col) { H.orbA += dt * speed; for (int i = 0; i < n; i++) { float a = H.orbA + i / (float)n * Tau, x = H.x + Sin(a) * r, z = H.z + Cos(a) * r; if (kind == 3 && H.bones[i] > 0) continue; H.orbs.Add(new Orb { kind = kind, x = x, z = z, a = a }); Near(x, z, .6f, q => { if (clock - q.orbT < .4f) return; q.orbT = clock; Hurt(q, d, 3, col: col, by: name); }); } }
        void Rogue(float dt)
        {
            Enemy e; int L; if (Ready(Sk.Daggers) && (e = Closest(H.x, H.z, 13)) != null) { L = Lv(Sk.Daggers); Cool(Sk.Daggers, .55f); Cast("Dualwield_Melee_Attack_Slice", 2.3f); fx.Snd("whoosh_light", .3f); int n = 3 + Up(Sk.Daggers, 2) + 2 * Up(Sk.Daggers, 4); float a0 = Aim(e); for (int i = 0; i < n; i++) { var s = Shoot(Look.Dagger, a0 + (i - (n - 1) / 2f) * .17f, 22, .65f, Dm(Sk.Daggers, 18), "Poison Daggers"); s.pierce = L > 2 ? 1 : 0; s.poison = Dm(Sk.Daggers, L > 4 ? 14 : 7); s.kb = 1.2f; s.col = 0xb0f090; } }
            if (Ready(Sk.Smoke) && Closest(H.x, H.z, 4) != null) { Cool(Sk.Smoke, 8.5f); Cast("Throw", 2); fx.Snd("whoosh_heavy", .4f); float r = (At(Sk.Smoke, 2) ? 4.9f : 3.7f) * Ar, l = At(Sk.Smoke, 4) ? 6.5f : 4.2f; AddZone(Zk.Smoke, H.x, H.z, r, l, Dm(Sk.Smoke, 11), "Smoke Bomb"); if (At(Sk.Smoke, 5) && (e = Dense(12, 3)) != null) AddZone(Zk.Smoke, e.x, e.z, r, l, Dm(Sk.Smoke, 11), "Smoke Bomb"); }
            if (Ready(Sk.Twin) && Closest(H.x, H.z, 9) != null) { Cool(Sk.Twin, 15); for (int i = 0; i <= Up(Sk.Twin, 4); i++) Summon(Al.Shadow, H.x + (i == 0 ? 1.4f : -1.4f), H.z); }
            if (Lv(Sk.Caltrops) > 0 && Len(H.vx, H.vz) > 2 && (H.dropT -= dt) <= 0) { H.dropT = (.95f - .22f * Up(Sk.Caltrops, 2, 4)) * S.haste; AddZone(Zk.Caltrop, H.x + R(-.5f, .5f), H.z + R(-.5f, .5f), 1.15f * Ar, At(Sk.Caltrops, 5) ? 12 : 6, Dm(Sk.Caltrops, 12), "Caltrops", Lv(Sk.Caltrops)); }
            if (Ready(Sk.Star) && (e = Closest(H.x, H.z, 12)) != null) { Cool(Sk.Star, 1.7f); fx.Snd("whoosh_light", .35f); int n = 1 + Up(Sk.Star, 3, 5); for (int i = 0; i < n; i++) Star(hx, hz, Aim(e) + (i - (n - 1) / 2f) * .4f, Dm(Sk.Star, 24), 4 + 2 * Up(Sk.Star, 2) + 3 * Up(Sk.Star, 4)); }
            if (Ready(Sk.Backstab) && Closest(H.x, H.z, 11) != null)
            {
                Cool(Sk.Backstab, At(Sk.Backstab, 3) ? 2.1f : 3.1f); int n = 1 + Up(Sk.Backstab, 2, 4); var used = new HashSet<Enemy>(); fx.Snd("swing", .4f); void Stab(Enemy q, float d) { fx.Bolt(H.x, 1.2f, H.z, q.x, 1.1f * q.sc, q.z, 0xff5a6a, .05f, .22f); fx.Arc(q.x, q.z, q.rot, 1.7f, 1.6f, 0xff7a7a); Hurt(q, d, 2, col: 0xffa0a0, by: "Backstab", crit: true); if (q.Dead && At(Sk.Backstab, 5) && H.charges < MaxDash) H.charges++; }
                for (int i = 0; i < n; i++) { Enemy b = null; foreach (var q in en) if (q.Solid && !used.Contains(q) && Len(q.x - H.x, q.z - H.z) < 11 && (b == null || q.hp > b.hp)) b = q; if (b == null) break; used.Add(b); Stab(b, Dm(Sk.Backstab, 58)); }
                if (Has(Fu.Vanish)) { src = "Vanishing Act"; int left = 14; foreach (var q in en.ToArray()) if (left > 0 && q.Solid && q.smoke > 0 && !used.Contains(q)) { left--; Stab(q, Dm(Sk.Backstab, 32)); } }
            }
        }
        void Warlock(float dt)
        {
            Enemy e; if (Ready(Sk.Curse)) { int n = 3 + 2 * Up(Sk.Curse, 2), c = 0; for (int i = 0; i < n; i++) { e = Closest(H.x, H.z, 11, q => q.curse <= 0); if (e == null) break; Curse(e, CurseD); fx.Bolt(hx, hy, hz, e.x, 1.2f * e.sc, e.z, 0xe0306a, .05f, .3f); c++; } if (c > 0) { Cool(Sk.Curse, 1.3f); Pay(.9f); Cast("Spellcast_Shoot", 1.7f); fx.Snd("whoosh_light", .3f); } }
            if (Lv(Sk.Drain) > 0) { float reach = (On(Fl.DrainReach) ? 1.25f : 1) * (At(Sk.Drain, 2) ? 9.5f : 7) * (.5f + .5f * Ar); bool tick = H.cd[(int)Sk.Drain] <= 0; for (int i = 0; i <= Up(Sk.Drain, 3); i++) { Enemy b = null; foreach (var q in en) if (q.Solid && q.st != St.Rise && !H.beams.Contains(q) && Len(q.x - H.x, q.z - H.z) - q.T.r < reach && (b == null || q.hp > b.hp)) b = q; if (b == null) break; H.beams.Add(b); if (tick) { float d = Dm(Sk.Drain, At(Sk.Drain, 4) ? 13 : 8); Hurt(b, d, quiet: true, by: "Life Drain"); Heal((At(Sk.Drain, 5) ? .38f : .19f) * (1 + .02f * H.lv)); } } if (tick) Cool(Sk.Drain, .25f); }
            if (Ready(Sk.Flame) && (e = Closest(H.x, H.z, 14)) != null) { Cool(Sk.Flame, 1.9f); Pay(.8f); Cast("Spellcast_Shoot", 1.7f); fx.Snd("fire", .3f); int n = 1 + Up(Sk.Flame, 2, 4); float a = Aim(e), r = (At(Sk.Flame, 3) ? 3 : 2.1f) * Ar, d = Dm(Sk.Flame, 30); bool trail = At(Sk.Flame, 5); for (int i = 0; i < n; i++) { var s = Shoot(Look.Skull, a + (i - (n - 1) / 2f) * .8f, 11, 2.4f, 0, "Black Flame"); s.home = 5; s.y = 1.4f; s.onHit = (q, _) => { q.l = 0; Explode(q.x, q.z, r, d, burn: 5, kb: 5, c1: 0xc07aff, c2: 0x5a1ad0); if (trail) AddZone(Zk.Fire, q.x, q.z, r * .8f, 3, 7, "Black Flame"); }; } }
            if (Ready(Sk.Hex) && (e = Dense(12, 3.5f)) != null) { Cool(Sk.Hex, 6); Pay(1.2f); Cast("Spellcast_Raise", 1.7f); for (int i = 0; i <= Up(Sk.Hex, 5); i++) { AddZone(Zk.Hex, e.x, e.z, (At(Sk.Hex, 2) ? 4.6f : 3.5f) * Ar, (At(Sk.Hex, 4) ? 6 : 4) * (On(Fl.HexLong) ? 1.5f : 1), Dm(Sk.Hex, 7), "Hex Circle", Lv(Sk.Hex)); var f = e; e = Closest(H.x, H.z, 14, q => Len(q.x - f.x, q.z - f.z) > 5) ?? e; } }
            if (Ready(Sk.Imps) && Closest(H.x, H.z, 10) != null) { Cool(Sk.Imps, At(Sk.Imps, 5) ? 8 : 12); Pay(1.5f); Cast("Spellcast_Raise", 1.7f); fx.Snd("fire", .4f); int n = 2 + Up(Sk.Imps, 2, 4); for (int i = 0; i < n; i++) Imp(H.x + Sin(i * 2.1f) * 2, H.z + Cos(i * 2.1f) * 2); }
            if (Ready(Sk.Dread) && Closest(H.x, H.z, 12) != null) { Cool(Sk.Dread, 5); Pay(1); Cast("Spellcast_Shoot", 1.6f); int n = 1 + Up(Sk.Dread, 3, 5); for (int i = 0; i < n; i++) { Enemy b = null; foreach (var q in en) if (q.Solid && q.marked <= 0 && Len(q.x - H.x, q.z - H.z) < 12 && (b == null || q.hp > b.hp)) b = q; if (b == null) break; Mark(b, 0); } }
        }
        void Mark(Enemy b, int chain)
        {
            float wait = At(Sk.Dread, 4) ? 1.2f : 2; b.marked = wait; fx.Bolt(b.x, 6, b.z, b.x, 1.5f, b.z, 0xff3a5a, .07f, .3f);
            In(wait, () => { src = "Dread Mark"; float x = b.x, z = b.z; Explode(x, z, (At(Sk.Dread, 2) ? 4 : 2.9f) * Ar, Dm(Sk.Dread, 43), kb: 7, c1: 0xff5a7a, c2: 0x9a0a3a); fx.Snd("boom", .35f); if (On(Fl.DreadTwice)) In(.45f, () => { src = "Dread Mark"; Explode(x, z, (At(Sk.Dread, 2) ? 4 : 2.9f) * Ar, Dm(Sk.Dread, 43), kb: 5, c1: 0xff5a7a, c2: 0x9a0a3a); }); if (!Has(Fu.Harvest)) return; Heal(1.5f); if (chain < 2) { var q = Closest(x, z, 8, w => w != b && w.marked <= 0); if (q != null) Mark(q, chain + 1); } });
        }
        void Imp(float x, float z) { int n = 0; foreach (var a in allies) if (a.k == Al.Imp && a.gone <= 0) n++; if (n < 9) Summon(Al.Imp, x, z); }
        void Axe(float a, float d) { var s = Shoot(Look.Axe, a, 17, .5f, d, "Spinning Axes"); s.boomerang = true; s.pierce = 999; s.kb = 4; s.r = (At(Sk.Axes, 3) ? 1.15f : .8f) * (.5f + .5f * Ar); s.col = 0xffd0a0; }
        void Barbarian(float dt)
        {
            Enemy e; if (Ready(Sk.Axes) && (e = Closest(H.x, H.z, 9)) != null) { Cool(Sk.Axes, 1.15f); if (H.spin <= 0) Cast("Dualwield_Melee_Attack_Chop", 2.2f); fx.Snd("whoosh_heavy", .4f); int n = 1 + Up(Sk.Axes, 2, 4, 5); float a = Aim(e, 0); for (int i = 0; i < n; i++) Axe(a + i / (float)n * Tau, Dm(Sk.Axes, 21)); }
            if (Ready(Sk.Split) && (e = Closest(H.x, H.z, 10)) != null) { Cool(Sk.Split, 2.9f); Cast("2H_Melee_Attack_Chop", 2.1f); int n = 1 + Up(Sk.Split, 4, 5), len = At(Sk.Split, 2) ? 11 : 7; float a = Aim(e, .1f), sx = H.x, sz = H.z; var seen = new HashSet<Enemy>(); In(.15f, () => { fx.Shake(.25f); fx.Snd("spikes", .4f); }); for (int i = 0; i < n; i++) Fissure(sx, sz, a + (i - (n - 1) / 2f) * .5f, len, 1.5f, 1.25f * Ar, Dm(Sk.Split, 36), "Earthsplitter", At(Sk.Split, 3) ? 1 : 0, 0xb89068, seen); }
            if (Ready(Sk.Boulder) && (e = Dense(12, 3)) != null)
            {
                Cool(Sk.Boulder, At(Sk.Boulder, 5) ? 2.6f : 3.6f); if (H.spin <= 0) Cast("Throw", 1.8f); fx.Snd("whoosh_heavy", .4f); for (int i = 0; i <= Up(Sk.Boulder, 4); i++) { float x = e.x + (i > 0 ? R(-4, 4) : 0), z = e.z + (i > 0 ? R(-4, 4) : 0), a = Atan(x - H.x, z - H.z), r = (At(Sk.Boulder, 2) ? 3.4f : 2.5f) * Ar; mets.Add(new Meteor { k = Mk.Rock, src = "Thrown Boulder", x = x, z = z, fx = H.x, fz = H.z, l = .62f + i * .1f, L = .62f + i * .1f, r = r, d = Dm(Sk.Boulder, 50), stun = .5f, land = m => { if (At(Sk.Boulder, 3)) { var s = Shoot(Look.Boulder, a, 12, .75f, Dm(Sk.Boulder, 28), "Thrown Boulder", m.x, m.z); s.pierce = 999; s.r = 1.1f; s.kb = 7; } if (Has(Fu.Earth)) { var seen = new HashSet<Enemy>(); for (int k = 0; k < 4; k++) Fissure(m.x, m.z, a + k * Pi / 2, 5, 1.4f, 1.2f, 28, "Earthbreaker", .5f, 0xd86a3a, seen); } } }); fx.Pool(x, z, r, .6f, 0xb08a5a, .5f); }
            }
            if (Ready(Sk.Cyclone) && Closest(H.x, H.z, 3) != null) { Cool(Sk.Cyclone, 6.5f); H.spin = (1.6f + .8f * Up(Sk.Cyclone, 2, 4)) * S.dur; H.spinT = 0; fx.Snd("whoosh_heavy", .5f); }
            if (H.spin > 0) { H.spin -= dt; float r = (At(Sk.Cyclone, 3) ? 3.9f : 3) * Ar; if ((H.spinT -= dt) <= 0) { H.spinT = .24f; fx.Arc(H.x, H.z, clock * 9, r, Pi, 0xffd8b0); fx.Snd("swing", .25f); Near(H.x, H.z, r, q => Hurt(q, Dm(Sk.Cyclone, 10), 1.5f, col: 0xffd8b0, by: "Cyclone")); if (Has(Fu.StormAxes)) { src = "Storm of Axes"; Axe(clock * 5, 15); } } if (At(Sk.Cyclone, 5)) Near(H.x, H.z, r + 3, q => { if (!q.Boss) Push(q, -22 * dt, H.x, H.z); }); }
            if (Ready(Sk.Cry) && Closest(H.x, H.z, 5) != null) { Cool(Sk.Cry, 11); Cast("Cheer", 1.6f); H.cry = At(Sk.Cry, 2) ? 6 : 4; float r = (At(Sk.Cry, 4) ? 8 : 5.5f) * Ar; fx.Ring(H.x, H.z, .5f, r, .4f, 0xff6a3a, 2); fx.Shake(.3f); fx.Snd("roar", .35f); if (At(Sk.Cry, 3)) Heal(H.max * .08f); bool pull = Has(Fu.Escape); Near(H.x, H.z, r + (pull ? 3 : 0), q => { if (At(Sk.Cry, 5)) q.vuln = 5; if (pull) Stun(q, 1.3f); Hurt(q, Dm(Sk.Cry, 8), 0, col: 0xffa07a, by: "War Cry"); Push(q, pull ? -Math.Min(16, Len(q.x - H.x, q.z - H.z) * 4) : 15, H.x, H.z); }); }
            if (Ready(Sk.Hooks) && Closest(H.x, H.z, 12, q => Len(q.x - H.x, q.z - H.z) > 4) != null) { Cool(Sk.Hooks, 4); if (H.spin <= 0) Cast("Throw", 2); fx.Snd("chain_creak", .4f); int n = 3 + 2 * Up(Sk.Hooks, 2, 4); var l = new List<Enemy>(); foreach (var q in en) { float d = Len(q.x - H.x, q.z - H.z); if (q.Solid && d > 4 && d < 12) l.Add(q); } l.Sort((a, b) => b.max.CompareTo(a.max)); for (int i = 0; i < n && i < l.Count; i++) { var q = l[i]; fx.Bolt(H.x, 1.3f, H.z, q.x, 1.1f, q.z, 0xc8d0d8, .06f, .35f); if (At(Sk.Hooks, 3)) Stun(q, .9f); if (!q.Boss) { float a = Atan(H.x - q.x, H.z - q.z), v = Math.Max(0, Len(H.x - q.x, H.z - q.z) - 2) * 7; q.kx = Sin(a) * v; q.kz = Cos(a) * v; } Hurt(q, Dm(Sk.Hooks, 18), by: "Iron Hooks"); if (At(Sk.Hooks, 5) && i % 2 == 0) In(.4f, () => { src = "Iron Hooks"; Explode(q.x, q.z, 2, 24, kb: 0); }); } }
        }
        void Bolt(float a, float d, float x, float z, string name, int pierce) { var s = Shoot(Look.Bolt, a, 32, .7f, d, name, x, z); s.pierce = pierce; s.kb = 2.5f; s.col = 0xf0f0c0; if (Has(Fu.Storm) && name == "Crossbow Bolts") s.split = 3; }
        void Ranger(float dt)
        {
            Enemy e; if (Ready(Sk.Bolts) && (e = Closest(H.x, H.z, 20)) != null) { Cool(Sk.Bolts, At(Sk.Bolts, 4) ? .52f : .7f); Cast("2H_Ranged_Shoot", 2f); fx.Snd("swing", .3f); int n = 1 + Up(Sk.Bolts, 3, 5); float a = Aim(e); for (int i = 0; i < n; i++) Bolt(a + (i - (n - 1) / 2f) * .13f, Dm(Sk.Bolts, 23), hx, hz, "Crossbow Bolts", 2 + 2 * Up(Sk.Bolts, 2)); }
            if (Ready(Sk.Rain) && (e = Dense(14, 3.5f)) != null) { Cool(Sk.Rain, 5); fx.Snd("whoosh_light", .4f); for (int i = 0; i <= Up(Sk.Rain, 5); i++) { AddZone(Zk.Rain, e.x, e.z, (At(Sk.Rain, 2) ? 4.4f : 3.3f) * Ar, At(Sk.Rain, 3) ? 3.4f : 2.2f, Dm(Sk.Rain, 12), "Arrow Rain", Lv(Sk.Rain)); var f = e; e = Closest(H.x, H.z, 15, q => Len(q.x - f.x, q.z - f.z) > 5) ?? e; } }
            if (Ready(Sk.Traps)) { Cool(Sk.Traps, 4); int n = 1 + Up(Sk.Traps, 3, 5); for (int i = 0; i < n; i++) Trap(H.x + (i > 0 ? R(-3, 3) : 0), H.z + (i > 0 ? R(-3, 3) : 0)); fx.Snd("click", .3f); }
            if (Ready(Sk.Ballista) && Closest(H.x, H.z, 12) != null) { Cool(Sk.Ballista, 14); for (int i = 0; i <= Up(Sk.Ballista, 5); i++) Summon(Al.Ballista, H.x + (i == 0 ? 1.5f : -1.5f), H.z + 1); fx.Snd("clank", .5f); }
            if (Ready(Sk.Splinter) && (e = Closest(H.x, H.z, 15)) != null) { Cool(Sk.Splinter, 1.7f); fx.Snd("swing", .3f); int n = 1 + Up(Sk.Splinter, 3, 5); float a = Aim(e); for (int i = 0; i < n; i++) { var s = Shoot(Look.Splinter, a + (i - (n - 1) / 2f) * .35f, 24, .8f, Dm(Sk.Splinter, 28), "Splitting Arrow"); s.split = 4 + 2 * Up(Sk.Splinter, 2); s.col = 0xa8f0b8; } }
            int want = Lv(Sk.Hawk) == 0 ? 0 : 1 + Up(Sk.Hawk, 4); while (H.hawks.Count < want) H.hawks.Add(new Hawk { x = H.x, z = H.z, a = H.hawks.Count * Pi });
            foreach (var h in H.hawks)
            {
                h.a += dt * 1.7f; h.tm += dt; float ox = H.x + Sin(h.a) * 3.4f, oz = H.z + Cos(h.a) * 3.4f, px = h.x, pz = h.z;
                if (!h.dive) { float k = 1 - Exp(-dt * 6); h.x += (ox - h.x) * k; h.z += (oz - h.z) * k; h.y += (3.3f - h.y) * k; if (h.tm > (At(Sk.Hawk, 2) ? .8f : 1.2f) * S.haste) { h.target = null; foreach (var q in en) if (q.Solid && Len(q.x - H.x, q.z - H.z) < 11 && (h.target == null || R() < .25f || q.T.big)) h.target = q; if (h.target != null) { h.dive = true; h.hit = false; h.sx = h.x; h.sz = h.z; } h.tm = 0; } }
                else { float u = Math.Min(1, h.tm / .32f); h.x = h.sx + (h.target.x - h.sx) * u; h.z = h.sz + (h.target.z - h.sz) * u; h.y = 3.3f + (1 - 3.3f) * u; if (u >= 1) { h.dive = false; h.tm = 0; var q = h.target; float d = Dm(Sk.Hawk, 34); H.hunted = q; void Claw(Enemy w) { if (At(Sk.Hawk, 5)) w.vuln = 4; Hurt(w, d, 4, col: 0xffe0a0, by: "Hawk"); } if (At(Sk.Hawk, 3)) { fx.Ring(q.x, q.z, .4f, 2.4f, .25f, 0xf0c070, 1.4f); Near(q.x, q.z, 2.1f * Ar, Claw); } else Claw(q); fx.Burst(q.x, 1.4f, q.z, 7, 0xf0d0a0, 0xffffff, 4, .4f, .3f, 1); } }
                if (Len(h.x - px, h.z - pz) > .001f) h.rot = Atan(h.x - px, h.z - pz);
            }
        }
        void Necromancer(float dt)
        {
            Enemy e; int L; if (Ready(Sk.Bones) && (e = Closest(H.x, H.z, 10)) != null)
            {
                Cool(Sk.Bones, At(Sk.Bones, 3) ? .95f : 1.3f); Cast("Spellcast_Raise", 1.9f); fx.Snd("spikes", .35f); int n = 1 + Up(Sk.Bones, 4, 5), len = At(Sk.Bones, 2) ? 8 : 6; float a = Atan(e.x - H.x, e.z - H.z); var seen = new HashSet<Enemy>(); for (int q = 0; q < n; q++) Fissure(H.x, H.z, a + (q - (n - 1) / 2f) * .55f, len, 1.45f, .95f * Ar, Dm(Sk.Bones, 19), "Bone Spikes", 0, 0xe6dcc0, seen);
                if (Has(Fu.Prison)) { float sx = H.x, sz = H.z; for (int i = 0; i < 12; i++) { float b = i / 12f * Tau, x = sx + Sin(b) * 3.6f, z = sz + Cos(b) * 3.6f; In(.05f + i * .02f, () => { fx.Spike(x, z, 0xf0ead0); Near(x, z, 1.1f, w => { if (!seen.Add(w)) return; Hurt(w, 24, 6, sx, sz, col: 0xf0e6cc, by: "Bone Prison"); }); }); } }
            }
            L = Lv(Sk.Ring); if (L > 0) { int n = 3 + Up(Sk.Ring, 2, 4) + 2 * Up(Sk.Ring, 5); while (H.bones.Count < n) H.bones.Add(0); for (int i = 0; i < n; i++) if (H.bones[i] > 0) H.bones[i] -= dt; Orbit(dt, n, 2.3f * (.6f + .4f * Ar), 2.6f, 3, Dm(Sk.Ring, 17), "Bone Shield", 0xf0ead0); }
            if (Ready(Sk.Spirits) && Closest(H.x, H.z, 13) != null) { Cool(Sk.Spirits, 2.1f); Cast("Spellcast_Shoot", 1.7f); fx.Snd("whoosh_light", .35f); int n = 2 + Up(Sk.Spirits, 2, 4) + 2 * Up(Sk.Spirits, 5); for (int i = 0; i < n; i++) Spirit(H.x, H.z, H.rot + i / (float)n * Tau); }
            L = Lv(Sk.Mist); if (L > 0) { float r = (3 + .8f * Up(Sk.Mist, 2, 4)) * Ar; if (R() < dt * 26) { float a = R(Tau), q = r * (float)Math.Sqrt(R()); fx.Part(H.x + Sin(a) * q, R(.1f, .6f), H.z + Cos(a) * q, R(-.4f, .4f), R(.2f, .7f), R(-.4f, .4f), 1.1f, R(1.1f, 2), 0x3f7a58, 1, .8f, 0, .32f, true); } if (Ready(Sk.Mist)) { H.cd[(int)Sk.Mist] = L > 4 ? .25f : .5f; Near(H.x, H.z, r, q => { if (L > 2) Slow(q, .65f, .8f); Hurt(q, Dm(Sk.Mist, 8), quiet: true, by: "Grave Mist"); }); } if (Has(Fu.Haunt) && (H.dropT -= dt) <= 0) { H.dropT = .55f; float a = R(Tau); Spirit(H.x + Sin(a) * r * .8f, H.z + Cos(a) * r * .8f, a); } }
            if (Lv(Sk.Golem) > 0 && Ready(Sk.Golem)) { int n = 0; foreach (var a in allies) if (a.k == Al.Golem) n++; if (n < 1 + Up(Sk.Golem, 5)) { Summon(Al.Golem, H.x + 1.6f, H.z + 1); fx.Snd("spikes", .5f); H.cd[(int)Sk.Golem] = 1; } }
        }
        void Spirit(float x, float z, float a) { var s = Shoot(Look.Spirit, a, 10, 2.6f, Dm(Sk.Spirits, 15), "Wailing Spirits", x, z); s.home = 5.5f; s.pierce = At(Sk.Spirits, 3) ? 3 : 1; s.r = .5f; s.col = 0xa8f8e8; s.kb = 1; }
        void Paladin(float dt)
        {
            Enemy e; int L; if (Ready(Sk.Hammers) && Closest(H.x, H.z, 7) != null)
            {
                Cool(Sk.Hammers, 1.25f); Cast("1H_Melee_Attack_Slice_Horizontal", 1.8f); fx.Snd("whoosh_heavy", .35f); int n = 1 + Up(Sk.Hammers, 2, 4, 5); for (int i = 0; i < n; i++) { var s = Shoot(Look.Hammer, 0, 0, At(Sk.Hammers, 3) ? 3.2f : 2.3f, Dm(Sk.Hammers, 17), "Circling Hammers", H.x, H.z); s.spiral = 2.3f; s.sr = 1; s.sa = H.rot + i / (float)n * Tau; s.cx = H.x; s.cz = H.z; s.pierce = 999; s.r = .75f * Ar; s.kb = 4; s.col = 0xffe08a; if (Has(Fu.SunHammer)) s.onHit = (q, w) => { if (q.tick > 0) return; q.tick = .35f; Beam(q.x, q.z, Atan(w.x - q.cx, w.z - q.cz), 6, .8f, 15, 0, "Hammer of the Sun"); }; }
            }
            L = Lv(Sk.Hallow); if (L > 0) { float r = (3 + .75f * Up(Sk.Hallow, 2, 4)) * Ar; if (L > 2) Heal(.5f * dt); if (R() < dt * 34) { float a = R(Tau), q = r * (float)Math.Sqrt(R()); fx.Part(H.x + Sin(a) * q, .1f, H.z + Cos(a) * q, 0, R(1, 2.6f), 0, .7f, R(.25f, .5f), R() < .5f ? 0xffe08a : 0xffc04a, 1.4f, -.8f); } if (Ready(Sk.Hallow)) { H.cd[(int)Sk.Hallow] = L > 4 ? .25f : .5f; Near(H.x, H.z, r, q => Hurt(q, Dm(Sk.Hallow, 6), quiet: true, by: "Hallowed Ground")); } }
            if (Ready(Sk.SkyHammer) && (e = Dense(12, 3)) != null) { Cool(Sk.SkyHammer, At(Sk.SkyHammer, 3) ? 3.1f : 4.3f); Cast("Spellcast_Raise", 1.7f); for (int i = 0; i <= Up(Sk.SkyHammer, 4); i++) { float x = e.x + (i > 0 ? R(-5, 5) : 0), z = e.z + (i > 0 ? R(-5, 5) : 0), l = .6f + i * .18f, r = (At(Sk.SkyHammer, 2) ? 3.5f : 2.6f) * Ar; mets.Add(new Meteor { k = Mk.Hammer, src = "Falling Hammer", x = x, z = z, l = l, L = l, r = r, d = Dm(Sk.SkyHammer, 52), stun = At(Sk.SkyHammer, 5) ? 2 : 1, land = m => { if (Has(Fu.Dawnfall)) AddZone(Zk.Holy, m.x, m.z, r, 4, 13, "Dawnfall"); } }); fx.Pool(x, z, r, l, 0xffd45a, .6f); } }
            L = Lv(Sk.SunShield); if (L > 0) { int max = 1 + Up(Sk.SunShield, 5); if (H.shield < max && (H.shieldT -= dt) <= 0) { H.shield++; H.shieldT = (L > 2 ? 7 : 11) * S.haste; fx.Ring(H.x, H.z, 2.4f, .8f, .4f, 0xffd45a, 1.6f); fx.Snd("chime", .25f); } }
            if (Ready(Sk.SunLance) && (e = Dense(13, 2)) != null) { Cool(Sk.SunLance, At(Sk.SunLance, 5) ? 1.8f : 2.7f); Cast("1H_Melee_Attack_Chop", 1.8f); fx.Snd("zap", .3f); float a = Aim(e, 0), w = (At(Sk.SunLance, 2) ? 1.5f : .9f) * Ar, b = At(Sk.SunLance, 3) ? 8 : 0; Beam(H.x, H.z, a, 15, w, Dm(Sk.SunLance, 32), b, "Sun Lance"); if (At(Sk.SunLance, 4)) Beam(H.x, H.z, a + Pi, 15, w, Dm(Sk.SunLance, 32), b, "Sun Lance"); }
            if (Ready(Sk.Feathers) && Closest(H.x, H.z, 13) != null) { Cool(Sk.Feathers, 2.3f); fx.Snd("whoosh_light", .3f); int n = 4 + 2 * Up(Sk.Feathers, 2, 4) + 4 * Up(Sk.Feathers, 5); for (int i = 0; i < n; i++) Feather(i / (float)n * Tau + clock); }
        }

        // ---------- things in flight ----------
        void StepShots(float dt)
        {
            for (int i = 0; i < later.Count; i++) later[i].t -= dt; for (int i = 0; i < later.Count; i++) if (later[i].t <= 0) { var g = later[i].go; later.RemoveAt(i--); if (won <= 0) g(); }
            for (int n = 0; n < shots.Count; n++)
            {
                var s = shots[n]; s.l -= dt; s.tick -= dt; s.spin += dt * 20; src = s.src;
                if (s.spiral > 0) { s.sr += s.spiral * dt; s.sa += dt * 6.5f / (float)Math.Sqrt(s.sr); float ox = s.x, oz = s.z; s.x = s.cx + Sin(s.sa) * s.sr; s.z = s.cz + Cos(s.sa) * s.sr; if (dt > 0) { s.vx = (s.x - ox) / dt; s.vz = (s.z - oz) / dt; } }
                else
                {
                    if (s.home > 0) { var q = Closest(s.x, s.z, 9, w => !s.hit.Contains(w)); if (q != null) { float v = Len(s.vx, s.vz), a = Atan(s.vx, s.vz); a += Clamp(Turn(a, Atan(q.x - s.x, q.z - s.z)), -s.home * dt, s.home * dt); s.vx = Sin(a) * v; s.vz = Cos(a) * v; } }
                    if (s.boomerang && s.l <= 0 && !s.back) { s.back = true; s.l = 1.6f; s.hit.Clear(); } if (s.back) { float dx = H.x - s.x, dz = H.z - s.z, d = Math.Max(Len(dx, dz), .01f); s.vx = dx / d * 19; s.vz = dz / d * 19; if (d < 1) s.l = 0; }
                    s.x += s.vx * dt; s.z += s.vz * dt; if (s.k == Look.Fire || s.k == Look.Skull) s.y += (1.15f - s.y) * dt * 6;
                }
                Trail(s); bool stop1 = false;
                Near(s.x, s.z, s.r, e =>
                {
                    if (stop1 || s.l <= 0 || !s.hit.Add(e)) return; float ex = e.x, ez = e.z; if (s.poison > 0) { e.poison = 3 * S.dur; e.poisonD = Math.Max(e.poisonD, s.poison); } if (s.stun > 0) Stun(e, s.stun); if (s.heal > 0) Heal(s.heal);
                    if (s.d > 0) Hurt(e, s.d, s.kb, s.x, s.z, s.freeze, s.burn, s.col, s.k == Look.Shard2, s.src); s.onHit?.Invoke(s, e); src = s.src;
                    if (s.split > 0) { float a = Atan(s.vx, s.vz); int c = s.split; s.split = 0; bool th = At(Sk.Splinter, 4); for (int i = 0; i < c; i++) { var q = Shoot(Look.Shard2, a + (i - (c - 1) / 2f) * (c > 3 ? .5f : .6f), 20, .45f, s.d * .55f, s.src, ex, ez); q.hit.Add(e); q.pierce = th ? 1 : 0; q.col = s.col; q.r = .4f; } }
                    if (s.bounce > 0) { s.bounce--; stop1 = true; var q = Closest(s.x, s.z, 8, w => !s.hit.Contains(w)); if (q == null) { s.l = 0; return; } float a = Atan(q.x - s.x, q.z - s.z), v = Len(s.vx, s.vz); s.vx = Sin(a) * v; s.vz = Cos(a) * v; s.l = Math.Max(s.l, .6f); fx.Snd("hit_metal", .12f); }
                    else if (s.pierce-- <= 0) s.l = 0;
                });
            }
            shots.RemoveAll(s => s.l <= 0);
            for (int i = 0; i < mets.Count; i++)
            {
                var m = mets[i]; m.l -= dt; float k = Math.Max(0, m.l / m.L); if (m.k == Mk.Fire || m.k == Mk.Ice) for (int q = 0; q < 4; q++) fx.Part(m.x + k * 7 + R(-.5f, .5f), k * 22 + R(-.5f, .5f), m.z + k * 7 + R(-.5f, .5f), R(-1, 1), R(2), R(-1, 1), .5f, R(1, 2), m.k == Mk.Ice ? (q % 2 == 0 ? 0xdff6ff : 0x6fb8ff) : (q % 2 == 0 ? 0xff8a24 : 0xe03a08), .8f, -1); else if (m.k == Mk.Hammer) fx.Part(m.x + R(-.6f, .6f), 1.5f + k * k * 20, m.z + R(-.6f, .6f), 0, 1, 0, .4f, R(.6f, 1.2f), 0xffd45a, 1.2f, -1);
                if (m.l > 0) continue; src = m.src; bool gold = m.k == Mk.Hammer, rock = m.k == Mk.Rock; Explode(m.x, m.z, m.r, m.d, m.k == Mk.Ice, m.k == Mk.Fire ? 7 : 0, 9, m.stun, gold ? 0xffe08a : rock ? 0xe0c8a0 : 0xffa040, gold ? 0xffa02a : rock ? 0x8a6a4a : 0xe04008); fx.Shake(.45f); stop = Math.Max(stop, .03f); fx.Snd("boom", .45f); m.land?.Invoke(m);
            }
            mets.RemoveAll(m => m.l <= 0);
        }
        void Trail(Shot s)
        {
            switch (s.k)
            {
                case Look.Fire: for (int i = 0; i < 2; i++) fx.Part(s.x + R(-.12f, .12f), s.y + R(-.12f, .12f), s.z + R(-.12f, .12f), -s.vx * .08f, R(.6f), -s.vz * .08f, .28f, R(.5f, 1), i == 0 ? 0xffb04a : 0xff6a14, 1.4f, -1.5f); break;
                case Look.Skull: for (int i = 0; i < 2; i++) fx.Part(s.x + R(-.15f, .15f), s.y + R(-.1f, .3f), s.z + R(-.15f, .15f), -s.vx * .1f, R(.4f, 1.4f), -s.vz * .1f, .4f, R(.6f, 1.1f), i == 0 ? 0xb06aff : 0x5a1ad0, 1.3f, -1.2f); break;
                case Look.Shard: fx.Part(s.x, 1, s.z, 0, 0, 0, .16f, .45f, 0x5fb8ff, 1.2f); break;
                case Look.Axe: fx.Part(s.x, 1.2f, s.z, 0, 0, 0, .14f, 1.1f * s.r, 0xffa050, .5f, -.5f); break;
                case Look.Dagger: fx.Part(s.x, s.y, s.z, 0, 0, 0, .13f, .35f, 0x8fe86a, 1, -.6f); break;
                case Look.Bolt: case Look.Shard2: fx.Part(s.x, s.y, s.z, 0, 0, 0, .13f, .42f, s.col, 1, -.6f); break;
                case Look.Splinter: fx.Part(s.x, s.y, s.z, 0, 0, 0, .18f, .5f, 0x90e0a0, 1.2f, -.6f); break;
                case Look.Star: fx.Part(s.x, s.y, s.z, 0, 0, 0, .15f, .5f, 0xb8c8d8, .8f, -.6f); break;
                case Look.Shield: fx.Part(s.x, s.y, s.z, 0, 0, 0, .15f, .9f, 0x9fc4ff, .6f, -.6f); break;
                case Look.Spirit: fx.Part(s.x, 1.2f + Sin(s.spin * .4f) * .2f, s.z, -s.vx * .1f, .2f, -s.vz * .1f, .45f, .8f, 0x6af0d8, 1, -1); break;
                case Look.Feather: fx.Part(s.x, s.y, s.z, 0, 0, 0, .3f, .3f, 0xffd87a, 1.2f, -1); break;
                case Look.Hammer: fx.Part(s.x, 1.2f, s.z, 0, 0, 0, .25f, 1.1f, 0xffc83a, .7f, -1); break;
                case Look.Boulder: if (R() < .4f) fx.Smoke(s.x, s.z, 1, .4f, 0x5a4a3a, .4f); break;
                case Look.Rider: fx.Part(s.x + R(-.4f, .4f), R(.2f, 1.8f), s.z + R(-.4f, .4f), -s.vx * .1f, 0, -s.vz * .1f, .45f, .7f, 0x7ab8ff, .8f, -1); break;
                case Look.Blade: fx.Part(s.x, 1.2f, s.z, 0, 0, 0, .15f, .6f, 0xc8d8ff, .8f, -.6f); break;
            }
        }
        void StepZones(float dt)
        {
            for (int n = 0; n < zones.Count; n++)
            {
                var q = zones[n]; q.l -= dt; q.tick -= dt; q.age += dt; src = q.src; float a = R(Tau), r = q.r * (float)Math.Sqrt(R()), px = q.x + Sin(a) * r, pz = q.z + Cos(a) * r; bool tick = q.tick <= 0;
                switch (q.k)
                {
                    case Zk.Trap: { bool go = q.l <= 0; if (q.tick < 0) Near(q.x, q.z, 1.1f, e => go = true); if (go) { q.l = 0; Explode(q.x, q.z, q.r, q.d, burn: 4, kb: 7); if (q.lv > 3) Near(q.x, q.z, q.r, e => { if (!e.Boss) e.freeze = Math.Max(e.freeze, 1.3f); }); fx.Snd("boom", .3f); } break; }
                    case Zk.Fire: for (int i = 0; i < 2; i++) { a = R(Tau); r = R(q.r); fx.Part(q.x + Sin(a) * r, .1f, q.z + Cos(a) * r, 0, R(1.5f, 3.5f), 0, .5f, R(.5f, 1), R() < .5f ? 0xff6a14 : 0xffb04a, 1.3f, -1); } if (tick) { q.tick = .4f; Near(q.x, q.z, q.r, e => Hurt(e, q.d, burn: 4, quiet: true)); } break;
                    case Zk.Holy: for (int i = 0; i < 2; i++) { a = R(Tau); r = R(q.r); fx.Part(q.x + Sin(a) * r, .1f, q.z + Cos(a) * r, 0, R(1.5f, 4), 0, .6f, R(.3f, .7f), 0xffd87a, 1.4f, -1); } if (tick) { q.tick = .4f; Near(q.x, q.z, q.r, e => Hurt(e, q.d, quiet: true)); if (Len(H.x - q.x, H.z - q.z) < q.r) Heal(.4f); } break;
                    case Zk.Rift: { for (int i = 0; i < 3; i++) { a = R(Tau); fx.Part(q.x + Sin(a) * q.r, R(.2f, 2), q.z + Cos(a) * q.r, -Sin(a) * q.r * 1.9f + Cos(a) * 3, 0, -Cos(a) * q.r * 1.9f - Sin(a) * 3, .55f, R(.4f, .9f), i == 0 ? 0xe0b0ff : 0x8a3aff, 1.2f, -.8f); } Near(q.x, q.z, q.r, e => { if (e.Boss) return; float d = Len(e.x - q.x, e.z - q.z); if (d < .6f) return; float v = 26 * dt * Math.Max(.3f, e.T.kb); e.kx -= (e.x - q.x) / d * v; e.kz -= (e.z - q.z) / d * v; }); if (tick) { q.tick = .4f; Near(q.x, q.z, q.r * .6f, e => Hurt(e, 5, quiet: true)); } if (q.l <= 0) { Explode(q.x, q.z, q.r * .75f, q.d, kb: 9, c1: 0xe0a0ff, c2: 0x7a2aff); fx.Snd("boom", .45f); fx.Shake(.3f); } break; }
                    case Zk.Banner: if (R() < dt * 22) fx.Part(px, .1f, pz, 0, R(.8f, 2), 0, .8f, .35f, 0xff6a5a, 1.2f, -.8f); if (tick) { q.tick = .5f; Near(q.x, q.z, q.r, e => { Slow(e, .65f, .8f); if (q.lv > 2) Hurt(e, q.d, quiet: true); }); if (q.lv > 4 && Len(H.x - q.x, H.z - q.z) < q.r) Heal(H.max * .008f); if (Has(Fu.Cavalry) && (int)(q.age / 1.2f) != (int)((q.age - .5f) / 1.2f)) Rider(q.x, q.z, q.age * 2.4f, Dm(Sk.Lance, 26)); } break;
                    case Zk.Smoke: if (R() < dt * 30) fx.Part(px, R(.3f, 1.6f), pz, R(-.5f, .5f), R(.1f, .5f), R(-.5f, .5f), 1.4f, R(1.8f, 3.2f), 0x5a6a68, 1, .5f, 0, .42f * Math.Min(1, q.l), true); if (tick) { q.tick = .5f; Near(q.x, q.z, q.r, e => { e.smoke = .8f; Slow(e, .5f, .8f); Hurt(e, q.d, quiet: true); }); } break;
                    case Zk.Caltrop: if (tick) { bool any = false; q.tick = .5f; bool venom = Has(Fu.Venom); Near(q.x, q.z, q.r, e => { any = true; Slow(e, .7f, .7f); if (q.lv > 2) { e.poison = 3 * S.dur; e.poisonD = Math.Max(e.poisonD, Dm(Sk.Caltrops, 5)); } Hurt(e, q.d, col: 0xe0d090, quiet: true); }); if (any && venom) { q.l = 0; AddZone(Zk.Venom, q.x, q.z, 2.5f * Ar, 4, 18, "Venom Garden"); fx.Burst(q.x, .5f, q.z, 14, 0x9fe04a, 0x4a8a1a, 5, .6f, .7f, 1.2f); } } break;
                    case Zk.Venom: if (R() < dt * 16) fx.Part(px, R(.2f, 1), pz, 0, R(.2f, .6f), 0, 1.1f, R(1, 1.9f), 0x4a7a1c, 1, .6f, 0, .4f * Math.Min(1, q.l), true); if (tick) { q.tick = .5f; Near(q.x, q.z, q.r, e => { e.poison = 2; e.poisonD = Math.Max(e.poisonD, 6); Hurt(e, q.d, quiet: true); }); } break;
                    case Zk.Hex: if (R() < dt * 20) fx.Part(px, .1f, pz, 0, R(1, 2.8f), 0, .7f, .4f, R() < .5f ? 0xe0306a : 0x9a2aff, 1.2f, -1); if (tick) { q.tick = .5f; Near(q.x, q.z, q.r, e => { Slow(e, .5f, .8f); if (q.lv > 2 && e.curse <= 0) Curse(e, CurseD); Hurt(e, q.d, quiet: true); }); if (Has(Fu.Gate) && (int)(q.age / 1.6f) != (int)((q.age - .5f) / 1.6f)) Imp(q.x, q.z); } break;
                    case Zk.Rain: for (int i = 0; i < 2; i++) { a = R(Tau); r = q.r * (float)Math.Sqrt(R()); float ax = q.x + Sin(a) * r, az = q.z + Cos(a) * r; fx.Bolt(ax + .5f, 7, az + .5f, ax, .1f, az, 0xe8d8a0, .025f, .09f); } if (tick) { q.tick = .3f; Near(q.x, q.z, q.r, e => { if (q.lv > 3) Slow(e, .6f, .6f); Hurt(e, q.d, quiet: true); }); } if (q.l <= 0 && Has(Fu.Minefield)) for (int i = 0; i < 3; i++) Trap(q.x + Sin(i * 2.1f) * q.r * .6f, q.z + Cos(i * 2.1f) * q.r * .6f); break;
                    case Zk.Lava: if (R() < dt * 30) fx.Part(px, .1f, pz, 0, R(1, 2.6f), 0, .6f, R(.5f, 1), R() < .5f ? 0xff4a10 : 0xff9a2a, 1.3f, -1); if (tick) { q.tick = .4f; if (Len(H.x - q.x, H.z - q.z) < q.r) HeroHit(q.d); foreach (var y in allies) if (Len(y.x - q.x, y.z - q.z) < q.r) y.hp -= q.d; } break;
                }
            }
            zones.RemoveAll(q => q.l <= 0);
        }

        // ---------- allies ----------
        void Summon(Al k, float x, float z)
        {
            float hp = k == Al.Demon ? 160 + H.lv * 26 : k == Al.Skel ? 28 + H.lv * 5 : k == Al.Golem ? (220 + H.lv * 26) * (1 + .5f * Up(Sk.Golem, 2, 4)) : k == Al.Imp ? 30 + H.lv * 5 : k == Al.Soul ? 160 + H.lv * 22 : 1e8f;
            float life = (k == Al.Skel ? 24 : k == Al.Imp ? 14 : k == Al.Shadow ? (At(Sk.Twin, 2) ? 13 : 8.5f) : k == Al.Ballista ? (At(Sk.Ballista, 3) ? 14 : 9) : 1e9f) * (life0(k) ? S.dur : 1); var D = AllyDef.Of(k); bool rise = D.spawn != null && D.spawn.StartsWith("Spawn");
            allies.Add(new Ally { k = k, D = D, x = x, z = z, hp = hp, max = hp, life = life, rot = H.rot, sc = k == Al.Skel ? .92f : k == Al.Golem ? 1.6f : k == Al.Imp ? .52f : 1, clip = D.spawn, prev = D.spawn, tm = rise ? -1.1f : 0 }); int c = D.color;
            if (k == Al.Demon) { fx.Burst(x, 1.4f, z, 50, 0xff4a2a, 0xa02aff, 8, .8f, .6f, 1.5f); fx.Ring(x, z, .5f, 4, .5f, 0xd0306a, 1.6f); fx.Snd("growl", .5f); } else { fx.Burst(x, .7f, z, k == Al.Golem ? 34 : 12, c, 0xffffff, 4, .6f, .4f, 1.4f, 0, -2); if (k == Al.Skel) fx.Snd("chime", .12f); } int alive = 0; foreach (var a in allies) if (a.gone <= 0) alive++; info.allies = Math.Max(info.allies, alive);
        }
        static bool life0(Al k) => k == Al.Skel || k == Al.Imp || k == Al.Shadow || k == Al.Ballista;
        float demonBack; void StepAllies(float dt)
        {
            if (H.cls == Cls.Warlock && (demonBack -= dt) <= 0) { int any = 0; foreach (var a in allies) if (a.k == Al.Demon) any++; if (any < (On(Fl.TwoDemons) ? 2 : 1)) Summon(Al.Demon, H.x + R(-1.5f, 1.5f), H.z + 1.5f); }
            for (int ai = 0; ai < allies.Count; ai++)
            {
                var a = allies[ai]; var D = a.D; a.tm += dt; a.fl = Math.Max(0, a.fl - dt * 6); a.life -= dt; a.cd -= dt; a.ct += dt * a.rate; if (a.mix < 1) { a.mix = Math.Min(1, a.mix + dt / .15f); a.pt += dt * a.rate; }
                if (a.k == Al.Demon) { a.sc = Math.Min(1.45f, .85f + H.lv * .02f); float m = 160 + H.lv * 26; a.hp = Math.Min(m, a.hp + (m - a.max) + dt * 6); a.max = m; } if (a.k == Al.Golem) a.hp = Math.Min(a.max, a.hp + dt * 4);
                if (a.gone > 0) { a.gone += dt; continue; }
                if (a.hp <= 0 || a.life <= 0)
                {
                    a.gone = .01f; a.rate = 1; a.Play(D.die); if (a.k == Al.Demon) demonBack = 12; if (a.k == Al.Golem) H.cd[(int)Sk.Golem] = 14; if (a.k == Al.Imp) { src = "Little Demons"; Explode(a.x, a.z, (At(Sk.Imps, 3) ? 3.1f : 2.2f) * Ar, Dm(Sk.Imps, 30) * S.summon, burn: 5); fx.Snd("boom", .25f); a.gone = 9; }
                    if (a.k == Al.Skel && Has(Fu.Legion)) { src = "Legion of Graves"; Explode(a.x, a.z, 2.6f * Ar, 34 * S.summon, kb: 5, c1: 0x9ff8f0, c2: 0x2a9a90); } if (a.k == Al.Shadow) { fx.Burst(a.x, 1, a.z, 24, 0x5a4a8a, 0x1a1030, 4, .7f, .7f, .8f); if (At(Sk.Twin, 5)) AddZone(Zk.Venom, a.x, a.z, 3 * Ar, 4, 8, "Shadow Twin"); a.gone = 9; } if (a.k == Al.Ballista) { fx.Burst(a.x, .8f, a.z, 16, 0xc09060, 0x6a4a2a, 5, .5f, .3f, 1, 0, 9, true); a.gone = 9; } continue;
                }
                if (a.k == Al.Soul) { if (R() < dt * 12) fx.Part(a.x + R(-.6f, .6f), R(.2f, 1.8f), a.z + R(-.6f, .6f), 0, 1, 0, .8f, .4f, 0x8af0ff, 1.2f, -.8f); continue; }
                if (a.k == Al.Ballista) { bool hunt = Has(Fu.Hunt) && H.hunted != null && H.hunted.Solid; var e = hunt ? H.hunted : Closest(a.x, a.z, 14); if (e != null) { a.rot += Turn(a.rot, Atan(e.x - a.x, e.z - a.z)) * Math.Min(1, dt * 10); if (a.cd <= 0) { a.cd = (At(Sk.Ballista, 2) ? .6f : .95f) * S.haste; a.aux = .2f; var s = Shoot(Look.Bolt, Atan(e.x + e.vx * .15f - a.x, e.z + e.vz * .15f - a.z), 30, .75f, Dm(Sk.Ballista, 31) * (hunt ? 2 : 1), "Ballista", a.x, a.z); s.pierce = 2; s.kb = 3; s.col = 0xffe0a8; fx.Snd("swing", .2f); if (At(Sk.Ballista, 4)) s.onHit = (q, w) => { q.l = 0; Explode(w.x, w.z, 2 * Ar, 18, burn: 3); }; } } a.aux = Math.Max(0, a.aux - dt); continue; }
                if (a.tm < 0) { a.rate = 2.6f; continue; }
                float up = 1 + H.lv * .03f, dmg = (a.k == Al.Demon ? 17 : a.k == Al.Golem ? Dm(Sk.Golem, 30) : a.k == Al.Imp ? Dm(Sk.Imps, 9) : a.k == Al.Shadow ? Dm(Sk.Twin, 44) : 13) * up * S.summon, reach = D.reach * (a.k == Al.Skel || a.k == Al.Shadow ? 1 : a.sc) + (a.k == Al.Imp ? .4f : 0);
                if (a.target == null || a.target.Dead || a.tm > 1.2f) { a.target = Closest(a.x, a.z, 9, q => Len(q.x - H.x, q.z - H.z) < 12); if (!a.atk) a.tm = 0; }
                float gx, gz, stopAt; var T = a.target; if (T != null) { gx = T.x; gz = T.z; stopAt = reach + T.T.r - .3f; } else { float an = ai * 2.4f + H.rot; gx = H.x + Sin(an) * (2.4f + ai * .2f); gz = H.z + Cos(an) * (2.4f + ai * .2f); stopAt = .7f; }
                float dx = gx - a.x, dz = gz - a.z, d = Math.Max(Len(dx, dz), .01f), hd = Len(a.x - H.x, a.z - H.z), sp = hd > 11 ? 9.5f : D.speed, wx = 0, wz = 0; if (hd > 24) { a.x = H.x + R(-2, 2); a.z = H.z + R(-2, 2); fx.Burst(a.x, 1, a.z, 10, 0xffffff, 0x9a7cff, 3, .4f, .4f); }
                float quick = a.k == Al.Shadow && At(Sk.Twin, 3) ? 1.5f : 1; if (a.k == Al.Shadow && Has(Fu.Cuts) && a.cd <= 0 && T != null) { a.cd = 1; Star(a.x, a.z, Atan(dx, dz), Dm(Sk.Star, 13), 4); }
                if (a.atk)
                {
                    a.rate = D.rate * quick; if (!a.hit && a.ct > D.hitAt)
                    {
                        a.hit = true; float fxx = a.x + Sin(a.rot) * reach * .6f, fz = a.z + Cos(a.rot) * reach * .6f; if (a.k == Al.Demon) { fx.Ring(fxx, fz, .4f, 2.2f, .25f, 0xff5a2a, 1.3f); Near(fxx, fz, 1.7f * a.sc, q => Hurt(q, dmg, 4, a.x, a.z, col: 0xffa0b0, by: "Demon")); }
                        else if (a.k == Al.Golem) { bool sh = At(Sk.Golem, 3); fx.Ring(fxx, fz, .5f, sh ? 3.6f : 2.4f, .3f, 0x9ae8d0, 1.4f); if (sh) fx.Shake(.15f); fx.Smoke(fxx, fz, 4, 1); Near(fxx, fz, sh ? 3.2f : 2, q => { if (sh) Stun(q, .5f); Hurt(q, dmg, 5, a.x, a.z, col: 0xb0fff4, by: "Bone Golem"); }); }
                        else if (T != null && !T.Dead && Len(T.x - a.x, T.z - a.z) < reach + T.T.r + .6f) Hurt(T, dmg, 2, a.x, a.z, col: D.color, by: a.k == Al.Skel ? "Raised skeletons" : a.k == Al.Imp ? "Little Demons" : "Shadow Twin");
                    }
                    if (a.ct > D.atkEnd) { a.atk = false; a.tm = 0; }
                }
                else if (T != null && d < stopAt) { a.atk = true; a.hit = false; a.rot = Atan(dx, dz); a.Play(D.atk); a.ct = 0; }
                else if (d > stopAt) { wx = dx / d * sp; wz = dz / d * sp; }
                foreach (var b in allies) if (b != a) { float ax = a.x - b.x, az = a.z - b.z; if (ax > 1.1f || ax < -1.1f) continue; float m = Math.Max(Len(ax, az), .01f); if (m < 1.1f) { wx += ax / m * 2; wz += az / m * 2; } }
                float ac = 1 - Exp(-dt * 10); a.vx += (wx - a.vx) * ac; a.vz += (wz - a.vz) * ac; a.x += a.vx * dt; a.z += a.vz * dt; Block(ref a.x, ref a.z, .5f); float v = Len(a.vx, a.vz); if (!a.atk) { if (v > .7f) { a.rot += Turn(a.rot, Atan(a.vx, a.vz)) * Math.Min(1, dt * 11); a.Play(D.run); a.rate = Clamp(v / (D.foot * a.sc), .45f, 2); } else { a.Play(D.idle); a.rate = 1; } }
            }
            allies.RemoveAll(a => a.gone > (a.k == Al.Demon ? 1.6f : 2.2f));
        }
    }
}
