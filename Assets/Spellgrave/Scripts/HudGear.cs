using System.Collections.Generic;
using System;
using UnityEngine;

namespace Spellgrave
{
    public partial class Hud
    {
        public int slot, kind = -1; int rollAt = -1; (int a, float r) rolled; Item rollItem; public static int PeekRoll = -1;
        static Color QC(Q q, float a = 1) => Art.Ui(Gear.QCol[(int)q], a);
/// <summary>An item's painted tile. The frame shows its quality; a picture still in the dark is not found yet.</summary>
        void GearIcon(Rect r, int hero, int slot, int kind, bool owned = true, bool bright = false)
        {
            if (icons.TryGetValue($"gt_{hero}_{slot}_{kind}", out var t)) { Ink = owned ? Color.white : new Color(.2f, .17f, .25f, .95f); GUI.DrawTexture(r, t, ScaleMode.ScaleToFit, true); Ink = Color.white; } if (bright) Edge(new Rect(r.x - 4 * S, r.y - 4 * S, r.width + 8 * S, r.height + 8 * S), Moon);
        }
        /// <summary>"gear:hero:slot:kind" or the name of an icon.</summary>
        void NewsIcon(Rect r, string n, Color c) { if (n.StartsWith("gear:")) { var p = n.Split(':'); GearIcon(r, int.Parse(p[1]), int.Parse(p[2]), int.Parse(p[3])); } else Icon(r, n, c); }

        /// <summary>What a boss drops on the difficulty that is chosen now.</summary>
        static string Odds { get { int d = Mathf.Min(Pref.Diff, Mathf.Max(0, Pref.Top(Pref.Map))); var (l, e, r) = Gear.Chance(0, d); return $"Bosses on {Abyss.Level(d).name}: " + (l > 0 ? $"{l:0.#}% Legendary, " : "") + $"{e:0.#}% Epic, {r:0.#}% Rare"; } }
        void GearPage() { var o = off; GearAll(); off = o; }
        void GearAll()
        {
            int c = g.sel; var d = ClassDef.All[c]; var own = Bag.Of(c); int worn = Bag.WornKind(c, slot); if (kind < 0) kind = worn >= 0 ? worn : 0; var col = Art.Ui(d.color); Bag.Seen(c);
            Ink = new Color(.07f, .03f, .1f, .55f); GUI.DrawTexture(new Rect(X(700, 0, 0, 0).x, 0, Screen.width, Screen.height), Texture2D.whiteTexture); Ink = Color.white;
            Txt(X(60, 30, 640, 100), d.name, 84, col, 2); Txt(X(64, 132, 600, 34), $"{Bag.Count(c)} of {Gear.Total} items found", 25, Moon); if (Btn(X(60, 940, 64, 64), "<", false, 34)) { Turn(-1); return; } if (Btn(X(134, 940, 64, 64), ">", false, 34)) { Turn(1); return; } Txt(X(214, 940, 300, 64), "Other heroes", 23, Dim, 0, TextAnchor.MiddleLeft);
            SoulsAt(740, 38, Pref.Souls, 40); Icon(X(1030, 40, 44, 44), "i_dust", Art.Ui(0x9fe0c0)); string du = Pref.All ? "∞" : Bag.Dust(c).ToString(); Txt(X(1084, 34, 90, 52), du, 40, Moon, 1); Txt(X(1092 + 26 * du.Length, 48, 260, 40), "Gravedust", 24, Dim); if (Btn(X(1680, 34, 180, 60), "Back", true, 28)) { g.page = Page.None; return; }
            for (int s = 0; s < 7; s++) { float x = 740 + s * 161; var r = X(x, 112, 150, 158); bool on = s == slot, hv = Over(r); int k = Bag.WornKind(c, s); Fill(r, on ? Art.Ui(0x5a3468) : hv ? Art.Ui(0x44265a) : new Color(Plum.r, Plum.g, Plum.b, .95f)); if (on) Edge(r, Moon); if (k >= 0) { GearIcon(X(x + 25, 122, 100, 100), c, s, k); Txt(X(x + 25, 187, 89, 30), own[s * Gear.Wide + k].lv.ToString(), 21, Moon, 1, TextAnchor.LowerRight); } else { GearIcon(X(x + 25, 122, 100, 100), c, s, 0, false); } Txt(X(x, 228, 150, 36), Gear.SlotName[s], 22, on ? Moon : Dim, 1, TextAnchor.MiddleCenter); if (Hit(r)) { slot = s; int w = Bag.WornKind(c, s); if (w >= 0) kind = w; rollItem = null; g.sound.Play("click", .6f); } }
            int[] ord = Gear.Order; float kw = Mathf.Min(141, 1131f / ord.Length), ks = kw - (kw < 80 ? 6 : 12); for (int j = 0; j < ord.Length; j++) { int k = ord[j]; float x = 740 + j * kw; var r = X(x, 290, ks, ks); var it = own[slot * Gear.Wide + k]; GearIcon(r, c, slot, k, it != null, k == kind); if (it != null) Txt(X(x, 290 + ks - 32, ks - 6, 30), it.lv.ToString(), 20, Moon, 1, TextAnchor.LowerRight); if (worn == k) { var b = X(x + ks / 2 - 30, 288 + ks, 60, 22); Fill(b, Art.Ui(0x5ac06a)); Txt(b, "Worn", 18, Deep, 1, TextAnchor.MiddleCenter, false, false); } if (Hit(r)) { kind = k; rollItem = null; g.sound.Play("click", .5f); } }
            Outfits(c); Compare(c, own[slot * Gear.Wide + kind]);
            off.y -= 58 * S; // the row of items is lower than it once was
            Item sel = own[slot * Gear.Wide + kind]; var q = Item.Quality(kind); var p = X(740, 446, 640, 648); Fill(p, new Color(Deep.r, Deep.g, Deep.b, .95f)); Edge(p, QC(q, .8f)); GearIcon(X(764, 468, 104, 104), c, slot, kind, sel != null); Txt(X(888, 462, 480, 44), Gear.Name((Cls)c, (Slot)slot, kind), 33, QC(q), 1); Txt(X(888, 504, 480, 34), q + " " + Gear.SlotName[slot].ToLower() + (sel != null ? $", level {sel.lv} of 50" : ", not found yet"), 23, Dim);
            float y = 590; if (sel == null)
            {
                var ghost = new Item { hero = (Cls)c, slot = (Slot)slot, kind = kind }; Txt(X(766, y, 590, 60), "At level 50: " + ghost.MainText(50), 23, Moon, 0, TextAnchor.UpperLeft, true); y += 66; Txt(X(766, y, 590, 34), $"{(int)q + 1} random {(q == Q.Common ? "bonus" : "bonuses")}", 23, Dim); y += 44; if (ghost.Power != null) { Txt(X(766, y, 590, 60), ghost.Power.text, 23, QC(q), 1, TextAnchor.UpperLeft, true); y += 70; }
                Txt(X(766, y, 590, 90), "Bosses drop two items, mini-bosses one, and cursed chests sometimes one, always for the hero you play." + (q == Q.Legendary ? $" Legendary items drop from Oblivion on, and one is certain after {Gear.Pity} wins there without one." : "") + "\n" + Odds, 21, Dim, 0, TextAnchor.UpperLeft, true);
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
                if (sel.lv < 50) { int one = Item.Cost(sel.lv), to = Pref.All ? 50 : Mathf.Min(50, sel.lv + 10), ten = Item.CostTo(sel.lv, to); Txt(X(766, 992, 590, 30), $"Level {to}: " + sel.MainText(to), 20, Dim); void Up(float x, float w, string t, int n, int price) { var r = X(x, 1024, w, 54); if (Pref.Souls >= price) { if (Btn(r, $"{t}: {price:N0} souls", true, 23) && Bag.Raise(sel, n)) g.sound.Play("chime", .6f); } else { Fill(r, new Color(0, 0, 0, .4f)); Txt(r, $"{t}: {price:N0} souls", 23, Dim, 1, TextAnchor.MiddleCenter); } } Up(766, 280, "1 level", 1, one); Up(1058, 300, $"{to - sel.lv} levels", to - sel.lv, ten); }
                else Txt(X(766, 1024, 590, 54), "Highest level", 26, QC(q), 1, TextAnchor.MiddleCenter);
            }
            // the set this item belongs to
            var sr = X(1396, 446, 464, 648); Fill(sr, new Color(Deep.r, Deep.g, Deep.b, .95f)); if (kind < 2) { Edge(sr, new Color(1, 1, 1, .15f)); Txt(X(1420, 462, 420, 44), "No set", 30, Moon, 1); Txt(X(1420, 512, 420, 200), "Epic and Legendary items belong to sets. Wear several of the same set for its bonuses.", 23, Dim, 0, TextAnchor.UpperLeft, true); return; }
            var st = Gear.Sets[c][kind - 2]; int have = 0, on2 = 0; for (int s = 0; s < 7; s++) { if (own[s * Gear.Wide + kind] != null) have++; if (Bag.WornKind(c, s) == kind) on2++; } Edge(sr, Art.Ui(st.color, .8f)); Txt(X(1420, 460, 424, 44), st.name, 33, Art.Ui(st.color), 1); Txt(X(1420, 502, 420, 32), $"{have} of 7 found, {on2} worn", 23, Dim);
            for (int s = 0; s < 7; s++) GearIcon(X(1420 + s * 60, 542, 54, 54), c, s, kind, own[s * Gear.Wide + kind] != null, Bag.WornKind(c, s) == kind);
            float yy = 612; void Line(string left, string icon, string head, string s, bool lit, Color c) { var q1 = lit ? Moon : Dim; if (icon != null) { Icon(X(1416, yy + 2, 50, 50), icon, Color.white); if (!lit) Fill(X(1416, yy + 2, 50, 50), new Color(Deep.r, Deep.g, Deep.b, .45f)); } else { Fill(X(1420, yy + 2, 40, 32), lit ? new Color(.2f, .42f, .22f, .9f) : new Color(1, 1, 1, .07f)); Txt(X(1420, yy + 2, 40, 32), left, 22, lit ? c : Dim, 1, TextAnchor.MiddleCenter); } float y0 = yy; if (head != null) { Txt(X(1476, yy, 372, 28), head, 22, lit ? c : Dim, 1); yy += 28; } yy = Mathf.Max(yy + Para(1476, yy, 370, s, 19, q1) + 10, y0 + (icon != null ? 64 : 44)); }
            var gr = Art.Ui(0x8ae08a); void Boosts() { bool lit = on2 >= st.BoostAt; foreach (var (bi, bn, bt) in st.Boosts()) Line(null, bi, $"{st.BoostAt} pieces: {bn}", bt, lit, Art.Ui(0xffc46a)); }
            if (st.legend)
            {
                // the powers of the seven pieces first, because they work from the first piece on; the letters shrink until everything fits
                int fs = 20; float All(int f, bool draw)
                {
                    float ly = 606; if (draw) Txt(X(1420, ly, 424, 28), "Each piece has a power of its own", 21, QC(Q.Legendary), 1); ly += 29; for (int s = 0; s < 7; s++) { bool lit = Bag.WornKind(c, s) == kind; if (draw) { Txt(X(1420, ly, 100, 28), Gear.SlotName[s], f - 1, lit ? gr : Dim, 1); Para(1522, ly, 322, st.own[s].text, f, lit ? Moon : Dim); } ly += Tall(322, st.own[s].text, f) + 4; }
                    ly += 8; bool full = on2 >= 7; if (draw) Txt(X(1420, ly, 424, 28), "All 7 pieces", 21, full ? gr : Dim, 1); ly += 28; if (draw) Para(1420, ly, 424, st.perks[0].text, f, full ? Moon : Dim); ly += Tall(424, st.perks[0].text, f) + 7; if (st.lift > 0) { if (draw) Para(1420, ly - 3, 424, Gear.Lift(st), f, full ? Moon : Dim); ly += Tall(424, Gear.Lift(st), f) + 5; }
                    foreach (var (bi, bn, bt) in st.Boosts()) { if (draw) { Icon(X(1420, ly + 2, 44, 44), bi, Color.white); if (!full) Fill(X(1420, ly + 2, 44, 44), new Color(Deep.r, Deep.g, Deep.b, .45f)); Txt(X(1474, ly, 370, 26), "Boosts " + bn, f, full ? Art.Ui(0xffc46a) : Dim, 1); Para(1474, ly + f + 5, 370, bt, f - 1, full ? Moon : Dim); } ly += Mathf.Max(50, f + 5 + Tall(370, bt, f - 1)) + 6; }
                    return ly;
                }
                while (fs > 14 && All(fs, false) > 1050) fs--; All(fs, true);
            }
            else for (int i = 0; i < st.perks.Length; i++) { int need = Gear.Needs(st, i); Line(need.ToString(), null, null, st.perks[i].text, on2 >= need, gr); if (need == st.BoostAt) Boosts(); }
            if (!st.legend) { int legs = 0; foreach (var w in Bag.Worn(c)) if (w != null && w.q == Q.Legendary) legs++; Line("7", null, null, Gear.Full, on2 >= 7, gr); Line("6", null, "With one Legendary piece", Gear.Bond, on2 >= 6 && legs > 0, QC(Q.Legendary)); }
            Txt(X(1420, 1052, 424, 34), st.legend ? "Every map, better chances on higher difficulties" : st.map >= 0 ? "Drops more often in " + MapDef.All[st.map].name : "Drops on every map", 21, Art.Ui(0xffc46a), 0, TextAnchor.UpperLeft, true);
        }
/// <summary>Three saved gear setups per hero, in the bottom left.</summary>
        void Outfits(int c) { if (Bag.Count(c) == 0) return; Fill(X(44, 780, 376, 156), new Color(Deep.r, Deep.g, Deep.b, .88f)); Txt(X(64, 792, 350, 30), "Saved gear", 22, Moon, 1); Txt(X(64, 824, 350, 30), "Three setups. Switch with one click.", 20, Dim); int on = Bag.Outfit(c); for (int i = 0; i < Bag.Outfits; i++) if (Btn(X(60 + i * 74, 868, 64, 54), (i + 1).ToString(), on == i, 26) && on != i) { Bag.Change(c, i); int w = Bag.WornKind(c, slot); if (w >= 0) kind = w; rollItem = null; g.Dress(); } }
        static readonly (string n, Func<Stats, float> v, bool less, string f)[] Sheet = { ("Damage", s => 1 + s.power, false, "%"), ("Attack speed", s => 1 / s.haste, false, "%"), ("Critical chance", s => s.crit * 100, false, "p"), ("Critical damage", s => s.critD * 100, false, "p"), ("Health", s => s.hp, false, "n"), ("Damage taken", s => s.taken, true, "%"), ("Area", s => s.area, false, "%"), ("Speed", s => s.speed, false, "%"), ("Dash wait", s => s.dash, true, "%"), ("Healing a second", s => s.regen, false, "d"), ("Life from hits", s => s.leech * 100, false, "d"), ("Lasting effects", s => s.dur, false, "%"), ("Experience", s => s.xp, false, "%"), ("Souls", s => s.souls, false, "%") };
        /// <summary>What changes if you wear the item you are looking at, set bonuses included.</summary>
        void Compare(int c, Item it)
        {
            var l = Diff(c, it); if (l.Count == 0) return; int show = Mathf.Min(l.Count, 13); var r = X(40, 186, 316, 58 + show * 35); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .9f)); Edge(r, new Color(1, 1, 1, .25f)); Txt(X(58, 194, 290, 34), "If you wear this", 24, Moon, 1); for (int i = 0; i < show; i++) Txt(X(58, 232 + i * 35, 294, 34), l[i].Item1, 21, l[i].Item2 ? Art.Ui(0x8ae08a) : Art.Ui(0xff8a7a), 1);
        }
        List<(string, bool)> Diff(int c, Item it)
        {
            var l = new List<(string, bool)>(); if (it == null || Bag.WornKind(c, slot) == it.kind) return l; var a = Bag.Worn(c); var b = (Item[])a.Clone(); b[slot] = it; Stats A = new Stats(), B = new Stats(); Gear.Add(A, a); Gear.Add(B, b); var inv = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var q in Sheet) { float x = q.v(A), y = q.v(B), d = q.f == "%" ? (y / x - 1) * 100 : y - x; if (Mathf.Abs(d) < (q.f == "d" ? .008f : .08f)) continue; l.Add(($"{q.n} {(d > 0 ? "+" : "-")}{Mathf.Abs(d).ToString(q.f == "d" ? "0.##" : "0.#", inv)}{(q.f == "%" || q.f == "p" ? "%" : "")}", d > 0 != q.less)); }
            void Sets(Item[] w, Item[] other, bool good) { foreach (var i in w) { if (i == null || i.Set == null) continue; int n = 0, m = 0, first = -1; for (int s = 0; s < 7; s++) { if (w[s] != null && w[s].kind == i.kind) { n++; if (first < 0) first = s; } if (other[s] != null && other[s].kind == i.kind) m++; } if (first != (int)i.slot) continue; for (int p = 0; p < i.Set.perks.Length; p++) if (n >= Gear.Needs(i.Set, p) && m < Gear.Needs(i.Set, p)) l.Add(($"{(good ? "Gains" : "Loses")} {i.Set.name} ({Gear.Needs(i.Set, p)})", good)); } } Sets(b, a, true); Sets(a, b, false);
            return l;
        }
        public void Turn(int s) { int i = g.sel; do i = (i + s + ClassDef.All.Length) % ClassDef.All.Length; while (!Game.Unlocked((Cls)i)); g.Select(i); kind = -1; rollItem = null; }

        /// <summary>Items found in this run, on the left for a few seconds.</summary>
        void Loot(float left)
        {
            float y = 170; foreach (var l in g.finds) { if (l.t <= 0) continue; float a = Mathf.Clamp01(l.t / .6f); var q = l.item.q; var r = X(left + 26, y, 440, 84); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .9f * a)); if (a > .5f) { Edge(r, QC(q)); GearIcon(X(left + 36, y + 9, 66, 66), (int)l.item.hero, (int)l.item.slot, l.item.kind); Txt(X(left + 116, y + 10, 340, 34), l.item.Name, 24, QC(q), 1); Txt(X(left + 116, y + 42, 340, 30), l.dust > 0 ? $"Owned already: +{l.dust} Gravedust" : "New " + q + " item", 20, Moon); } y += 94; }
        }
        void Tip() { var t = g.tips; if (t.left <= 0) return; float a = Mathf.Clamp01(t.left / .5f) * Mathf.Clamp01((8 - t.left) / .3f); var r = X(560, 724, 800, 92); Fill(r, new Color(Deep.r, Deep.g, Deep.b, .92f * a)); if (a > .6f) { Edge(r, Art.Ui(0x7fc8ff)); Txt(X(590, 728, 740, 84), t.text, 27, Moon, 0, TextAnchor.MiddleCenter, true); } }
    }
}
