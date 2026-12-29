using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>The story: short pages with a picture. Each chapter is earned once and can be read again in the Collection.</summary>
    public static class Story
    {
        public class Page { public string pic, title, text; public bool credits; }
        static Page P(string pic, string title, string text) => new Page { pic = pic, title = title, text = text };
        public static readonly string[] Name = { "The unfinished spell", "The Grave Caller", "The Winter King", "The Forge Lord", "The seal of bones", "The seal of ice", "The seal of fire", "The open grave", "The first dawn", "The fourth pupil", "The first page", "The last ferry", "The crossing" };
        public static readonly string[] How = { "", "Win on The Old Graveyard", "Win on Frosthollow Village", "Win on The Ember Forge", "Win Abyss 10 on The Old Graveyard", "Win Abyss 10 in Frosthollow Village", "Win Abyss 10 in The Ember Forge", "Break all three seals", "Defeat the First Mage", "Win on The First Mage's Tower", "After the First Mage, win on his tower", "Win on The First Mage's Tower", "Win on The Last Ferry" };
        public static readonly string[] Cover = { "grave", "boss0", "boss1", "boss2", "seal0", "seal1", "seal2", "open", "dawn", "reads", "sleep", "lantern", "cross" }; public const int Count = 13;
        static readonly Page[][] All =
        {
            new[] { P("spell", "The unfinished spell", "Long ago the First Mage lost everyone he loved. So he began one great spell that would end death itself."), P("grave", "The unfinished spell", "He died before he could say its last word. The spell never stopped, and now the dead rise from their graves every night."), P("pupils", "The unfinished spell", "His three pupils closed his grave with three seals. They guard them still, afraid of what would come out. Until somebody ends the spell, the sun will not rise.") },
            new[] { P("boss0", "The Grave Caller", "She was his first pupil. \"I only call them so that he is not alone,\" she whispers. Then she points north, where the snow never melts.") },
            new[] { P("boss1", "The Winter King", "He froze a whole village so that nobody in it would ever grow old. \"The seals must hold,\" he says. \"He would not know us any more.\"") },
            new[] { P("boss2", "The Forge Lord", "He made the seals with his own hammer. \"They break only in the deepest night. If you go down that far, finish what he began.\"") },
            new[] { P("seal0", "The seal of bones breaks", "Under the old graveyard a stone cracks from edge to edge. Something below it takes a long, slow breath.") },
            new[] { P("seal1", "The seal of ice breaks", "The ice under the village splits with a sound like thunder. For one moment every candle in Frosthollow burns violet.") },
            new[] { P("seal2", "The seal of fire breaks", "The oldest fire in the forge goes out. In the dark, a voice begins to speak the words of an old spell.") },
            new[] { P("open", "The grave is open", "All three seals are broken, and the hat is gone from the gravestone. Go back to The Old Graveyard, at Abyss 10 or deeper. Behind the Grave Caller, he is waiting.") },
            null,
            new[] { P("away", "The fourth pupil", "There was a fourth pupil, the youngest. He begged the others not to close the grave. Nobody listened, so he tore the first page out of the spell and ran."), P("reads", "The fourth pupil", "He hid in his master's tower. Every night he reads the page aloud to bring him home. It only wakes the dead."), P("escape", "The fourth pupil", "\"You will not take it from me,\" he says. He opens his paper wings, and the Runaway is gone, with the page in his hand.") },
            new[] { P("still", "The first page", "The First Mage is at rest, and the sun has come up over the whole land. Only over his tower is it still night."), P("told", "The first page", "\"I found him,\" you say. \"His last word was goodbye.\" The Runaway says nothing for a long time."), P("sleep", "The first page", "Then he puts the page down. One after the other the ghosts close their books, and the morning comes to the tower too.") },
            new[] { P("wait", "The last ferry", "The spell is over. So the dead walk down to the old harbour, to be taken to the other shore. But no ferry comes."), P("lantern", "The last ferry", "At the end of the pier stands a little girl with a lantern. Her father promised to come for her. That was a hundred years ago."), P("ferry", "The last ferry", "The Ferrywoman has waited too, for so long that she forgot what for. Now she lets nobody on her boat, and nobody off it.") },
            new[] { P("mask", "The crossing", "The mask and the crown fall into the water. Under them there is only the spirit of an old, tired woman. She looks at her hands, and picks up her oar."), P("late", "The crossing", "The girl sees the hat before she sees the man. \"You are late,\" she says. \"I know,\" says the First Mage. \"I am here now.\""), P("cross", "The crossing", "All morning the boats go over, one after the other. And when the sun is high, the old harbour is empty for the first time.") },
        };
        /// <summary>What each hero says at the end, in the order of Cls.</summary>
        static readonly string[] Last =
        {
            "\"I found his last word in my own book. It was goodbye. I have written it down, so that nobody has to look for it again.\"",
            "\"I swore to stand guard until morning. I had stopped believing in it. Now I will sit down for a while and watch it come.\"",
            "\"I could have taken the hat. It would sell for more than a castle. I left it there. Do not tell anyone.\"",
            "\"My demons asked what that light is. I told them it is called morning, and that they will have to get used to it.\"",
            "\"Good fight. The best one. Now I am hungry, and somebody here must know how to make breakfast.\"",
            "\"The birds came back an hour before the sun did. My hawk heard them first. I just stood there and listened.\"",
            "\"I let them all lie down, every bone I ever woke. They were tired. I think I was too.\"",
            "\"I prayed for this light for so many years. When it came, I forgot every word, and just laughed.\"",
            "\"The trees knew it first. By noon there will be flowers on every grave here. I only had to ask them once.\"",
            "\"I counted my breaths until morning. Then I lost count, and it did not matter any more.\"",
            "\"My robot has never seen the sun. He has a hundred questions. I have time for all of them now.\"",
            "\"I had a sad song ready for this night. I will not need it. So I wrote a new one, and it starts with the sun.\"",
        };
        static readonly string[] End = { "The First Mage looks at his hands, as if he had just woken up. \"I was so afraid of the end,\" he says. Then he speaks the last word, and lets go.", "All over the land the dead lie down and sleep. And then, for the first time in a hundred years, the sun comes up over the Spellgrave." };
        /// <summary>Who stands in the moving pictures.</summary>
        public static int Hero; /// <summary>Self-test: the pictures without words, for the covers in the Collection.</summary>
        public static bool Bare; /// <summary>Opened from the Collection: then nothing is left out in the beta.</summary>
        public static bool Reading;
        /// <summary>Which hero says this last page, or -1 for the storyteller.</summary>
        public static int Speaker(string text) => System.Array.IndexOf(Last, text);
        public static List<Page> Of(int chapter, int hero)
        {
            Hero = hero;             var l = new List<Page>(); if (chapter != 8) { l.AddRange(All[chapter]); bool all = Pref.All && Reading; if (chapter == 11 && !Pref.Page && !all) l[0] = P("wait", "The last ferry", "The dead walk down to the old harbour, to be taken to the other shore. But for a hundred years no ferry has come."); if (chapter == 12 && Pref.Ended == 0 && !all) { l.RemoveAt(2); l[1] = P("lantern", "The crossing", "But the little girl does not get on. \"I am waiting for my father,\" she says. \"He always wears a big hat.\""); } if (chapter == 9 && Pref.Ended != 0) l.RemoveAt(2); /* he stays when the First Mage is free */ return l; } l.Add(P("free", "The last word", End[0])); l.Add(P("dawn", "The first dawn", End[1])); l.Add(P("rest", "The " + ClassDef.All[hero].name, Last[hero])); l.Add(new Page { pic = "rest", credits = true }); return l;
        }
        public static bool Open(int chapter) => chapter == 0 || (chapter < 4 ? Pref.Open(chapter - 1) > 0 : chapter < 7 ? Pref.Broken(chapter - 4) : chapter == 7 ? Pref.Seals == 3 : chapter == 8 ? Pref.Ended != 0 : chapter == 9 || chapter == 11 ? Pref.Open(3) > 0 : chapter == 12 ? Pref.Open(4) > 0 : Pref.Page);
        /// <summary>What can be read in the Collection: everything while the beta lasts. The story itself still goes by real wins.</summary>
        public static bool Can(int chapter) => Pref.All || Open(chapter);
        /// <summary>The heroes who have seen the end, for reading it again.</summary>
        public static int LastHero(int now) { if ((Pref.Ended & 1 << now) != 0) return now; for (int i = 0; i < ClassDef.All.Length; i++) if ((Pref.Ended & 1 << i) != 0) return i; return now; }

        // ---------- the book on the screen ----------
        public static List<Page> Book; public static int At; public static float T; static string shown; static Texture2D pic, was; public static Texture2D Pic => pic; public static Texture2D Was => was;
        public static bool On => Book != null; public static void Show(List<Page> l) { if (l.Count == 0) return; Book = l; At = 0; T = 0; Load(); }
        public static void Next() { if (T < .35f) return; if (++At >= Book.Count) { Close(); return; } if (Film.On && Book[At].pic == shown) Film.Ahead += T; T = 0; Load(); }
        public static void Close() { Book = null; Game.I.talk.Hush(); Film.Close(); if (pic) UnityEngine.Object.Destroy(pic); if (was) UnityEngine.Object.Destroy(was); pic = was = null; shown = null; }
        static void Load() { Game.I.talk.Page(Book[At]); string n = Book[At].pic; if (n == shown) return; Film.Open(Game.I, n); if (Film.On) { if (was) UnityEngine.Object.Destroy(was); if (pic) UnityEngine.Object.Destroy(pic); was = pic = null; shown = n; return; } if (was) UnityEngine.Object.Destroy(was); was = pic; pic = Picture(n); shown = n; }
        public static Texture2D Picture(string n) { var b = Resources.Load<TextAsset>("Story/" + n); var t = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp }; if (b == null) Debug.LogError("[Story] no picture " + n); else t.LoadImage(b.bytes, true); return t; }
    }

    public partial class Hud
    {
        readonly Dictionary<string, Texture2D> covers = new Dictionary<string, Texture2D>();
        /// <summary>Fills a box with a picture; what does not fit is cut off.</summary>
        static void Cover(Rect r, Texture2D t, float a, float zoom = 1, float up = .42f) { if (!t || Event.current.type != EventType.Repaint) return; float k = Mathf.Max(r.width / t.width, r.height / t.height) * zoom, w = r.width / (t.width * k), h = r.height / (t.height * k); Ink = new Color(1, 1, 1, a); GUI.DrawTextureWithTexCoords(r, t, new Rect((1 - w) / 2, (1 - h) * (1 - up), w, h)); Ink = Color.white; }
        void StoryPage()
        {
            var full = new Rect(0, 0, Screen.width, Screen.height); var p = Story.Book[Story.At]; float t = Story.T, a = Mathf.Clamp01(t / .7f); bool film = Film.On; Ink = new Color(.03f, .01f, .06f, film ? Film.Dark : 1); GUI.DrawTexture(full, Texture2D.whiteTexture); Ink = Color.white; if (!film && a < 1 && Story.Was) Cover(full, Story.Was, 1); if (!film) Cover(full, Story.Pic, a, 1.02f + .035f * Mathf.Clamp01(t / 14));
            if (Story.Bare) return; bool ph = Phone.On; float w = ph ? W : 1920, h = ph ? 640 : 1080, bottom = Screen.height, band = Screen.height * .5f; if (p.credits) { Ink = new Color(.03f, .01f, .06f, .66f * Mathf.Clamp01(t / 1.5f)); GUI.DrawTexture(full, Texture2D.whiteTexture); } else { Ink = Color.white; GUI.DrawTexture(new Rect(0, bottom - band, Screen.width, band), Fade()); } Ink = Color.white;
            if (p.credits)
            {
                string[] l = { "Spellgrave", "", "A game by polemarxos", "", "Heroes, skeletons and scenery: KayKit by Kay Lousberg", "Monsters: Quaternius", "Sounds: the artists of Freesound", "Music: written for this game, played by the VSCO 2 orchestra", "Lettering: Grenze Gotisch, Alegreya and Alegreya Sans", "", "Thank you for playing", "The Abyss stays open for those who want to go deeper." };
                float y = ph ? 60 : 130; foreach (var s in l) { bool big = s == "Spellgrave", thx = s.StartsWith("Thank"); if (s == "") { y += ph ? 14 : 30; continue; } int z = ph ? (big ? 70 : thx ? 34 : 22) : big ? 120 : thx ? 54 : 32; Txt(X(0, y, w, z * 1.5f), s, z, big || thx ? Art.Ui(0xffd890) : Moon, big || thx ? 2 : 0, TextAnchor.MiddleCenter); y += z * 1.55f; }
            }
            else { float x = ph ? 60 : 260, tw = w - 2 * x, y = h * (ph ? .66f : .7f); Txt(X(x, y, tw, ph ? 54 : 84), p.title, ph ? 42 : 66, Art.Ui(0xffd890), 2, TextAnchor.UpperCenter); Txt(X(x + tw * .06f, y + (ph ? 58 : 92), tw * .88f, 150), p.text, ph ? 24 : 34, Moon, 0, TextAnchor.UpperCenter, true); }
            var c = Dim; c.a = Mathf.Clamp01((t - 1.2f) / .6f); if (ph) { Txt(X(0, 604, w, 30), $"{Story.At + 1} of {Story.Book.Count}    " + (g.pad ? Hud.PadGo : "Tap to go on"), 18, c, 0, TextAnchor.UpperCenter); } else Txt(X(0, 1036, w, 34), $"{Story.At + 1} of {Story.Book.Count}    " + (g.pad ? Hud.PadGo : "Click to go on"), 23, c, 0, TextAnchor.UpperCenter);
            if (Story.At < Story.Book.Count - 1 && Btn(ph ? X(w - 144, 14, 120, 50) : X(1720, 40, 150, 54), "Skip", false, ph ? 21 : 23)) { Story.Close(); return; } var e = Event.current; if (e.type == EventType.MouseDown && e.button == 0) { e.Use(); if (Story.T > .35f) { g.sound.Play("whoosh_light", .4f); Story.Next(); } }
        }
        static Texture2D fade; static Texture2D Fade() { if (fade) return fade; fade = new Texture2D(1, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < 128; y++) { float u = 1 - y / 127f; fade.SetPixel(0, y, new Color(.09f, .04f, .14f, Mathf.Clamp01(u * u * (3 - 2 * u) * 1.25f) * .94f)); } fade.Apply(); return fade; }
        Texture2D CoverOf(string n) { if (!covers.TryGetValue(n, out var t) || !t) { var big = Story.Picture(n); var rt = RenderTexture.GetTemporary(480, 270, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); bool srgb = GL.sRGBWrite; GL.sRGBWrite = true; Graphics.Blit(big, rt); GL.sRGBWrite = srgb; var old = RenderTexture.active; RenderTexture.active = rt; t = new Texture2D(480, 270, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp }; t.ReadPixels(new Rect(0, 0, 480, 270), 0, 0); t.Apply(false, true); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.Destroy(big); covers[n] = t; } return t; }
        /// <summary>One chapter in the Collection.</summary>
        void Chapter(Rect r, int i, int size) { bool on = Story.Can(i); Fill(r, Plum); var p = new Rect(r.x + 6 * S, r.y + 6 * S, r.width - 12 * S, r.height - (size + 24) * S); if (on) Cover(p, CoverOf(Story.Cover[i]), 1, 1, .35f); else { Ink = new Color(0, 0, 0, .35f); GUI.DrawTexture(p, Texture2D.whiteTexture); Ink = Color.white; float k = 48 * S; Icon(new Rect(p.center.x - k / 2, p.center.y - k / 2, k, k), "i_lock", Dim); } Edge(r, on ? Over(r) ? Moon : Art.Ui(0xffd890, .6f) : new Color(1, 1, 1, .1f)); Txt(new Rect(r.x, r.yMax - (size + 16) * S, r.width, (size + 10) * S), on ? Story.Name[i] : Story.How[i], on ? size : size - 3, on ? Moon : Dim, 1, TextAnchor.MiddleCenter); if (on && Hit(r)) { g.sound.Play("click", .7f); Story.Reading = true; var pages = Story.Of(i, Story.LastHero(g.sel)); Story.Reading = false; Story.Show(pages); } }
        /// <summary>What the player has to do next in the story.</summary>
        static string Goal { get { if (Pref.Seals == 3) return Pref.Ended != 0 ? !Pref.Page ? "Over the tower it is still night. Win on The First Mage's Tower." : !Pref.Cross ? "The dead still wait at the harbour. Win on The Last Ferry." : "The sun is up and the ferry goes again. The Abyss stays open." : "The grave is open. Win on The Old Graveyard, Abyss 10 or deeper, and face the First Mage."; bool deep = false; for (int m = 0; m < 3; m++) deep |= Pref.Open(m) > 4; return deep ? $"Seals broken: {Pref.Seals} of 3. Win Abyss 10 on a map to break its seal." : "Survive the night for fifteen minutes, then face what rules it."; } }
    }
}
