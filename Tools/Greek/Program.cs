// Every text that lives in the game's data, one a line: kind, tab, text. Numbers become #, because the translator puts them back.
using System; using System.Linq; using System.Collections.Generic; using System.Text.RegularExpressions; using Spellgrave;
class P {
    static readonly HashSet<string> seen = new HashSet<string>(); static void O(string k, params string[] t) { foreach (var s in t) { if (string.IsNullOrEmpty(s)) continue; string n = Regex.Replace(s, @"\d[\d,.]*\d|\d", "#"); if (seen.Add(n)) Console.WriteLine(k + "\t" + n); } }
    static void Main() {
        foreach (var c in ClassDef.All) O("hero", c.name, c.role, c.strength, c.dash); foreach (var s in SkillDef.All) { O("skill", s.name); O("skilltext", s.text); } foreach (var f in FusionDef.All) O("fusion", f.name, f.text); foreach (var h in TalentDef.All) foreach (var t in h) O("talent", t.name, t.text);
        foreach (var e in EnemyDef.All) O("enemy", e.name); foreach (var m in MapDef.All) O("map", m.name, m.text); foreach (var l in LevelDef.All) O("level", l.name, l.text); for (int i = 5; i < 50; i++) O("level", Abyss.Level(i).name, Abyss.Level(i).text); foreach (var u in UpgradeDef.All) O("upgrade", u.name, u.text); foreach (var c in CharmDef.All) O("charm", c.name, c.text); foreach (var f in FeatDef.All) O("feat", f.name, f.text); foreach (var r in Daily.Rules) O("daily", r.name, r.text);
        foreach (var r in RelicDef.All) O("relic", r.name); foreach (var a in AffixDef.All) O("affix", a.Show(.5f)); O("slot", Gear.SlotName); O("gear", Gear.Full, Gear.Bond); foreach (Q q in Enum.GetValues(typeof(Q))) O("quality", q.ToString()); foreach (Slot s in Enum.GetValues(typeof(Slot))) O("gear", new Item { slot = s, kind = 2, lv = 20 }.MainText());
        foreach (var p in PathDef.All) { O("path", p.name); O("pathtext", p.text); } foreach (var b in PathDef.Boost) O("boost", b); foreach (var h in Gear.Sets) foreach (var s in h) O("set", s.name); foreach (var h in Gear.Sets) foreach (var s in h) { foreach (var p in s.perks) O("perk", p.text); if (s.own != null) foreach (var p in s.own) O("perk", p.text); } foreach (var r in RelicDef.All) O("perk", r.perk.text); O("champ", Sim.ChampName); O("prize", Sim.EvPrize);
        for (int c = 0; c < ClassDef.All.Length; c++) for (int k = 0; k < Gear.Kinds; k++) for (int t = 0; t < 7; t++) O("item", Gear.Name((Cls)c, (Slot)t, k));
    }
}
