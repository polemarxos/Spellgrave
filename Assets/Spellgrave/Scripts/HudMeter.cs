using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Cooldowns as a dark clock over the skills, everything that helps the hero for a while, and the damage meter.</summary>
    public partial class Hud
    {
        readonly Fades fades = new Fades(); readonly Meter meter = new Meter(); readonly Dictionary<int, float> shine = new Dictionary<int, float>(); Sim fadeOf; static readonly Texture2D[] pies = new Texture2D[61];
        /// <summary>A rounded square of which the last part of a clock round is dark; it empties clockwise from the top.</summary>
        static Texture2D Pie(int step)
        {
            if (pies[step]) return pies[step]; const int N = 72; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[N * N]; float from = (1 - step / 60f) * Mathf.PI * 2, c = (N - 1) / 2f, half = c * .9f, round = c * .3f;
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = x - c, dy = y - c, qx = Mathf.Max(0, Mathf.Abs(dx) - half + round), qy = Mathf.Max(0, Mathf.Abs(dy) - half + round), box = Mathf.Clamp01(round - Mathf.Sqrt(qx * qx + qy * qy) + .5f), a = Mathf.Atan2(dx, dy), r = Mathf.Sqrt(dx * dx + dy * dy); if (a < 0) a += Mathf.PI * 2; float dark = step == 60 ? 1 : Mathf.Clamp01((a - from) * r + .5f), line = 0; if (step > 0 && step < 60) { float ex = Mathf.Sin(from), ey = Mathf.Cos(from), along = dx * ex + dy * ey, off = Mathf.Abs(dx * ey - dy * ex); if (along > 0) line = Mathf.Clamp01(1.6f - off); } px[y * N + x] = Color.Lerp(new Color(.02f, .01f, .05f, .74f * dark * box), new Color(1, .93f, .74f, .9f * box), line); }
            t.SetPixels(px); t.Apply(); return pies[step] = t;
        }
        void Fresh() { if (fadeOf == g.sim) return; fadeOf = g.sim; fades.Clear(); shine.Clear(); }
        /// <summary>The clock over a skill. When it is ready again the picture lights up for a moment.</summary>
        void Cooldown(Rect r, Hero H, int i)
        {
            if (Event.current.type != EventType.Repaint) return; Fresh(); string key = "s" + i; float v = fades.Left(key, H.cd[i]); if (fades.Full(key) >= .7f && v > 0) { GUI.DrawTexture(r, Pie(Mathf.Clamp(Mathf.CeilToInt(v * 60), 1, 60))); shine[i] = -1; return; }
            if (!shine.TryGetValue(i, out float t)) return; if (t < 0) shine[i] = t = g.clock; float a = 1 - (g.clock - t) / .35f; if (a <= 0) { shine.Remove(i); return; } Ink = new Color(1, .95f, .8f, a * .75f); GUI.DrawTexture(r, White()); Ink = Color.white;
        }
        static Texture2D white; static Texture2D White() { if (white) return white; var p = Pie(60).GetPixels(); for (int i = 0; i < p.Length; i++) p[i] = new Color(1, 1, 1, p[i].a / .74f); white = new Texture2D(72, 72, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; white.SetPixels(p); white.Apply(); return white; }

        /// <summary>Everything that helps (or slows) the hero right now, and the seconds that are left.</summary>
        void Buffs(float mid, float y, float size, int font)
        {
            if (Event.current.type != EventType.Repaint) return; Fresh(); var s = g.sim; var H = s.H; var l = new List<(string icon, float left, bool bad)>(); void Add(string icon, float left, bool bad = false) { if (left > 0) l.Add((icon, left, bad)); else fades.Left("b" + icon, 0); }
            Add("u_0", s.mightT); Add("u_3", s.hasteT); Add("c_feather", s.dashMight); Add("c_vial", s.demonT); Add(SkillIcon(H, (int)Sk.Cry), H.cry); Add(SkillIcon(H, (int)Sk.Breath), H.ironT); Add(SkillIcon(H, (int)Sk.Song), H.songT); if (H.form > 0) Add("t_8_0", H.formT); if (s.mine.banner) l.Add((SkillIcon(H, (int)Sk.Banner), 0, false)); Add("s_frost", H.chill, true);
            float x = mid - l.Count * (size + 8) / 2 + 4; foreach (var q in l) { var r = X(x, y, size, size); Icon(r, q.icon, Color.white); float v = q.left > 0 ? fades.Left("b" + q.icon, q.left) : 1; bool timed = q.left > 0 && fades.Full("b" + q.icon) > 1; if (timed) GUI.DrawTexture(r, Pie(Mathf.Clamp(Mathf.RoundToInt((1 - v) * 60), 0, 60))); Edge(X(x + size * .04f, y + size * .04f, size * .92f, size * .92f), q.bad ? Art.Ui(0xff5a4a) : Art.Ui(0x8af0a0)); if (timed) Txt(X(x - 10, y + size - font * .75f, size + 20, font * 1.4f), Mathf.CeilToInt(q.left).ToString(), font, q.left < 1.5f ? Art.Ui(0xff8a6a) : Moon, 2, TextAnchor.MiddleCenter, false, false); x += size + 8; }
        }

        /// <summary>Damage per second: every skill of mine, and in a game with friends one line for each player.</summary>
        void Damage(float x, float y, float w, float row, int font, int most, bool up)
        {
            if (Event.current.type == EventType.Repaint) meter.Tick(g.sim); if (meter.rows.Count == 0) return; bool co = g.Co; int n = Mathf.Min(most, meter.rows.Count), m = co ? meter.men.Count : 0; bool small = Pref.Meter == 2; if (small) n = 0; float h = row * (1.25f + n + (co ? m + .55f : 0)) + 8; if (up) y -= h; var box = X(x, y, w, h); Fill(box, new Color(Deep.r, Deep.g, Deep.b, .66f));
            void Line(string icon, string name, float v, float best, Color c, bool mine) { if (Event.current.type == EventType.Repaint) { Ink = new Color(c.r, c.g, c.b, .42f); GUI.DrawTexture(X(x + 5, y + 1, (w - 10) * (best > 0 ? v / best : 0), row - 2), Texture2D.whiteTexture); Ink = Color.white; } float tx = x + 10; if (icon != null) { Icon(X(x + 7, y + 1, row - 2, row - 2), icon, Color.white); tx = x + row + 10; } Txt(X(tx, y, w - (tx - x) - font * 3.6f, row), name, font, mine ? Color.white : Moon, 1, TextAnchor.MiddleLeft); Txt(X(x + w - font * 6 - 9, y, font * 6, row), Meter.Short(v), font, Moon, 1, TextAnchor.MiddleRight, false, false); y += row; }
            y += 4; Txt(X(x + 10, y, w - 20, row * 1.2f), "Damage per second", font, Art.Ui(0xffd890), 1, TextAnchor.MiddleLeft); Txt(X(x + 10, y, w - 20, row * 1.2f), Meter.Short(meter.total), font + 2, Art.Ui(0xffd890), 1, TextAnchor.MiddleRight, false, false); y += row * 1.25f;
            float top = n > 0 ? meter.rows[0].dps : 0; for (int i = 0; i < n; i++) { var q = meter.rows[i]; Look2(q.name, out var icon, out var c); Line(icon, q.name, q.dps, top, c, false); }
            if (co) { if (Event.current.type == EventType.Repaint) { Ink = new Color(1, 1, 1, .22f); GUI.DrawTexture(X(x + 8, y + row * .24f, w - 16, 1.5f), Texture2D.whiteTexture); Ink = Color.white; } y += row * .5f; float best = meter.men.Count > 0 ? meter.men[0].dps : 0; foreach (var q in meter.men) Line(null, q.seat == g.sim.mine ? "You" : q.seat.name, q.dps, best, Color.Lerp(Art.Ui(q.seat.H.D.color), Color.white, .15f), q.seat == g.sim.mine); }
            if (g.mode == Mode.Play && Hit(box)) Pref.Meter = small ? 1 : 2;
        }
        /// <summary>The picture and colour that belong to a name in the list of damage.</summary>
        void Look2(string name, out string icon, out Color c)
        {
            var H = g.sim.H; for (int i = 0; i < SkillDef.All.Length; i++) if (SkillDef.All[i].name == name) { icon = SkillIcon(H, i); c = Art.Ui(SkillDef.All[i].color); return; } for (int i = 0; i < FusionDef.All.Length; i++) if (FusionDef.All[i].name == name) { icon = "f_" + ((Fu)i).ToString().ToLower(); c = Art.Ui(FusionDef.All[i].color); return; } icon = null; c = Art.Ui(H.D.color);
        }
    }
}
