using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The gear a player owns, per hero, kept between runs.</summary>
    public static class Bag
    {
        static readonly Dictionary<int, Item[]> own = new Dictionary<int, Item[]>(); static readonly System.Random rng = new System.Random();
        /// <summary>56 places: slot * 8 + kind.</summary>
        public static Item[] Of(int c) { if (own.TryGetValue(c, out var a)) return a; a = new Item[56]; foreach (var t in PlayerPrefs.GetString("gear" + c, "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) { var i = Item.Load((Cls)c, t); if (i != null) a[(int)i.slot * 8 + i.kind] = i; } return own[c] = a; }
        public static void Forget() => own.Clear();
        static void Keep(int c) { var l = new List<string>(); foreach (var i in Of(c)) if (i != null) l.Add(i.Save()); PlayerPrefs.SetString("gear" + c, string.Join(";", l)); PlayerPrefs.Save(); }
        public static int Dust(int c) => PlayerPrefs.GetInt("dust" + c, 0); static void Dust(int c, int v) => PlayerPrefs.SetInt("dust" + c, v);
        public static int WornKind(int c, int slot) { int k = PlayerPrefs.GetInt("worn" + c + "_" + slot, -1); return k >= 0 && k < 8 && Of(c)[slot * 8 + k] != null ? k : -1; }
        public static void Wear(int c, int slot, int kind) { PlayerPrefs.SetInt("worn" + c + "_" + slot, kind); PlayerPrefs.Save(); }
        public static Item[] Worn(int c) { var o = new Item[7]; for (int s = 0; s < 7; s++) { int k = WornKind(c, s); if (k >= 0) o[s] = Of(c)[s * 8 + k]; } return o; }
        public static int Count(int c) { int n = 0; foreach (var i in Of(c)) if (i != null) n++; return n; } public static bool New(int c) => PlayerPrefs.GetInt("gnew" + c, 0) == 1; public static void Seen(int c) => PlayerPrefs.SetInt("gnew" + c, 0);
        public static bool Raise(Item i, int levels) { int to = Mathf.Min(50, i.lv + levels), p = Item.CostTo(i.lv, to); if (to == i.lv || Pref.Souls < p) return false; Pref.Souls -= p; i.lv = to; Keep((int)i.hero); return true; }
        public static bool CanRoll(Item i) => Dust((int)i.hero) >= (int)i.q + 1;
        /// <summary>Pays the dust and shows a new bonus. Nothing changes until it is taken.</summary>
        public static (int a, float r) Roll(Item i, int at) { Dust((int)i.hero, Dust((int)i.hero) - (int)i.q - 1); i.rolls++; Keep((int)i.hero); return i.Roll(rng, at); }
        public static void Take(Item i, int at, (int a, float r) b) { i.bonus[at] = b; Keep((int)i.hero); }
        /// <summary>A drop. src: 0 first item of a boss, 3 his second, 1 mini-boss, 2 chest. Items owned already become Gravedust.</summary>
        public static (Item item, int dust) Drop(Cls hero, int src, int map, int diff)
        {
            int c = (int)hero; var a = Of(c); var q = Gear.Quality(rng, src == 3 ? 0 : src, diff); int pity = PlayerPrefs.GetInt("pity" + c, 0) + (src == 0 ? 1 : 0); if (src == 0 && pity >= Gear.Pity) q = Q.Legendary; PlayerPrefs.SetInt("pity" + c, q == Q.Legendary ? 0 : pity);
            var (s, k) = Gear.Pick(rng, hero, q, map, i => a[i] != null); int at = (int)s * 8 + k; if (a[at] != null) { int d = (int)q + 1; Dust(c, Dust(c) + d); PlayerPrefs.Save(); return (a[at], d); }
            a[at] = Item.Make(hero, s, k, rng); PlayerPrefs.SetInt("gnew" + c, 1); Keep(c); if (WornKind(c, (int)s) < 0) Wear(c, (int)s, k); return (a[at], 0);
        }
    }

    /// <summary>Short hints for the first runs. Each one is shown once.</summary>
    public class Tips
    {
        static readonly string[] All = { "Move with W A S D or the left stick. Your skills attack by themselves.", "Space bar or A on a gamepad: dash through danger. Nothing can hurt you while you dash.", "Pick up the gems. They bring new levels, and every level lets you choose a card.", "The golden arrow leads to an event. Finish it for souls and healing.", "Raise both skills of a pair to level 3 and they fuse. Pause with Escape to see the pairs.", "A mini-boss carries a chest with a relic. His red marks on the ground show where he will strike.", "The chest is yours. You choose one of three relics, and it lasts for this run.", "You found gear! It is yours forever. Look at it under Gear in the main menu." };
        int done => PlayerPrefs.GetInt("tips", 0); public static bool On { get => PlayerPrefs.GetInt("tipsoff", 0) == 0; set { PlayerPrefs.SetInt("tipsoff", value ? 0 : 1); if (value) PlayerPrefs.SetInt("tips", 0); } } public string text; public float left;
        void Show(int i) { if (left > 0 || (done & 1 << i) != 0) return; PlayerPrefs.SetInt("tips", done | 1 << i); text = All[i]; left = 8; }
        public void Clear() => left = 0;
        public void Step(Sim s, float dt) { left -= dt; if (!On || s.won > 0 || s.H.dead > 0) return; if (s.t > 2) Show(0); if (s.t > 14) Show(1); if (s.t > 24) Show(2); if (s.ev != null) Show(3); if (s.H.lv >= 4) Show(4); if (s.mini != null && !s.mini.Dead) Show(5); foreach (var g in s.gems) if (g.kind == 3) { Show(6); break; } if (s.found) Show(7); }
    }
}
