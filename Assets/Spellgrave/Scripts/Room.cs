using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Spellgrave
{
    /// <summary>The line to the server for a shared night. Everything slow happens on its own thread, and a broken line is mended by itself.</summary>
    public class Link : IDisposable
    {
        readonly MiniMqtt m; readonly ConcurrentQueue<(string t, byte[] d, bool r)> box = new ConcurrentQueue<(string, byte[], bool)>(); readonly AutoResetEvent bell = new AutoResetEvent(false); volatile bool stop; volatile bool up; int waiting; public long sent, got; public bool Up => up; public bool Ever { get; private set; } public int Backlog => waiting; public int Times { get; private set; }
        public Link(string[] listen, string willTopic, byte willKind) { m = new MiniMqtt { Host = CloudNet.Host, Port = CloudNet.Port, Raw = _ => true, WillTopic = willTopic, WillPayload = willTopic == null ? null : ((char)willKind).ToString(), WillRetain = false }; foreach (var t in listen) m.Subscribe(t); new Thread(Run) { IsBackground = true, Name = "coop" }.Start(); }
        void Run()
        {
            int pause = 500; while (!stop)
            {
                if (!m.Connected) { up = false; if (!m.Connect(6000)) { for (int i = 0; i < pause && !stop; i += 50) Thread.Sleep(50); pause = Math.Min(4000, pause * 2); continue; } pause = 500; Times++; Ever = true; up = true; }
                while (box.TryDequeue(out var q)) { bool ok = m.Publish(q.t, q.d, q.r); Interlocked.Decrement(ref waiting); if (!ok) break; sent += q.d.Length + q.t.Length + 6; } m.Alive(); bell.WaitOne(stop ? 0 : 250);
            }
            while (m.Connected && box.TryDequeue(out var q)) m.Publish(q.t, q.d, q.r); m.Close(); up = false;
        }
        public void Send(string t, byte[] d, bool retain = false) { if (stop) return; Interlocked.Increment(ref waiting); box.Enqueue((t, d, retain)); bell.Set(); }
        public bool Take(out string t, out byte[] d) { bool b = m.Take(out t, out d); if (b) got += d.Length + t.Length + 6; return b; }
        public void Dispose() { stop = true; bell.Set(); }
    }

    public class Mate { public string pid = "", name = ""; public Cls cls; public Loadout load = new Loadout(); public byte skin, look; /// <summary>Where he is while the group waits: 0 here, 1 gear, 2 upgrades, 3 menu, 4 the page after the night.</summary>
        public byte where; public bool ready, me, gone; public bool Here => me || quiet < 6; public float quiet; public int seat; }

    /// <summary>
    /// A group of two to four players who play one night after the other. One of them opens it and gets a code of five digits; his device runs the nights. Between them everybody can see to his gear and upgrades. Topics:
    /// bg/spellgrave/v1/r/CODE/i (kept: is there such a room), /d (host to all), /u (players to host). No Unity types: Tools/NetTest uses this too.
    /// </summary>
    public class Room : IDisposable
    {
        public const byte Proto = 10, CodeLen = 5; const byte Lobby = 1, Begin = 2, Frame = 3, Bye = 4, Join = 11, Input = 12, Leave = 13, Again = 14, Pick = 15, Fresh = 16; public const int Max = 4; public const float CardTime = 20;
        public enum State { Opening, Looking, Lobby, Night, Closed } public State state; public readonly bool host; public string code, why = ""; public readonly List<Mate> mates = new List<Mate>(); public Mate me; public int map, diff; public bool last; public string version = ""; readonly string pid; Link link; float wait, beat, quiet; static readonly Random rnd = new Random();
        public Sim sim; public NetFx nfx; IFx plain; byte[] begin; int night; uint seq, seenSeq; float frameT, infoT, now; bool full; public Action<int> onBegin; public int Night => night; public bool Alone => mates.Count < 2;
        string T(string s) => CloudNet.Root + "r/" + code + "/" + s; public Link Line => link; public bool Playing => state == State.Night && sim != null;
        public Room(bool host, string code, Mate me, string version) { this.host = host; this.me = me; me.me = true; me.pid = pid = Guid.NewGuid().ToString("N").Substring(0, 10); this.version = version; mates.Add(me); this.code = host ? NewCode() : Clean(code); state = host ? State.Opening : State.Looking; Open(); }
        static string NewCode() => rnd.Next(10000, 100000).ToString(); public static string Clean(string s) { string o = ""; foreach (char q in s ?? "") if (q >= '0' && q <= '9' && o.Length < CodeLen) o += q; return o; }
        public static string CleanName(string s) { string o = ""; foreach (char c in s ?? "") if ((char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_') && o.Length < 12) o += c; return o.Trim(); }
        void Open() { link?.Dispose(); link = host ? new Link(new[] { T("i"), T("u") }, null, 0) : new Link(new[] { T("i"), T("d") }, null, 0); wait = 0; }
        static byte[] Msg(byte kind, Action<BinaryWriter> f = null) { var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write(kind); f?.Invoke(w); w.Flush(); return m.ToArray(); }
        public void Close(string reason = "") { if (state == State.Closed) return; if (host) { link.Send(T("d"), Msg(Bye)); if (state != State.Opening) link.Send(T("i"), new byte[0], true); } else link.Send(T("u"), Msg(Leave, w => w.Write(pid))); state = State.Closed; why = reason; link.Dispose(); } public void Dispose() => Close();

        // ---------- every frame ----------
        public void Update(float dt)
        {
            if (state == State.Closed) return; dt = Math.Min(dt, .5f); /* a phone that slept has not been silent for hours */ now += dt; wait += dt; elsewhere -= dt; age += dt; beat += dt; quiet += dt; foreach (var q in mates) q.quiet += dt;
            while (state != State.Closed && link.Take(out var t, out var d)) { if (d.Length == 0) { if (!host && t == T("i") && (state != State.Looking || later)) Close("The group was closed"); continue; } try { using (var r = new BinaryReader(new MemoryStream(d))) { byte k = r.ReadByte(); if (t == T("i")) Info(k, r); else if (host && t == T("u")) FromPlayer(k, r); else if (!host && t == T("d")) FromHost(k, r, d); } } catch (EndOfStreamException) { } catch (InvalidDataException) { Resync(); } catch (IOException) { } }
            if (!host && state == State.Night && hostBack && beat > 1.2f) { beat = 0; me.ready = false; me.where = 4; SendJoin(); } if (state == State.Closed) return; if (!link.Ever && wait > 14) { Close("Can't reach the server. Check your internet."); return; }
            if (host)
            {
                if (state == State.Opening) { if (link.Up && wait > 1.2f) { if (taken) { taken = false; code = NewCode(); Open(); return; } state = State.Lobby; Notice(); } else if (!link.Up) wait = Math.Min(wait, link.Ever ? .2f : wait); return; }
                if (link.Times != times) { times = link.Times; Notice(); full = true; } if (age > 600) Notice(); if (state == State.Lobby) { if (mates.RemoveAll(q => !q.me && q.quiet > 90) > 0) Notice(); if (beat > .8f) { beat = 0; link.Send(T("d"), LobbyMsg()); } }
            }
            else
            {
                if (state == State.Looking && later) { if (quiet > 25) Close("The other player doesn't answer"); return; } if (state == State.Looking && beat > .7f && link.Up) { beat = 0; if (found) SendJoin(); else if (wait > 7) Close("There is no group with the code " + code); } if (state == State.Looking && wait > 16) Close(found ? "The other player doesn't answer" : "There is no group with the code " + code);
                if (state == State.Lobby && beat > 1.2f) { beat = 0; SendJoin(); } if (state == State.Lobby && quiet > 90) Close("The connection to the other player is lost"); if (state == State.Night && quiet > 60) Close("The connection to the other player is lost"); if (state == State.Night && !hostBack && quiet > 2 && beat > 1.5f) Resync();
            }
        }
        bool taken, found, later; int times; float elsewhere, age; /// <summary>The group is in a night, and I wait outside until it ends.</summary>
        public bool Later => later; public bool Elsewhere => elsewhere > 0; void Notice() { age = 0; link.Send(T("i"), Msg(Proto, w => { w.Write(version); w.Write(state == State.Night); w.Write((byte)mates.Count); w.Write(DateTimeOffset.UtcNow.ToUnixTimeSeconds()); w.Write(pid); }), true); }
        void Info(byte proto, BinaryReader r) { string v = r.ReadString(); bool on = r.ReadBoolean(); int n = r.ReadByte(); long at = r.ReadInt64(); string who = r.ReadString(); if (host) { if (who != pid && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - at < 6 * 3600) taken = true; return; } if (state != State.Looking) return; if (proto != Proto || v != version) { Close($"You both need the same version of the game. Yours is {version}, his is {v}."); return; } if (n >= Max && !found) { Close("That group is full"); return; } if (on) { if (!later) quiet = 0; later = true; found = false; return; } if (later) { later = false; wait = 0; beat = 9; } found = true; }
        void Resync() { beat = 0; link.Send(T("u"), Msg(Again, w => w.Write(pid))); }

        // ---------- the lobby ----------
        static void Put(BinaryWriter w, Mate q) { w.Write(q.pid); w.Write(q.name); w.Write((byte)q.cls); w.Write(q.skin); w.Write(q.look); w.Write(q.ready); w.Write(q.where); Pack.Load(w, q.load); } static Mate Get(BinaryReader r) { var q = new Mate { pid = r.ReadString(), name = CleanName(r.ReadString()), cls = (Cls)Math.Min((int)r.ReadByte(), ClassDef.All.Length - 1), skin = r.ReadByte(), look = r.ReadByte(), ready = r.ReadBoolean(), where = r.ReadByte() }; if (q.name == "") q.name = "Player"; q.load = Pack.Load(r, q.cls); return q; }
        void SendJoin() => link.Send(T("u"), Msg(Join, w => { w.Write(Proto); w.Write(version); Put(w, me); })); byte[] LobbyMsg() => Msg(Lobby, w => { w.Write((byte)map); w.Write((short)diff); w.Write(last); w.Write((byte)mates.Count); foreach (var q in mates) Put(w, q); });
        /// <summary>My hero, gear, name or readiness has changed.</summary>
        public void Changed() { beat = 9; }
        public bool AllReady { get { int n = 0; foreach (var q in mates) if (!q.me && q.Here) { if (!q.ready) return false; n++; } return n > 0; } }
        /// <summary>The host starts the night for everyone.</summary>
        public void Start(int seed) { if (!host || state != State.Lobby) return; mates.RemoveAll(q => !q.Here); /* who sleeps stays behind and comes back in after the night */ night++; begin = Msg(Begin, w => { w.Write(night); w.Write(seed); w.Write((byte)map); w.Write((short)diff); w.Write(last); w.Write((byte)mates.Count); foreach (var q in mates) Put(w, q); }); state = State.Night; Notice(); link.Send(T("d"), begin); begun = true; foreach (var q in mates) q.quiet = 0; full = true; seq = 0; onBegin?.Invoke(seed); }
        bool begun; /// <summary>Both sides build the same night from the same seed.</summary>
        public Sim Build(int seed, IFx fx) { for (int i = 0; i < mates.Count; i++) { mates[i].seat = i; var l = mates[i].load; l.map = map; l.diff = diff; l.last = last; l.daily = null; } var a = mates[0]; sim = new Sim(a.cls, seed, a.load); sim.me.name = a.name; for (int i = 1; i < mates.Count; i++) sim.Join(mates[i].cls, mates[i].load, mates[i].name); foreach (var s in sim.seats) s.info.players = mates.Count; foreach (var q in mates) { var s = sim.seats[q.seat]; s.far = !q.me; s.nx = s.H.x; s.nz = s.H.z; if (q.me) { sim.me = sim.mine = s; } } plain = fx; if (host) { nfx = new NetFx(fx, sim); sim.fx = nfx; sim.told = (s, x, y) => nfx.Said(s.id, x, y); } else { sim.fx = fx; sim.mirror = true; sim.allies.Clear(); } frames.Clear(); play = -1; seenSeq = 0; told = false; hostBack = false; want = .17f; return sim; }
        /// <summary>After the night everybody meets in the lobby again.</summary>
        public void Back() { if (state != State.Night) return; me.where = 0; if (host) { sim = null; state = State.Lobby; mates.RemoveAll(q => q.gone); foreach (var q in mates) { q.ready = false; if (!q.me) q.where = 4; if (q.Here) q.quiet = 0; } Notice(); beat = 9; } else { sim = null; state = State.Lobby; me.ready = false; quiet = 0; beat = 9; } }

        // ---------- host ----------
        void FromPlayer(byte k, BinaryReader r)
        {
            if (k == Join) { byte pr = r.ReadByte(); string v = r.ReadString(); var q = Get(r); var old = mates.Find(x => x.pid == q.pid && !x.me); if (old != null) old.quiet = 0; if (state != State.Lobby || pr != Proto || v != version) return; if (old != null) { int i = mates.IndexOf(old); mates[i] = q; } else if (mates.Count < Max && q.pid != pid) { mates.Add(q); beat = 9; Notice(); } return; }
            var p = r.ReadString(); var m = mates.Find(x => x.pid == p && !x.me); if (m == null) return; m.quiet = 0; if (k == Leave) { if (state == State.Lobby) { mates.Remove(m); beat = 9; Notice(); } else { m.gone = true; if (sim != null) Gone(sim.seats[m.seat]); } return; } if (state != State.Night || sim == null) return; var s = sim.seats[m.seat];
            if (k == Again) { if (begin != null) link.Send(T("d"), begin); full = true; infoT = 9; return; }
            if (k == Input) { if (r.ReadInt32() != night) return; float x = Pack.At(r), z = Pack.At(r), vx = Pack.At(r), vz = Pack.At(r), sx = r.ReadSByte() / 100f, sz = r.ReadSByte() / 100f, dx = r.ReadSByte() / 100f, dz = r.ReadSByte() / 100f; sim.Input(s, x, z, vx, vz, sx, sz, dx, dz, r.ReadByte()); return; }
            if (k == Pick || k == Fresh) { if (r.ReadInt32() != night) return; int no = r.ReadByte(), i = r.ReadByte(); if (s.cards == null || (s.cardNo & 255) != no) return; if (k == Pick) sim.Take(s, i); else if (sim.Redeal(s)) SendCards(s); }
        }
        void Gone(Seat s) { if (s.left) return; s.left = true; s.away = false; s.cards = null; s.H.hp = 0; if (s.H.dead <= 0) s.H.dead = .01f; sim.allies.RemoveAll(a => a.o == s); var was = sim.me; nfx.Say(s.name + " has left", ""); sim.me = was; }
        void SendCards(Seat s, bool again = false) { if (!again) s.cardNo++; if (!s.far) return; var w = nfx.Out; nfx.count++; w.Write((byte)20); w.Write((byte)s.id); w.Write((byte)s.cardNo); w.Write((byte)s.picking); w.Write(s.blessed); w.Write((byte)s.cards.Count); foreach (var c in s.cards) { w.Write(c.name); w.Write(c.tag); w.Write(c.text); w.Write(c.icon ?? ""); w.Write(c.color); } }
        /// <summary>The host's step: the rules, unless somebody is still choosing.</summary>
        public void HostStep(float dt)
        {
            bool busy = false; foreach (var q in mates) { var s = sim.seats[q.seat]; if (!q.me && !s.left) { bool a = q.quiet > 3; if (a != s.away) { s.away = a; nfx.Say(a ? q.name + " has lost the connection" : q.name + " is back", a ? "Nothing can hurt an absent hero" : ""); } if (q.quiet > 60) Gone(s); } if (sim.over) continue; if (s.cards == null && !s.left && sim.Wants(s)) { sim.Deal(s); if (s.cards.Count == 0) s.cards = null; else SendCards(s); } if (s.cards != null) { s.cardT += dt; if (s.cardT > (s.away ? 1 : CardTime + (s.far ? 1 : 0))) sim.Take(s, s.cards.IndexOf(Sim.BotPick(s.cards))); } busy |= s.cards != null; }
            sim.frozen = busy; if (!busy && !sim.over) sim.Step(dt); foreach (var s in sim.seats) if (s.far && s.loot.Count > 0) { s.given.AddRange(s.loot); s.loot.Clear(); infoT = 9; }
            frameT += dt; infoT += dt; bool done = sim.over && !told; if (frameT < (busy ? .15f : sim.en.Count > 180 ? .1f : .08f) && !done) return; if (link.Backlog > 3 && !done) { if (nfx.log.Length > 60000) { full = true; } return; } bool infos = infoT > 1 || done; if (infos) infoT = 0; if (sim.over) told = true; frameT = 0; uint n = ++seq; bool all = full; full = false; if (all) foreach (var s in sim.seats) if (s.far && s.cards != null) SendCards(s, true); link.Send(T("d"), Msg(Frame, w => { w.Write(night); w.Write(n); w.Write(now); sim.Write(w, nfx, all, infos); })); if (!sim.over) told = false;
        }
        bool told;

        // ---------- guest ----------
        readonly Queue<(float at, byte[] d, bool full)> frames = new Queue<(float, byte[], bool)>(); float play = -1, newest, want = .17f, lastAt, inputT; public Action onCards; public float Lag => newest - play; public float Quiet => quiet;
        void FromHost(byte k, BinaryReader r, byte[] raw)
        {
            quiet = 0; if (k == Bye) { Close("The host has closed the group"); return; }
            if (k == Lobby) { if (state == State.Night) { if (sim != null && !sim.over && !sim.Ended) return; hostBack = true; return; } int mp = Math.Min((int)r.ReadByte(), MapDef.All.Length - 1), df = Math.Max(0, (int)r.ReadInt16()); bool l = r.ReadBoolean(); int n = r.ReadByte(); var list = new List<Mate>(); bool inside = false; for (int i = 0; i < n; i++) { var q = Get(r); if (q.pid == pid) { inside = true; q = me; } list.Add(q); } if (!inside) { if (state == State.Looking && n >= Max) Close("That group is full"); else if (state == State.Lobby && wait > 4) SendJoin(); return; } map = mp; diff = df; last = l; mates.Clear(); mates.AddRange(list); if (state == State.Looking) { state = State.Lobby; wait = 0; } return; }
            if (k == Begin) { int no = r.ReadInt32(); if (no == night && sim != null) return; int seed = r.ReadInt32(); int mp = Math.Min((int)r.ReadByte(), MapDef.All.Length - 1), df = r.ReadInt16(); bool l = r.ReadBoolean(); int n = r.ReadByte(); var list = new List<Mate>(); bool inside = false; for (int i = 0; i < n; i++) { var q = Get(r); if (q.pid == pid) { inside = true; me.load = q.load; me.cls = q.cls; q = me; } list.Add(q); } if (!inside) { elsewhere = 2; return; } night = no; map = mp; diff = df; last = l; mates.Clear(); mates.AddRange(list); state = State.Night; hostBack = false; onBegin?.Invoke(seed); return; }
            if (k == Frame && state == State.Lobby) elsewhere = 2; if (k != Frame || state != State.Night) return; if (sim == null || r.ReadInt32() != night) { if (sim == null && beat > 1.5f) Resync(); return; } uint s = r.ReadUInt32(); float at = r.ReadSingle(); bool whole = (raw[13] & 4) != 0; if (seenSeq == 0 && !whole) { if (beat > 1) Resync(); return; } if (seenSeq != 0 && s != seenSeq + 1 && !whole) { if (beat > .5f) Resync(); if (s <= seenSeq) return; } seenSeq = s; frames.Enqueue((at, raw, whole)); newest = at;
        }
        public bool hostBack; /// <summary>The host is already in the lobby again.</summary>
        public void GuestStep(float dt)
        {
            if (play < 0) { if (frames.Count < 2) { if (frames.Count == 0) return; } var q = frames.Dequeue(); Apply(q.d, .08f); lastAt = q.at; play = q.at - .05f; }
            float ahead = newest - play; if (ahead > 1.2f || ahead < -2) play = newest - want; else play += dt * (1 + Math.Max(-.12f, Math.Min(.2f, (ahead - want) * .9f)));
            while (frames.Count > 0 && play >= lastAt) { var q = frames.Dequeue(); float len = Math.Max(.02f, Math.Min(.4f, q.at - play)); Apply(q.d, len); lastAt = q.at; if (sim == null) return; } if (play > lastAt + .06f && !sim.Ended) { want = Math.Min(.45f, want + dt * .35f); play = Math.Min(play, lastAt + .1f); } else want = Math.Max(.15f, want - dt * .012f);
            sim.Reflect(dt); if (sim.Ended) sim.over = true; inputT += dt; var h = sim.mine.H; if (inputT > .066f || h.dashN != sentDash) { inputT = 0; sentDash = h.dashN; sbyte B(float v) => (sbyte)Math.Max(-100, Math.Min(100, v * 100)); beat = Math.Min(beat, 1.4f); link.Send(T("u"), Msg(Input, w => { w.Write(pid); w.Write(night); Pack.At(w, h.x); Pack.At(w, h.z); Pack.At(w, h.vx); Pack.At(w, h.vz); w.Write(B(sim.mine.ix)); w.Write(B(sim.mine.iz)); w.Write(B(h.dx)); w.Write(B(h.dz)); w.Write((byte)h.dashN); })); }
        }
        int sentDash; void Apply(byte[] d, float len) { using (var r = new BinaryReader(new MemoryStream(d))) { r.ReadBytes(13); try { sim.extra = Extra; sim.Read(r, len); } catch (Exception e) when (e is EndOfStreamException || e is InvalidDataException) { Fault = e.Message; seenSeq = 0; Resync(); } } } public string Fault;
        bool Extra(byte k, BinaryReader r)
        {
            if (k == 20) { int id = r.ReadByte(), no = r.ReadByte(), pick = r.ReadByte(); bool bl = r.ReadBoolean(); int n = r.ReadByte(); var c = new List<Card>(); for (int i = 0; i < n; i++) c.Add(new Card { name = r.ReadString(), tag = r.ReadString(), text = r.ReadString(), icon = r.ReadString(), color = r.ReadInt32() }); var s = sim.mine; if (id != s.id) return true; s.cards = c; s.cardNo = no; s.picking = pick; s.blessed = bl; s.cardT = 0; onCards?.Invoke(); return true; }
            return false;
        }
        /// <summary>I have chosen a card (or want others).</summary>
        public void Choose(int i) { var s = sim.mine; if (host) { sim.Take(s, i); return; } if (s.cards == null) return; int no = s.cardNo; s.cards = null; link.Send(T("u"), Msg(Pick, w => { w.Write(pid); w.Write(night); w.Write((byte)no); w.Write((byte)i); })); }
        public void Reroll() { var s = sim.mine; if (host) { sim.Redeal(s); return; } int no = s.cardNo; link.Send(T("u"), Msg(Fresh, w => { w.Write(pid); w.Write(night); w.Write((byte)no); w.Write((byte)0); })); }
    }
}
