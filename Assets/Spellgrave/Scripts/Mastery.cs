using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Every hero grows with his own runs, from level 1 to 20: a little stronger each level, with new colours and weapon looks on the way.</summary>
    public static class Mastery
    {
        public const int Top = 20; public const float Bonus = .005f;
        public class Prize { public int level, id, color; public bool weapon; public string name; }
        /// <summary>Colours continue the hero colours after the first four; weapon looks count from 1.</summary>
        public static readonly Prize[] All =
        {
            new Prize { level = 3, weapon = true, id = 1, name = "Moonlight", color = 0x9fd0ff }, new Prize { level = 5, id = 4, name = "Frost", color = 0x6ac8f0 }, new Prize { level = 7, weapon = true, id = 2, name = "Embers", color = 0xff6a1a }, new Prize { level = 9, id = 5, name = "Rose", color = 0xf07ab0 },
            new Prize { level = 11, weapon = true, id = 3, name = "Venom", color = 0x7af04a }, new Prize { level = 13, id = 6, name = "Copper", color = 0xd8803a }, new Prize { level = 15, weapon = true, id = 4, name = "Starlight", color = 0xc07aff }, new Prize { level = 17, id = 7, name = "Ghost", color = 0xc8d4e8 }, new Prize { level = 20, weapon = true, id = 5, name = "The First Dawn", color = 0xffd45a },
        };
        public static int Need(int level) => 150 + 60 * level;
        /// <summary>Points so far. Heroes played before 0.6 start with what their old runs were worth.</summary>
        public static int Points(int c) { int p = PlayerPrefs.GetInt("mast" + c, -1); return p >= 0 ? p : Pref.Wins(c) * 200 + Pref.Runs(c) * 60; }
        public static int Level(int c) => Of(Points(c)).level; public static (int level, int into, int need) Of(int p) { int l = 1; while (l < Top && p >= Need(l)) p -= Need(l++); return (l, l >= Top ? 0 : p, l >= Top ? 0 : Need(l)); }
        /// <summary>Ten points a minute and 100 for a win, more on harder nights.</summary>
        public static int Worth(RunInfo r) => Mathf.RoundToInt((r.time / 6 + (r.win ? 100 : 0) + (r.ended ? 150 : 0)) * (1 + .2f * Mathf.Min(14, r.diff)));
        public static bool Open(Prize p, int c) => Pref.All || Level(c) >= p.level; public static int Look(int c) { int w = PlayerPrefs.GetInt("wlook" + c, 0); foreach (var p in All) if (p.weapon && p.id == w) return Open(p, c) ? w : 0; return 0; } public static void SetLook(int c, int w) => PlayerPrefs.SetInt("wlook" + c, w);
        public static int LookColor(int w) { foreach (var p in All) if (p.weapon && p.id == w) return p.color; return 0xffffff; } public static bool SkinOpen(int c, int k) { foreach (var p in All) if (!p.weapon && p.id == k) return Open(p, c); return false; }
        /// <summary>Banks a run and tells what it opened.</summary>
        public static void Finish(RunInfo r, List<(string, string, string, int)> o) { int c = (int)r.cls, p = Points(c), a = Of(p).level; p += Worth(r); PlayerPrefs.SetInt("mast" + c, p); int b = Of(p).level; if (b <= a) return; string got = ""; if (!Pref.All) foreach (var q in All) if (q.level > a && q.level <= b) got += (got == "" ? "New: " : ", ") + q.name + (q.weapon ? " weapon" : " colours"); o.Insert(0, ("x_paint", $"{ClassDef.All[c].name} mastery {b}", got != "" ? got : $"+{(b - 1) * Bonus * 100:0.#}% damage and health", ClassDef.All[c].color)); }
    }

    public partial class Hud
    {
        /// <summary>One page for both screens: the hero stands on the left, his mastery on the right.</summary>
        void MasteryPage()
        {
            bool ph = Phone.On; int c = g.sel; var d = ClassDef.All[c]; var col = Art.Ui(d.color); var (lv, into, need) = Mastery.Of(Mastery.Points(c)); float w = ph ? W : 1920, x = ph ? 286 : 740, pw = w - x - (ph ? 24 : 60), k = ph ? .72f : 1; int Z(int s) => Mathf.RoundToInt(s * k);
            Ink = new Color(.07f, .03f, .1f, .6f); GUI.DrawTexture(new Rect(X(x - (ph ? 14 : 40), 0, 0, 0).x, 0, Screen.width, Screen.height), Texture2D.whiteTexture); Ink = Color.white; Txt(ph ? X(24, 0, 300, 60) : X(60, 30, 640, 100), d.name, ph ? 46 : 84, col, 2);
            if (Btn(ph ? X(24, 572, 56, 54) : X(60, 940, 64, 64), "<", false, ph ? 30 : 34)) { g.Select(c - 1); return; } if (Btn(ph ? X(86, 572, 56, 54) : X(134, 940, 64, 64), ">", false, ph ? 30 : 34)) { g.Select(c + 1); return; } if (Btn(ph ? X(W - 164, 8, 140, 52) : X(1680, 34, 180, 60), "Back", true, ph ? 24 : 28)) { g.page = Page.None; return; }
            float y = ph ? 6 : 36; Txt(X(x, y, 700, 90 * k), $"Mastery {lv}", Z(74), Moon, 2); y += 104 * k; Bar(X(x, y, pw, 18 * k), lv >= Mastery.Top ? 1 : into / (float)need, col, new Color(0, 0, 0, .55f)); y += 28 * k; float b = (lv - 1) * Mastery.Bonus * 100;
            Txt(X(x, y, pw, 36 * k), lv >= Mastery.Top ? "The highest level" : $"{into:N0} of {need:N0} points to level {lv + 1}", Z(24), Dim); Txt(X(x, y, pw, 36 * k), $"+{b:0.#}% damage and health", Z(26), Art.Ui(0x8ae08a), 1, TextAnchor.UpperRight); y += 56 * k;
            Txt(X(x, y, pw, 34 * k), "Colours", Z(27), Moon, 1); y += 42 * k; float s8 = pw / 8, s6 = pw / 6; for (int i = 0; i < 8; i++) { bool un = Pref.SkinOpen(c, i), on = Pref.Skin(c) == i; int need1 = 0; foreach (var p in Mastery.All) if (!p.weapon && p.id == i) need1 = p.level; if (Tile(X(x + i * s8, y, s8 - 12 * k, 150 * k), Pref.SkinCol[i], Pref.SkinName[i], un, on, need1 > 0 ? "Level " + need1 : i == 1 ? "1 win" : i == 2 ? "3 wins" : "Win on Cruel", k)) { Pref.SetSkin(c, i); g.Skins(); } } y += 178 * k;
            Txt(X(x, y, pw, 34 * k), "Weapon looks", Z(27), Moon, 1); y += 42 * k; if (Tile(X(x, y, s6 - 12 * k, 150 * k), 0x8a8494, "From the gear", true, Mastery.Look(c) == 0, "", k)) { Mastery.SetLook(c, 0); g.Dress(); } int n = 1; foreach (var p in Mastery.All) if (p.weapon) { if (Tile(X(x + n * s6, y, s6 - 12 * k, 150 * k), p.color, p.name, Mastery.Open(p, c), Mastery.Look(c) == p.id, "Level " + p.level, k)) { Mastery.SetLook(c, p.id); g.Dress(); } n++; } y += 178 * k;
            Txt(X(x, y, pw, 100 * k), $"Every run with the {d.name} brings points: ten a minute, a hundred for a win, and more on harder nights. Each level adds {Mastery.Bonus * 100:0.#}% damage and health for this hero.", Z(24), Dim, 0, TextAnchor.UpperLeft, true);
        }
        bool Tile(Rect r, int color, string name, bool open, bool on, string how, float k) { Fill(r, on ? Art.Ui(0x4a2a5a) : Plum); Edge(r, on ? Moon : new Color(1, 1, 1, .14f)); float q = 62 * k * S; var b = new Rect(r.center.x - q / 2, r.y + 16 * k * S, q, q); Fill(b, open ? Art.Ui(color) : Art.Ui(0x241530)); if (!open) { float z = 30 * k * S; Icon(new Rect(b.center.x - z / 2, b.center.y - z / 2, z, z), "i_lock", Dim); } Txt(new Rect(r.x + 4 * S, r.y + 86 * k * S, r.width - 8 * S, 60 * k * S), open ? name : how, Mathf.RoundToInt((Phone.On ? 23 : 21) * k), open ? Moon : Dim, 1, TextAnchor.UpperCenter, true); if (open && Hit(r)) { g.sound.Play("click", .7f); return true; } return false; }
    }
}
