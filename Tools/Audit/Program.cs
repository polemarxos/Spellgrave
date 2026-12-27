// Every level, path and boosted path of every skill, alone: damage on a crowd and on one boss, blows that reach the hero, healing, how many enemies are held.
// dotnet run -c Release -- [runs] [part of a skill's or hero's name] [strong = haste, duration and area of a full set]
using System; using System.IO; using System.Linq; using System.Collections.Generic; using System.Threading.Tasks; using Spellgrave;
class P {
    static void Main(string[] a) {
        int runs = a.Length > 0 ? int.Parse(a[0]) : 4; string only = a.Length > 1 && a[1] != "all" ? a[1] : null; bool strong = a.Length > 2 && a[2] == "strong"; string dir = Path.Combine(AppContext.BaseDirectory, "../../../../../Assets/Spellgrave/Resources/Models/"); var sk = new Dictionary<string, Skel>();
        foreach (var T in EnemyDef.All) { if (!sk.ContainsKey(T.skel)) sk[T.skel] = new Skel(File.ReadAllBytes(dir + T.skel + "_skel.bytes")); new MeshData(File.ReadAllBytes(dir + T.mesh + "_mesh.bytes"), sk[T.skel]); for (int i = 0; i < T.clips.Length; i++) { var c = sk[T.skel].Get(T.clips[i]); T.dur[i] = c.dur; T.foot[i] = c.foot; } if (T.run > 0) T.foot[0] = T.run; }
        foreach (var c in ClassDef.All) if (File.Exists(dir + c.model + "_mesh.bytes")) new MeshData(File.ReadAllBytes(dir + c.model + "_mesh.bytes"), sk["kay"]);
        Console.WriteLine("hero\tskill\tstate\tcrowd\tboss\ttries\tstopped\twounds\theal\theld\tpower");
        for (int c = 0; c < ClassDef.All.Length; c++) for (int s = -1; s < 6; s++) {
            string name = s < 0 ? "-" : ((Sk)(c * 6 + s)).ToString(), hero = ClassDef.All[c].name; if (only != null && hero != only && name != only) continue;
            foreach (var st in s < 0 ? new[] { 0 } : new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }) { // 1-5 levels (5 without a path), 6 7 paths, 8 9 boosted
                var r = new double[8]; object lk = new object(); int cc = c, ss = s;
                Parallel.For(0, runs * 2, q => {
                    bool bossy = q % 2 == 1; var m = new Sim((Cls)cc, 50 + q, new Loadout()); m.H.lv = 24; Array.Clear(m.H.sk, 0, m.H.sk.Length); if (ss >= 0) { int k = cc * 6 + ss; m.H.sk[k] = Math.Min(st, 5); m.H.path[k] = (byte)(st > 5 ? (st - 6) % 2 + 1 : 0); if (st > 7) m.S.boost[k] = 3; }
                    if (strong) { m.S.haste = .5f; m.S.dur = 1.6f; m.S.area = 1.4f; } if (bossy) { m.OpenYard(); m.Against(3); m.yard.hurts = false; m.god = true; } else m.t = 480;
                    double d0 = 0, pw = 0, held = 0, near = 0; int n0 = 40 * 10, n1 = 40 * 70; for (int n = 0; n < n1; n++) {
                        if (n == n0) { d0 = m.dealt.Values.Sum(); m.tries = m.missed = m.wounds = m.healed = 0; }
                        m.queue = 0; m.bless = 0; m.free = 0; m.relic = 0; m.H.xp = 0; m.Bot(); if (n % 160 == 0) m.Dash(); m.H.hx = m.H.x; m.H.hz = m.H.z; m.H.hp = m.H.max * .7f; if (bossy && m.boss != null) m.boss.hp = m.boss.max; m.Step(1 / 40f); if (!bossy && m.t > 560) m.t = 500;
                        if (n >= n0 && n % 8 == 0 && !bossy) { pw += m.PowerNow; foreach (var e in m.en) if (!e.Dead && Math.Abs(e.x - m.H.x) < 5 && Math.Abs(e.z - m.H.z) < 5) { near++; if (e.freeze > 0 || e.stun > 0 || e.slow > 0 && e.slowK < .75f) held++; } } }
                    double T = (n1 - n0) / 40.0; lock (lk) { if (bossy) r[1] += (m.dealt.Values.Sum() - d0) / T / runs; else { r[0] += (m.dealt.Values.Sum() - d0) / T / runs; r[2] += m.tries / T * 60 / runs; r[3] += m.missed / T * 60 / runs; r[4] += m.wounds / T * 60 / runs; r[5] += m.healed / T * 60 / runs; r[6] += held / Math.Max(1, near) / runs; r[7] += pw / ((n1 - n0) / 8) / runs; } } });
                Console.WriteLine($"{hero}\t{name}\t{(st < 6 ? "L" + st : st < 8 ? "P" + (st - 5) : "B" + (st - 7))}\t{r[0]:0}\t{r[1]:0}\t{r[2]:0}\t{r[3]:0}\t{r[4]:0}\t{r[5]:0}\t{r[6]:0.00}\t{r[7]:0.00}"); } } } }
