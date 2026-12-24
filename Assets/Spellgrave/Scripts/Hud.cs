using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Menus and in-game display. Everything is laid out for 1920x1080 and scaled, with text drawn at its real size.</summary>
    public class Hud
    {
        readonly Game g; float S; Vector2 off; Font title, body, bold; Texture2D fill, line, arrow; readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>(); readonly Dictionary<int, GUIStyle> text = new Dictionary<int, GUIStyle>(); GUIStyle box, edge;
        static readonly Color Moon = Art.Ui(0xf3e6d0), Dim = Art.Ui(0xcdbbd0), Plum = Art.Ui(0x2a1733), Deep = Art.Ui(0x170c1f), Pump = Art.Ui(0xf58a2c);
        public Hud(Game g)
        {
            this.g = g; title = Resources.Load<Font>("Fonts/GrenzeGotisch-Bold"); body = Resources.Load<Font>("Fonts/AlegreyaSans-Medium"); bold = Resources.Load<Font>("Fonts/AlegreyaSans-Bold"); foreach (var t in Resources.LoadAll<Texture2D>("Icons")) icons[t.name] = t;
            fill = Round(false); line = Round(true); arrow = new Texture2D(48, 48, TextureFormat.RGBA32, false); for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) { float u = x / 47f, v = Mathf.Abs(y / 47f - .5f) * 2; bool a = v < 1 - u && !(u < .28f && v < (.28f - u) / .28f * .75f); arrow.SetPixel(x, y, new Color(1, 1, 1, a ? 1 : 0)); } arrow.Apply();
        }
        static Texture2D Round(bool border) { const int N = 48; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float r = 13, dx = Mathf.Max(0, Mathf.Abs(x + .5f - N / 2f) - (N / 2f - r)), dy = Mathf.Max(0, Mathf.Abs(y + .5f - N / 2f) - (N / 2f - r)), d = Mathf.Sqrt(dx * dx + dy * dy); if (dx == 0 || dy == 0) d = Mathf.Max(Mathf.Abs(x + .5f - N / 2f), Mathf.Abs(y + .5f - N / 2f)) - (N / 2f - r); float a = Mathf.Clamp01(r - d); if (border) a *= Mathf.Clamp01(d - (r - 3.2f)); t.SetPixel(x, y, new Color(1, 1, 1, a)); } t.Apply(); return t; }
        Rect X(float x, float y, float w, float h) => new Rect(off.x + x * S, off.y + y * S, w * S, h * S);
        void Fill(Rect r, Color c) { if (box == null) { box = new GUIStyle { border = new RectOffset(14, 14, 14, 14) }; box.normal.background = fill; edge = new GUIStyle { border = new RectOffset(14, 14, 14, 14) }; edge.normal.background = line; } if (Event.current.type != EventType.Repaint) return; GUI.color = c; if (r.width < 30 || r.height < 30) GUI.DrawTexture(r, Texture2D.whiteTexture); else box.Draw(r, GUIContent.none, false, false, false, false); GUI.color = Color.white; }
        void Edge(Rect r, Color c) { if (box == null) Fill(r, Color.clear); if (Event.current.type != EventType.Repaint) return; GUI.color = c; edge.Draw(r, GUIContent.none, false, false, false, false); GUI.color = Color.white; }
        void Bar(Rect r, float v, Color a, Color bg) { GUI.color = bg; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = a; GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height), Texture2D.whiteTexture); GUI.color = new Color(1, 1, 1, .16f); GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height * .4f), Texture2D.whiteTexture); GUI.color = Color.white; }
        /// <summary>f: 0 body, 1 bold, 2 title.</summary>
        void Txt(Rect r, string s, int size, Color c, int f = 0, TextAnchor a = TextAnchor.UpperLeft, bool wrap = false, bool shadow = true)
        {
            if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(s)) return; int px = Mathf.Max(9, Mathf.RoundToInt(size * S)), k = px * 64 + f * 16 + (int)a + (wrap ? 1 << 20 : 0); if (!text.TryGetValue(k, out var st)) text[k] = st = new GUIStyle { font = f == 2 ? title : f == 1 ? bold : body, fontSize = px, alignment = a, wordWrap = wrap, clipping = TextClipping.Overflow };
            if (shadow) { st.normal.textColor = Color.white; GUI.color = new Color(.04f, .01f, .06f, c.a * .85f); float o = Mathf.Max(1, px * .05f); st.Draw(new Rect(r.x + o * .6f, r.y + o, r.width, r.height), s, false, false, false, false); } st.normal.textColor = Color.white; if (c.maxColorComponent > .3f) { float al = c.a; c = c.gamma; c.a = al; } /* Unity darkens GUI text in linear colour */ GUI.color = c; st.Draw(r, s, false, false, false, false); GUI.color = Color.white;
        }
        void Icon(Rect r, string n, Color c) { if (icons.TryGetValue(n, out var t)) { GUI.color = c; GUI.DrawTexture(r, t, ScaleMode.ScaleToFit, true); GUI.color = Color.white; } }
        bool Btn(Rect r, string s, bool main = true, int size = 28) { bool h = r.Contains(Event.current.mousePosition); Fill(r, main ? (h ? Art.Ui(0xffa64f) : Pump) : h ? Art.Ui(0x4a2a5a) : Plum); if (!main) Edge(r, new Color(1, 1, 1, .2f)); Txt(r, s, size, main ? Deep : Moon, 1, TextAnchor.MiddleCenter, false, !main); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { g.sound.Play("click", .7f); return true; } return false; }

        public void OnGUI()
        {
            S = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f); off = new Vector2((Screen.width - 1920 * S) / 2, (Screen.height - 1080 * S) / 2);
            if (g.mode == Mode.Menu) { if (g.settings) Settings(); else Menu(); Update(); return; } Play(); if (g.mode == Mode.Pick) Pick(); if (g.settings) Settings(); else if (g.mode == Mode.Pause) Pause(); if (g.mode == Mode.End) End();
        }
        void Shade(float a) { GUI.color = new Color(.07f, .03f, .1f, a); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white; }
        void Update() { if (!string.IsNullOrEmpty(Updater.Status)) Txt(X(60, 1035, 900, 30), Updater.Status, 22, Dim, 0); Txt(X(1560, 1040, 330, 30), "Version " + Application.version, 20, new Color(Dim.r, Dim.g, Dim.b, .6f), 0, TextAnchor.UpperRight); }

        void Menu()
        {
            float left = -off.x / S; Txt(X(60, 10, 900, 150), "Spellgrave", 128, Moon, 2); Txt(X(68, 186, 560, 70), "Survive four minutes in the graveyard, then face the Grave Caller.", 25, Moon, 0, TextAnchor.UpperLeft, true); if (Btn(X(1690, 40, 170, 52), "Settings", false, 23)) g.settings = true; if (Btn(X(1690, 104, 170, 52), "Quit", false, 23)) Application.Quit(); if (Pref.Wins > 0) Txt(X(1300, 48, 370, 40), $"Grave Caller defeated: {Pref.Wins}", 23, Dim, 0, TextAnchor.UpperRight);
            var d = ClassDef.All[g.sel]; bool open = Game.Unlocked((Cls)g.sel); var c = Art.Ui(d.color); var r = X(60, 806, 1800, 214); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .9f)); Edge(r, new Color(c.r, c.g, c.b, .8f));
            Txt(X(96, 806, 460, 70), d.name, 58, c, 2); Txt(X(98, 894, 440, 40), d.role, 24, Moon, 0, TextAnchor.UpperLeft, true); if (Pref.Kills((Cls)g.sel) > 0) Txt(X(98, 966, 440, 30), $"Best {Pref.Kills((Cls)g.sel)} defeated, {Pref.WinsOf((Cls)g.sel)} wins", 21, Dim);
            string[] h = { "Starts with", "Strength", "Dash", "Own fusion" }, t = { SkillDef.Of(d.start).name + (g.sel == (int)Cls.Warlock ? " and Life Drain" : ""), d.strength, d.dash, d.fusion }; float[] w = { 230, 292, 292, 200 }; float x = 556; for (int i = 0; i < 4; i++) { Txt(X(x, 828, w[i], 30), h[i], 21, Dim, 0); Txt(X(x, 858, w[i] - 22, 100), t[i], 23, Moon, 1, TextAnchor.UpperLeft, true); x += w[i]; }
            if (open) { if (Btn(X(1604, 852, 224, 84), "Play", true, 38)) g.Play((Cls)g.sel); Txt(X(1604, 944, 224, 30), "Enter", 20, Dim, 0, TextAnchor.UpperCenter); } else { Icon(X(1684, 836, 64, 64), "lock", Pump); Txt(X(1594, 906, 244, 80), "Defeat the Grave Caller to unlock", 22, Moon, 1, TextAnchor.UpperCenter, true); }
            int[] order = { 6, 4, 2, 0, 1, 3, 5 }; for (int k = 0; k < 7; k++) { int i = order[k]; var q = ClassDef.All[i]; var b = X(60 + k * 258, 744, 252, 50); bool on = i == g.sel, hv = b.Contains(Event.current.mousePosition), un = Game.Unlocked((Cls)i); Fill(b, on ? Art.Ui(q.color) : hv ? Art.Ui(0x4a2a5a, .95f) : new Color(Plum.r, Plum.g, Plum.b, .9f)); Icon(X(72 + k * 258, 753, 32, 32), un ? "s_" + q.start.ToString().ToLower() : "lock", on ? Deep : Art.Ui(q.color)); Txt(X(112 + k * 258, 744, 190, 50), q.name, 24, on ? Deep : Moon, 1, TextAnchor.MiddleLeft, false, !on); if (GUI.Button(b, GUIContent.none, GUIStyle.none)) g.Select(i); }
        }

        void Play()
        {
            var s = g.sim; var H = s.H; bool rp = Event.current.type == EventType.Repaint;
            if (rp && g.mode != Mode.End) foreach (var n in g.fx.nums) { var p = g.cam.WorldToScreenPoint(n.p); if (p.z < 0) continue; float a = Mathf.Clamp01(n.l / .3f), z = 1 + Mathf.Max(0, n.l - .58f) * 4; var c = n.c; c.a = a; int sz = Mathf.RoundToInt((n.big ? 36 : 25) * z / 2) * 2; Txt(new Rect(p.x - 60, Screen.height - p.y - 20, 120, 40), n.v, sz, c, 1, TextAnchor.MiddleCenter); }
            if (rp && s.boss == null && g.mode == Mode.Play) { Shrine q = null; float bd = 1e9f; foreach (var k in s.shrines) if (!k.done) { float d = (k.x - H.x) * (k.x - H.x) + (k.z - H.z) * (k.z - H.z); if (d < bd) { bd = d; q = k; } } if (q != null && bd > 81) { float a = Mathf.Atan2(q.z - H.z, q.x - H.x), rr = Mathf.Min(Screen.width, Screen.height) * .4f; var c = new Vector2(Screen.width / 2f + Mathf.Cos(a) * rr, Screen.height / 2f - Mathf.Sin(a) * rr * .85f); float z = 24 * S; var m = GUI.matrix; GUIUtility.RotateAroundPivot(-a * Mathf.Rad2Deg, c); GUI.color = new Color(.06f, .02f, .08f, .8f); GUI.DrawTexture(new Rect(c.x - z * 1.2f, c.y - z * 1.2f, z * 2.4f, z * 2.4f), arrow); GUI.color = Art.Ui(0xffb45a); GUI.DrawTexture(new Rect(c.x - z, c.y - z, z * 2, z * 2), arrow); GUI.color = Color.white; GUI.matrix = m; } }
            Bar(new Rect(0, 0, Screen.width, 15 * S), H.xp / H.need, Art.Ui(0x4fb4ea), new Color(0, 0, 0, .55f)); float left = -off.x / S, right = 1920 + off.x / S; if (s.boss == null) { float tl = Mathf.Max(0, Sim.BossAt - s.t); Txt(X(760, 22, 400, 70), $"{(int)tl / 60}:{(int)tl % 60:00}", 58, Moon, 2, TextAnchor.UpperCenter); }
            Txt(X(right - 430, 26, 400, 40), "Level " + H.lv, 30, Moon, 1, TextAnchor.UpperRight); Txt(X(right - 430, 62, 400, 40), s.kills + " defeated", 25, Dim, 0, TextAnchor.UpperRight);
            int done = 0; foreach (var k in s.shrines) if (k.done) done++; Txt(X(left + 30, 26, 520, 40), s.boss != null ? "Defeat the Grave Caller" : done < 3 ? $"Shrines claimed: {done} of 3" : "All shrines claimed", 28, Moon, 1); if (s.boss == null) Txt(X(left + 30, 60, 520, 40), done < 3 ? "Follow the arrow for a double upgrade" : "Survive until the boss arrives", 23, Dim);
            if (s.boss != null) { Txt(X(560, 26, 800, 60), "The Grave Caller", 50, Moon, 2, TextAnchor.UpperCenter); Bar(X(490, 90, 940, 26), s.boss.hp / s.boss.max, Art.Ui(0xd8414a), new Color(0, 0, 0, .6f)); }
            // skills, health, dash
            var list = new List<(string i, Color c, string b)>(); for (int i = 0; i < H.sk.Length; i++) if (H.sk[i] > 0) list.Add(("s_" + ((Sk)i).ToString().ToLower(), Art.Ui(SkillDef.All[i].color), H.sk[i].ToString())); for (int i = 0; i < H.fu.Length; i++) if (H.fu[i]) list.Add(("f_" + ((Fu)i).ToString().ToLower(), Art.Ui(FusionDef.All[i].color), "Fused"));
            float w = list.Count * 82, x = 960 - w / 2 + 5; foreach (var q in list) { bool f = q.b == "Fused"; var r = X(x, 902, 72, 72); Fill(r, f ? new Color(q.c.r * .35f, q.c.g * .35f, q.c.b * .35f, .95f) : new Color(.11f, .06f, .15f, .92f)); Edge(r, q.c); Icon(X(x + 11, 911, 50, 50), q.i, q.c); var b = X(f ? x + 8 : x + 50, 958, f ? 56 : 24, 24); GUI.color = q.c; GUI.DrawTexture(b, Texture2D.whiteTexture); GUI.color = Color.white; Txt(b, q.b, 19, Deep, 1, TextAnchor.MiddleCenter, false, false); x += 82; }
            float hp = H.hp / H.max; Bar(X(675, 994, 570, 30), hp, hp < .3f ? Art.Ui(0xff3a3a) : Art.Ui(0xd8505a), new Color(0, 0, 0, .65f)); Txt(X(675, 994, 570, 30), $"{Mathf.CeilToInt(H.hp)} / {Mathf.RoundToInt(H.max)}", 21, Moon, 1, TextAnchor.MiddleCenter);
            int n2 = H.D.dashes; for (int i = 0; i < n2; i++) { float ww = (570 - (n2 - 1) * 8) / n2, v = i < H.charges ? 1 : i == H.charges ? 1 - H.dcd / s.DashMax : 0; Bar(X(675 + i * (ww + 8), 1030, ww, 9), v, v >= 1 ? Moon : Dim, new Color(0, 0, 0, .65f)); }
            if (g.msgT > 0 && g.mode == Mode.Play) { float a = Mathf.Clamp01(g.msgT / .5f) * Mathf.Clamp01((2.8f - g.msgT) / .2f); var c = Moon; c.a = a; Txt(X(360, 230, 1200, 90), g.MsgA, 76, c, 2, TextAnchor.UpperCenter); Txt(X(360, 322, 1200, 50), g.MsgB, 28, c, 0, TextAnchor.UpperCenter); }
        }

        void Pick()
        {
            Shade(.72f); var H = g.sim.H; Txt(X(360, 168, 1200, 90), g.blessed ? "Shrine blessing" : "Level " + (H.lv - g.sim.queue), 74, Moon, 2, TextAnchor.UpperCenter); int n = g.cards.Count; float w = 350, x = 960 - (n * w + (n - 1) * 30) / 2;
            for (int i = 0; i < n; i++) { var k = g.cards[i]; var c = Art.Ui(k.color); var r = X(x, 290, w, 430); bool h = r.Contains(Event.current.mousePosition) || g.Focus == i, fu = k.tag.StartsWith("Fusion"); Fill(r, h ? Art.Ui(0x44265a) : fu ? Art.Ui(0x3a1c30) : Plum); Edge(r, h ? Color.Lerp(c, Color.white, .35f) : c); Icon(X(x + w / 2 - 54, 318, 108, 108), k.icon, c); Txt(X(x + 16, 440, w - 32, 40), k.name, 33, Moon, 1, TextAnchor.UpperCenter); Txt(X(x + 16, 484, w - 32, 60), k.tag, 22, c, 1, TextAnchor.UpperCenter, true); Txt(X(x + 26, 546, w - 52, 110), k.text, 25, Moon, 0, TextAnchor.UpperCenter, true); var b = X(x + w / 2 - 19, 666, 38, 38); Fill(b, Moon); Txt(b, (i + 1).ToString(), 25, Deep, 1, TextAnchor.MiddleCenter, false, false); if (GUI.Button(r, GUIContent.none, GUIStyle.none) && g.modeT > .25f) { g.Pick(i); return; } x += w + 30; }
        }
        void Pause() { Shade(.72f); Txt(X(360, 250, 1200, 90), "Paused", 84, Moon, 2, TextAnchor.UpperCenter); if (Btn(X(800, 390, 320, 72), "Continue")) g.mode = Mode.Play; if (Btn(X(800, 482, 320, 72), "Settings", false)) g.settings = true; if (Btn(X(800, 574, 320, 72), "Give up", false)) g.ToMenu(); }
        void End()
        {
            Shade(.76f); var s = g.sim; bool win = s.won > 0; int tm = (int)s.t; Txt(X(260, 170, 1400, 110), win ? "The graveyard is quiet" : "You have fallen", 96, win ? Art.Ui(0xffc46a) : Moon, 2, TextAnchor.UpperCenter); Txt(X(260, 296, 1400, 50), $"{s.H.D.name}, level {s.H.lv}. {s.kills} defeated. " + (win ? "You beat the Grave Caller." : s.boss != null ? "You fell to the Grave Caller." : $"You lasted {tm / 60}:{tm % 60:00}."), 30, Moon, 0, TextAnchor.UpperCenter);
            if (g.unlockedNow) { var r = X(620, 356, 680, 58); Fill(r, Art.Ui(0x5fe0d8)); Txt(r, "New hero unlocked: the Necromancer", 28, Deep, 1, TextAnchor.MiddleCenter, false, false); }
            var l = new List<KeyValuePair<string, float>>(s.dealt); l.Sort((a, b) => b.Value.CompareTo(a.Value)); float sum = 0; foreach (var q in l) sum += q.Value; float y = 450; Txt(X(610, y - 12, 700, 40), "Where your damage came from", 24, Dim, 0); y += 26; for (int i = 0; i < Mathf.Min(6, l.Count); i++, y += 46) { Txt(X(610, y, 280, 40), l[i].Key, 26, Moon, 1, TextAnchor.MiddleLeft); Bar(X(900, y + 10, 330, 20), l[i].Value / l[0].Value, Art.Ui(s.H.D.color), new Color(0, 0, 0, .5f)); Txt(X(1240, y, 80, 40), $"{l[i].Value / sum * 100:0}%", 25, Moon, 0, TextAnchor.MiddleRight); }
            if (Btn(X(640, 800, 310, 74), "Play again")) g.Play(s.H.cls); else if (Btn(X(970, 800, 310, 74), "Choose a hero", false)) g.ToMenu();
        }
        void Settings()
        {
            Shade(.8f); Txt(X(360, 180, 1200, 90), "Settings", 84, Moon, 2, TextAnchor.UpperCenter); float y = 330; string[] q = { "Low", "Medium", "High" };
            void Row(string n, string v, System.Action a, System.Action b) { Txt(X(610, y, 340, 60), n, 30, Moon, 0, TextAnchor.MiddleLeft); if (Btn(X(960, y, 60, 60), "<", false, 30)) a(); Txt(X(1030, y, 210, 60), v, 30, Moon, 1, TextAnchor.MiddleCenter); if (Btn(X(1250, y, 60, 60), ">", false, 30)) b(); y += 78; }
            Row("Music", Pref.Music.ToString(), () => Pref.Music--, () => Pref.Music++); Row("Sounds", Pref.Sfx.ToString(), () => Pref.Sfx--, () => Pref.Sfx++); Row("Graphics", q[Pref.Quality], () => Pref.Quality--, () => Pref.Quality++); Row("Full screen", Pref.Full ? "On" : "Off", () => Pref.Full = !Pref.Full, () => Pref.Full = !Pref.Full); Row("Damage numbers", Pref.Nums ? "On" : "Off", () => Pref.Nums = !Pref.Nums, () => Pref.Nums = !Pref.Nums); if (Btn(X(800, y + 30, 320, 72), "Back")) g.settings = false;
        }
    }
}
