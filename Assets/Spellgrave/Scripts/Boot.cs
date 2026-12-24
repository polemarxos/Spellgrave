using UnityEngine;
namespace Spellgrave
{
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Go() { Debug.Log("[Spellgrave] boot"); }
    }
}
