using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Spellgrave
{
    /// <summary>The game thinks in English; only what is drawn is translated, so two players of one game can each see their own language. No Unity types.
    /// The list (Resources/Text/el.txt, written by Tools/Greek) has one text a line: English, tab, Greek. # stands for any number, {a} to {d} for another text that is translated by itself.</summary>
    public static class Lang
    {
        public static bool Greek; /// <summary>For the self-tests: texts without a translation.</summary>
        public static readonly HashSet<string> Missing = new HashSet<string>();
        const string Num = @"\d[\d,.:]*\d|\d"; static readonly Regex num = new Regex(Num), hole = new Regex(@"\{([a-d])\}|#(\d)?"), change = new Regex(@"^([A-Z][A-Za-z ]+) ([+-]\d[\d,.]*%?)$");
        class Form { public Regex r; public string to, head; public List<string> names = new List<string>(); public int weight; }
        static readonly Dictionary<string, string> list = new Dictionary<string, string>(), done = new Dictionary<string, string>(); static readonly List<Form> forms = new List<Form>();

        public static void Load(string text)
        {
            list.Clear(); done.Clear(); forms.Clear();
            foreach (var l in text.Split('\n'))
            {
                int t = l.IndexOf('\t'); if (t < 1) continue; string en = l.Substring(0, t), el = l.Substring(t + 1).TrimEnd('\r');
                if (!en.Contains("{a}")) { list[en] = el; continue; }
                var f = new Form { to = el }; var sb = new StringBuilder("^"); int at = 0; foreach (Match m in hole.Matches(en)) { string lit = en.Substring(at, m.Index - at); sb.Append(Regex.Escape(lit)); if (at == 0) f.head = lit; f.weight += lit.Length; sb.Append(m.Value == "#" ? "(" + Num + ")" : "(.+?)"); f.names.Add(m.Value); at = m.Index + m.Length; }
                sb.Append(Regex.Escape(en.Substring(at))).Append('$'); f.weight += en.Length - at; f.r = new Regex(sb.ToString(), RegexOptions.CultureInvariant | RegexOptions.Singleline); forms.Add(f);
            }
            forms.Sort((x, y) => y.weight.CompareTo(x.weight));
        }

        public static string T(string s)
        {
            if (!Greek || string.IsNullOrEmpty(s)) return s; if (done.TryGetValue(s, out var o)) return o;
            if (s.IndexOf('\n') >= 0) { var p = s.Split('\n'); for (int i = 0; i < p.Length; i++) p[i] = T(p[i]); o = string.Join("\n", p); }
            else { o = Try(s, 0); if (o == null) { if (s != "Spellgrave" && Regex.IsMatch(s, "[a-z]{2}")) Missing.Add(s); o = Numbers(s); } }
            if (done.Count > 6000) done.Clear(); done[s] = o; return o;
        }

        static string Try(string s, int deep)
        {
            if (deep > 5) return null; if (!Regex.IsMatch(s, "[A-Za-z]")) return Numbers(s); string q = s.Trim(); if (q.Length != s.Length) { if (q.Length == 0) return s; string i = Try(q, deep); return i == null ? null : s.Replace(q, i); }
            var n = new List<string>(); string key = num.Replace(s, m => { n.Add(m.Value); return "#"; }); if (list.TryGetValue(key, out var el)) { int k = 0; return hole.Replace(el, m => { int at = m.Groups[2].Success ? m.Groups[2].Value[0] - '1' : k++; return at < n.Count ? One(n[at]) : "?"; }); }
            if (char.IsLower(s[0])) { string u = char.ToUpperInvariant(s[0]) + s.Substring(1), t = u != s && list.ContainsKey(num.Replace(u, "#")) ? Try(u, deep + 1) : null; if (t != null) return char.ToLowerInvariant(t[0]) + t.Substring(1); }
            var c = change.Match(s); if (c.Success) { string t = Try(c.Groups[1].Value, deep + 1); if (t != null) return t + " " + Numbers(c.Groups[2].Value); }
            foreach (var f in forms)
            {
                if (f.head.Length > 0 && !s.StartsWith(f.head, StringComparison.Ordinal)) continue; var m = f.r.Match(s); if (!m.Success) continue; var v = new Dictionary<string, string>(); var ns = new List<string>(); bool sure = f.weight > 4;
                for (int i = 0; i < f.names.Count; i++) { string g = m.Groups[i + 1].Value; if (f.names[i] == "#") { ns.Add(One(g)); continue; } string t = Try(g, deep + 1); if (t == null) { if (f.weight < 5) sure = false; else if (Regex.IsMatch(g, "[A-Za-z]{2}")) Missing.Add("part of: " + s + " | " + g); } else sure = true; v[f.names[i]] = t ?? g; }
                if (!sure) continue; int k = 0; return hole.Replace(f.to, x => x.Value[0] == '{' ? v[x.Value] : ns[x.Groups[2].Success ? x.Groups[2].Value[0] - '1' : k++]);
            }
            return Parts(s, ". ", deep) ?? Parts(s, " + ", deep) ?? Parts(s, ": ", deep) ?? Parts(s, ", ", deep) ?? (s.EndsWith("...") || s.EndsWith("..") || s.EndsWith(".") ? Dots(s, deep) : null);
        }
        static string Dots(string s, int deep) { string b = s.TrimEnd('.'), t = b.Length > 0 && list.ContainsKey(num.Replace(b, "#")) ? Try(b, deep + 1) : null; return t == null ? null : t + s.Substring(b.Length); }
        static string Parts(string s, string by, int deep)
        {
            int at = s.IndexOf(by, StringComparison.Ordinal); if (at < 1) return null; string dot = by == ". " ? "." : "", a = Try(s.Substring(0, at) + dot, deep + 1) ?? (dot == "" ? null : Try(s.Substring(0, at), deep + 1)); if (a == null) return null;
            string b = Try(s.Substring(at + by.Length), deep + 1); if (b == null) return null; return a + (dot != "" && a.EndsWith(".") ? " " : by) + b;
        }
        static string Numbers(string s) => num.Replace(s, m => One(m.Value));
        /// <summary>1,234 becomes 1.234 and 0.5 becomes 0,5. Times and version numbers stay as they are.</summary>
        static string One(string n) { if (n.IndexOf(':') >= 0) return n; int d = n.IndexOf('.'), c = n.IndexOf(','); if (d < 0 && c < 0) return n; if (d >= 0 && n.IndexOf('.', d + 1) >= 0) return n; return n.Replace(',', '\u0001').Replace('.', ',').Replace('\u0001', '.'); }
        public static bool HasGreek(string s) { foreach (char c in s) if (c >= '\u0370' && c <= '\u03ff') return true; return false; }
    }
}
