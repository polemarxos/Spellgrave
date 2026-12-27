using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The voices: twenty lines for every hero and occasion, and the storyteller. Files in Resources/Voice/en and el, loaded one at a time.</summary>
    public class Talk : MonoBehaviour
    {
        public const int Lines = 20; AudioSource src; ResourceRequest load; string want; float wait; bool ours; readonly Dictionary<string, List<int>> bags = new Dictionary<string, List<int>>(); /// <summary>What was said last, for the self-test.</summary>
        public string last = ""; public int said, missing; public bool Busy => src != null && src.isPlaying || want != null;
        /// <summary>Lines that also fit somewhere else, for each hero in the order of Cls: boss lines for elites and mini-bosses, lines of the menu for the middle of a fight, last words that are only pain.</summary>
        public static readonly int[][][] Also =
        {
            new[] { new[] { 1, 2, 3, 5, 8, 10, 12, 13, 14, 15, 17, 19 }, new[] { 1, 3, 5, 6, 7, 8, 9, 10, 12, 13, 17, 18 }, new[] { 1, 4, 5, 10 } },
            new[] { new[] { 0, 1, 3, 4, 6, 7, 8, 12, 13, 14, 15, 19 }, new[] { 1, 3, 5, 6, 7, 8, 12, 14, 16, 17, 18 }, new[] { 4, 6, 13, 17, 18 } },
            new[] { new[] { 0, 2, 3, 4, 5, 7, 8, 9, 10, 11, 13, 14, 15, 16 }, new[] { 1, 3, 4, 6, 8, 10, 11, 12, 13, 14, 15, 16, 19 }, new[] { 3, 9, 10, 11, 12, 16 } },
            new[] { new[] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 13, 14, 15, 16, 18 }, new[] { 3, 4, 6, 7, 11, 12, 13, 15, 17, 18 }, new[] { 3, 7, 8, 14 } },
            new[] { new[] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 14, 15, 16, 17, 18 }, new[] { 3, 5, 6, 7, 9, 10, 11, 13, 15, 17, 18, 19 }, new[] { 4, 6, 8, 12 } },
            new[] { new[] { 0, 1, 3, 4, 5, 7, 9, 10, 12, 13, 16, 19 }, new[] { 2, 3, 4, 5, 8, 10, 12, 15, 16, 17, 18, 19 }, new[] { 1, 5, 11, 12, 19 } },
            new[] { new[] { 0, 1, 4, 5, 6, 7, 8, 9, 11, 12, 13, 17, 18 }, new[] { 1, 2, 3, 4, 5, 6, 9, 10, 11, 12, 14, 16, 18 }, new[] { 2, 5, 7 } },
            new[] { new[] { 0, 2, 3, 4, 5, 6, 7, 9, 10, 11, 12, 13, 14, 16, 17, 18 }, new[] { 1, 3, 5, 6, 7, 8, 10, 11, 13, 16, 18 }, new[] { 3, 11, 14, 19 } },
            new[] { new[] { 1, 2, 3, 4, 5, 6, 7, 8, 10, 11, 12, 13, 14, 17, 18 }, new[] { 1, 2, 3, 6, 7, 9, 10, 12, 13, 16, 17, 18 }, new[] { 2, 4, 5, 14 } },
            new[] { new[] { 1, 2, 4, 5, 6, 7, 8, 9, 10, 12, 14, 16, 17, 18 }, new[] { 0, 1, 2, 5, 6, 7, 9, 10, 12, 14, 15, 17, 18 }, new[] { 2, 4, 5, 11, 13 } },
            new[] { new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 10, 11, 12, 13, 15, 16, 17, 18 }, new[] { 1, 2, 4, 5, 6, 7, 11, 13, 14, 16, 17, 19 }, new[] { 6, 7, 8, 9, 11, 15 } },
            new[] { new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 14, 15, 16, 17 }, new[] { 3, 4, 5, 6, 8, 9, 10, 11, 14, 15, 16, 17 }, new[] { 1, 6, 7, 12, 15 } }
        };
        static readonly string[] From = { "boss", "pick", "fall" }; float quiet;
        /// <summary>0 an elite or mini-boss shows up, 1 in the middle of a fight, 2 badly hurt.</summary>
        public void Aside(int cls, int kind, float after = 0) { if (Pref.Voice == 0 || Busy) return; string h = ClassDef.All[cls].name.ToLowerInvariant(), key = h + "+" + kind; var l = Also[cls][kind]; if (!bags.TryGetValue(key, out var b) || b.Count == 0) { b = new List<int>(l); for (int i = b.Count - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (b[i], b[k]) = (b[k], b[i]); } bags[key] = b; } int n = b[b.Count - 1]; b.RemoveAt(b.Count - 1); Speak($"{h}_{From[kind]}_{n:00}", after); }
        /// <summary>How long nobody has spoken.</summary>
        public float Quiet => quiet;
        void Awake() { src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = false; }
        static string Folder => Lang.Greek ? "Voice/el/" : "Voice/en/";
        /// <summary>Another line every time: a line comes back only after all twenty were heard.</summary>
        int Draw(string key) { if (!bags.TryGetValue(key, out var b) || b.Count == 0) { int before = b == null ? -1 : bags[key + "!"][0]; b = new List<int>(); for (int i = 0; i < Lines; i++) b.Add(i); for (int i = Lines - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (b[i], b[k]) = (b[k], b[i]); } if (b[Lines - 1] == before) (b[0], b[Lines - 1]) = (b[Lines - 1], b[0]); bags[key] = b; } int n = b[b.Count - 1]; b.RemoveAt(b.Count - 1); bags[key + "!"] = new List<int> { n }; return n; }
        public void Hero(int cls, string kind, float after = 0) { if (Pref.Voice == 0) return; string h = ClassDef.All[cls].name.ToLowerInvariant(); Speak($"{h}_{kind}_{Draw(h + kind):00}", after); }
        public void Page(Story.Page p) { if (Pref.Voice == 0 || p.credits) { Hush(); return; } string n = p.pic; int who = Story.Speaker(p.text); if (who >= 0) n = "dawn_" + ClassDef.All[who].name.ToLowerInvariant(); else { if (n == "wait" && p.text.StartsWith("The dead walk")) n = "wait_early"; if (n == "lantern" && p.text.StartsWith("But the")) n = "lantern_early"; n = "story_" + n; } Speak(n, .5f); }
        void Speak(string name, float after) { Hush(); want = name; wait = after; load = Resources.LoadAsync<AudioClip>(Folder + name); last = name; }
        public void Hush() { want = null; load = null; if (src.isPlaying) src.Stop(); if (src.clip) { var c = src.clip; src.clip = null; Resources.UnloadAsset(c); } }
        void Update()
        {
            quiet = Busy ? 0 : quiet + Time.deltaTime; src.volume = Pref.Voice / 10f; if (want != null) { wait -= Time.unscaledDeltaTime; if (wait <= 0 && load != null && load.isDone) { var c = load.asset as AudioClip; if (c == null) { missing++; Debug.LogWarning("[Voice] none: " + want); } else { src.clip = c; src.Play(); said++; } want = null; load = null; } }
            Sound.Duck = Mathf.MoveTowards(Sound.Duck, src.isPlaying ? Sound.Down : 1, Time.unscaledDeltaTime * (src.isPlaying ? 5 : 1.6f));
        }
    }
}
