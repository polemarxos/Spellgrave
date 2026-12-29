using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The game's side of a night with friends: the room, the other heroes on the screen, and what everyone takes home.</summary>
    public partial class Game
    {
        public Room room; public string coopWhy = "", coopCode = "", nickNow; public bool Co => room != null && room.Playing && mode != Mode.Menu; public static bool Auto; readonly List<HeroRig> guests = new List<HeroRig>(); HeroRig[] seatRig = new HeroRig[0]; int[] seatCast = new int[0], seatWeapon = new int[0], seatLook = new int[0]; List<Card> shown; bool coLost;
        public static string Nick { get { string n = PlayerPrefs.GetString("nick", ""); return n != "" ? n : Cloud.In ? Room.CleanName(Cloud.User) : ""; } set { PlayerPrefs.SetString("nick", Room.CleanName(value)); } }
        Mate Me() { var m = new Mate(); Fill(m); return m; }
        void Fill(Mate m) { int own = Pref.Class; Pref.Class = sel; m.name = Nick == "" ? "Player" : Nick; m.cls = (Cls)sel; m.load = Pref.Load(); m.skin = (byte)Pref.Skin(sel); m.look = (byte)Mastery.Look(sel); Pref.Class = own; }
        public void CoOpen() { coopWhy = ""; Pref.Save(); room = new Room(true, "", Me(), Application.version); room.onBegin = Begin; CoRules(); Application.runInBackground = true; }
        public void CoJoin(string code) { code = Room.Clean(code); if (code.Length < Room.CodeLen) { coopWhy = "The code has five digits"; return; } coopWhy = ""; Pref.Save(); room = new Room(false, code, Me(), Application.version); room.onBegin = Begin; Application.runInBackground = true; }
        /// <summary>The big button of the menu: a night alone, or back to the group I am in.</summary>
        public void Go(Cls c) { if (room != null) page = Page.Coop; else Play(c); }
        /// <summary>From the group's page to my gear or my upgrades, and "Back" leads to the group again.</summary>
        public void CoVisit(Page p) { page = p; viaGroup = p != Page.None; }
        void CoMoved() { var m = room.me; m.where = (byte)(page_ == Page.Coop ? 0 : page_ == Page.Gear ? 1 : page_ == Page.Upgrades ? 2 : 3); m.ready = false; if (m.where == 0) { if (!Unlocked((Cls)sel)) sel = (int)m.cls; Fill(m); CoRules(); } room.Changed(); }
        /// <summary>The host's map and difficulty hold for everyone.</summary>
        public void CoRules() { if (room == null || !room.host) return; room.map = Pref.Map; room.diff = Mathf.Min(Pref.Diff, Mathf.Max(0, Pref.Top(Pref.Map))); room.last = room.map == 0 && room.diff >= Pref.Seal && Pref.Seals == 3; room.Changed(); }
        public void CoHero(int d) { int i = Array.IndexOf(Order, sel); do i = (i + d + Order.Length) % Order.Length; while (!Unlocked((Cls)Order[i])); Select(Order[i]); Fill(room.me); room.me.ready = false; room.Changed(); }
        public void CoReady() { Fill(room.me); room.me.ready = !room.me.ready; room.Changed(); sound.Play("chime", .5f); }
        public void CoLeave(string why = "") { if (room == null) return; var r = room; room = null; r.Close(); coopWhy = why; Application.runInBackground = false; }
        public void CoStart() { if (room.AllReady) { Fill(room.me); CoRules(); room.Start(Environment.TickCount & 0xffffff); } }

        void OnApplicationQuit() { if (room == null) return; room.Close(); System.Threading.Thread.Sleep(250); }
        /// <summary>Everybody's device gets here with the same seed.</summary>
        void Begin(int seed)
        {
            Story.Close(); while (Story.On) Story.Close(); fx.Clear(); banked = false; news.Clear(); finds.Clear(); tips.Clear(); settings = false; viaGroup = false; mode = Mode.Play; page = Page.None; shown = null; coLost = false; sim = room.Build(seed, fx); world.Build(sim); Look(sim.load.map); Skins(); int n = sim.seats.Count; seatRig = new HeroRig[n]; seatCast = new int[n]; seatWeapon = new int[n]; seatLook = new int[n]; var used = new HashSet<int>(); int extra = 0;
            for (int k = 0; k < n; k++) { int i = (sim.mine.id + k) % n; var q = room.mates.Find(x => x.seat == i); int c = (int)q.cls; HeroRig r; if (used.Add(c)) r = world.rigs[c]; else { while (extra < guests.Count && guests[extra].cls != c) extra++; if (extra < guests.Count) r = guests[extra++]; else { r = new HeroRig(ClassDef.All[c]) { cls = c }; guests.Add(r); extra = guests.Count; } } var w = q.load.gear[0]; seatWeapon[i] = w == null ? 0 : w.kind; seatLook[i] = q.look; world.Arms(i, q.look); r.Weapon(seatWeapon[i], q.look > 0 ? Mastery.LookColor(q.look) : w == null ? 0x8a8494 : w.kind < 2 ? 0x5a9aff : w.Set.color, q.look > 0); r.Skin(Pref.SkinOf(q.skin)); r.Play("run", 0); r.Play("idle", 0); seatRig[i] = r; }
            Pref.Class = (int)sim.H.cls; Pref.Save(); mode = Mode.Play; modeT = 0; hurt = 0; Cam(0, true); Say(sim.map.name, "Together until dawn"); sound.Music("map" + sim.load.map); Phone.Tick(40, 160);
        }
        /// <summary>For films: friends join the night that is on the screen.</summary>
        public void Company(Cls[] others)
        {
            foreach (var c in others) sim.Join(c, new Loadout(), c.ToString()); int n = sim.seats.Count; Team = true; seatRig = new HeroRig[n]; seatCast = new int[n]; seatWeapon = new int[n]; seatLook = new int[n];
            for (int i = 0; i < n; i++) { var r = world.rigs[(int)sim.seats[i].H.cls]; world.Arms(i, 0); r.Play("run", 0); r.Play("idle", 0); seatRig[i] = r; }
        }
        public void Casts() { foreach (var s in sim.seats) if (s != sim.mine && s.H.castN != seatCast[s.id]) { seatCast[s.id] = s.H.castN; if (s.H.dash <= 0 && !string.IsNullOrEmpty(s.H.cast)) seatRig[s.id].Cast(s.H.cast, Mathf.Max(.5f, s.H.castSpeed)); } }
        /// <summary>Once a frame, also in the menus.</summary>
        void CoUpdate(float dt)
        {
            if (room == null) return; room.Update(dt); if (room.state != Room.State.Closed) return; string why = room.why; if (mode == Mode.Menu) { room = null; coopWhy = why; Application.runInBackground = false; return; } if (mode != Mode.End) CoEnd(why); else { room = null; coopWhy = why; }
        }
        void CoEnd(string why) { if (mode == Mode.End) return; coopWhy = why; mode = Mode.End; modeT = 0; Bank(); sound.Music("ambient"); }
        void CoStep(float dt)
        {
            if (mode == Mode.End) { if (room.host) room.HostStep(dt); return; } if (room.host) room.HostStep(dt); else room.GuestStep(dt); if (room == null || room.sim == null) return; var me = sim.mine; var H = me.H; if (sim.loot.Count > 0) Take(); foreach (var f in finds) f.t -= dt; tips.Step(sim, dt); if (H.flash > .9f) { if (hurt < .5f) Phone.Tick(24, 90); hurt = .8f; }
            foreach (var s in sim.seats) if (s.H.castN != seatCast[s.id]) { seatCast[s.id] = s.H.castN; if (s.H.dash <= 0 && !string.IsNullOrEmpty(s.H.cast)) seatRig[s.id].Cast(s.H.cast, Mathf.Max(.5f, s.H.castSpeed)); }
            if (sim.boss != null && sim.won <= 0) sound.Music(Fight); if (sim.over) { CoEnd(""); return; } if (me.left && !room.host) { room.Close(); CoEnd("You were away for too long"); return; }
            if (me.cards != null) { if (shown != me.cards) { shown = cards = me.cards; blessed = me.blessed; if (mode != Mode.Pick) sound.Play("chime", .7f); mode = Mode.Pick; settings = false; modeT = 0; focus = -1; } } else if (mode == Mode.Pick) { mode = Mode.Play; shown = null; }
        }
        /// <summary>After the night: back to the room where everybody meets.</summary>
        public void CoAgain() { if (room == null || room.state == Room.State.Closed) { room = null; ToMenu(); page = Page.Coop; return; } room.Back(); var keep = room; room = null; ToMenu(); room = keep; page = Page.Coop; Select((int)keep.me.cls); Fill(room.me); CoRules(); room.Changed(); }
        /// <summary>Who is still choosing a card.</summary>
        public string Waits { get { string o = ""; if (sim == null || !sim.frozen) return o; foreach (var s in sim.seats) if (s != sim.mine && (room.host ? s.cards != null : s.busy)) o += (o == "" ? "" : ", ") + s.name; return o; } }
        /// <summary>The hero whom the camera follows: my own, or the nearest friend while I am down.</summary>
        Hero Eye { get { var H = sim.H; if (!Co || H.dead < 2.2f) return H; Hero b = H; float d = 1e9f; foreach (var s in sim.seats) { if (s.H.dead > 0) continue; float q = (s.H.x - H.x) * (s.H.x - H.x) + (s.H.z - H.z) * (s.H.z - H.z); if (q < d) { d = q; b = s.H; } } return b; } }
        /// <summary>The Druid as a wolf or as a bear.</summary>
        void DrawBeast(Seat s, HeroRig r, float v, bool live, float d)
        {
            var H = s.H; float k = Mathf.SmoothStep(.3f, 1, H.formAge / .22f); var tint = s.away ? new Vector4(.3f, .3f, .4f, .6f) : H.chill > 0 ? new Vector4(.3f, .6f, 1, .3f) : Vector4.zero; r.biteT += d; if (r.bites != H.biteN) { r.bites = H.biteN; r.biteT = 0; if (H.form == 2 && r.beast != null) r.beast.Cast(H.biteN % 2 == 0 ? "Dualwield_Melee_Attack_Slice" : "Dualwield_Melee_Attack_Chop", 2.4f); } H.hx = H.x + Mathf.Sin(H.rot); H.hz = H.z + Mathf.Cos(H.rot); H.hy = 1.3f;
            if (H.form == 1) { string c = v > .8f || H.dash > 0 ? "Gallop" : r.biteT < .5f ? "Attack" : "Idle"; r.wolfT += d * (c == "Gallop" ? Mathf.Clamp(v / 8, .7f, 2) : c == "Attack" ? 2.4f : 1); world.Wolf(H.x, H.z, H.rot, .82f * k, c, r.wolfT, tint, H.flash * .25f); }
            else { if (r.beast == null) r.beast = HeroRig.Bear(); var b = r.beast; b.Play(v > .8f || H.dash > 0 ? "run" : "idle"); b.Tick(d, b.clip == "run" ? Mathf.Clamp(v / (b.Foot * 1.45f), .7f, 1.7f) : 1); b.Draw(WorldView.HeroAt(H.x, 0, H.z, H.rot) * Matrix4x4.Scale(Vector3.one * 1.3f * k), tint, H.flash * .25f); }
            if (sim.ward > 0) fx.Mark(0, H.x, H.z, 1.3f, Art.Hex(0x9fd8ff, 1.5f), .35f + .5f * sim.ward / sim.wardMax); fx.Mark(4, H.x, H.z, H.form == 1 ? 1.5f : 1.8f, Art.Hex(H.form == 1 ? 0xc8f090 : 0xffc070, 1.2f), .8f, Mathf.Max(.001f, H.formT / (Sim.FormTime * s.S.form)));
        }
        /// <summary>What shows that a hero is strong right now.</summary>
        void Extras(Hero H, bool live, float dt)
        {
            if (!live || H.dead > 0) return; float R(float a, float b) => UnityEngine.Random.Range(a, b); if (H.combo > 15 && R(0, 1) < dt * H.combo * .4f) fx.Part(H.x + R(-.5f, .5f), R(.3f, 2), H.z + R(-.5f, .5f), 0, 2, 0, .45f, .4f, H.combo > 85 ? 0xff7a2a : 0xffc04a, 1.7f, -1, 0, 1, false); if (H.combo > 30) fx.Mark(0, H.x, H.z, 1.3f, Art.Hex(0xffb040, 1.4f), .2f + .6f * H.combo / Sim.FullRow); if (H.focus > 0) fx.Mark(3, H.x, H.z, 2, Art.Hex(0x7ae8d0), .6f); if (H.ironT > 0) fx.Mark(0, H.x, H.z, 1.6f, Art.Hex(0xd8e8f0, 1.6f), .9f);
            if (H.songT > 0 && R(0, 1) < dt * 14) fx.Part(H.x + R(-.7f, .7f), R(.2f, 1.6f), H.z + R(-.7f, .7f), 0, 1.6f, 0, .6f, .3f, R(0, 1) < .5f ? 0x8af0b0 : 0xffe08a, 1.6f, -.6f, 0, 1, false); if (H.cls == Cls.Bard) for (int i = 0; i < H.beat; i++) { float a = clock * 2.2f + i * 2.09f; world.Ball(new Vector3(H.x + Mathf.Sin(a) * .95f, 1.9f, H.z + Mathf.Cos(a) * .95f), .1f, i == 2 ? 0xffb040 : 0xff8ac0, 2); }
        }
        /// <summary>One hero with his weapon, his circle on the ground and what glows on him.</summary>
        void DrawHero(Seat s, HeroRig r, int weapon, int look, bool live, float d, float dt)
        {
            sim.me = s; var H = s.H; float v = Mathf.Sqrt(H.vx * H.vx + H.vz * H.vz), rate = 1, y = 0; if (H.dead > 0) r.Play("die"); else if (sim.won > 0) r.Play("cheer"); else if (H.dash > 0) { r.Play(H.leap ? "leap" : "dash", .05f); rate = r.Dur / (H.leap ? .42f : .3f); if (H.leap) y = Mathf.Sin(Mathf.Clamp01(1 - H.dash / .34f) * Mathf.PI) * 1.9f; } else if (H.spin > 0) { r.Play("spin", .1f); rate = 2.2f; } else r.Play(v > .8f ? "run" : "idle"); if (r.clip == "run") rate = Mathf.Clamp(v / (r.Foot * 1.12f), .7f, 1.7f);
            if (H.form > 0 && H.dead <= 0 && sim.won <= 0) { DrawBeast(s, r, v, live, d); sim.me = sim.mine; return; } r.Tick(d, rate); var m = WorldView.HeroAt(H.x, y, H.z, H.rot); if (H.cls == Cls.Druid && H.formAge < .25f) m *= Matrix4x4.Scale(Vector3.one * Mathf.SmoothStep(.3f, 1, H.formAge / .25f)); Extras(H, live, dt); var hand = r.Hand(m); H.hx = hand.x; H.hy = hand.y; H.hz = hand.z; if (sim.demonT > 0) m *= Matrix4x4.Scale(Vector3.one * 1.3f); if (!s.left) r.Draw(m, s.away ? new Vector4(.3f, .3f, .4f, .6f) : sim.demonT > 0 ? new Vector4(1, .06f, .03f, .5f) : H.chill > 0 ? new Vector4(.3f, .6f, 1, .3f) : Vector4.zero, H.flash * .25f); if (look > 0 && live && UnityEngine.Random.value < dt * 16) fx.Part(hand.x, hand.y, hand.z, UnityEngine.Random.Range(-.6f, .6f), 1, UnityEngine.Random.Range(-.6f, .6f), .6f, .2f, Mastery.LookColor(look), 1.8f, -.3f, 0, 1, false); if (sim.ward > 0) fx.Mark(0, H.x, H.z, 1.3f, Art.Hex(0x9fd8ff, 1.5f), .35f + .5f * sim.ward / sim.wardMax); if (Item.Quality(weapon) == Q.Legendary && live && UnityEngine.Random.value < dt * 22) fx.Part(hand.x, hand.y, hand.z, UnityEngine.Random.Range(-.5f, .5f), 1.2f, UnityEngine.Random.Range(-.5f, .5f), .6f, .22f, Gear.Sets[(int)H.cls][weapon - 2].color, 1.7f, -.3f, 0, 1, false); if (!s.left) fx.Mark(0, H.x, H.z, 1.05f, Art.Hex(H.D.color), .75f); if (H.cls == Cls.Knight && H.block <= 0 && H.dead <= 0) fx.Mark(0, H.x, H.z, 1.45f, Art.Hex(0xbfd8ff, 1.4f), .5f);
            if (Co && H.dead > .6f && !s.left) { fx.Mark(4, H.x, H.z, 2.4f, Art.Hex(0xffe0a0, 1.3f), .95f, Mathf.Max(.001f, s.help)); fx.Mark(3, H.x, H.z, 3.2f, Art.Hex(0xffc46a), .35f + .15f * Mathf.Sin(clock * 4)); }
            foreach (var b in H.beams) if (live) fx.Beam(new Vector3(b.x, 1.2f * b.sc, b.z), hand, 0xff3a5a, clock); sim.me = sim.mine;
        }
    }
}
