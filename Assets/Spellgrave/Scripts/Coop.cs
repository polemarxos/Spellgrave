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
        public void CoJoin(string code) { code = Room.Clean(code); if (code.Length < 4) { coopWhy = "The code has four letters"; return; } coopWhy = ""; Pref.Save(); room = new Room(false, code, Me(), Application.version); room.onBegin = Begin; Application.runInBackground = true; }
        /// <summary>The host's map and difficulty hold for everyone.</summary>
        public void CoRules() { if (room == null || !room.host) return; room.map = Pref.Map; room.diff = Mathf.Min(Pref.Diff, Mathf.Max(0, Pref.Open(Pref.Map))); room.last = room.map == 0 && room.diff >= Pref.Seal && Pref.Seals == 3; room.Changed(); }
        public void CoHero(int d) { int i = Array.IndexOf(Order, sel); do i = (i + d + 8) % 8; while (!Unlocked((Cls)Order[i])); Select(Order[i]); Fill(room.me); room.me.ready = false; room.Changed(); }
        public void CoReady() { Fill(room.me); room.me.ready = !room.me.ready; room.Changed(); sound.Play("chime", .5f); }
        public void CoLeave(string why = "") { if (room == null) return; var r = room; room = null; r.Close(); coopWhy = why; Application.runInBackground = false; }
        public void CoStart() { if (room.AllReady) { Fill(room.me); CoRules(); room.Start(Environment.TickCount & 0xffffff); } }

        void OnApplicationQuit() { if (room == null) return; room.Close(); System.Threading.Thread.Sleep(250); }
        /// <summary>Everybody's device gets here with the same seed.</summary>
        void Begin(int seed)
        {
            Story.Close(); while (Story.On) Story.Close(); fx.Clear(); banked = false; news.Clear(); finds.Clear(); tips.Clear(); settings = false; page = Page.None; shown = null; coLost = false; sim = room.Build(seed, fx); world.Build(sim); Look(sim.load.map); Skins(); int n = sim.seats.Count; seatRig = new HeroRig[n]; seatCast = new int[n]; seatWeapon = new int[n]; seatLook = new int[n]; var used = new HashSet<int>(); int extra = 0;
            for (int k = 0; k < n; k++) { int i = (sim.mine.id + k) % n; var q = room.mates.Find(x => x.seat == i); int c = (int)q.cls; HeroRig r; if (used.Add(c)) r = world.rigs[c]; else { while (extra < guests.Count && guests[extra].cls != c) extra++; if (extra < guests.Count) r = guests[extra++]; else { r = new HeroRig(ClassDef.All[c]) { cls = c }; guests.Add(r); extra = guests.Count; } } var w = q.load.gear[0]; seatWeapon[i] = w == null ? 0 : w.kind; seatLook[i] = q.look; r.Weapon(seatWeapon[i], q.look > 0 ? Mastery.LookColor(q.look) : w == null ? 0x8a8494 : w.kind < 2 ? 0x5a9aff : w.Set.color, q.look > 0); r.Skin(Pref.SkinOf(q.skin)); r.Play("run", 0); r.Play("idle", 0); seatRig[i] = r; }
            Pref.Class = (int)sim.H.cls; Pref.Save(); mode = Mode.Play; modeT = 0; hurt = 0; Cam(0, true); Say(sim.map.name, "Together until dawn"); sound.Music("map" + sim.load.map); Phone.Tick(40, 160);
        }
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
        /// <summary>One hero with his weapon, his circle on the ground and what glows on him.</summary>
        void DrawHero(Seat s, HeroRig r, int weapon, int look, bool live, float d, float dt)
        {
            sim.me = s; var H = s.H; float v = Mathf.Sqrt(H.vx * H.vx + H.vz * H.vz), rate = 1, y = 0; if (H.dead > 0) r.Play("die"); else if (sim.won > 0) r.Play("cheer"); else if (H.dash > 0) { r.Play(H.leap ? "leap" : "dash", .05f); rate = r.Dur / (H.leap ? .42f : .3f); if (H.leap) y = Mathf.Sin(Mathf.Clamp01(1 - H.dash / .34f) * Mathf.PI) * 1.9f; } else if (H.spin > 0) { r.Play("spin", .1f); rate = 2.2f; } else r.Play(v > .8f ? "run" : "idle"); if (r.clip == "run") rate = Mathf.Clamp(v / (r.Foot * 1.12f), .7f, 1.7f);
            r.Tick(d, rate); var m = WorldView.HeroAt(H.x, y, H.z, H.rot); var hand = r.Hand(m); H.hx = hand.x; H.hy = hand.y; H.hz = hand.z; if (sim.demonT > 0) m *= Matrix4x4.Scale(Vector3.one * 1.3f); if (!s.left) r.Draw(m, s.away ? new Vector4(.3f, .3f, .4f, .6f) : sim.demonT > 0 ? new Vector4(1, .06f, .03f, .5f) : H.chill > 0 ? new Vector4(.3f, .6f, 1, .3f) : Vector4.zero, H.flash * .25f); if (look > 0 && live && UnityEngine.Random.value < dt * 16) fx.Part(hand.x, hand.y, hand.z, UnityEngine.Random.Range(-.6f, .6f), 1, UnityEngine.Random.Range(-.6f, .6f), .6f, .2f, Mastery.LookColor(look), 1.8f, -.3f, 0, 1, false); if (sim.ward > 0) fx.Mark(0, H.x, H.z, 1.3f, Art.Hex(0x9fd8ff, 1.5f), .35f + .5f * sim.ward / sim.wardMax); if (Item.Quality(weapon) == Q.Legendary && live && UnityEngine.Random.value < dt * 22) fx.Part(hand.x, hand.y, hand.z, UnityEngine.Random.Range(-.5f, .5f), 1.2f, UnityEngine.Random.Range(-.5f, .5f), .6f, .22f, Gear.Sets[(int)H.cls][weapon - 2].color, 1.7f, -.3f, 0, 1, false); if (!s.left) fx.Mark(0, H.x, H.z, 1.05f, Art.Hex(H.D.color), .75f); if (H.cls == Cls.Knight && H.block <= 0 && H.dead <= 0) fx.Mark(0, H.x, H.z, 1.45f, Art.Hex(0xbfd8ff, 1.4f), .5f);
            if (Co && H.dead > .6f && !s.left) { fx.Mark(4, H.x, H.z, 2.4f, Art.Hex(0xffe0a0, 1.3f), .95f, Mathf.Max(.001f, s.help)); fx.Mark(3, H.x, H.z, 3.2f, Art.Hex(0xffc46a), .35f + .15f * Mathf.Sin(clock * 4)); }
            foreach (var b in H.beams) if (live) fx.Beam(new Vector3(b.x, 1.2f * b.sc, b.z), hand, 0xff3a5a, clock); sim.me = sim.mine;
        }
    }
}
