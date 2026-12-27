using System;

namespace Spellgrave
{
    /// <summary>One piece of advice after a night: the first thing that would have helped most.</summary>
    public static class Lesson
    {
        public static string Of(Sim s)
        {
            var i = s.info; int worn = 0, ups = 0, best = 0; foreach (var g in s.load.gear) if (g != null) worn++; foreach (int u in s.load.ups) ups += u; foreach (int l in s.H.sk) best = Math.Max(best, l);
            if (s.won > 0) return s.load.diff < 4 ? "Try the next difficulty. It pays more souls and brings better gear." : "Go one level deeper into the Abyss. It pays more souls every time.";
            if (ups == 0 && s.load.daily == null) return "You have no upgrades yet. Buy some in the menu, they stay with you for good.";
            if (worn < 7 && s.load.daily == null) return $"You wore {worn} of 7 pieces of gear. Mini-bosses and bosses bring the rest.";
            if (i.fusions == 0 && s.t > 300) return $"You made no fusion. Bring two skills that belong together to level {s.FuseAt} and they become one.";
            if (best < 5 && s.t > 420) return "None of your skills reached level 5. Choose fewer skills and raise them higher.";
            int top = -1; for (int k = 0; k < (int)Ty.Count; k++) if (i.hurt[k] > 0 && (top < 0 || i.hurt[k] > i.hurt[top])) top = k; var T = top < 0 ? null : EnemyDef.All[top];
            if (s.boss != null || T != null && (T.boss || T.mini)) return "The boss marks the ground before he strikes. Keep one dash ready for that.";
            if (T != null && T.boom) return "The ones who explode hurt you most. Hit them from afar or dash away in time.";
            if (T != null && T.range > 0) return "Those who shoot hurt you most. Go for them first, they stop to aim.";
            if (T != null && T.big) return "The big ones hurt you most. Walk in circles and don't let them corner you.";
            return "The crowd hurt you most. Keep moving, and dash out where it is thinnest.";
        }
    }
}
