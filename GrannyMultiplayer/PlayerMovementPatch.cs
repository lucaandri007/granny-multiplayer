// PlayerMovementPatch.cs

using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GrannyMultiplayer
{
    // This patch targets the 'Update' method within the game's 'MobileFPS' class.
    [HarmonyPatch(typeof(MobileFPS), "Update")]
    public class PlayerMovementPatch
    {
        // This Postfix code runs every frame, immediately after the original 'Update' method finishes.
        static void Postfix(MobileFPS __instance)
        {
            // '__instance' gives us a reference to the specific MobileFPS object.
            Vector3 currentPosition = __instance.transform.position;

            // This message will stream to the console if the patch is working.
            MelonLogger.Msg($"Player Position: {currentPosition}");
        }
    }
}