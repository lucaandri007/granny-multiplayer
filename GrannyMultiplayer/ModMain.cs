// ModMain.cs

using MelonLoader;
using HarmonyLib;

namespace GrannyMultiplayer
{
    // This class name 'ModMain' must match the one used in your AssemblyInfo.cs
    public class ModMain : MelonMod
    {
        public override void OnInitializeMelon()
        {
            // This message will appear if Melon Loader successfully loads the mod.
            LoggerInstance.Msg("Granny Multiplayer Mod Initialized!");

            // Applies all Harmony patches from this project.
            HarmonyInstance.PatchAll();
        }
    }
}