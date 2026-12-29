using System.Collections.Generic;
using UnityEngine;

namespace Spellgrave
{
    /// <summary>Playing the menus with a gamepad: everything that can be clicked is listed while it is drawn, the stick jumps to the nearest one in that direction.</summary>
    public partial class Hud
    {
        readonly List<Rect> spots = new List<Rect>(), mains = new List<Rect>(); List<Rect> seen = new List<Rect>(), seenMain = new List<Rect>(); Rect at; bool fire, fresh; string where = "";
        static Vector2 Mouse => Event.current.mousePosition; bool Over(Rect r) => g.pad ? Same(Real(r), at) : !Phone.On && r.Contains(Mouse); Rect Real(Rect r) => new Rect(r.position + grp, r.size); static bool Same(Rect a, Rect b) => Mathf.Abs(a.x - b.x) < 2 && Mathf.Abs(a.y - b.y) < 2 && Mathf.Abs(a.width - b.width) < 2;
        /// <summary>A place to click, with the mouse or with A on the gamepad.</summary>
        bool Hit(Rect r) { if (Event.current.type == EventType.Repaint) { var a = Real(r); spots.Add(a); if (fire && g.pad && Same(a, at)) { fire = false; return true; } } return GUI.Button(r, GUIContent.none, GUIStyle.none) && !g.pad && !(Phone.On && Phone.Dragged); }
        void NavFrame()
        {
            if (Event.current.type != EventType.Repaint) return; seen = new List<Rect>(spots); seenMain = new List<Rect>(mains); spots.Clear(); mains.Clear(); if (!g.pad || seen.Count == 0) return;
            string w = $"{g.mode}{g.page}{g.settings}{(Cloud.I ? Cloud.I.step : 0)}"; if (w != where) { where = w; fresh = true; fire = false; return; } if (fresh) { fresh = false; at = Start(); return; } if (seen.Exists(r => Same(r, at))) return; at = Near(at.center); // the button under the ring has gone: go to its neighbour
        }
        Rect Start() { if (g.page == Page.Gear && !g.settings) return Near(Phone.On ? X(286, 66, 80, 80).center : X(740, 112, 150, 158).center); Rect b = default; float most = -1; foreach (var r in seenMain) { float a = r.width * r.height; if (a > most) { most = a; b = r; } } return most > 0 ? b : seen[0]; } Rect Near(Vector2 p) { Rect b = seen[0]; float d = 1e9f; foreach (var r in seen) { float q = (r.center - p).sqrMagnitude; if (q < d) { d = q; b = r; } } return b; }
        void NavRing() { if (Event.current.type != EventType.Repaint) return; fire = false; if (!g.pad || at.width < 1 || g.mode == Mode.Pick || g.mode == Mode.Play && !g.settings) return; float o = 5 * S; Edge(new Rect(at.x - o, at.y - o, at.width + o * 2, at.height + o * 2), Color.white); Edge(new Rect(at.x - o - 2 * S, at.y - o - 2 * S, at.width + o * 2 + 4 * S, at.height + o * 2 + 4 * S), Art.Ui(0xffc46a)); }
        public void Press() => fire = true; /// <summary>Self-test.</summary>
        public bool OnDigits => digitAt.Exists(r => Same(r, at)); readonly List<Rect> digitAt = new List<Rect>();
        public void Move(int dx, int dy)
        {
            if (seen.Count == 0) return; if (at.width < 1) { at = Start(); return; } Rect best = at; float low = 1e9f; foreach (var r in seen)
            {
                if (Same(r, at)) continue; float ahead = dx != 0 ? (r.center.x - at.center.x) * dx : (r.center.y - at.center.y) * dy; if (ahead < 4 * S) continue; float side = dx != 0 ? Gap(r.yMin, r.yMax, at.yMin, at.yMax) : Gap(r.xMin, r.xMax, at.xMin, at.xMax), off = dx != 0 ? Mathf.Abs(r.center.y - at.center.y) : Mathf.Abs(r.center.x - at.center.x); float v = ahead + side * 3 + off * .35f; if (v < low) { low = v; best = r; }
            }
            if (!Same(best, at)) { at = best; g.sound.Play("ui_hover", .4f); }
        }
        /// <summary>Self-test: how many of the buttons on this page the stick can get to.</summary>
        public (int, int, string) Reach() { var got = new List<Rect>(); var todo = new Queue<Rect>(); at = Start(); got.Add(at); todo.Enqueue(at); while (todo.Count > 0) { var from = todo.Dequeue(); foreach (var (x, y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { at = from; Move(x, y); if (!got.Exists(r => Same(r, at))) { got.Add(at); todo.Enqueue(at); } } } string miss = ""; foreach (var r in seen) if (!got.Exists(q => Same(q, r))) miss += $" {r.x / S:0},{r.y / S:0}"; at = Start(); return (seen.Count - (miss == "" ? 0 : miss.Trim().Split(' ').Length), seen.Count, miss); }
        static float Gap(float a0, float a1, float b0, float b1) => Mathf.Max(0, Mathf.Max(a0, b0) - Mathf.Min(a1, b1));
    }
}
