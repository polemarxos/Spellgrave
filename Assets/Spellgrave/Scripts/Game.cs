using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    public enum Mode { Menu, Play, Pick, Pause, End }
    public enum Page { None, Upgrades, Feats, Gear, Account, Daily, Collection, Mastery, Coop }

    public partial class Game : MonoBehaviour
    {
        public static Game I; public Mode mode = Mode.Menu; public Sim sim; public FxView fx; public WorldView world; public Camera cam; public Post post; public Hud hud; public Sound sound; public int sel; public List<Card> cards; public bool blessed; public float clock, modeT; public bool held; public Light sun; bool tellFirst;
        Vector3 cp, ct; float hurt; int castSeen; string msgA = "", msgB = ""; public float msgT; public string MsgA => msgA; public string MsgB => msgB; public List<(string icon, string a, string b, int col)> news = new List<(string, string, string, int)>(); public bool settings; Page page_; bool viaGroup; /// <summary>The page on the screen. Who leaves the group's page to see to his gear comes back to it, and the others see where he is.</summary>
        public Page page { get => page_; set { bool group = room != null && room.state == Room.State.Lobby && mode == Mode.Menu; if (value == Page.None && viaGroup && mode == Mode.Menu) value = Page.Coop; if (value == Page.Coop || mode != Mode.Menu) viaGroup = false; var was = page_; page_ = value; if (group && was != value) CoMoved(); } } bool banked; public readonly Tips tips = new Tips(); public class Find { public Item item; public int dust; public float t; } public readonly List<Find> finds = new List<Find>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot() { if (I) return; var g = new GameObject("Spellgrave"); DontDestroyOnLoad(g); g.AddComponent<Game>(); }
        public static bool Unlocked(Cls c) => Pref.Own((int)c);

        void Awake()
        {
            I = this; if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") < 0) Pref.NewVersion(); Lang.Load(Resources.Load<TextAsset>("Text/el")?.text ?? ""); string say = AutoTest.Arg("-lang", ""); if (say == "") Pref.Language = Pref.Language; else Lang.Greek = say == "el"; Application.targetFrameRate = -1; Shader.SetGlobalVector("_FogC", Art.Hex(0x3a2348)); Shader.SetGlobalVector("_FogR", new Vector4(34, 78, 1));
            var c = new GameObject("Camera"); cam = c.AddComponent<Camera>(); c.AddComponent<AudioListener>(); cam.fieldOfView = 38; cam.nearClipPlane = 1; cam.farClipPlane = 170; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Art.Ui(0x2b1b3d); cam.allowHDR = true; cam.renderingPath = RenderingPath.Forward; post = c.AddComponent<Post>();
            var l = new GameObject("Sun"); sun = l.AddComponent<Light>(); sun.type = LightType.Directional; sun.color = Art.Ui(0xffa862); sun.intensity = .97f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .88f; sun.shadowBias = .04f; sun.shadowNormalBias = .3f; l.transform.rotation = Quaternion.LookRotation(new Vector3(19, -24, 9));
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = Art.Ui(0x6f72b2); RenderSettings.ambientEquatorColor = Art.Ui(0x565280); RenderSettings.ambientGroundColor = Art.Ui(0x392939); RenderSettings.fog = false; RenderSettings.skybox = null;
            sound = gameObject.AddComponent<Sound>(); talk = gameObject.AddComponent<Talk>(); fx = new FxView(); fx.onSay = Say; fx.onSnd = sound.Play; world = new WorldView(); hud = new Hud(this); sel = Mathf.Clamp(Pref.Class, 0, ClassDef.All.Length - 1); if (!Unlocked((Cls)sel)) sel = 0; Pref.Apply(this); bool auto = Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0; Cloud.Off = auto; gameObject.AddComponent<Cloud>(); if (Phone.On) Phone.Setup(); Hud.Pale = PlayerPrefs.GetInt("pale", Application.isMobilePlatform && SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 ? 1 : 0) == 1; StartCoroutine(LookAtDot()); if (PlayerPrefs.GetInt("lost", 0) > 0) { Pref.Souls += PlayerPrefs.GetInt("lost"); PlayerPrefs.DeleteKey("lost"); Pref.Save(); } ToMenu(); tellFirst = !auto && PlayerPrefs.GetInt("story", 0) < 2; Updater.Begin(this);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0) gameObject.AddComponent<AutoTest>();
        }
        /// <summary>Other progress has been loaded from the account.</summary>
        public void Reload() { sel = Mathf.Clamp(Pref.Class, 0, ClassDef.All.Length - 1); if (!Unlocked((Cls)sel)) sel = 0; if (mode == Mode.Menu) Scene(); }
        /// <summary>The try counts from the moment it starts.</summary>
        public void PlayDaily(Daily d) { if (Pref.DailyDone) return; int own = Pref.Class; Pref.DailyStart(); Play(d.cls, d.day * 7919 + 13, d.load); Pref.Class = own; Say(d.rule.name, d.rule.text); }
        public void Say(string a, string b) { msgA = a; msgB = b; msgT = 2.8f; }
        /// <summary>Light, sky and mist of a map.</summary>
        public void Look(int map)
        {
            fx.dim = map == 1 ? .6f : 1; // glow adds up quickly over snow
            int[] fog = { 0x3a2348, 0x3a5284, 0x2c1a22, 0x1a1a44, 0x1a4254 }, back = { 0x2b1b3d, 0x2c4270, 0x1c1016, 0x10102c, 0x12303e }, light = { 0xffa862, 0xffd2a8, 0xffb27a, 0xb4c0ff, 0xc4e2ff }, sky = { 0x6f72b2, 0x6a80c0, 0x8a7084, 0x7078d0, 0x5a90b0 }, side = { 0x565280, 0x50629a, 0x6c4c50, 0x5450a0, 0x426e88 }, low = { 0x392939, 0x3c4668, 0x5a3428, 0x46305a, 0x2e4250 };
            Shader.SetGlobalVector("_FogC", Art.Hex(fog[map])); Shader.SetGlobalVector("_FogR", new Vector4(map == 1 ? 30 : 34, map == 1 ? 74 : 78, 1)); cam.backgroundColor = Art.Ui(back[map]); sun.color = Art.Ui(light[map]); sun.intensity = map == 0 ? .97f : map == 1 ? .95f : map == 2 ? 1f : 1.05f; RenderSettings.ambientSkyColor = Art.Ui(sky[map]); RenderSettings.ambientEquatorColor = Art.Ui(side[map]); RenderSettings.ambientGroundColor = Art.Ui(low[map]);
        }
        int SetCol(Cls c) => Gear.Sets[(int)c][armed[(int)c] - 2].color;
        static bool Stage(float x, float z) => z < 5 && z > -24 && Mathf.Abs(x) < 14;
        public void ToMenu()
        {
            if (mode == Mode.Pause || mode == Mode.Pick && Co) Bank(); CoLeave(); viaGroup = false; mode = Mode.Menu; modeT = 0; page = Page.None; Scene(); msgT = 0; sound.Music("ambient"); Cam(0, true);
        }
        /// <summary>The menu shows the chosen map behind the heroes.</summary>
        public void Scene() { fx.Clear(); var l = Pref.Load(); sim = new Sim(Cls.Knight, 77, new Loadout { map = l.map }) { fx = fx }; sim.allies.Clear(); sim.props.RemoveAll(p => Stage(p.x, p.z)); sim.lamps.RemoveAll(p => Stage(p.x, p.z)); world.Build(sim); Look(l.map); Skins(); foreach (var r in world.rigs) r.Play("idle", 0); }
        /// <summary>After a moving story: the place and the light of the game again.</summary>
        public void Restage() { fx.Clear(); cam.fieldOfView = 38; world.Build(sim); Look(sim.load.map); foreach (var r in world.rigs) { r.Play("run", 0); r.Play("idle", 0); } Cam(0, true); }
        /// <summary>Shows the weapons the heroes wear.</summary>
        public void Dress() { for (int i = 0; i < world.rigs.Length; i++) Arm(i, Bag.Worn(i)[0]); }
        readonly int[] armed = new int[ClassDef.All.Length]; void Arm(int i, Item w) { armed[i] = w == null ? 0 : w.kind; int look = Mastery.Look(i); world.rigs[i].Weapon(armed[i], look > 0 ? Mastery.LookColor(look) : w == null ? 0x8a8494 : w.kind < 2 ? 0x5a9aff : w.Set.color, look > 0); }
        public void Skins() { Dress(); for (int i = 0; i < world.rigs.Length; i++) world.rigs[i].Skin(Pref.SkinVec(i)); }
        void Bank() { if (banked) return; banked = true; var had = new bool[Story.Count]; for (int i = 0; i < Story.Count; i++) had[i] = Story.Open(i); bool first = sim.info.ended && (Pref.Ended & 1 << (int)sim.H.cls) == 0; PlayerPrefs.DeleteKey("lost"); Take(); bool page = sim.info.win && !sim.info.daily && sim.load.map == 3 && Pref.Ended != 0 && !Pref.Page, cross = sim.info.win && !sim.info.daily && sim.load.map == 4 && Pref.Ended != 0 && !Pref.Cross; news = Pref.Finish(sim); if (cross) { Pref.Cross = true; Pref.Souls += Pref.PageSouls; news.Insert(0, ("n_33", "The ferry goes again", $"+{Pref.PageSouls:N0} souls", 0x8af4ff)); Pref.Save(); } if (page) { Pref.Page = true; Pref.Souls += Pref.PageSouls; news.Insert(0, ("n_27", "The Runaway has put the page down", $"+{Pref.PageSouls:N0} souls", 0xffd890)); Pref.Save(); } if (first) { Pref.Ended |= 1 << (int)sim.H.cls; Pref.Souls += Pref.EndSouls; news.Insert(0, ("n_22", "The First Mage is at rest", $"+{Pref.EndSouls:N0} souls for the {sim.H.D.name}", 0xffd890)); Pref.Save(); } if (mode == Mode.End) { var tell = new List<Story.Page>(); for (int i = 1; i < 8; i++) if (!had[i] && Story.Open(i)) tell.AddRange(Story.Of(i, (int)sim.H.cls)); if (first) tell.AddRange(Story.Of(8, (int)sim.H.cls)); for (int i = 9; i < Story.Count; i++) if (Story.Open(i) && (!had[i] || i == 12 && cross)) tell.AddRange(Story.Of(i, (int)sim.H.cls)); if (tell.Count > 0) Story.Show(tell); } int at = 0; foreach (var f in finds) if (f.dust == 0) news.Insert(at++, ($"gear:{(int)f.item.hero}:{(int)f.item.slot}:{f.item.kind}", f.item.Name, "New " + f.item.q + " item", Gear.QCol[(int)f.item.q])); int d = 0; foreach (var f in finds) d += f.dust; if (d > 0) news.Insert(at, ("i_dust", $"+{d} Gravedust", "From items you owned already", 0x9fe0c0)); }
        /// <summary>Hands out what bosses and chests have dropped. Saved at once.</summary>
        void Take() { bool boss = false; foreach (int s in sim.loot) { var (i, d) = Bag.Drop(sim.H.cls, s == 0 && boss ? 3 : s, sim.load.map, sim.load.diff); boss |= s == 0; finds.Add(new Find { item = i, dust = d, t = 7 }); sim.found = true; sound.Play("chime", .8f); } sim.loot.Clear(); }
        public void Play(Cls c, int seed = 0, Loadout lo = null) { fx.Clear(); banked = false; news.Clear(); finds.Clear(); tips.Clear(); CoLeave(); viaGroup = false; Pref.Class = (int)c; lo = lo ?? Pref.Load(); if (Cloud.I) Cloud.I.Look(); met = null; intro = -1; sim = new Sim(c, seed == 0 ? Environment.TickCount : seed, lo) { fx = fx }; world.Build(sim); Look(lo.map); Skins(); Arm((int)c, lo.gear[0]); for (int i = 0; i < 8; i++) world.Arms(i, i == 0 ? Mastery.Look((int)c) : 0); var r = world.rigs[(int)c]; r.Play("run", 0); r.Play("idle", 0); castSeen = 0; mode = Mode.Play; modeT = 0; hurt = 0; settings = false; page = Page.None; Pref.Class = (int)c; Pref.Save(); Cam(0, true); Say(sim.map.name, sim.Abyss > 0 ? sim.level.name + ": survive fifteen minutes" : "Survive fifteen minutes"); sound.Music("map" + lo.map); }

        /// <summary>The practice yard: nothing is saved and nothing is won.</summary>
        public void Practice() { Play((Cls)sel); banked = true; sim.OpenYard(); int s = (int)sim.H.D.start; sim.YardSet(s, 5); Say("Practice", "Try your skills. Nothing can go wrong here"); }
        void Update()
        {
            CoUpdate(Time.unscaledDeltaTime); if (Cloud.Off) FxView.Keep = 1; else if (mode == Mode.Play && !settings) FxView.Pace(Time.unscaledDeltaTime, 1f / Mathf.Max(30, Application.targetFrameRate > 0 ? Mathf.Min(Application.targetFrameRate, 60) : 60)); else if (!Pref.Less && !Phone.On) FxView.Keep = 1;
            if (tellFirst && Time.frameCount > 45 && mode == Mode.Menu) { tellFirst = false; PlayerPrefs.SetInt("story", 2); Pref.Save(); Story.Show(Story.Of(0, sel)); } if (Phone.On && Input.GetKeyDown(KeyCode.Escape)) Debug.Log("[Phone] back"); if (Phone.On) { Phone.Lists(); Phone.Read(sim, mode == Mode.Play && !settings && !held || Phone.Fake != null && mode == Mode.Play); if (Phone.Stop) { Phone.Stop = false; if (mode == Mode.Play) mode = Mode.Pause; } } if (held) return; if (Story.On) { Story.T += Time.unscaledDeltaTime; Draw(Mathf.Min(Time.unscaledDeltaTime, .05f)); Pad.Step(Time.unscaledDeltaTime); bool anyPad = Pad.Down(Pad.B.A, Pad.B.B); if (anyPad) pad = true; if (Key(KeyCode.Escape) || Pad.Down(Pad.B.B)) Story.Close(); else if (Pad.Down(Pad.B.A) || Key(KeyCode.Space, KeyCode.Return, KeyCode.KeypadEnter)) Story.Next(); modeT = 0; return; } float dt = Mathf.Min(Time.unscaledDeltaTime, Auto ? .3f : .05f); Keys(); if (Entering) { sim.ix = sim.iz = 0; } int n = Mathf.Max(1, Mathf.CeilToInt(dt / (1 / 60f) - .01f)); for (int i = 0; i < n; i++) Step(dt / n); Draw(dt);
        }
        static bool Key(params KeyCode[] k) { foreach (var q in k) if (Input.GetKeyDown(q)) return true; return false; } float padX; int focus = -1; public int Focus => focus; public bool pad { get => PadNow; set => PadNow = value; } public static bool PadNow; Vector3 mouse; int held1, held2; float again;
        int Dir(float v, float d) => Mathf.Abs(v) > .55f ? (int)Mathf.Sign(v) : Mathf.Abs(d) > .5f ? (int)Mathf.Sign(d) : 0;
        void Keys()
        {
            Pad.Step(Time.unscaledDeltaTime); if (Pad.Lost && pad) { pad = false; if (mode == Mode.Play && !settings) mode = Mode.Pause; } float lx = Pad.X + Pad.DX; int nav = Mathf.Abs(lx) > .5f && Mathf.Abs(padX) <= .5f ? (int)Mathf.Sign(lx) : 0; padX = lx; bool ok = Pad.Down(Pad.B.A), back = Key(KeyCode.Escape) || Pad.Down(Pad.B.B), menu = Key(KeyCode.Escape, KeyCode.P) || Pad.Down(Pad.B.Start); bool cross = Phone.On && Pad.Here; /* on some phones the cross comes in as arrow keys */
            if (Entering && mode == Mode.Play && !settings) { if (ok || Pad.Down(Pad.B.B) || Key(KeyCode.Space, KeyCode.Return)) SkipIntro(); if (menu) mode = Mode.Pause; return; }
            // the last thing touched decides: gamepad or mouse
            int hx = Dir(Pad.X, Pad.DX), hy = Dir(-Pad.Y, -Pad.DY); if (cross) { if (hx == 0) hx = (Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0); if (hy == 0) hy = (Input.GetKey(KeyCode.DownArrow) ? 1 : 0) - (Input.GetKey(KeyCode.UpArrow) ? 1 : 0); } if (hx != 0 || hy != 0 || ok || Pad.Down(Pad.B.B, Pad.B.X) || Pad.Down(Pad.B.LB, Pad.B.RB)) { pad = true; mouse = Input.mousePosition; } else if ((Input.mousePosition - mouse).sqrMagnitude > 60 || Input.GetMouseButtonDown(0)) { pad = false; mouse = Input.mousePosition; }
            if (pad && (mode == Mode.Menu || mode == Mode.Pause || settings || mode == Mode.End && modeT > .8f))
            {
                if (hx != 0) hy = 0; if (hx != held1 || hy != held2) { again = .42f; if (hx != 0 || hy != 0) hud.Move(hx, hy); } else if ((hx != 0 || hy != 0) && (again -= Time.unscaledDeltaTime) < 0) { again = .13f; hud.Move(hx, hy); } held1 = hx; held2 = hy; if (ok) hud.Press(); if (settings && Pad.Down(Pad.B.B)) { settings = false; return; }
                int lr = Pad.Down(Pad.B.RB) ? 1 : Pad.Down(Pad.B.LB) ? -1 : 0; if (lr != 0 && mode == Mode.Menu && !settings) { if (page == Page.Gear) hud.Turn(lr); else if (page == Page.None || page == Page.Mastery) Select(sel + lr); else if (page == Page.Coop && room != null && room.state == Room.State.Lobby) CoHero(lr); }
            } else { held1 = hx; held2 = hy; }
            if (page == Page.Coop && mode == Mode.Menu) { if (back) { page = Page.None; coopWhy = ""; } return; }
            if (page == Page.Account && mode == Mode.Menu) { if (back && Cloud.I.step != Cloud.Step.Key && !Cloud.I.busy) page = Page.None; return; }
            if (mode == Mode.Menu && page != Page.None) { if (back) { page = Page.None; return; } } else if (mode == Mode.Menu && !settings) { if (Key(KeyCode.D) || !cross && Key(KeyCode.RightArrow)) Select(sel + 1); if (Key(KeyCode.A) || !cross && Key(KeyCode.LeftArrow)) Select(sel - 1); if (Key(KeyCode.Return, KeyCode.Space) && Unlocked((Cls)sel)) { Go((Cls)sel); return; } }
            else if (mode == Mode.Pick) { if (pad && focus < 0) focus = 0; if (modeT > (pad ? .5f : .25f)) { for (int i = 0; i < cards.Count; i++) if (Key(KeyCode.Alpha1 + i, KeyCode.Keypad1 + i)) { Pick(i); return; } if (nav != 0 || Key(KeyCode.RightArrow, KeyCode.LeftArrow, KeyCode.D, KeyCode.A)) { int d = nav != 0 ? nav : Key(KeyCode.RightArrow, KeyCode.D) ? 1 : -1; focus = focus < 0 ? (d > 0 ? 0 : cards.Count - 1) : (focus + d + cards.Count) % cards.Count; } if (Key(KeyCode.R) || Pad.Down(Pad.B.Y)) Reroll(); if (focus >= 0 && (ok || Key(KeyCode.Return, KeyCode.Space))) { Pick(focus); return; } } }
            else if (mode == Mode.End) { if (modeT > .8f && Key(KeyCode.Return)) { if (sim.info.players > 1 || room != null) CoAgain(); else if (sim.load.daily != null) { ToMenu(); page = Page.Daily; } else Play(sim.H.cls); return; } }
            if (menu || pad && mode == Mode.Pause && Pad.Down(Pad.B.B)) { if (settings) settings = false; else if (mode == Mode.Play) mode = Mode.Pause; else if (mode == Mode.Pause) mode = Mode.Play; else if (mode == Mode.End) { if (room != null) CoAgain(); else ToMenu(); } else if (Phone.On && mode == Mode.Menu && page == Page.None) Phone.Home(); }
            if (Key(KeyCode.F11)) Pref.Full = !Pref.Full;
            if (Co && (mode != Mode.Play || settings)) sim.ix = sim.iz = 0; if (Auto && Co) { if (mode == Mode.Play && !sim.frozen) sim.Bot(); if (mode == Mode.Pick && modeT > .8f) Pick(cards.IndexOf(Sim.BotPick(cards))); }
            else if (mode == Mode.Play && !settings)
            {
                float x = Pad.X, z = Pad.Y; if (Pad.DX * Pad.DX + Pad.DY * Pad.DY > .2f) { x = Pad.DX; z = Pad.DY; } if (x * x + z * z < .06f) x = z = 0; if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1; if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1; if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) z += 1; if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) z -= 1; if (Phone.Held) { x = Phone.Move.x; z = Phone.Move.y; } sim.ix = x; sim.iz = z; bool pull = Pad.Trigger(); if (Key(KeyCode.Space) || ok || pull || Pad.Down(Pad.B.X, Pad.B.RB)) sim.Dash();
            }
        }
        /// <summary>A phone may close the game while it is in the background: the souls of the run and the cloud save go out first.</summary>
        void OnApplicationPause(bool p) { if (!p && Cloud.I) Cloud.I.Look(); if (!p || held) return; if ((mode == Mode.Play || mode == Mode.Pick || mode == Mode.Pause) && !banked) PlayerPrefs.SetInt("lost", (int)sim.souls); if (mode == Mode.Play) mode = Mode.Pause; Pref.Save(); if (Cloud.I) Cloud.I.Away(); }
        void OnApplicationFocus(bool f) { if (f && Cloud.I) Cloud.I.Look(); if (!f && !Co && mode == Mode.Play && !held) mode = Mode.Pause; }
        static readonly string[] Show = { "Spellcast_Raise", "1H_Melee_Attack_Slice_Horizontal", "Dualwield_Melee_Attack_Slice", "Spellcast_Raise", "Dualwield_Melee_Attack_Chop", "2H_Ranged_Shoot", "Spellcast_Raise", "1H_Melee_Attack_Chop", "Spellcast_Raise", "Unarmed_Melee_Attack_Kick", "1H_Melee_Attack_Chop", "2H_Ranged_Shoot" };
        public Talk talk; Enemy foretold; bool fell; public void Select(int i) { int old = sel; sel = (i % step.Length + step.Length) % step.Length; if (sel != old && mode == Mode.Menu && (page == Page.None || page == Page.Coop)) talk.Hero(sel, "pick", .22f); sound.Play("ui_hover", .5f); world.rigs[sel].Cast(Show[sel], 1.3f); }
        public void Pick(int i) { if (mode != Mode.Pick) return; if (Co) { room.Choose(i); mode = Mode.Play; sound.Play("click", .7f); return; } sim.Chosen(i >= 0 && i < cards.Count ? cards[i] : null); mode = Mode.Play; sound.Play("click", .7f); }
        public void Reroll() { if (mode != Mode.Pick || sim.H.rerolls <= 0 || sim.picking == 3) return; if (Co) { room.Reroll(); sound.Play("whoosh_light", .6f); return; } sim.H.rerolls--; cards = sim.picking == 2 ? sim.RelicCards() : sim.Options(blessed); focus = -1; modeT = 0; sound.Play("whoosh_light", .6f); }

        public void Step(float dt)
        {
            if (Entrance(dt)) return; modeT += dt; msgT -= dt; hurt = Mathf.Max(0, hurt - dt * 1.6f); if (Co) { CoStep(dt); return; } if (mode != Mode.Play) return; var H = sim.H; sim.Step(dt); if (sim.loot.Count > 0) Take(); foreach (var f in finds) f.t -= dt; tips.Step(sim, dt); if (H.flash > .9f) { if (hurt < .5f) Phone.Tick(24, 90); hurt = .8f; } var r = world.rigs[(int)H.cls]; if (H.castN != castSeen) { castSeen = H.castN; if (H.dash <= 0) r.Cast(H.cast, H.castSpeed); }
            if (sim.boss != null && sim.won <= 0) sound.Music(Fight); if (sim.over) { mode = Mode.End; modeT = 0; Bank(); sound.Music("ambient"); }
            else if (sim.Waiting) { cards = sim.Next(out blessed); mode = Mode.Pick; modeT = 0; focus = -1; sound.Play("chime", .7f); }
        }
        readonly HashSet<Enemy> met2 = new HashSet<Enemy>(); float nextWord = 40; bool sore;
        /// <summary>A word now and then: for every mini-boss, for some champions, when it hurts, and sometimes just so. Never twice within a short time.</summary>
        void Chatter(Hero H)
        {
            int c = (int)H.cls; var s = sim; if (s.t < 1) { met2.Clear(); nextWord = 40; sore = false; } foreach (var e in new[] { s.mini, s.mini2 }) if (e != null && !e.Dead && met2.Add(e)) { talk.Aside(c, 0, .9f); return; }
            bool low = H.hp < H.max * .25f; if (low && !sore && talk.Quiet > 12) { sore = true; talk.Aside(c, 2, .1f); return; } if (H.hp > H.max * .6f) sore = false;
            if (s.boss != null || s.won > 0 || s.t < nextWord || talk.Quiet < 25) return; foreach (var e in s.en) if (e.champ > 0 && !e.Dead && !met2.Contains(e)) { float dx = e.x - H.x, dz = e.z - H.z; if (dx * dx + dz * dz > 130) continue; met2.Add(e); nextWord = s.t + 45 + UnityEngine.Random.value * 30; talk.Aside(c, 0); return; }
            int near = 0; foreach (var e in s.en) if (!e.Dead && (e.x - H.x) * (e.x - H.x) + (e.z - H.z) * (e.z - H.z) < 60) near++; if (near < 8) return; nextWord = s.t + 60 + UnityEngine.Random.value * 50; talk.Aside(c, 1);
        }
        public void Draw(float dt)
        {
            if (Story.On && Film.On) { clock += dt; Shader.SetGlobalFloat("_SgTime", clock); Film.Now.Draw(dt); return; }
            bool live = Co ? !sim.frozen : mode != Mode.Pause && mode != Mode.Pick && !settings; if (!Pref.Shake) fx.shake = 0; float d = live ? (sim.stop > 0 ? dt * .2f : dt) : 0; clock += dt; Shader.SetGlobalFloat("_SgTime", clock); var H = sim.H; Vector3 at;
            // the hero speaks when the boss has made his entrance, and when he falls
            if (mode == Mode.Play && sim.yard == null) { var mine = sim.mine.H; bool down = mine.dead > 0; if (down && !fell) talk.Hero((int)mine.cls, "fall", .15f); fell = down; if (sim.boss == null) foretold = null; else if (sim.boss != foretold && !Entering && !sim.boss.Dead && !down) { foretold = sim.boss; talk.Hero((int)mine.cls, "boss", .7f); } if (!down && !Entering) Chatter(mine); }
            if (mode == Mode.Menu) at = Lineup(d); else
            {
                var eye = Eye; at = new Vector3(eye.x, 0, eye.z); if ((Co || Team) && seatRig.Length == sim.seats.Count) foreach (var s in sim.seats) DrawHero(s, seatRig[s.id], seatWeapon[s.id], seatLook[s.id], live, d, dt); else DrawHero(sim.mine, world.rigs[(int)H.cls], armed[(int)H.cls], Mastery.Look((int)H.cls), live, d, dt);
                if (Entering) IntroThings(); world.Draw(sim, fx, clock);
            }
            world.Marks(sim, fx, clock); world.DrawStill(); int mp = sim.load.map; for (float n = dt * (mp == 1 ? 40 : mp == 2 ? 14 : mp == 3 ? 12 : 5); live && !Entering && n > 0; n--) { if (UnityEngine.Random.value > n) break; float R(float a, float b) => UnityEngine.Random.Range(a, b); if (mp == 1) fx.Part(at.x + R(-22, 22), R(6, 12), at.z + R(-12, 20), R(-1.8f, -.3f), -R(1.6f, 3), R(-.6f, .4f), 5, R(.1f, .24f), 0xdce8ff, .9f, 0, 0, .9f, true); else if (mp == 2) fx.Part(at.x + R(-20, 20), R(.1f, 2), at.z + R(-12, 18), R(-.8f, .8f), R(1.4f, 3.4f), R(-.5f, .5f), R(1.5f, 3.5f), R(.12f, .28f), R(0, 1) < .6f ? 0xff6a1a : 0xffb04a, 1.8f, -.6f, -.5f, 1, false); else if (mp == 3) { if (R(0, 1) < .3f) fx.Part(at.x + R(-20, 20), R(5, 10), at.z + R(-10, 16), R(-.9f, .9f), -R(.7f, 1.3f), R(-.6f, .6f), 7, R(.2f, .32f), 0xf2e6c6, .95f, 0, 0, 1, true); else fx.Part(at.x + R(-20, 20), R(.4f, 5), at.z + R(-12, 18), R(-.3f, .3f), R(.1f, .5f), R(-.3f, .3f), R(2, 4), R(.08f, .18f), R(0, 1) < .7f ? 0xffc070 : 0x7ad0ff, 1.7f, -.2f, 0, 1, false); } else fx.Part(at.x + R(-18, 18), R(5, 9), at.z + R(-10, 16), R(-1.6f, -.4f), -R(.8f, 1.4f), R(-.5f, .5f), 6, .3f, R(0, 1) < .5f ? 0xd8722a : 0xc89a3a, 1, 0, 0, .9f, true); }
            Cam(dt, false); if (Entering && mode == Mode.Play) IntroCam(); else if (mode != Mode.Menu && cam.fieldOfView != 38) cam.fieldOfView = 38; fx.Tick(d, cam); fx.Draw(at); Shader.SetGlobalVector("_HeroPos", at); post.hurt = hurt + (H.dead > 0 ? .5f : mode != Mode.Menu && H.hp < H.max * .3f ? .22f + .12f * Mathf.Sin(clock * 5) : 0);
        }
        /// <summary>Menu: all eight stand together, the chosen one steps forward.</summary>
        public static readonly int[] Order = { 6, 4, 0, 1, 7, 5, 2, 8, 9, 10, 11, 3 }; readonly float[] step = new float[ClassDef.All.Length]; /// <summary>Two rows of six; the second stands in the gaps of the first.</summary>
        static float LineAt(int i) { int k = Array.IndexOf(Order, i); return k < 6 ? (k - 2.5f) * 2.7f - .55f : (k - 8.5f) * 3.15f + 1.05f; } static float RowAt(int i) => (Array.IndexOf(Order, i) < 6 ? 0 : 3.3f) + Mathf.Abs(LineAt(i)) * .1f; static float Front(int i) => Mathf.Abs(LineAt(i)) * .1f - 1.7f;
        /// <summary>Pages where one hero stands alone on the left.</summary>
        bool Alone => page == Page.Gear || page == Page.Mastery;
        Vector3 Lineup(float dt)
        {
            Vector3 c = Vector3.zero; for (int i = 0; i < step.Length; i++) { if (Alone && i != sel) { step[i] = 0; continue; } float x = LineAt(i), z = RowAt(i); step[i] = Mathf.Lerp(step[i], i == sel ? 1 : 0, 1 - Mathf.Exp(-dt * 7)); z = Mathf.Lerp(z, Front(i), step[i]); var r = world.rigs[i]; r.Tick(dt, 1); bool open = i == sel || Unlocked((Cls)i); r.Draw(WorldView.HeroAt(x, 0, z, Alone ? Mathf.PI - .25f + Mathf.Sin(clock * .5f) * .6f : Mathf.PI - x * .045f), open ? Vector4.zero : new Vector4(.01f, .008f, .02f, .93f)); fx.Mark(6, x, z, .85f, Color.black, .5f); if (step[i] > .02f) { fx.Mark(4, x, z, 1.7f, Art.Hex(ClassDef.All[i].color), step[i] * .9f, .001f); fx.Mark(3, x, z, 3.2f, Art.Hex(ClassDef.All[i].color), step[i] * .5f); } if (i == sel) c = new Vector3(x, 0, z); }
            return c;
        }
        /// <summary>For films: the camera comes closer, and several heroes fight on one device.</summary>
        public static float Near = 1; public bool Team;
        public void Cam(float dt, bool snap)
        {
            Vector3 p, l; if (mode == Mode.Menu) { float x = LineAt(sel); p = new Vector3(x * .12f + .6f + Mathf.Sin(clock * .25f) * .3f, 5.3f, -16); l = new Vector3(x * .1f + .6f, .6f, 0); if (Phone.On && page == Page.None) { float far = Mathf.Clamp01((2.2f - cam.aspect) * 2.4f); p.x += 1.6f; l.x += 1.6f; p.y = 5.4f + far * .5f; l.y = -.15f; p.z -= far * 3.4f; } if (Alone) { float zz = Front(sel); float sx = Phone.On ? 2.95f * cam.aspect : 2.75f; p = new Vector3(x + sx, Phone.On ? 2.6f : 2.1f, zz - (Phone.On ? 10.6f : 8.6f)); l = new Vector3(x + sx, Phone.On ? 1.75f : 1.35f, zz); } }
            else { var H = Eye; float b = sim.boss != null && sim.won <= 0 ? .34f : 0, z = sim.boss != null ? 1.12f : 1, ax = H.x + H.vx * .1f, az = H.z + H.vz * .1f; if (b > 0) { ax += Mathf.Clamp((sim.boss.x - H.x) * b, -6, 6); az += Mathf.Clamp((sim.boss.z - H.z) * b, -4.5f, 4.5f); } if (Phone.On) z *= .87f; z *= Near; p = new Vector3(ax, 24.5f * z, az - 16.5f * z); l = new Vector3(ax, .8f, az + .6f); }
            float q = snap ? 1 : 1 - Mathf.Exp(-dt * (mode == Mode.Menu ? 3 : 7)); cp = Vector3.Lerp(cp, p, q); ct = Vector3.Lerp(ct, l, q); float s = fx.shake * fx.shake * .5f; cam.transform.position = cp + new Vector3(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s)); cam.transform.LookAt(ct);
        }
        void OnGUI() { hud?.OnGUI(); if (hud != null && hud.dot && Event.current.type == EventType.Repaint) { GUI.color = new Color(.5f, .5f, .5f, 1); GUI.DrawTexture(hud.Dot, Texture2D.whiteTexture); GUI.color = Color.white; } }
        /// <summary>Looks at the grey dot: 128 is right, about 188 means that this device shows menu colours too pale.</summary>
        System.Collections.IEnumerator LookAtDot()
        {
            for (int k = 0; k < 2; k++) { for (int i = 0; i < (k == 0 ? 2 : 40); i++) yield return null; hud.dot = true; yield return null; yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); hud.dot = false; var c = t.GetPixel(3, 3); Destroy(t); bool grey = Mathf.Abs(c.r - c.g) < .05f && Mathf.Abs(c.g - c.b) < .05f; if (grey && c.r > .4f && c.r < .85f) { Hud.Pale = c.r > .62f; PlayerPrefs.SetInt("pale", Hud.Pale ? 1 : 0); } Debug.Log($"[Menu] grey dot {c.r:0.00}, pale {Hud.Pale}"); }
        }
    }

    [RequireComponent(typeof(Camera))]
    public class Post : MonoBehaviour
    {
        Material m; public float hurt; public bool bloom = true; void Awake() => m = Art.Mat("Post");
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            const int N = 5; var t = new RenderTexture[N]; int w = src.width / (Phone.On ? 4 : 2), h = src.height / (Phone.On ? 4 : 2); m.SetFloat("_Hurt", hurt); m.SetFloat("_Amount", bloom ? .42f : 0);
            for (int i = 0; i < N; i++) { t[i] = RenderTexture.GetTemporary(Mathf.Max(1, w), Mathf.Max(1, h), 0, RenderTextureFormat.DefaultHDR); t[i].filterMode = FilterMode.Bilinear; if (i == 0) Graphics.Blit(src, t[0], m, 0); else Graphics.Blit(t[i - 1], t[i], m, 1); w /= 2; h /= 2; }
            for (int i = N - 1; i > 0; i--) Graphics.Blit(t[i], t[i - 1], m, 2); m.SetTexture("_BloomTex", t[0]); Graphics.Blit(src, dst, m, 3); foreach (var r in t) RenderTexture.ReleaseTemporary(r);
        }
    }

    public class Sound : MonoBehaviour
    {
        public static float Duck = 1; readonly Dictionary<string, List<AudioClip>> clips = new Dictionary<string, List<AudioClip>>(); readonly Dictionary<string, float> last = new Dictionary<string, float>(); AudioSource[] pool; float[] full; int pi; /// <summary>While somebody speaks, blows and spells step back, so that every word is heard.</summary>
        static float Low => Mathf.Lerp(.42f, 1, (Duck - Down) / (1 - Down)); public const float Down = .3f; AudioSource a, b; string cur;
        void Awake()
        {
            foreach (var c in Resources.LoadAll<AudioClip>("Audio")) { int k = c.name.LastIndexOf('_'); string n = c.name.Substring(0, k); if (!clips.TryGetValue(n, out var l)) clips[n] = l = new List<AudioClip>(); l.Add(c); } clips["gem"] = new List<AudioClip> { Tone(880, 1500, .08f), Tone(988, 1650, .08f), Tone(1174, 1900, .08f) };
            pool = new AudioSource[20]; full = new float[20]; for (int i = 0; i < pool.Length; i++) { pool[i] = gameObject.AddComponent<AudioSource>(); pool[i].playOnAwake = false; } a = gameObject.AddComponent<AudioSource>(); b = gameObject.AddComponent<AudioSource>(); a.loop = b.loop = true; a.volume = b.volume = 0;
        }
        static AudioClip Tone(float f0, float f1, float d) { int n = (int)(44100 * d); var s = new float[n]; float p = 0; for (int i = 0; i < n; i++) { float u = i / (float)n; p += Mathf.Lerp(f0, f1, u) / 44100 * 6.283f; s[i] = Mathf.Sin(p) * (1 - u) * .5f * Mathf.Min(1, i / 60f); } var c = AudioClip.Create("gem", n, 1, 44100, false); c.SetData(s, 0); return c; }
        public void Play(string n, float vol = 1) { if (Pref.Sfx == 0) return; if (!clips.TryGetValue(n, out var l)) { Debug.LogWarning("[Sound] none: " + n); clips[n] = new List<AudioClip>(); return; } if (l.Count == 0) return; float t = Time.unscaledTime; if (last.TryGetValue(n, out var q) && t - q < (n == "hit_bone" ? .09f : .06f)) return; last[n] = t; var s = pool[pi = (pi + 1) % pool.Length]; s.clip = l[UnityEngine.Random.Range(0, l.Count)]; s.pitch = UnityEngine.Random.Range(.93f, 1.07f); full[pi] = vol * Pref.Sfx / 10f; s.volume = full[pi] * (n.StartsWith("ui") || n == "click" ? 1 : Low); s.Play(); }
        public void Music(string n) { if (cur == n) return; cur = n; (a, b) = (b, a); if (clips.TryGetValue("music_" + n, out var l)) { a.clip = l[0]; a.Play(); } }
        void Update() { if (Duck < 1) for (int i = 0; i < pool.Length; i++) if (pool[i].isPlaying) pool[i].volume = full[i] * Low; float v = Pref.Music / 10f * .5f * Duck, d = Time.unscaledDeltaTime * .6f; a.volume = Mathf.MoveTowards(a.volume, v, Duck < 1 ? d * 4 : d); b.volume = Mathf.MoveTowards(b.volume, 0, d); if (b.volume <= 0 && b.isPlaying) b.Stop(); }
    }
}
