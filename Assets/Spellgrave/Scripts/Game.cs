using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    public enum Mode { Menu, Play, Pick, Pause, End }

    public class Game : MonoBehaviour
    {
        public static Game I; public Mode mode = Mode.Menu; public Sim sim; public FxView fx; public WorldView world; public Camera cam; public Post post; public Hud hud; public Sound sound; public int sel; public List<Card> cards; public bool blessed; public float clock, modeT; public bool held; Light sun;
        Vector3 cp, ct; float hurt; int castSeen; string msgA = "", msgB = ""; public float msgT; public string MsgA => msgA; public string MsgB => msgB; public bool unlockedNow; public bool settings;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot() { if (I) return; var g = new GameObject("Spellgrave"); DontDestroyOnLoad(g); g.AddComponent<Game>(); }
        public static bool Unlocked(Cls c) => c != Cls.Necromancer || Pref.Necro;

        void Awake()
        {
            I = this; Application.targetFrameRate = -1; Shader.SetGlobalVector("_FogC", Art.Hex(0x3a2348)); Shader.SetGlobalVector("_FogR", new Vector4(34, 78, 1));
            var c = new GameObject("Camera"); cam = c.AddComponent<Camera>(); c.AddComponent<AudioListener>(); cam.fieldOfView = 38; cam.nearClipPlane = 1; cam.farClipPlane = 170; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Art.Ui(0x2b1b3d); cam.allowHDR = true; cam.renderingPath = RenderingPath.Forward; post = c.AddComponent<Post>();
            var l = new GameObject("Sun"); sun = l.AddComponent<Light>(); sun.type = LightType.Directional; sun.color = Art.Ui(0xffa862); sun.intensity = .97f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .88f; sun.shadowBias = .04f; sun.shadowNormalBias = .3f; l.transform.rotation = Quaternion.LookRotation(new Vector3(19, -24, 9));
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = Art.Ui(0x6f72b2); RenderSettings.ambientEquatorColor = Art.Ui(0x565280); RenderSettings.ambientGroundColor = Art.Ui(0x392939); RenderSettings.fog = false; RenderSettings.skybox = null;
            sound = gameObject.AddComponent<Sound>(); fx = new FxView(); fx.onSay = Say; fx.onSnd = sound.Play; world = new WorldView(); hud = new Hud(this); sel = Mathf.Clamp(Pref.Class, 0, 6); if (!Unlocked((Cls)sel)) sel = 0; Pref.Apply(this); ToMenu(); Updater.Begin(this);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0) gameObject.AddComponent<AutoTest>();
        }
        public void Say(string a, string b) { msgA = a; msgB = b; msgT = 2.8f; }
        public void ToMenu() { mode = Mode.Menu; modeT = 0; fx.Clear(); sim = new Sim(Cls.Knight, Environment.TickCount) { fx = fx }; sim.allies.Clear(); sim.props.RemoveAll(p => p.z < 4 && p.z > -22 && Mathf.Abs(p.x) < 12); sim.lamps.RemoveAll(p => p.z < 4 && p.z > -22 && Mathf.Abs(p.x) < 12); world.Build(sim); foreach (var r in world.rigs) r.Play("idle", 0); msgT = 0; sound.Music("ambient"); Cam(0, true); }
        public void Play(Cls c, int seed = 0) { fx.Clear(); sim = new Sim(c, seed == 0 ? Environment.TickCount : seed) { fx = fx }; world.Build(sim); var r = world.rigs[(int)c]; r.Play("run", 0); r.Play("idle", 0); castSeen = 0; mode = Mode.Play; modeT = 0; hurt = 0; unlockedNow = false; settings = false; Pref.Class = (int)c; Cam(0, true); Say("Survive", "Shrines give double upgrades"); sound.Music("dungeon"); }

        void Update()
        {
            if (held) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .05f); Keys(); int n = Mathf.Max(1, Mathf.CeilToInt(dt / (1 / 60f) - .01f)); for (int i = 0; i < n; i++) Step(dt / n); Draw(dt);
        }
        static bool Key(params KeyCode[] k) { foreach (var q in k) if (Input.GetKeyDown(q)) return true; return false; } float padX; int focus = -1; public int Focus => focus;
        void Keys()
        {
            float lx = Input.GetAxisRaw("Pad LX") + Input.GetAxisRaw("Pad DX"); int nav = Mathf.Abs(lx) > .5f && Mathf.Abs(padX) <= .5f ? (int)Mathf.Sign(lx) : 0; padX = lx; bool ok = Key(KeyCode.JoystickButton0);
            if (mode == Mode.Menu && !settings) { if (Key(KeyCode.RightArrow, KeyCode.D) || nav > 0) Select(sel + 1); if (Key(KeyCode.LeftArrow, KeyCode.A) || nav < 0) Select(sel - 1); if ((Key(KeyCode.Return, KeyCode.Space) || ok) && Unlocked((Cls)sel)) { Play((Cls)sel); return; } }
            else if (mode == Mode.Pick) { if (modeT > .25f) { for (int i = 0; i < cards.Count; i++) if (Key(KeyCode.Alpha1 + i, KeyCode.Keypad1 + i)) { Pick(i); return; } if (nav != 0 || Key(KeyCode.RightArrow, KeyCode.LeftArrow, KeyCode.D, KeyCode.A)) { int d = nav != 0 ? nav : Key(KeyCode.RightArrow, KeyCode.D) ? 1 : -1; focus = focus < 0 ? (d > 0 ? 0 : cards.Count - 1) : (focus + d + cards.Count) % cards.Count; } if (focus >= 0 && (ok || Key(KeyCode.Return, KeyCode.Space))) { Pick(focus); return; } } }
            else if (mode == Mode.End) { if (modeT > .8f && (ok || Key(KeyCode.Return))) { Play(sim.H.cls); return; } }
            if (Key(KeyCode.Escape, KeyCode.P, KeyCode.JoystickButton7)) { if (settings) settings = false; else if (mode == Mode.Play) mode = Mode.Pause; else if (mode == Mode.Pause) mode = Mode.Play; else if (mode == Mode.End) ToMenu(); }
            if (Key(KeyCode.F11)) Pref.Full = !Pref.Full;
            if (mode == Mode.Play && !settings)
            {
                float x = Input.GetAxisRaw("Pad LX"), z = -Input.GetAxisRaw("Pad LY"); if (x * x + z * z < .06f) x = z = 0; if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1; if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1; if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) z += 1; if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) z -= 1; sim.ix = x; sim.iz = z; if (Key(KeyCode.Space) || ok || Key(KeyCode.JoystickButton5)) sim.Dash();
            }
        }
        void OnApplicationFocus(bool f) { if (!f && mode == Mode.Play && !held) mode = Mode.Pause; }
        public void Select(int i) { sel = (i % 7 + 7) % 7; sound.Play("ui_hover", .5f); var d = ClassDef.All[sel]; world.rigs[sel].Cast(d.start == Sk.Sword ? "1H_Melee_Attack_Slice_Horizontal" : d.start == Sk.Daggers ? "Dualwield_Melee_Attack_Slice" : d.start == Sk.Axes ? "Dualwield_Melee_Attack_Chop" : d.start == Sk.Bolts ? "2H_Ranged_Shoot" : "Spellcast_Raise", 1.3f); }
        public void Pick(int i) { if (mode != Mode.Pick) return; sim.Chosen(i >= 0 && i < cards.Count ? cards[i] : null); mode = Mode.Play; sound.Play("click", .7f); }

        public void Step(float dt)
        {
            modeT += dt; msgT -= dt; hurt = Mathf.Max(0, hurt - dt * 1.6f); if (mode != Mode.Play) return; var H = sim.H; sim.Step(dt); if (H.flash > .9f) hurt = .8f; var r = world.rigs[(int)H.cls]; if (H.castN != castSeen) { castSeen = H.castN; if (H.dash <= 0) r.Cast(H.cast, H.castSpeed); }
            if (sim.boss != null && sim.won <= 0) sound.Music("boss"); if (sim.over) { mode = Mode.End; modeT = 0; bool win = sim.won > 0; if (win) { if (!Pref.Necro) { Pref.Necro = true; unlockedNow = true; } Pref.Wins++; } Pref.Best(H.cls, sim.kills, win); sound.Music("ambient"); }
            else if (sim.Waiting) { cards = sim.Next(out blessed); mode = Mode.Pick; modeT = 0; focus = -1; sound.Play("chime", .7f); }
        }
        public void Draw(float dt)
        {
            bool live = mode != Mode.Pause && mode != Mode.Pick && !settings; float d = live ? (sim.stop > 0 ? dt * .2f : dt) : 0; clock += dt; Shader.SetGlobalFloat("_SgTime", clock); var H = sim.H; Vector3 at;
            if (mode == Mode.Menu) at = Lineup(d); else
            {
                at = new Vector3(H.x, 0, H.z); var r = world.rigs[(int)H.cls]; float v = Mathf.Sqrt(H.vx * H.vx + H.vz * H.vz), rate = 1, y = 0; if (H.dead > 0) r.Play("die"); else if (sim.won > 0) r.Play("cheer"); else if (H.dash > 0) { r.Play(H.leap ? "leap" : "dash", .05f); rate = r.Dur / (H.leap ? .42f : .3f); if (H.leap) y = Mathf.Sin(Mathf.Clamp01(1 - H.dash / .34f) * Mathf.PI) * 1.9f; } else r.Play(v > .8f ? "run" : "idle"); if (r.clip == "run") rate = Mathf.Clamp(v / (r.Foot * 1.12f), .7f, 1.7f);
                r.Tick(d, rate); var m = WorldView.HeroAt(H.x, y, H.z, H.rot); var hand = r.Hand(m); H.hx = hand.x; H.hy = hand.y; H.hz = hand.z; r.Draw(m, Vector4.zero, H.flash * .25f); fx.Mark(0, H.x, H.z, 1.05f, Art.Hex(H.D.color), .75f); if (H.cls == Cls.Knight && H.block <= 0 && H.dead <= 0) fx.Mark(0, H.x, H.z, 1.45f, Art.Hex(0xbfd8ff, 1.4f), .5f);
                foreach (var b in H.beams) if (live) { fx.Beam(new Vector3(b.e.x, 1.2f * b.e.sc, b.e.z), hand, 0xff3a5a, clock); }
                world.Draw(sim, fx, clock);
            }
            world.Marks(sim, fx, clock, mode != Mode.Menu); world.DrawStill(); if (live && UnityEngine.Random.value < dt * 5) { float R(float a, float b) => UnityEngine.Random.Range(a, b); fx.Part(at.x + R(-18, 18), R(5, 9), at.z + R(-10, 16), R(-1.6f, -.4f), -R(.8f, 1.4f), R(-.5f, .5f), 6, .3f, R(0, 1) < .5f ? 0xd8722a : 0xc89a3a, 1, 0, 0, .9f, true); }
            Cam(dt, false); fx.Tick(d, cam); fx.Draw(at); Shader.SetGlobalVector("_HeroPos", at); post.hurt = hurt + (H.dead > 0 ? .5f : mode != Mode.Menu && H.hp < H.max * .3f ? .22f + .12f * Mathf.Sin(clock * 5) : 0);
        }
        static readonly float[] LineX = { 0, 2.6f, -2.6f, 5.1f, -5.1f, 7.4f, -7.4f };
        /// <summary>Menu: all seven stand together, the chosen one steps forward.</summary>
        readonly float[] step = new float[7];
        Vector3 Lineup(float dt)
        {
            int[] order = { 6, 4, 2, 0, 1, 3, 5 }; Vector3 c = Vector3.zero; for (int i = 0; i < 7; i++) { float x = (System.Array.IndexOf(order, i) - 3) * 2.25f, z = Mathf.Abs(x) * .16f; step[i] = Mathf.Lerp(step[i], i == sel ? 1 : 0, 1 - Mathf.Exp(-dt * 7)); z -= step[i] * 2.1f; var r = world.rigs[i]; r.Tick(dt, 1); bool open = Unlocked((Cls)i); r.Draw(WorldView.HeroAt(x, 0, z, Mathf.PI - x * .045f), open ? Vector4.zero : new Vector4(.01f, .008f, .02f, .93f)); fx.Mark(6, x, z, .85f, Color.black, .5f); if (step[i] > .02f) { fx.Mark(4, x, z, 1.7f, Art.Hex(ClassDef.All[i].color), step[i] * .9f, .001f); fx.Mark(3, x, z, 3.2f, Art.Hex(ClassDef.All[i].color), step[i] * .5f); } if (i == sel) c = new Vector3(x, 0, z); }
            return c;
        }
        public void Cam(float dt, bool snap)
        {
            Vector3 p, l; if (mode == Mode.Menu) { int k = System.Array.IndexOf(new[] { 6, 4, 2, 0, 1, 3, 5 }, sel); float x = (k - 3) * 2.25f; p = new Vector3(x * .4f + Mathf.Sin(clock * .25f) * .3f, 3.7f, -15.2f); l = new Vector3(x * .34f, 1.15f, 0); }
            else { var H = sim.H; float b = sim.boss != null && sim.won <= 0 ? .34f : 0, z = sim.boss != null ? 1.12f : 1, ax = H.x + H.vx * .1f, az = H.z + H.vz * .1f; if (b > 0) { ax += Mathf.Clamp((sim.boss.x - H.x) * b, -6, 6); az += Mathf.Clamp((sim.boss.z - H.z) * b, -4.5f, 4.5f); } p = new Vector3(ax, 24.5f * z, az - 16.5f * z); l = new Vector3(ax, .8f, az + .6f); }
            float q = snap ? 1 : 1 - Mathf.Exp(-dt * (mode == Mode.Menu ? 3 : 7)); cp = Vector3.Lerp(cp, p, q); ct = Vector3.Lerp(ct, l, q); float s = fx.shake * fx.shake * .5f; cam.transform.position = cp + new Vector3(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s)); cam.transform.LookAt(ct);
        }
        void OnGUI() { hud?.OnGUI(); }
    }

    public static class Pref
    {
        static int G(string k, int d) => PlayerPrefs.GetInt(k, d); static void S(string k, int v) { PlayerPrefs.SetInt(k, v); PlayerPrefs.Save(); }
        public static int Class { get => G("cls", 0); set => S("cls", value); } public static bool Necro { get => G("necro", 0) == 1; set => S("necro", value ? 1 : 0); } public static int Wins { get => G("wins", 0); set => S("wins", value); }
        public static int Music { get => G("music", 6); set { S("music", Mathf.Clamp(value, 0, 10)); } } public static int Sfx { get => G("sfx", 8); set { S("sfx", Mathf.Clamp(value, 0, 10)); } } public static bool Full { get => G("full", 1) == 1; set { S("full", value ? 1 : 0); Apply(Game.I); } } public static int Quality { get => G("quality", 2); set { S("quality", Mathf.Clamp(value, 0, 2)); Apply(Game.I); } } public static bool Nums { get => G("nums", 1) == 1; set { S("nums", value ? 1 : 0); Apply(Game.I); } }
        public static int Kills(Cls c) => G("k" + (int)c, 0); public static int WinsOf(Cls c) => G("w" + (int)c, 0); public static void Best(Cls c, int kills, bool win) { if (kills > Kills(c)) S("k" + (int)c, kills); if (win) S("w" + (int)c, WinsOf(c) + 1); }
        public static void Apply(Game g)
        {
            QualitySettings.vSyncCount = 1; QualitySettings.antiAliasing = Quality == 2 ? 4 : Quality == 1 ? 2 : 0; QualitySettings.shadows = Quality == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.shadowResolution = Quality == 2 ? ShadowResolution.VeryHigh : Quality == 1 ? ShadowResolution.High : ShadowResolution.Medium; QualitySettings.shadowDistance = 62; QualitySettings.shadowCascades = Quality == 0 ? 1 : 2; QualitySettings.shadowProjection = ShadowProjection.StableFit; if (g != null) { g.fx.showNums = Nums; g.post.bloom = Quality > 0; }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0) return; if (Full && Screen.fullScreenMode != FullScreenMode.FullScreenWindow) { var r = Screen.currentResolution; Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow); } else if (!Full && Screen.fullScreen) Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
        }
    }

    [RequireComponent(typeof(Camera))]
    public class Post : MonoBehaviour
    {
        Material m; public float hurt; public bool bloom = true; void Awake() => m = Art.Mat("Post");
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            const int N = 5; var t = new RenderTexture[N]; int w = src.width / 2, h = src.height / 2; m.SetFloat("_Hurt", hurt); m.SetFloat("_Amount", bloom ? .42f : 0);
            for (int i = 0; i < N; i++) { t[i] = RenderTexture.GetTemporary(Mathf.Max(1, w), Mathf.Max(1, h), 0, RenderTextureFormat.DefaultHDR); t[i].filterMode = FilterMode.Bilinear; if (i == 0) Graphics.Blit(src, t[0], m, 0); else Graphics.Blit(t[i - 1], t[i], m, 1); w /= 2; h /= 2; }
            for (int i = N - 1; i > 0; i--) Graphics.Blit(t[i], t[i - 1], m, 2); m.SetTexture("_BloomTex", t[0]); Graphics.Blit(src, dst, m, 3); foreach (var r in t) RenderTexture.ReleaseTemporary(r);
        }
    }

    public class Sound : MonoBehaviour
    {
        readonly Dictionary<string, List<AudioClip>> clips = new Dictionary<string, List<AudioClip>>(); readonly Dictionary<string, float> last = new Dictionary<string, float>(); AudioSource[] pool; int pi; AudioSource a, b; string cur;
        void Awake()
        {
            foreach (var c in Resources.LoadAll<AudioClip>("Audio")) { int k = c.name.LastIndexOf('_'); string n = c.name.Substring(0, k); if (!clips.TryGetValue(n, out var l)) clips[n] = l = new List<AudioClip>(); l.Add(c); } clips["gem"] = new List<AudioClip> { Tone(880, 1500, .08f), Tone(988, 1650, .08f), Tone(1174, 1900, .08f) };
            pool = new AudioSource[20]; for (int i = 0; i < pool.Length; i++) { pool[i] = gameObject.AddComponent<AudioSource>(); pool[i].playOnAwake = false; } a = gameObject.AddComponent<AudioSource>(); b = gameObject.AddComponent<AudioSource>(); a.loop = b.loop = true; a.volume = b.volume = 0;
        }
        static AudioClip Tone(float f0, float f1, float d) { int n = (int)(44100 * d); var s = new float[n]; float p = 0; for (int i = 0; i < n; i++) { float u = i / (float)n; p += Mathf.Lerp(f0, f1, u) / 44100 * 6.283f; s[i] = Mathf.Sin(p) * (1 - u) * .5f * Mathf.Min(1, i / 60f); } var c = AudioClip.Create("gem", n, 1, 44100, false); c.SetData(s, 0); return c; }
        public void Play(string n, float vol = 1) { if (Pref.Sfx == 0) return; if (!clips.TryGetValue(n, out var l)) { Debug.LogWarning("[Sound] none: " + n); clips[n] = new List<AudioClip>(); return; } if (l.Count == 0) return; float t = Time.unscaledTime; if (last.TryGetValue(n, out var q) && t - q < .06f) return; last[n] = t; var s = pool[pi = (pi + 1) % pool.Length]; s.clip = l[UnityEngine.Random.Range(0, l.Count)]; s.pitch = UnityEngine.Random.Range(.93f, 1.07f); s.volume = vol * Pref.Sfx / 10f; s.Play(); }
        public void Music(string n) { if (cur == n) return; cur = n; (a, b) = (b, a); if (clips.TryGetValue("music_" + n, out var l)) { a.clip = l[0]; a.Play(); } }
        void Update() { float v = Pref.Music / 10f * .5f, d = Time.unscaledDeltaTime * .6f; a.volume = Mathf.MoveTowards(a.volume, v, d); b.volume = Mathf.MoveTowards(b.volume, 0, d); if (b.volume <= 0 && b.isPlaying) b.Stop(); }
    }
}
