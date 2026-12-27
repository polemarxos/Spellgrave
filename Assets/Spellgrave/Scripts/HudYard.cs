using UnityEngine;

namespace Spellgrave
{
    /// <summary>The practice yard on the screen: which enemies, which skills, and whether it hurts.</summary>
    public partial class Hud
    {
        int yardFresh = -1; static readonly string[] Foes = { "Straw men", "Crowd", "Mini-boss", "Boss" };
        /// <summary>The panel at the right on a computer; the whole pause page on a phone.</summary>
        void YardPanel(float x, float y, float w, float k)
        {
            var s = g.sim; var Y = s.yard; var H = s.H; int c = (int)H.cls; int Z(int v) => Mathf.RoundToInt(v * k); float half = (w - 10 * k) / 2; if (yardFresh != Y.fresh) { yardFresh = Y.fresh; meter.Clear(); }
            Txt(X(x, y, w, 30 * k), "Enemies", Z(21), Dim); y += 32 * k; for (int i = 0; i < 4; i++) { var r = X(x + i % 2 * (half + 10 * k), y + i / 2 * 54 * k, half, 46 * k); if (Btn(r, Foes[i], Y.kind == i, Z(21))) s.Against(i); } y += 112 * k;
            if (Btn(X(x, y, w, 46 * k), Y.hurts ? "They hurt you: yes" : "They hurt you: no", false, Z(21))) Y.hurts = !Y.hurts; y += 58 * k;
            Txt(X(x, y, w, 30 * k), Phone.On ? "Skills: tap for the next level" : "Skills: click for the next level", Z(21), Dim); y += 32 * k; float cell = w / 3; for (int i = 0; i < 6; i++) { int q = c * 6 + i, at = s.YardAt(q); float qs = 74 * k, qx = x + i % 3 * cell + (cell - qs) / 2, qy = y + i / 3 * 106 * k; var r = X(qx, qy, qs, qs); Icon(r, SkillIcon(H, q), at == 0 ? Dim : Color.white); Txt(X(qx - 22 * k, qy + qs, qs + 44 * k, 26 * k), at == 0 ? "Not taken" : at < 5 ? "Level " + at : at == 5 ? "Path 1" : "Path 2", Z(18), at > 4 ? Art.Ui(0xffc46a) : at > 0 ? Moon : Dim, 1, TextAnchor.UpperCenter); if (Hit(r)) { s.YardSet(q, at + 1); g.sound.Play("click", .7f); } } y += 216 * k;
            for (int i = 0; i < 3; i++) { int q = c * 3 + i; float qs = 74 * k, qx = x + i * cell + (cell - qs) / 2; var r = X(qx, y, qs, qs); Icon(r, "f_" + ((Fu)q).ToString().ToLower(), H.fu[q] ? Color.white : Dim); Txt(X(qx - 22 * k, y + qs, qs + 44 * k, 26 * k), H.fu[q] ? "Fused" : "Not taken", Z(18), H.fu[q] ? Art.Ui(0xffc46a) : Dim, 1, TextAnchor.UpperCenter); if (Hit(r)) { s.YardFuse(q); g.sound.Play("click", .7f); } } y += 112 * k;
            if (Btn(X(x, y, half, 46 * k), "All at the top", false, Z(20))) s.YardAll(true); if (Btn(X(x + half + 10 * k, y, half, 46 * k), "All off", false, Z(20))) s.YardAll(false); y += 56 * k; if (Btn(X(x, y, half, 46 * k), "Reset meter", false, Z(20))) s.Again(); if (Btn(X(x + half + 10 * k, y, half, 46 * k), "Leave", false, Z(20))) g.ToMenu();
        }
        void YardSide() { float x = 1920 + off.x / S - 372; Fill(X(x - 18, 26, 372, 748), new Color(Deep.r, Deep.g, Deep.b, .84f)); Edge(X(x - 18, 26, 372, 748), new Color(1, 1, 1, .16f)); Txt(X(x, 32, 340, 50), "Practice", 38, Moon, 2); YardPanel(x, 88, 336, 1); }
        /// <summary>On a phone the panel is wide: enemies at the left, skills at the right.</summary>
        void YardPage()
        {
            Shade(.86f); var s = g.sim; var Y = s.yard; var H = s.H; int c = (int)H.cls; if (yardFresh != Y.fresh) { yardFresh = Y.fresh; meter.Clear(); } Txt(X(24, 4, 500, 70), "Practice", 54, Moon, 2); if (Btn(X(W - 264, 14, 240, 60), "Continue", true, 25)) { g.mode = Mode.Play; return; } if (Btn(X(W - 456, 14, 180, 60), "Leave", false, 23)) { g.ToMenu(); return; } if (Btn(X(W - 648, 14, 180, 60), "Settings", false, 23)) g.settings = true;
            float lw = 330; Txt(X(24, 92, lw, 30), "Enemies", 20, Dim); for (int i = 0; i < 4; i++) if (Btn(X(24, 124 + i * 66, lw, 58), Foes[i], Y.kind == i, 23)) { s.Against(i); g.mode = Mode.Play; } if (Btn(X(24, 404, lw, 58), Y.hurts ? "They hurt you: yes" : "They hurt you: no", false, 22)) Y.hurts = !Y.hurts; if (Btn(X(24, 476, lw, 58), "Reset meter", false, 22)) s.Again();
            float x0 = 24 + lw + 30, cw = (W - 24 - x0) / 6, qs = Mathf.Min(96, cw - 12); Txt(X(x0, 92, 600, 30), "Skills: tap for the next level", 20, Dim); for (int i = 0; i < 6; i++) { int q = c * 6 + i, at = s.YardAt(q); float qx = x0 + i * cw + (cw - qs) / 2; var r = X(qx, 128, qs, qs); Icon(r, SkillIcon(H, q), at == 0 ? Dim : Color.white); Txt(X(x0 + i * cw, 130 + qs, cw, 28), at == 0 ? "Not taken" : at < 5 ? "Level " + at : at == 5 ? "Path 1" : "Path 2", 19, at > 4 ? Art.Ui(0xffc46a) : at > 0 ? Moon : Dim, 1, TextAnchor.UpperCenter); Txt(X(x0 + i * cw + 3, 158 + qs, cw - 6, 50), at > 4 ? PathDef.All[q].name[at - 5] : SkillDef.All[q].name, 16, Dim, 0, TextAnchor.UpperCenter, true); if (Hit(r)) { s.YardSet(q, at + 1); g.sound.Play("click", .7f); } }
            float fy = 326; Txt(X(x0, fy, 600, 30), "Fusions", 20, Dim); float fw = (W - 24 - x0) / 3; for (int i = 0; i < 3; i++) { int q = c * 3 + i; float qx = x0 + i * fw + 6; var r = X(qx, fy + 36, 84, 84); Icon(r, "f_" + ((Fu)q).ToString().ToLower(), H.fu[q] ? Color.white : Dim); Txt(X(qx + 94, fy + 36, fw - 104, 56), FusionDef.All[q].name, 20, H.fu[q] ? Moon : Dim, 1, TextAnchor.UpperLeft, true); Txt(X(qx + 94, fy + 92, fw - 104, 28), H.fu[q] ? "Fused" : "Not taken", 18, H.fu[q] ? Art.Ui(0xffc46a) : Dim, 1); if (Hit(r)) { s.YardFuse(q); g.sound.Play("click", .7f); } }
            float bw = (W - 24 - x0 - 14) / 2; if (Btn(X(x0, 476, bw, 58), "All at the top", false, 22)) s.YardAll(true); if (Btn(X(x0 + bw + 14, 476, bw, 58), "All off", false, 22)) s.YardAll(false); Txt(X(24, 550, W - 48, 60), "You train with your own gear and upgrades. Nothing here brings souls or items.", 19, Dim, 0, TextAnchor.UpperLeft, true);
        }
    }
}
