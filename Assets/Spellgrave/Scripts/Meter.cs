using System;
using System.Collections.Generic;

namespace Spellgrave
{
    /// <summary>Who does how much damage a second: over the last ten seconds, for every skill and for every player. It only looks at what the rules count anyway (Seat.dealt), so it works the same for the host and for his guests.</summary>
    public class Meter
    {
        public class Row { public string name; public float dps, all; } public class Man { public Seat seat; public float dps, all; }
        public const float Window = 10; class Shot { public float at; public Dictionary<string, float>[] dealt; }
        public readonly List<Row> rows = new List<Row>(); public readonly List<Man> men = new List<Man>(); public float total; Sim of; readonly List<Shot> shots = new List<Shot>(); float next;
        public void Clear() { shots.Clear(); rows.Clear(); men.Clear(); total = 0; next = 0; of = null; }
        public void Tick(Sim s)
        {
            if (of != s) { Clear(); of = s; } if (s.clock < next) return; next = s.clock + .5f; var now = new Shot { at = s.clock, dealt = new Dictionary<string, float>[s.seats.Count] }; for (int i = 0; i < s.seats.Count; i++) now.dealt[i] = new Dictionary<string, float>(s.seats[i].dealt); shots.Add(now); while (shots.Count > 2 && shots[1].at <= s.clock - Window) shots.RemoveAt(0);
            var old = shots[0]; float span = Math.Max(1, now.at - old.at); rows.Clear(); men.Clear(); total = 0; for (int i = 0; i < s.seats.Count; i++)
            {
                var m = new Man { seat = s.seats[i] }; if (s.seats[i].left) continue; var was = i < old.dealt.Length ? old.dealt[i] : null; foreach (var k in now.dealt[i]) { float b = 0; was?.TryGetValue(k.Key, out b); float d = Math.Max(0, k.Value - b) / span; m.dps += d; m.all += k.Value; if (s.seats[i] == s.mine) rows.Add(new Row { name = k.Key, dps = d, all = k.Value }); } men.Add(m); if (s.seats[i] == s.mine) total = m.dps;
            }
            rows.RemoveAll(r => r.dps < .5f && r.all < 1); rows.Sort((a, b) => b.dps != a.dps ? b.dps.CompareTo(a.dps) : b.all.CompareTo(a.all)); men.Sort((a, b) => b.dps != a.dps ? b.dps.CompareTo(a.dps) : b.all.CompareTo(a.all));
        }
        public static string Short(float v) => v < 1000 ? ((int)v).ToString() : v < 100000 ? (v / 1000).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "k" : v < 1e6f ? (int)(v / 1000) + "k" : (v / 1e6f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "m";
    }

    /// <summary>Something that runs out: how much of it is left, from 1 to 0. The full length is whatever it last started with.</summary>
    public class Fades
    {
        class F { public float was, max; } readonly Dictionary<string, F> all = new Dictionary<string, F>(); public void Clear() => all.Clear();
        public float Left(string key, float left) { if (!all.TryGetValue(key, out var f)) all[key] = f = new F(); if (left <= 0) { f.was = f.max = 0; return 0; } if (left > f.was + .15f || f.max <= 0) f.max = left; f.max = Math.Max(f.max, left); f.was = left; return left / f.max; }
        public float Full(string key) => all.TryGetValue(key, out var f) ? f.max : 0;
    }
}
