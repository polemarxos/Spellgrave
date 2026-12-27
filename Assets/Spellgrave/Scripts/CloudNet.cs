using System;
using System.Threading;

namespace Spellgrave
{
    /// <summary>
    /// The cloud save's line to the board-games server on the Oracle machine. An account is kept at bg/spellgrave/v1/acct/&lt;id&gt;
    /// and its sealed save at bg/spellgrave/v1/save/&lt;id&gt;; the server's game-saves service keeps both on its disk.
    /// Everything here blocks, so it runs off the main thread. No Unity types: Tools/CloudTest uses this file too.
    /// </summary>
    public class CloudNet : IDisposable
    {
        public const string Root = "bg/spellgrave/v1/"; public static string Host = "boardgamesagk.duckdns.org"; public static int Port = 1884; readonly MiniMqtt m;
        public class Offline : Exception { public Offline() : base("Can't reach the server. Check your internet.") { } }
        /// <summary>Knocks three times: one lost connection must not read as "no internet".</summary>
        public CloudNet() { for (int i = 0; ; i++) { m = new MiniMqtt { Host = Host, Port = Port }; if (m.Connect()) return; m.Close(); if (i == 2) throw new Offline(); Thread.Sleep(700 * (i + 1)); } }
        public void Dispose() => m.Close();
        public static string Acct(string user) => Root + "acct/" + CloudCrypto.UserId(user); public static string Save(string user) => Root + "save/" + CloudCrypto.UserId(user);
        /// <summary>What the server keeps under this name, or null.</summary>
        public string Get(string topic)
        {
            while (m.Poll(out _, out _)) { } m.Subscribe(topic); if (!m.Sync(8000)) throw new Offline(); string v = null; for (int i = 0; i < 12 && v == null; i++) { while (m.Poll(out var t, out var p)) if (t == topic) v = p; if (v == null) Thread.Sleep(50); } m.Unsubscribe(topic); m.Sync(4000); while (m.Poll(out _, out _)) { } return string.IsNullOrEmpty(v) || v == Gone ? null : v;
        }
        const string Gone = "gone"; // the server puts back what was wiped, so deleting means writing this over it
        public void Drop(string topic) { if (!m.Publish(topic, Gone, true) || !m.Sync(10000) || Get(topic) != null) throw new Offline(); }
        /// <summary>Stores a value and reads it back to be sure.</summary>
        public void Put(string topic, string value) { for (int i = 0; i < 3; i++) { if (!m.Publish(topic, value, true) || !m.Sync(10000)) throw new Offline(); if (Get(topic) == value) return; } throw new Exception("The server didn't keep it. Try again."); }
    }
}
