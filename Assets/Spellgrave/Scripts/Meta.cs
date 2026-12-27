using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Settings and everything kept between runs.</summary>
    public static class Pref
    {
        static int G(string k, int d) => PlayerPrefs.GetInt(k, d); static void S(string k, int v) => PlayerPrefs.SetInt(k, v); public static void Save() => PlayerPrefs.Save();
        /// <summary>0 as the device, 1 English, 2 Greek. It belongs to this device and is not in the cloud save.</summary>
        public static int Language { get => G("lang", 0); set { S("lang", (value + 3) % 3); Lang.Greek = Language == 2 || Language == 0 && Application.systemLanguage == SystemLanguage.Greek; } } public static string LangName => Language == 0 ? "As the device" : Language == 1 ? "English" : "Ελληνικά";
        public static int Class { get => G("cls", 0); set => S("cls", value); } /// <summary>Self-test: every hero is open.</summary>
        public static bool Free; /// <summary>The Mage is everyone's first hero. The others are bought with souls.</summary>
        public static bool Own(int c) => c == 0 || Free || All || G("own" + c, 0) == 1; public static bool BuyHero(int c) { if (Own(c) || Souls < ClassDef.Price) return false; Souls -= ClassDef.Price; S("own" + c, 1); Save(); return true; }
        // ---- the beta is over: since 1.0 no update touches the progress ----
        /// <summary>In the beta everybody had every hero and every item, and souls and Gravedust never ran out. Only the self-tests turn it on now.</summary>
        public static bool All = Beta; public const int Endless = 999999;
        public const bool Beta = false; /// <summary>Progress made in the beta was given up once, with 1.0. NEVER change this word again: it would empty everyone's save.</summary>
        const string Season = "1"; /// <summary>A save from the beta has just been emptied on this device.</summary>
        public static bool Fresh; public static void NewVersion() { if (PlayerPrefs.GetString("season", "") == Season) return; bool had = G("souls", 0) > 0; for (int c = 0; c < ClassDef.All.Length; c++) had |= Runs(c) > 0; foreach (var k in new List<string>(Keys())) if (k != "tips") PlayerPrefs.DeleteKey(k); PlayerPrefs.DeleteKey("lost"); PlayerPrefs.SetString("cloud_t", "0"); PlayerPrefs.SetString("cloud_sig", ""); PlayerPrefs.SetString("season", Season); Save(); Bag.Forget(); Fresh = had; }
        public static int Music { get => G("music", 6); set { S("music", Mathf.Clamp(value, 0, 10)); } } public static int Sfx { get => G("sfx", 8); set { S("sfx", Mathf.Clamp(value, 0, 10)); } } public static int Voice { get => G("voice", 9); set { S("voice", Mathf.Clamp(value, 0, 10)); } } public static bool Full { get => G("full", 1) == 1; set { S("full", value ? 1 : 0); Apply(Game.I); } } public static int Quality { get => G("quality", 2); set { S("quality", Mathf.Clamp(value, 0, 2)); Apply(Game.I); } } public static bool Nums { get => G("nums", 1) == 1; set { S("nums", value ? 1 : 0); Apply(Game.I); } } /// <summary>The damage meter: 0 off, 1 all lines, 2 only the sum.</summary>
        public static int Meter { get => G("meter", 1); set { S("meter", value); Apply(Game.I); } } /// <summary>Fewer sparks and less smoke, for weaker phones and calmer eyes.</summary>
        public static bool Less { get => G("less", 0) == 1; set => S("less", value ? 1 : 0); } public static bool Shake { get => G("shake", 1) == 1; set => S("shake", value ? 1 : 0); }
        public static int Kills(Cls c) => G("k" + (int)c, 0); public static int BestTime(Cls c) => G("t" + (int)c, 0);

        // ---- souls and upgrades ----
        public static int Souls { get => All ? Endless : G("souls", 0); set { if (!All) S("souls", value); } } public static int Up(int i) => G("up" + i, 0); public static bool Buy(int i) { var u = UpgradeDef.All[i]; int l = Up(i); if (l >= u.max || Souls < u.Price(l)) return false; S("paid", Spent + u.Price(l)); Souls -= u.Price(l); S("up" + i, l + 1); Save(); return true; }
        /// <summary>What the upgrades really cost this player. Levels from before 0.5 count at the old price.</summary>
        public static int Spent { get { int n = G("paid", -1); if (n >= 0) return n; n = 0; for (int i = 0; i < UpgradeDef.All.Length; i++) for (int k = 0; k < Up(i); k++) n += UpgradeDef.Old(i, k); return n; } } public static void Refund() { Souls += Spent; S("paid", 0); for (int i = 0; i < UpgradeDef.All.Length; i++) S("up" + i, 0); Save(); }
        // ---- maps and difficulties: a win opens the next difficulty on that map, and the next map ----
        // Whoever had won in the forge before 0.9 finds the tower open, and whoever had won in the tower before 0.15 the harbour.
        public static int Open(int map) => G("open" + map, map == 0 || map > 2 && Open(map - 1) > 0 ? 0 : -1); public static bool MapOpen(int map) => All || Open(map) >= 0; /// <summary>The hardest night that can be chosen here. Open counts real wins, and the story follows it.</summary>
        public static int Top(int map) => All ? Mathf.Max(Open(map), Seal) : Open(map); public static int Map { get => Mathf.Clamp(G("map", 0), 0, MapDef.All.Length - 1); set => S("map", value); } public static int Diff { get => Mathf.Max(0, G("diff", 0)); set => S("diff", value); }
        // ---- the three seals: a win on Abyss 10 breaks the one of that map ----
        public const int Seal = 14, EndSouls = 10000, PageSouls = 5000; public static bool Broken(int map) => Open(map) > Seal; public static int Seals => (Broken(0) ? 1 : 0) + (Broken(1) ? 1 : 0) + (Broken(2) ? 1 : 0); public static int Ended { get => G("ended", 0); set => S("ended", value); } /// <summary>The Runaway has put the page down.</summary>
        public static bool Page { get => G("page", 0) == 1; set => S("page", value ? 1 : 0); } /// <summary>The Ferrywoman has taken the First Mage and his daughter across.</summary>
        public static bool Cross { get => G("cross", 0) == 1; set => S("cross", value ? 1 : 0); }
        // ---- achievements, charms, hero colours ----
        public static bool Feat(int i) => G("feat" + i, 0) == 1; public static int Feats { get { int n = 0; for (int i = 0; i < FeatDef.All.Length; i++) if (Feat(i)) n++; return n; } }
        public static bool CharmOpen(int i) { if (i == 0 || All) return true; for (int k = 0; k < FeatDef.All.Length; k++) if (FeatDef.All[k].charm == CharmDef.All[i].id) return Feat(k); return false; } public static int Charm { get { int c = Mathf.Clamp(G("charm", 0), 0, CharmDef.All.Length - 1); return CharmOpen(c) ? c : 0; } set => S("charm", value); }
        public static int Wins(int c) => G("w2_" + c, 0); public static int Best(int c) => G("d2_" + c, -1); public static int Skin(int c) => G("skin" + c, 0); public static void SetSkin(int c, int v) => S("skin" + c, v);
        /// <summary>Dusk: one win. Verdant: three wins. Royal: a win on Cruel or above.</summary>
        public static bool SkinOpen(int c, int k) => All || (k >= 4 ? Mastery.SkinOpen(c, k) : k == 0 || (k == 1 && Wins(c) >= 1) || (k == 2 && Wins(c) >= 3) || (k == 3 && Best(c) >= 1)); public static readonly string[] SkinName = { "First colours", "Dusk", "Verdant", "Royal", "Frost", "Rose", "Copper", "Ghost" }, SkinHow = { "", "Win once with this hero", "Win three times with this hero", "Win on Cruel with this hero", "", "", "", "" }; public static readonly int[] SkinCol = { 0xf3e6d0, 0x8a6ad8, 0x6ac86a, 0xffd45a, 0x6ac8f0, 0xf07ab0, 0xd8803a, 0xc8d4e8 };
        /// <summary>The clothes take exactly the colour of the square on the page.</summary>
        public static Vector4 SkinOf(int k) { k = Mathf.Clamp(k, 0, 7); var c = Art.Hex(SkinCol[k]); return new Vector4(c.r, c.g, c.b, k > 0 ? 1 : 0); } public static Vector4 SkinVec(int c) => SkinOf(Skin(c));

        // ---- records and the collection ----
        public static int Runs(int c) => G("runs" + c, 0); public static int AllKills(int c) => G("sum" + c, 0); public static int TopLevel(int c) => G("lv" + c, 0); public static int TopSouls(int c) => G("ts" + c, 0); public static int Slain(int ty) => G("by" + ty, 0); public static bool Met(int ty) => All || Slain(ty) > 0; public static bool RelicSeen(int i) => All || G("rel" + i, 0) == 1;
        // ---- the daily run: one try a day, a longer streak pays more ----
        public static bool DailyDone => G("day", -1) >= Daily.Today; public static bool DailyWon => G("dayWin", 0) == 1; public static int DailyPaid => G("dayPay", 0); public static int Streak => G("day", -1) >= Daily.Today - 1 ? G("dayN", 0) : 0; public static void DailyStart() { S("dayN", Streak + 1); S("day", Daily.Today); S("dayPay", 0); S("dayWin", 0); Save(); }
        /// <summary>1,500 souls for a win, less for a shorter night, and 10% more for every day in a row, up to double.</summary>
        public static int DailyPay(bool win, float time, int streak = -1) => Mathf.RoundToInt((win ? 1500 : 900 * Mathf.Clamp01(time / 900)) * (1 + .1f * Mathf.Min(10, Mathf.Max(0, (streak < 0 ? Streak : streak) - 1))) / 10) * 10;
        /// <summary>Every key that is progress. Sound, graphics and window settings stay on each computer.</summary>
        public static IEnumerable<string> Keys()
        {
            foreach (var k in new[] { "cls", "souls", "map", "diff", "charm", "tips", "day", "dayN", "dayWin", "dayPay", "paid", "story", "ended", "page", "cross" }) yield return k; for (int i = 0; i < UpgradeDef.All.Length; i++) yield return "up" + i; for (int i = 0; i < MapDef.All.Length; i++) yield return "open" + i; for (int i = 0; i < FeatDef.All.Length; i++) yield return "feat" + i; for (int i = 0; i < (int)Ty.Count; i++) yield return "by" + i; for (int i = 0; i < RelicDef.All.Length; i++) yield return "rel" + i;
            for (int c = 0; c < ClassDef.All.Length; c++) { foreach (var k in new[] { "own", "k", "t", "w2_", "d2_", "skin", "dust", "pity", "gnew", "fit", "runs", "sum", "lv", "ts", "gear", "mast", "wlook" }) yield return k + c; for (int s = 0; s < 7; s++) for (int f = 0; f < Bag.Outfits; f++) yield return "worn" + c + "_" + s + (f > 0 ? "_" + f : ""); }
        }
        public static Loadout Load() { var l = new Loadout { map = Map, diff = Mathf.Min(Diff, Mathf.Max(0, Top(Map))), charm = Charm, gear = Bag.Worn(Class) }; l.mastery = Mastery.Level(Class) - 1; l.last = l.map == 0 && l.diff >= Seal && Seals == 3; for (int i = 0; i < l.ups.Length; i++) l.ups[i] = Up(i); return l; }
        /// <summary>Banks a finished run and returns what it opened.</summary>
        public static List<(string icon, string a, string b, int col)> Finish(Sim s)
        {
            var o = new List<(string, string, string, int)>(); var r = s.info; if (r.time == 0) { r.time = s.t; r.kills = s.kills; r.level = s.H.lv; r.hp = s.H.hp; r.souls = (int)s.souls; } Souls += r.souls; int c = (int)r.cls; if (r.kills > Kills(r.cls)) S("k" + c, r.kills); if ((int)r.time > BestTime(r.cls)) S("t" + c, (int)r.time);
            if (!r.daily) Mastery.Finish(r, o); S("runs" + c, Runs(c) + 1); S("sum" + c, AllKills(c) + r.kills); if (r.level > TopLevel(c)) S("lv" + c, r.level); if (r.souls > TopSouls(c)) S("ts" + c, r.souls); for (int i = 0; i < r.by.Length; i++) if (r.by[i] > 0) S("by" + i, Slain(i) + r.by[i]); foreach (int i in r.relics) S("rel" + i, 1);
            if (r.daily) { int pay = DailyPay(r.win, r.time); Souls += pay; S("dayWin", r.win ? 1 : 0); S("dayPay", pay); o.Add(("u_9", r.win ? "Daily run won" : "Daily run done", $"+{pay:N0} souls. Come back tomorrow for the next one", 0xffd45a)); }
            if (r.win && !r.daily)
            {
                bool[] had = { SkinOpen(c, 1), SkinOpen(c, 2), SkinOpen(c, 3) }; S("w2_" + c, Wins(c) + 1); if (r.diff > Best(c)) S("d2_" + c, r.diff); for (int k = 1; k < 4; k++) if (!had[k - 1] && SkinOpen(c, k)) o.Add(("x_paint", "New colours: " + SkinName[k], "For the " + ClassDef.All[c].name + ", in the menu", SkinCol[k]));
                if (r.map < MapDef.All.Length - 1 && (All || Open(r.map) >= 0) && Open(r.map + 1) < 0) { S("open" + (r.map + 1), 0); if (!All) o.Add(("m_" + (r.map + 1), "New map: " + MapDef.All[r.map + 1].name, MapDef.All[r.map + 1].text, 0x8ac8ff)); }
                if (r.diff == Open(r.map) || r.players < 2 && r.diff > Open(r.map)) { S("open" + r.map, r.diff + 1); var d = Abyss.Level(r.diff + 1); if (!All || r.diff >= Seal) o.Add(("s_dread", (r.diff >= 4 ? "Deeper: " : "New difficulty: ") + d.name, $"On {MapDef.All[r.map].name}. {d.souls:0.#} times the souls", d.color)); }
            }
            for (int i = 0; i < FeatDef.All.Length; i++) { var f = FeatDef.All[i]; if (Feat(i) || !f.test(r)) continue; S("feat" + i, 1); Souls += f.souls; CharmDef ch = null; foreach (var q in CharmDef.All) if (f.charm == q.id) ch = q; o.Add((ch != null ? ch.icon : (Resources.Load<Texture2D>("Icons/a_" + i) != null ? "a_" + i : "feat"), "Achievement: " + f.name, $"+{f.souls} souls" + (ch != null ? $" and the charm {ch.name}" : ""), 0xffc46a)); }
            Save(); return o;
        }
        public static void Apply(Game g)
        {
            if (Phone.On) { QualitySettings.vSyncCount = 0; QualitySettings.antiAliasing = Quality == 2 ? 2 : 0; QualitySettings.shadows = Quality == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.shadowResolution = Quality == 2 ? ShadowResolution.High : ShadowResolution.Medium; QualitySettings.shadowDistance = Quality == 0 ? 44 : 54; QualitySettings.shadowCascades = 1; QualitySettings.shadowProjection = ShadowProjection.StableFit; if (g != null) { g.fx.showNums = Nums; g.post.bloom = Quality > 0; } Phone.Size(); return; }
            QualitySettings.vSyncCount = 1; QualitySettings.antiAliasing = Quality == 2 ? 4 : Quality == 1 ? 2 : 0; QualitySettings.shadows = Quality == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.shadowResolution = Quality == 2 ? ShadowResolution.VeryHigh : Quality == 1 ? ShadowResolution.High : ShadowResolution.Medium; QualitySettings.shadowDistance = 62; QualitySettings.shadowCascades = Quality == 0 ? 1 : 2; QualitySettings.shadowProjection = ShadowProjection.StableFit; if (g != null) { g.fx.showNums = Nums; g.post.bloom = Quality > 0; }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0) return; if (Full && Screen.fullScreenMode != FullScreenMode.FullScreenWindow) { var r = Screen.currentResolution; Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow); } else if (!Full && Screen.fullScreen) Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
        }
    }
}
