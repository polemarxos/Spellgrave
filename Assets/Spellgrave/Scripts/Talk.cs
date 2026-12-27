using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The voices: twenty lines for every hero and occasion, and the storyteller. Files in Resources/Voice/en and el, loaded one at a time.</summary>
    public class Talk : MonoBehaviour
    {
        public const int Lines = 20; AudioSource src; ResourceRequest load; string want; float wait; bool ours; readonly Dictionary<string, List<int>> bags = new Dictionary<string, List<int>>(); /// <summary>What was said last, for the self-test.</summary>
        public string last = ""; public int said, missing; public bool Busy => src != null && src.isPlaying || want != null;
        void Awake() { src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = false; }
        static string Folder => Lang.Greek ? "Voice/el/" : "Voice/en/";
        /// <summary>Another line every time: a line comes back only after all twenty were heard.</summary>
        int Draw(string key) { if (!bags.TryGetValue(key, out var b) || b.Count == 0) { int before = b == null ? -1 : bags[key + "!"][0]; b = new List<int>(); for (int i = 0; i < Lines; i++) b.Add(i); for (int i = Lines - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (b[i], b[k]) = (b[k], b[i]); } if (b[Lines - 1] == before) (b[0], b[Lines - 1]) = (b[Lines - 1], b[0]); bags[key] = b; } int n = b[b.Count - 1]; b.RemoveAt(b.Count - 1); bags[key + "!"] = new List<int> { n }; return n; }
        public void Hero(int cls, string kind, float after = 0) { if (Pref.Voice == 0) return; string h = ClassDef.All[cls].name.ToLowerInvariant(); Start($"{h}_{kind}_{Draw(h + kind):00}", after); }
        public void Page(Story.Page p) { if (Pref.Voice == 0 || p.credits) { Hush(); return; } string n = p.pic; int who = Story.Speaker(p.text); if (who >= 0) n = "dawn_" + ClassDef.All[who].name.ToLowerInvariant(); else { if (n == "wait" && p.text.StartsWith("The dead walk")) n = "wait_early"; if (n == "lantern" && p.text.StartsWith("But the")) n = "lantern_early"; n = "story_" + n; } Start(n, .5f); }
        void Start(string name, float after) { Hush(); want = name; wait = after; load = Resources.LoadAsync<AudioClip>(Folder + name); last = name; }
        public void Hush() { want = null; load = null; if (src.isPlaying) src.Stop(); if (src.clip) { var c = src.clip; src.clip = null; Resources.UnloadAsset(c); } }
        void Update()
        {
            src.volume = Pref.Voice / 10f; if (want != null) { wait -= Time.unscaledDeltaTime; if (wait <= 0 && load != null && load.isDone) { var c = load.asset as AudioClip; if (c == null) { missing++; Debug.LogWarning("[Voice] none: " + want); } else { src.clip = c; src.Play(); said++; } want = null; load = null; } }
            Sound.Duck = Mathf.MoveTowards(Sound.Duck, src.isPlaying ? .45f : 1, Time.unscaledDeltaTime * 2.2f);
        }
    }
}
