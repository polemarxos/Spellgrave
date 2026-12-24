using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    public partial class Hud
    {
        public int slot, kind = -1; int rollAt = -1; (int a, float r) rolled; Item rollItem; public static int PeekRoll = -1;
        static Color QC(Q q, float a = 1) => Art.Ui(Gear.QCol[(int)q], a);
        static string Pic(int hero, int slot, int kind) => slot == 0 && kind > 1 ? $"g_{hero}_0_d" : slot < 5 ? $"g_{hero}_{slot}" : slot == 5 ? "g_ring_" + kind % 3 : "g_amulet_" + kind % 3;
        static int SetCol(int hero, int kind) => kind < 2 ? kind == 0 ? 0x8a8494 : 0x4a86d0 : Gear.Sets[hero][kind - 2].color;
        /// <summary>An item's picture: its set's colour behind, its quality around it.</summary>
        void GearIcon(Rect r, int hero, int slot, int kind, bool owned = true, bool bright = false)
        {
            var q = Item.Quality(kind); var c = Art.Ui(SetCol(hero, kind)); Fill(r, owned ? new Color(c.r * .34f + .04f, c.g * .34f + .03f, c.b * .34f + .05f, 1) : new Color(.08f, .05f, .11f, 1)); float p = r.width * .09f; var i = new Rect(r.x + p, r.y + p, r.width - p * 2, r.height - p * 2); if (icons.TryGetValue(Pic(hero, slot, kind), out var t)) { var w = Color.Lerp(Color.white, c, kind < 2 ? 0 : slot == 0 ? .8f : .28f); GUI.color = owned ? w : new Color(0, 0, 0, .55f); GUI.DrawTexture(i, t, ScaleMode.ScaleToFit, true); GUI.color = Color.white; }
            Edge(r, owned ? QC(q) : QC(q, .4f)); if (bright) { Edge(new Rect(r.x - 4 * S, r.y - 4 * S, r.width + 8 * S, r.height + 8 * S), Moon); }
        }
        /// <summary>"gear:hero:slot:kind" or the name of an icon.</summary>
        void NewsIcon(Rect r, string n, Color c) { if (n.StartsWith("gear:")) { var p = n.Split(':'); GearIcon(r, int.Parse(p[1]), int.Parse(p[2]), int.Parse(p[3])); } else Icon(r, n, c); }

        void GearPage()
        {
            int c = g.sel; var d = ClassDef.All[c]; var own = Bag.Of(c); int worn = Bag.WornKind(c, slot); if (kind < 0) kind = worn >= 0 ? worn : 0; var col = Art.Ui(d.color); Bag.Seen(c);
            GUI.color = new Color(.07f, .03f, .1f, .55f); GUI.DrawTexture(new Rect(X(700, 0, 0, 0).x, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            Txt(X(60, 30, 640, 100), d.name, 84, col, 2); Txt(X(64, 132, 600, 34), $"{Bag.Count(c)} of 56 items found", 25, Moon); if (Btn(X(60, 940, 64, 64), "<", false, 34)) { Turn(-1); return; } if (Btn(X(134, 940, 64, 64), ">", false, 34)) { Turn(1); return; } Txt(X(214, 940, 300, 64), "Other heroes", 23, Dim, 0, TextAnchor.MiddleLeft);
            SoulsAt(740, 38, Pref.Souls, 40); Icon(X(1030, 40, 44, 44), "p_leech", Art.Ui(0x9fe0c0)); Txt(X(1084, 34, 90, 52), Bag.Dust(c).ToString(), 40, Moon, 1); Txt(X(1084 + 26 * Bag.Dust(c).ToString().Length, 48, 260, 40), "Gravedust", 24, Dim); if (Btn(X(1680, 34, 180, 60), "Back", true, 28)) { g.page = Page.None; return; }
            for (int s = 0; s < 7; s++) { float x = 740 + s * 161; var r = X(x, 112, 150, 158); bool on = s == slot, hv = r.Contains(Event.current.mousePosition); int k = Bag.WornKind(c, s); Fill(r, on ? Art.Ui(0x5a3468) : hv ? Art.Ui(0x44265a) : new Color(Plum.r, Plum.g, Plum.b, .95f)); if (on) Edge(r, Moon); if (k >= 0) { GearIcon(X(x + 25, 122, 100, 100), c, s, k); Txt(X(x + 25, 192, 94, 30), own[s * 8 + k].lv.ToString(), 21, Moon, 1, TextAnchor.LowerRight); } else { GearIcon(X(x + 25, 122, 100, 100), c, s, 0, false); } Txt(X(x, 228, 150, 36), Gear.SlotName[s], 22, on ? Moon : Dim, 1, TextAnchor.MiddleCenter); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { slot = s; int w = Bag.WornKind(c, s); if (w >= 0) kind = w; rollItem = null; g.sound.Play("click", .6f); } }
            for (int k = 0; k < 8; k++) { float x = 740 + k * 141; var r = X(x, 290, 126, 126); var it = own[slot * 8 + k]; GearIcon(r, c, slot, k, it != null, k == kind); if (it != null) Txt(X(x, 384, 118, 30), it.lv.ToString(), 22, Moon, 1, TextAnchor.LowerRight); if (worn == k) { var b = X(x + 30, 408, 66, 24); Fill(b, Art.Ui(0x5ac06a)); Txt(b, "Worn", 18, Deep, 1, TextAnchor.MiddleCenter, false, false); } if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { kind = k; rollItem = null; g.sound.Play("click", .5f); } }
            Item sel = own[slot * 8 + kind]; var q = Item.Quality(kind); var p = X(740, 446, 640, 590); Fill(p, new Color(Deep.r, Deep.g, Deep.b, .95f)); Edge(p, QC(q, .8f)); GearIcon(X(764, 468, 104, 104), c, slot, kind, sel != null); Txt(X(888, 462, 480, 44), Gear.Name((Cls)c, (Slot)slot, kind), 33, QC(q), 1); Txt(X(888, 504, 480, 34), q + " " + Gear.SlotName[slot].ToLower() + (sel != null ? $", level {sel.lv} of 50" : ", not found yet"), 23, Dim);
            float y = 590; if (sel == null)
            {
                var ghost = new Item { hero = (Cls)c, slot = (Slot)slot, kind = kind }; Txt(X(766, y, 590, 60), "At level 50: " + ghost.MainText(50), 23, Moon, 0, TextAnchor.UpperLeft, true); y += 66; Txt(X(766, y, 590, 34), $"{(int)q + 1} random {(q == Q.Common ? "bonus" : "bonuses")}", 23, Dim); y += 44; if (ghost.Power != null) { Txt(X(766, y, 590, 60), ghost.Power.text, 23, QC(q), 1, TextAnchor.UpperLeft, true); y += 70; }
                Txt(X(766, y, 590, 90), "Bosses drop two items, mini-bosses one, and cursed chests sometimes one, always for the hero you play." + (q == Q.Legendary ? $" A Legendary is certain after {Gear.Pity} boss wins without one." : ""), 21, Dim, 0, TextAnchor.UpperLeft, true);
            }
            else
            {
                if (Btn(X(888, 540, 150, 40), worn == kind ? "Take off" : "Wear", worn != kind, 22)) { Bag.Wear(c, slot, worn == kind ? -1 : kind); g.Dress(); g.sound.Play("chain_creak", .5f); }
                Txt(X(766, y, 590, 60), sel.MainText(), 25, Moon, 1, TextAnchor.UpperLeft, true); y += 62; if (sel.Power != null) { Txt(X(766, y, 590, 60), sel.Power.text, 23, QC(q), 1, TextAnchor.UpperLeft, true); y += 62; }
                if (PeekRoll >= 0) { rollItem = sel; rollAt = PeekRoll; rolled = (2, .8f); PeekRoll = -1; }
                for (int i = 0; i < sel.bonus.Count; i++)
                {
                    var b = sel.bonus[i]; var A = AffixDef.All[b.a]; if (rollItem == sel && rollAt == i) { var rr = X(758, y - 4, 606, 78); Fill(rr, Art.Ui(0x3a2450)); Txt(X(770, y, 400, 34), "Now: " + A.Show(b.r), 22, Dim); Txt(X(770, y + 34, 400, 34), "New: " + AffixDef.All[rolled.a].Show(rolled.r), 23, Art.Ui(0x9fe0c0), 1); if (Btn(X(1156, y + 14, 98, 42), "Keep", false, 21)) rollItem = null; if (Btn(X(1260, y + 14, 98, 42), "Take", true, 21)) { Bag.Take(sel, i, rolled); rollItem = null; g.sound.Play("chime", .5f); } y += 84; continue; }
                    Txt(X(770, y, 440, 40), A.Show(b.r), 23, Moon, 0, TextAnchor.MiddleLeft); bool can = Bag.CanRoll(sel) && rollItem == null; var br = X(1222, y + 2, 136, 36); if (can) { if (Btn(br, "Reroll: " + ((int)q + 1), false, 20)) { rolled = Bag.Roll(sel, i); rollItem = sel; rollAt = i; g.sound.Play("whoosh_light", .6f); } } else Txt(br, "Reroll: " + ((int)q + 1), 20, new Color(Dim.r, Dim.g, Dim.b, .45f), 0, TextAnchor.MiddleCenter); y += 43;
                }
                if (sel.lv < 50) { int one = Item.Cost(sel.lv), to = Mathf.Min(50, sel.lv + 10), ten = Item.CostTo(sel.lv, to); Txt(X(766, 934, 590, 30), $"Level {to}: " + sel.MainText(to), 20, Dim); void Up(float x, float w, string t, int n, int price) { var r = X(x, 966, w, 54); if (Pref.Souls >= price) { if (Btn(r, $"{t}: {price:N0} souls", true, 23) && Bag.Raise(sel, n)) g.sound.Play("chime", .6f); } else { Fill(r, new Color(0, 0, 0, .4f)); Txt(r, $"{t}: {price:N0} souls", 23, Dim, 1, TextAnchor.MiddleCenter); } } Up(766, 280, "1 level", 1, one); Up(1058, 300, $"{to - sel.lv} levels", 10, ten); }
                else Txt(X(766, 966, 590, 54), "Highest level", 26, QC(q), 1, TextAnchor.MiddleCenter);
            }
            // the set this item belongs to
            var sr = X(1396, 446, 464, 590); Fill(sr, new Color(Deep.r, Deep.g, Deep.b, .95f)); if (kind < 2) { Edge(sr, new Color(1, 1, 1, .15f)); Txt(X(1420, 462, 420, 44), "No set", 30, Moon, 1); Txt(X(1420, 512, 420, 200), "Epic and Legendary items belong to sets. Wear several of the same set for its bonuses.", 23, Dim, 0, TextAnchor.UpperLeft, true); return; }
            var st = Gear.Sets[c][kind - 2]; int have = 0, on2 = 0; for (int s = 0; s < 7; s++) { if (own[s * 8 + kind] != null) have++; if (Bag.WornKind(c, s) == kind) on2++; } Edge(sr, Art.Ui(st.color, .8f)); Txt(X(1420, 460, 424, 44), st.name, 33, Art.Ui(st.color), 1); Txt(X(1420, 502, 420, 32), $"{have} of 7 found, {on2} worn", 23, Dim);
            for (int s = 0; s < 7; s++) GearIcon(X(1420 + s * 60, 542, 54, 54), c, s, kind, own[s * 8 + kind] != null, Bag.WornKind(c, s) == kind);
            float yy = 618; for (int i = 0; i < st.perks.Length; i++) { int need = Gear.Needs(st, i); bool lit = on2 >= need; Txt(X(1420, yy, 420, 32), need == 7 ? "All 7 pieces" : need + " pieces", 22, lit ? Art.Ui(0x8ae08a) : Dim, 1); Txt(X(1420, yy + 28, 420, 80), st.perks[i].text, 23, lit ? Moon : new Color(Dim.r, Dim.g, Dim.b, .75f), 0, TextAnchor.UpperLeft, true); yy += 102; }
            Txt(X(1420, 966, 424, 60), st.legend ? "Every map, better chances on higher difficulties" : st.map >= 0 ? "Drops more often in " + MapDef.All[st.map].name : "Drops on every map", 21, Art.Ui(0xffc46a), 0, TextAnchor.UpperLeft, true);
        }
        void Turn(int s) { int i = g.sel; do i = (i + s + 8) % 8; while (!Game.Unlocked((Cls)i)); g.Select(i); kind = -1; rollItem = null; }

        /// <summary>Items found in this run, on the left for a few seconds.</summary>
        void Loot(float left)
        {
            float y = 170; foreach (var l in g.finds) { if (l.t <= 0) continue; float a = Mathf.Clamp01(l.t / .6f); var q = l.item.q; var r = X(left + 26, y, 440, 84); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .9f * a)); if (a > .5f) { Edge(r, QC(q)); GearIcon(X(left + 36, y + 9, 66, 66), (int)l.item.hero, (int)l.item.slot, l.item.kind); Txt(X(left + 116, y + 10, 340, 34), l.item.Name, 24, QC(q), 1); Txt(X(left + 116, y + 42, 340, 30), l.dust > 0 ? $"Owned already: +{l.dust} Gravedust" : "New " + q + " item", 20, Moon); } y += 94; }
        }
        void Tip() { var t = g.tips; if (t.left <= 0) return; float a = Mathf.Clamp01(t.left / .5f) * Mathf.Clamp01((8 - t.left) / .3f); var r = X(560, 770, 800, 92); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .92f * a)); if (a > .6f) { Edge(r, Art.Ui(0x7fc8ff)); Txt(X(590, 774, 740, 84), t.text, 27, Moon, 0, TextAnchor.MiddleCenter, true); } }
    }
}
