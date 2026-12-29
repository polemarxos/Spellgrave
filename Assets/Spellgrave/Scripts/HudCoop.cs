using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Playing together: the page where friends meet, and what is shown about them during the night. One layout serves the monitor and the phone.</summary>
    public partial class Hud
    {
        const float CW = 1060; float CK => Phone.On ? 1 : 1.6f; float CX => Phone.On ? (W - CW) / 2 : (1920 - CW * 1.6f) / 2; float CY => Phone.On ? 0 : 28; int CS(int s) => Phone.On ? s : Mathf.RoundToInt(s * 1.35f);
        Rect C(float x, float y, float w, float h) { float k = CK; return X(CX + x * k, CY + y * k, w * k, h * k); } string Typed(Rect r, string v, int max, bool digits = false) { v = Phone.On ? PField(r, v, false, digits) : Field(r, v, false, max); return v.Length > max ? v.Substring(0, max) : v; }
        static readonly string[] Where = { "", "At the gear", "At the upgrades", "In the menu", "After the night" };
        void CoopPage()
        {
            var r = g.room; Shade(.84f); Txt(C(0, 4, 700, 70), "Play with friends", CS(50), Moon, 2);
            if (r == null || r.state == Room.State.Closed)
            {
                if (Btn(C(920, 14, 140, 54), "Back", false, CS(23))) { g.page = Page.None; g.coopWhy = ""; return; } Txt(C(0, 78, 1060, 34), "Two to four players, on computers and phones together. The group stays together night after night.", CS(21), Dim); Txt(C(0, 126, 400, 26), "Your name", CS(18), Dim); string n = Typed(C(0, 154, 400, 56), g.nickNow ?? (g.nickNow = Game.Nick), 12); g.nickNow = n;
                void Box(float x, string h, string t) { var b = C(x, 232, 518, 270); Fill(b, Plum); Edge(b, new Color(1, 1, 1, .18f)); Txt(C(x + 22, 242, 470, 40), h, CS(29), Moon, 1); Txt(C(x + 22, 284, 470, 60), t, CS(19), Dim, 0, TextAnchor.UpperLeft, true); } if (g.pad && Room.CleanName(n) == "") n = g.nickNow = "Player"; bool named = Room.CleanName(n) != "";
                Box(0, "Open a group", "You choose the map and the difficulty. Your friends join with a code of five digits."); if (Btn(C(22, 410, 474, 72), "Open a group", true, CS(27))) { if (!named) g.coopWhy = "Type your name first"; else { Game.Nick = n; g.CoOpen(); } }
                Box(542, "Join a friend", "Type the code that your friend sees."); g.coopCode = Room.Clean(Typed(C(564, 330, 474, 64), g.coopCode, Room.CodeLen, true)); if (Btn(C(564, 410, 474, 72), "Join", g.coopCode.Length == Room.CodeLen, CS(27))) { if (!named) g.coopWhy = "Type your name first"; else { Game.Nick = n; g.CoJoin(g.coopCode); } }
                if (g.pad) // the code can be typed with a gamepad too
                {
                    if (Event.current.type == EventType.Repaint) { digitAt.Clear(); for (int i = 0; i < 11; i++) digitAt.Add(C(i * 96.8f, 514, 92, 54)); }
                    for (int i = 0; i < 11; i++) if (Btn(C(i * 96.8f, 514, 92, 54), i < 10 ? ((i + 1) % 10).ToString() : "<", false, CS(26))) { g.coopCode = i < 10 ? Room.Clean(g.coopCode + (i + 1) % 10) : g.coopCode.Length > 0 ? g.coopCode.Substring(0, g.coopCode.Length - 1) : ""; g.sound.Play("click", .5f); }
                    Txt(C(0, 580, 1060, 34), g.coopWhy, CS(22), Art.Ui(0xffc46a), 1, TextAnchor.UpperCenter, true); return;
                }
                Txt(C(0, 522, 1060, 34), g.coopWhy, CS(22), Art.Ui(0xffc46a), 1, TextAnchor.UpperCenter, true); Txt(C(0, 562, 1060, 60), "You keep the souls, items and mastery you earn. A new map or difficulty opens only for players who had come that far.", CS(18), Dim, 0, TextAnchor.UpperCenter, true); return;
            }
            if (Btn(C(920, 14, 140, 54), "Leave", false, CS(23))) { g.CoLeave(); return; }
            if (r.Later) { if (Btn(C(764, 14, 140, 54), "Menu", false, CS(23))) { g.page = Page.None; return; } Txt(C(0, 250, 1060, 60), "Your friends are in the middle of a night", CS(34), Moon, 1, TextAnchor.UpperCenter); Txt(C(0, 312, 1060, 40), "You come in by yourself as soon as it ends", CS(22), Art.Ui(0xffc46a), 1, TextAnchor.UpperCenter); return; }
            if (r.state == Room.State.Opening || r.state == Room.State.Looking) { Txt(C(0, 270, 1060, 60), (r.host ? "Opening a group" : "Looking for the group " + r.code) + new string('.', 1 + (int)(Time.unscaledTime * 3) % 3), CS(34), Moon, 1, TextAnchor.UpperCenter); return; }
            var cb = C(0, 84, 330, 100); Fill(cb, Art.Ui(0x1c0f26)); Edge(cb, Art.Ui(0xffc46a)); Txt(C(0, 88, 330, 26), "The code for your friends", CS(17), Dim, 0, TextAnchor.UpperCenter); Txt(C(0, 106, 330, 76), string.Join(" ", r.code.ToCharArray()), CS(52), Art.Ui(0xffc46a), 1, TextAnchor.MiddleCenter);
            // what everybody can do between two nights, without leaving the group
            if (Btn(C(764, 14, 140, 54), "Menu", false, CS(23))) { g.page = Page.None; return; } bool can = false; for (int i = 0; i < UpgradeDef.All.Length; i++) can |= Pref.Up(i) < UpgradeDef.All[i].max && Pref.Souls >= UpgradeDef.All[i].Price(Pref.Up(i));
            if (Btn(C(876, 84, 184, 46), "Gear", false, CS(21))) { kind = -1; rollItem = null; g.CoVisit(Page.Gear); return; } if (Btn(C(876, 138, 184, 46), "Upgrades", false, CS(21))) { g.CoVisit(Page.Upgrades); return; } float gk = CK; Glint(CX + 1060 * gk, CY + 84 * gk, Bag.New(g.sel)); Glint(CX + 1060 * gk, CY + 138 * gk, can);
            // map and difficulty: the host decides
            var map = MapDef.All[r.map]; var lv = Abyss.Level(r.diff); void Line(float y, string v, Color c, Action<int> go) { if (go != null && Btn(C(350, y, 56, 46), "<", false, CS(25))) go(-1); var q = C(go != null ? 410 : 350, y, go != null ? 390 : 510, 46); Fill(q, new Color(Plum.r, Plum.g, Plum.b, .95f)); Txt(q, v, CS(21), c, 1, TextAnchor.MiddleCenter); if (go != null && Btn(C(804, y, 56, 46), ">", false, CS(25))) go(1); }
            Action<int> mp = null, df = null; if (r.host) { mp = s => { int m = Pref.Map; do m = (m + s + MapDef.All.Length) % MapDef.All.Length; while (!Pref.MapOpen(m)); if (m != Pref.Map) { Pref.Map = m; g.Scene(); } g.CoRules(); }; df = s => { Pref.Diff = Mathf.Clamp(r.diff + s, 0, Mathf.Max(0, Pref.Top(Pref.Map))); g.CoRules(); }; } Line(84, map.name, Moon, mp); Line(138, $"{lv.name}, souls x{lv.souls * map.souls:0.##}", Art.Ui(lv.color), df);
            for (int i = 0; i < Room.Max; i++)
            {
                float x = i % 2 * 536, y = 204 + i / 2 * 132; var b = C(x, y, 524, 120); if (i >= r.mates.Count) { Fill(b, new Color(Plum.r, Plum.g, Plum.b, .45f)); Edge(b, new Color(1, 1, 1, .1f)); Txt(b, "Free place", CS(21), new Color(Dim.r, Dim.g, Dim.b, .5f), 0, TextAnchor.MiddleCenter); continue; }
                var q = r.mates[i]; var D = ClassDef.All[(int)q.cls]; var c = Art.Ui(D.color); bool ok = q.ready || i == 0; Fill(b, Plum); Edge(b, q.me ? c : new Color(c.r, c.g, c.b, .5f)); Icon(C(x + 14, y + 18, 84, 84), "s_" + D.start.ToString().ToLower(), Color.white); Txt(C(x + 112, y + 10, 270, 36), q.name, CS(25), Moon, 1); Txt(C(x + 112, y + 44, 270, 34), D.name, CS(22), c, 1); Txt(C(x + 112, y + 76, 270, 30), Worn(q), CS(18), Dim);
                Txt(C(x + 330, y + 10, 180, 30), !q.Here && r.host ? "Away" : q.where > 0 && !q.me ? Where[Mathf.Min(4, (int)q.where)] : i == 0 ? "Host" : ok ? "Ready" : "Not ready yet", CS(19), ok ? Art.Ui(0x8ae08a) : Dim, 1, TextAnchor.UpperRight); if (q.me) { if (Btn(C(x + 392, y + 60, 56, 46), "<", false, CS(25))) g.CoHero(-1); if (Btn(C(x + 454, y + 60, 56, 46), ">", false, CS(25))) g.CoHero(1); }
            }
            string say; if (r.host) { bool all = r.AllReady; if (Btn(C(330, 484, 400, 78), "Start", all, CS(33))) { if (all) { g.CoStart(); return; } g.sound.Play("click", .3f); } say = r.Alone ? "Tell your friends the code. You need at least one of them." : all ? "Everyone is ready" : "Waiting until everyone is ready"; }
            else { if (Btn(C(330, 484, 400, 78), r.me.ready ? "Not yet" : "I am ready", !r.me.ready, CS(31))) g.CoReady(); say = r.Elsewhere ? "The others are still in the night" : r.Quiet > 6 ? "Waiting for the connection" : r.me.ready ? "Waiting for the host to start" : "Choose your hero and say when you are ready"; } Txt(C(0, 570, 1060, 34), say, CS(21), Art.Ui(0xffc46a), 1, TextAnchor.UpperCenter); Txt(C(0, 604, 1060, 30), "Orbs count for everyone. A fallen friend stands up again when you stay close.", CS(17), Dim, 0, TextAnchor.UpperCenter);
        }

        static string Worn(Mate q) { int n = 0, lv = 0; foreach (var i in q.load.gear) if (i != null) { n++; lv += i.lv; } return $"Mastery {q.load.mastery + 1}" + (n > 0 ? $", gear level {Mathf.RoundToInt(lv / 7f)}" : ""); }
        /// <summary>Friends during the night: names over their heads, arrows to those far away, and a small list.</summary>
        void Friends()
        {
            if (!g.Co || Event.current.type != EventType.Repaint) return; var s = g.sim; var H = s.H; bool ph = Phone.On; float right = ph ? W : 1920 + off.x / S; int row = 0; foreach (var q in s.seats)
            {
                if (q == s.mine) continue; var c = Color.Lerp(Art.Ui(q.H.D.color), Color.white, .5f); bool down = q.H.dead > 0; float w = ph ? 210 : 300, h = ph ? 40 : 54, x = right - w - (ph ? 16 : 30), y = (ph ? 150 : 222) + row++ * (h + 8); if (!q.left) { Fill(X(x, y, w, h), new Color(Deep.r, Deep.g, Deep.b, .72f)); Txt(X(x + 10, y + 1, w - 20, h * .6f), q.name, ph ? 17 : 23, c, 1); Txt(X(x + 10, y + 1, w - 20, h * .6f), q.away ? "Away" : down ? "Down" : "", ph ? 16 : 21, Art.Ui(0xffc46a), 1, TextAnchor.UpperRight); Bar(X(x + 10, y + h - (ph ? 13 : 17), w - 20, ph ? 7 : 10), down ? q.help : q.H.hp / q.H.max, down ? Art.Ui(0xffe0a0) : Art.Ui(0xd8505a), new Color(0, 0, 0, .6f)); } if (q.left) { row--; continue; }
                if (g.mode == Mode.Pause) continue; float dx = q.H.x - H.x, dz = q.H.z - H.z; var p = g.cam.WorldToScreenPoint(new Vector3(q.H.x, 2.9f, q.H.z)); bool seen = p.z > 0 && p.x > 0 && p.x < Screen.width && p.y > 0 && p.y < Screen.height; if (!seen) { Arrow(dx, dz, down && Mathf.Repeat(g.clock, .6f) < .3f ? Art.Ui(0xffe0a0) : c); continue; }
                Txt(new Rect(p.x - 120 * S, Screen.height - p.y - 34 * S, 240 * S, 28 * S), q.name, ph ? 17 : 21, c, 1, TextAnchor.LowerCenter); if (down) { var f = g.cam.WorldToScreenPoint(new Vector3(q.H.x, 0, q.H.z)); Txt(new Rect(f.x - 200 * S, Screen.height - f.y + 40 * S, 400 * S, 30 * S), q.help > 0 ? "Getting up" : "Stand here to help", ph ? 18 : 23, Art.Ui(0xffe0a0), 1, TextAnchor.UpperCenter); }
            }
            float M = ph ? W / 2 : 960; if (H.dead > 1 && !s.AllDown && s.won <= 0) { Txt(X(M - 400, ph ? 230 : 400, 800, 60), "You are down", ph ? 40 : 60, Moon, 2, TextAnchor.UpperCenter); Txt(X(M - 400, ph ? 284 : 474, 800, 40), s.mine.help > 0 ? "A friend is helping you up" : "A friend can bring you back by standing next to you", ph ? 20 : 27, Art.Ui(0xffe0a0), 0, TextAnchor.UpperCenter); if (s.mine.help > 0) Bar(X(M - 150, ph ? 320 : 522, 300, ph ? 10 : 14), s.mine.help, Art.Ui(0xffe0a0), new Color(0, 0, 0, .6f)); }
            string who = g.Waits; if (who != "" && g.mode != Mode.Pick) { var b = X(M - 330, ph ? 430 : 640, 660, ph ? 50 : 66); Fill(b, new Color(Deep.r, Deep.g, Deep.b, .92f)); Edge(b, Art.Ui(0x7fc8ff)); Txt(b, who + (who.Contains(",") ? " are choosing" : " is choosing"), ph ? 22 : 29, Moon, 1, TextAnchor.MiddleCenter); }
            if (!g.room.host && g.room.Quiet > 2.5f) Txt(X(M - 400, ph ? 130 : 210, 800, 40), "Waiting for the connection", ph ? 24 : 32, Art.Ui(0xffc46a), 1, TextAnchor.UpperCenter);
        }
        /// <summary>The seconds left to choose, and who else is still choosing.</summary>
        void PickClock()
        {
            if (!g.Co) return; float left = Mathf.Max(0, Room.CardTime - g.sim.mine.cardT); bool ph = Phone.On; float M = ph ? W / 2 : 960, y = ph ? 86 : 262, w = ph ? 420 : 620; Bar(X(M - w / 2, y, w, ph ? 6 : 9), left / Room.CardTime, left < 5 ? Art.Ui(0xff6a5a) : Art.Ui(0xffc46a), new Color(0, 0, 0, .6f)); Txt(X(M + w / 2 + 12, y - (ph ? 14 : 18), 80, 40), Mathf.CeilToInt(left).ToString(), ph ? 21 : 28, left < 5 ? Art.Ui(0xff6a5a) : Moon, 1);
        }
    }
}
