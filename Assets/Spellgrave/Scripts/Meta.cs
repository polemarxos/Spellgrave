using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Settings and everything kept between runs.</summary>
    public static class Pref
    {
        static int G(string k, int d) => PlayerPrefs.GetInt(k, d); static void S(string k, int v) => PlayerPrefs.SetInt(k, v); public static void Save() => PlayerPrefs.Save();
        public static int Class { get => G("cls", 0); set => S("cls", value); } public static bool Necro { get => G("necro", 0) == 1; set => S("necro", value ? 1 : 0); }
        public static int Music { get => G("music", 6); set { S("music", Mathf.Clamp(value, 0, 10)); } } public static int Sfx { get => G("sfx", 8); set { S("sfx", Mathf.Clamp(value, 0, 10)); } } public static bool Full { get => G("full", 1) == 1; set { S("full", value ? 1 : 0); Apply(Game.I); } } public static int Quality { get => G("quality", 2); set { S("quality", Mathf.Clamp(value, 0, 2)); Apply(Game.I); } } public static bool Nums { get => G("nums", 1) == 1; set { S("nums", value ? 1 : 0); Apply(Game.I); } } public static bool Shake { get => G("shake", 1) == 1; set => S("shake", value ? 1 : 0); }
        public static int Kills(Cls c) => G("k" + (int)c, 0); public static int BestTime(Cls c) => G("t" + (int)c, 0);

        // ---- souls and upgrades ----
        public static int Souls { get => G("souls", 0); set => S("souls", value); } public static int Up(int i) => G("up" + i, 0); public static bool Buy(int i) { var u = UpgradeDef.All[i]; int l = Up(i); if (l >= u.max || Souls < u.Price(l)) return false; Souls -= u.Price(l); S("up" + i, l + 1); Save(); return true; }
        public static int Spent { get { int n = 0; for (int i = 0; i < UpgradeDef.All.Length; i++) for (int k = 0; k < Up(i); k++) n += UpgradeDef.All[i].Price(k); return n; } } public static void Refund() { Souls += Spent; for (int i = 0; i < UpgradeDef.All.Length; i++) S("up" + i, 0); Save(); }
        // ---- maps and difficulties: a win opens the next difficulty on that map, and the next map ----
        public static int Open(int map) => G("open" + map, map == 0 ? 0 : -1); public static bool MapOpen(int map) => Open(map) >= 0; public static int Map { get => Mathf.Clamp(G("map", 0), 0, 2); set => S("map", value); } public static int Diff { get => Mathf.Max(0, G("diff", 0)); set => S("diff", value); }
        // ---- achievements, charms, hero colours ----
        public static bool Feat(int i) => G("feat" + i, 0) == 1; public static int Feats { get { int n = 0; for (int i = 0; i < FeatDef.All.Length; i++) if (Feat(i)) n++; return n; } }
        public static bool CharmOpen(int i) { if (i == 0) return true; for (int k = 0; k < FeatDef.All.Length; k++) if (FeatDef.All[k].charm == CharmDef.All[i].id) return Feat(k); return false; } public static int Charm { get { int c = Mathf.Clamp(G("charm", 0), 0, CharmDef.All.Length - 1); return CharmOpen(c) ? c : 0; } set => S("charm", value); }
        public static int Wins(int c) => G("w2_" + c, 0); public static int Best(int c) => G("d2_" + c, -1); public static int Skin(int c) => G("skin" + c, 0); public static void SetSkin(int c, int v) => S("skin" + c, v);
        /// <summary>Dusk: one win. Verdant: three wins. Royal: a win on Cruel or above.</summary>
        public static bool SkinOpen(int c, int k) => k == 0 || (k == 1 && Wins(c) >= 1) || (k == 2 && Wins(c) >= 3) || (k == 3 && Best(c) >= 1); public static readonly string[] SkinName = { "First colours", "Dusk", "Verdant", "Royal" }, SkinHow = { "", "Win once with this hero", "Win three times with this hero", "Win on Cruel with this hero" }; public static readonly int[] SkinCol = { 0xf3e6d0, 0x8a6ad8, 0x6ac86a, 0xffd45a };
        static readonly Vector4[] Shift = { new Vector4(0, 1, 1, 0), new Vector4(.42f, .85f, .72f, 1), new Vector4(.2f, 1.05f, .95f, 1), new Vector4(.72f, 1.25f, 1.12f, 1) }; public static Vector4 SkinVec(int c) => Shift[Mathf.Clamp(Skin(c), 0, 3)];

        public static Loadout Load() { var l = new Loadout { map = Map, diff = Mathf.Min(Diff, Mathf.Max(0, Open(Map))), charm = Charm, gear = Bag.Worn(Class) }; for (int i = 0; i < l.ups.Length; i++) l.ups[i] = Up(i); return l; }
        /// <summary>Banks a finished run and returns what it opened.</summary>
        public static List<(string icon, string a, string b, int col)> Finish(Sim s)
        {
            var o = new List<(string, string, string, int)>(); var r = s.info; if (r.time == 0) { r.time = s.t; r.kills = s.kills; r.level = s.H.lv; r.hp = s.H.hp; r.souls = (int)s.souls; } Souls += r.souls; int c = (int)r.cls; if (r.kills > Kills(r.cls)) S("k" + c, r.kills); if ((int)r.time > BestTime(r.cls)) S("t" + c, (int)r.time);
            if (r.win)
            {
                bool[] had = { SkinOpen(c, 1), SkinOpen(c, 2), SkinOpen(c, 3) }; S("w2_" + c, Wins(c) + 1); if (r.diff > Best(c)) S("d2_" + c, r.diff); for (int k = 1; k < 4; k++) if (!had[k - 1] && SkinOpen(c, k)) o.Add(("x_paint", "New colours: " + SkinName[k], "For the " + ClassDef.All[c].name + ", in the menu", SkinCol[k]));
                if (!Necro) { Necro = true; o.Add(("s_bones", "New hero: the Necromancer", "Raises an army of the fallen", 0x5fe0d8)); } if (r.map < 2 && !MapOpen(r.map + 1)) { S("open" + (r.map + 1), 0); o.Add(("m_" + (r.map + 1), "New map: " + MapDef.All[r.map + 1].name, MapDef.All[r.map + 1].text, 0x8ac8ff)); }
                if (r.diff >= Open(r.map)) { S("open" + r.map, r.diff + 1); var d = Abyss.Level(r.diff + 1); o.Add(("s_dread", (r.diff >= 4 ? "Deeper: " : "New difficulty: ") + d.name, $"On {MapDef.All[r.map].name}. {d.souls:0.#} times the souls", d.color)); }
            }
            for (int i = 0; i < FeatDef.All.Length; i++) { var f = FeatDef.All[i]; if (Feat(i) || !f.test(r)) continue; S("feat" + i, 1); Souls += f.souls; CharmDef ch = null; foreach (var q in CharmDef.All) if (f.charm == q.id) ch = q; o.Add((ch != null ? ch.icon : (Resources.Load<Texture2D>("Icons/a_" + i) != null ? "a_" + i : "feat"), "Achievement: " + f.name, $"+{f.souls} souls" + (ch != null ? $" and the charm {ch.name}" : ""), 0xffc46a)); }
            Save(); return o;
        }
        public static void Apply(Game g)
        {
            QualitySettings.vSyncCount = 1; QualitySettings.antiAliasing = Quality == 2 ? 4 : Quality == 1 ? 2 : 0; QualitySettings.shadows = Quality == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.shadowResolution = Quality == 2 ? ShadowResolution.VeryHigh : Quality == 1 ? ShadowResolution.High : ShadowResolution.Medium; QualitySettings.shadowDistance = 62; QualitySettings.shadowCascades = Quality == 0 ? 1 : 2; QualitySettings.shadowProjection = ShadowProjection.StableFit; if (g != null) { g.fx.showNums = Nums; g.post.bloom = Quality > 0; }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autotest") >= 0) return; if (Full && Screen.fullScreenMode != FullScreenMode.FullScreenWindow) { var r = Screen.currentResolution; Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow); } else if (!Full && Screen.fullScreen) Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
        }
    }
}
