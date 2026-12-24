// Bot runs for every class: dotnet run -c Release -- [runs per class]
using System; using System.IO; using System.Linq; using System.Collections.Generic; using System.Threading.Tasks; using Spellgrave;
class P { static void Main(string[] a) {
    int runs = a.Length > 0 ? int.Parse(a[0]) : 20; string dir = a.Length > 1 ? a[1] : "../../Assets/Spellgrave/Resources/Models/"; var sk = new Dictionary<string, Skel>();
    foreach (var T in EnemyDef.All) { if (!sk.ContainsKey(T.skel)) sk[T.skel] = new Skel(File.ReadAllBytes(dir + T.skel + "_skel.bytes")); new MeshData(File.ReadAllBytes(dir + T.mesh + "_mesh.bytes"), sk[T.skel]); for (int i = 0; i < T.clips.Length; i++) { var c = sk[T.skel].Get(T.clips[i]); T.dur[i] = c.dur; T.foot[i] = c.foot; } }
    foreach (var c in ClassDef.All) new MeshData(File.ReadAllBytes(dir + c.model + "_mesh.bytes"), sk["kay"]);
    foreach (Cls c in Enum.GetValues(typeof(Cls))) { var res = new (bool win, float t, int k, int lv, float boss, Dictionary<string, float> d)[runs];
        Parallel.For(0, runs, i => { var s = new Sim(c, 100 + i); int n = 0; float bt = 0; while (!s.over && n++ < 50 * 420) { while (s.Waiting) s.Chosen(Sim.BotPick(s.Next(out _))); s.Bot(); s.H.hx = s.H.x; s.H.hz = s.H.z; s.Step(1 / 50f); if (s.boss != null) bt += 1 / 50f; } res[i] = (s.won > 0, s.t, s.kills, s.H.lv, bt, s.dealt); });
        var tot = res.SelectMany(r => r.d).GroupBy(k => k.Key).Select(g => (g.Key, v: g.Sum(q => q.Value))).OrderByDescending(q => q.v).ToList(); float all = tot.Sum(q => q.v);
        Console.WriteLine($"{c,-12} wins {res.Count(r => r.win)}/{runs}  reached boss {res.Count(r => r.t >= 239)}/{runs}  avg time {res.Average(r => r.t):0}s  kills {res.Average(r => r.k):0}  level {res.Average(r => r.lv):0.0}  boss fight {res.Where(r => r.boss > 0).Select(r => r.boss).DefaultIfEmpty(0).Average():0}s | " + string.Join(", ", tot.Take(6).Select(q => $"{q.Key} {q.v / all:P0}"))); } } }
