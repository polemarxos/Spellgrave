using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>After the night: where the damage came from, what hurt the hero, what he brings home and one piece of advice.</summary>
    public partial class Hud
    {
        string EndTitle(Sim s) => s.info.ended ? "The sun comes up" : s.won > 0 ? "You saw the dawn" : s.info.opened ? "He would not let the night end" : s.info.players > 1 ? s.over ? "You have all fallen" : "The night was cut short" : "You have fallen";
        string EndLine(Sim s) => s.won > 0 ? $"{s.boss.T.name} is defeated." : g.coopWhy != "" && s.info.players > 1 ? g.coopWhy + "." : s.boss != null ? $"You fell to {s.boss.T.name}." : $"You lasted {Clock(s.t)}.";
        /// <summary>One line of a list: picture, name, a bar behind it, the amount and maybe a share.</summary>
        void EndRow(float x, float y, float w, float h, int font, string icon, string name, float v, float best, string share, Color c, bool mark = false)
        {
            if (Event.current.type != EventType.Repaint) return; Ink = new Color(0, 0, 0, .34f); GUI.DrawTexture(X(x, y, w, h), Texture2D.whiteTexture); Ink = new Color(c.r, c.g, c.b, .5f); GUI.DrawTexture(X(x, y, w * (best > 0 ? v / best : 0), h), Texture2D.whiteTexture); Ink = Color.white; if (mark) Edge(X(x - 2, y - 2, w + 4, h + 4), Art.Ui(0xff7a5a));
            float tx = x + 10; if (icon != null) { Icon(X(x + 2, y + 2, h - 4, h - 4), icon, Color.white); tx = x + h + 8; } float right = share != null ? font * 5.4f : font * 3; Txt(X(tx, y, w - (tx - x) - right - 6, h), name, font, Moon, 1, TextAnchor.MiddleLeft); if (share != null) Txt(X(x + w - font * 2.8f - 8, y, font * 2.8f, h), share, font, Moon, 1, TextAnchor.MiddleRight, false, false); Txt(X(x + w - right - 8, y, share != null ? font * 2.9f : right, h), Meter.Short(v), font, share != null ? Dim : Moon, 0, TextAnchor.MiddleRight, false, false);
        }
        float EndDealt(Sim s, float x, float y, float w, float row, int font, int most)
        {
            var l = new List<KeyValuePair<string, float>>(s.dealt); l.Sort((a, b) => b.Value.CompareTo(a.Value)); float sum = 0; foreach (var q in l) sum += q.Value;
            for (int i = 0; i < Mathf.Min(most, l.Count); i++, y += row) { Look2(l[i].Key, out var icon, out var c); EndRow(x, y, w, row - 5, font, icon, l[i].Key, l[i].Value, l[0].Value, $"{l[i].Value / Mathf.Max(1, sum) * 100:0}%", c); } return y;
        }
        float EndHurt(Sim s, float x, float y, float w, float row, int font, int most)
        {
            var h = s.info.hurt; var l = new List<int>(); for (int i = 0; i < h.Length; i++) if (h[i] >= 1) l.Add(i); l.Sort((a, b) => h[b].CompareTo(h[a])); bool fell = s.won <= 0 && s.H.hp <= 0; int last = fell ? s.info.last : -1; if (last >= 0 && l.IndexOf(last) >= most) { l.Remove(last); l.Insert(most - 1, last); }
            if (l.Count == 0) { Txt(X(x, y, w, row * 2), "Nobody touched you", font, Moon, 0, TextAnchor.UpperLeft, true); return y + row; } float best = 0; foreach (int i in l) best = Mathf.Max(best, h[i]);
            for (int n = 0; n < Mathf.Min(most, l.Count); n++, y += row) { int i = l[n]; bool named = i < (int)Ty.Count; EndRow(x, y, w, row - 5, font, named ? "n_" + i : null, named ? EnemyDef.All[i].name : "Fire and traps", h[i], best, null, Art.Ui(0xc83a42), i == last); }
            if (last >= 0) { Txt(X(x, y - 1, w, row * .7f), "The red frame shows who dealt the last blow", Mathf.RoundToInt(font * .8f), Dim); y += row * .7f; } return y;
        }
        float EndParty(Sim s, float x, float y, float w, float row, int font)
        {
            var men = new List<(Seat q, float v)>(); foreach (var q in s.seats) { float v = 0; foreach (var d in q.dealt) v += d.Value; men.Add((q, v)); } men.Sort((a, b) => b.v.CompareTo(a.v)); float sum = 0; foreach (var m in men) sum += m.v;
            foreach (var (q, v) in men) { EndRow(x, y, w, row - 5, font, null, q == s.mine ? "You" : q.name, v, men[0].v, $"{v / Mathf.Max(1, sum) * 100:0}%", Art.Ui(q.H.D.color), false); y += row; } return y;
        }
        void EndTip(Sim s, Rect r, int font) { Fill(r, new Color(Plum.r, Plum.g, Plum.b, .95f)); Edge(r, Art.Ui(0xffc46a, .7f)); float p = 18 * S; Txt(new Rect(r.x + p, r.y, r.width - p * 2, r.height * .46f), "Next time", Mathf.RoundToInt(font * .8f), Art.Ui(0xffc46a), 1, TextAnchor.LowerLeft); Txt(new Rect(r.x + p, r.y + r.height * .44f, r.width - p * 2, r.height * .5f), Lesson.Of(s), font, Moon, 0, TextAnchor.MiddleLeft); }

        void End()
        {
            Shade(.84f); var s = g.sim; bool win = s.won > 0, co = s.info.players > 1; Txt(X(260, 56, 1400, 110), EndTitle(s), 92, win ? Art.Ui(0xffc46a) : Moon, 2, TextAnchor.UpperCenter); Txt(X(260, 172, 1400, 50), $"{s.H.D.name}, level {s.H.lv}, {s.map.name}, {(s.load.daily != null ? "daily run, " + s.load.daily.rule.name : s.level.name)}. " + EndLine(s), 28, Moon, 0, TextAnchor.UpperCenter);
            float y = 250; Txt(X(120, y, 540, 40), "Where your damage came from", 25, Dim); EndDealt(s, 120, y + 46, 540, 47, 23, 10);
            Txt(X(720, y, 440, 40), "What hurt you", 25, Dim); float hy = EndHurt(s, 720, y + 46, 440, 47, 23, co ? 4 : 8); if (co) { hy += 14; Txt(X(720, hy, 440, 40), "The damage of everyone", 25, Dim); EndParty(s, 720, hy + 44, 440, 42, 22); }
            Txt(X(1220, y, 580, 40), "What you bring home", 25, Dim); SoulsAt(1220, y + 48, s.info.souls, 46); Txt(X(1450, y + 60, 360, 40), $"{s.kills:N0} defeated, {s.info.events} {(s.info.events == 1 ? "event" : "events")}", 23, Dim); y += 122; int more = g.news.Count - 5; for (int i = 0; i < Mathf.Min(5, g.news.Count); i++, y += 68) { var q = g.news[i]; var r = X(1220, y, 580, 60); Fill(r, Plum); Edge(r, Art.Ui(q.col)); NewsIcon(X(1230, y + 7, 46, 46), q.icon, Art.Ui(q.col)); Txt(X(1288, y + 3, 504, 32), q.a, 23, Moon, 1); Txt(X(1288, y + 31, 504, 28), q.b, 18, Dim); } if (more > 0) Txt(X(1220, y, 580, 30), $"and {more} more", 21, Dim);
            EndTip(s, X(120, 782, 1680, 84), 26); float by = 900;
            if (co && g.room != null) { if (Btn(X(500, by, 380, 78), "Back to the group")) g.CoAgain(); else if (Btn(X(900, by, 240, 78), "Gear", false)) { g.CoAgain(); kind = -1; rollItem = null; g.CoVisit(Page.Gear); } else if (Btn(X(1160, by, 300, 78), "Upgrades", false)) { g.CoAgain(); g.CoVisit(Page.Upgrades); } return; }
            if (co) { if (Btn(X(620, by, 400, 78), "Play with friends")) { g.CoAgain(); return; } if (Btn(X(1040, by, 260, 78), "Main menu", false)) g.ToMenu(); return; }
            if (s.load.daily != null ? Btn(X(500, by, 300, 78), "Daily run") : Btn(X(500, by, 300, 78), "Play again")) { if (s.load.daily != null) { g.ToMenu(); g.page = Page.Daily; } else g.Play(s.H.cls); } else if (Btn(X(820, by, 280, 78), "Gear", false)) { g.ToMenu(); g.Select((int)s.H.cls); kind = -1; rollItem = null; g.page = Page.Gear; } else if (Btn(X(1120, by, 300, 78), "Main menu", false)) g.ToMenu();
        }
        void PEnd()
        {
            Shade(.86f); var s = g.sim; bool win = s.won > 0, daily = s.load.daily != null, co = s.info.players > 1; Txt(X(24, 0, W - 48, 70), EndTitle(s), 54, win ? Art.Ui(0xffc46a) : Moon, 2, TextAnchor.UpperCenter); Txt(X(24, 76, W - 48, 34), $"{s.H.D.name}, level {s.H.lv}, {s.map.name}, {(daily ? "daily run" : s.level.name)}. " + EndLine(s), 20, Moon, 0, TextAnchor.UpperCenter);
            float gap = 18, h = (W - 48 - gap * 2) / 3, x1 = 24, x2 = x1 + h + gap, x3 = x2 + h + gap, y = 112; Txt(X(x1, y, h, 30), "Where your damage came from", 19, Dim); EndDealt(s, x1, y + 32, h, 38, 18, 8); Txt(X(x2, y, h, 30), "What hurt you", 19, Dim); float hy = EndHurt(s, x2, y + 32, h, 38, 18, co ? 3 : 7); if (co) { hy += 4; Txt(X(x2, hy, h, 30), "The damage of everyone", 19, Dim); EndParty(s, x2, hy + 28, h, 34, 17); }
            Txt(X(x3, y, h, 30), "What you bring home", 19, Dim); SoulsAt(x3, y + 32, s.info.souls, 32); Txt(X(x3, y + 74, h, 30), $"{s.kills:N0} defeated, {s.info.events} {(s.info.events == 1 ? "event" : "events")}", 18, Dim); List("news", x3 - 2, 218, h + 4, 230, Mathf.Max(1, g.news.Count) * 70, () => { float ny = 220; foreach (var q in g.news) { var r = X(x3, ny, h - 8, 62); Fill(r, Plum); Edge(r, Art.Ui(q.col)); NewsIcon(X(x3 + 6, ny + 8, 46, 46), q.icon, Color.white); Txt(X(x3 + 60, ny + 4, h - 74, 30), q.a, 18, Moon, 1); Txt(X(x3 + 60, ny + 32, h - 74, 28), q.b, 16, Dim); ny += 70; } });
            EndTip(s, X(24, 460, W - 48, 74), 22); if (g.modeT < .7f) return; if (co && g.room != null) { float gx = W / 2 - 387; if (Btn(X(gx, 550, 330, 72), "Back to the group", true, 25)) g.CoAgain(); else if (Btn(X(gx + 342, 550, 190, 72), "Gear", false, 25)) { g.CoAgain(); kind = -1; rollItem = null; g.CoVisit(Page.Gear); } else if (Btn(X(gx + 544, 550, 230, 72), "Upgrades", false, 25)) { g.CoAgain(); g.CoVisit(Page.Upgrades); } return; } if (co) { if (Btn(X(W / 2 - 312, 550, 340, 72), "Play with friends", true, 25)) { g.CoAgain(); return; } if (Btn(X(W / 2 + 42, 550, 270, 72), "Main menu", false, 25)) g.ToMenu(); return; } float bw = 230, bx = W / 2 - bw * 1.5f - 12; if (Btn(X(bx, 550, bw, 72), daily ? "Daily run" : "Play again", true, 26)) { if (daily) { g.ToMenu(); g.page = Page.Daily; } else g.Play(s.H.cls); return; } if (Btn(X(bx + bw + 12, 550, bw, 72), "Gear", false, 26)) { g.ToMenu(); g.Select((int)s.H.cls); kind = -1; rollItem = null; g.page = Page.Gear; return; } if (Btn(X(bx + bw * 2 + 24, 550, bw, 72), "Main menu", false, 26)) g.ToMenu();
        }
    }
}
