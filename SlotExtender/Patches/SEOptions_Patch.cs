using HarmonyLib;
using Nautilus.Json;
using SlotExtender.Configuration;

namespace SlotExtender.Patches
{
    [HarmonyPatch(typeof(ConfigFile), nameof(ConfigFile.Save))]
    internal static class ConfigFileSave_Patch
    {
        [HarmonyPostfix]
        static void Postfix(ConfigFile __instance)
        {
            if (__instance is SEOptions options)
            {
                SEConfig.SyncFromOptions(options);
                SEConfig.KEYBINDINGS_Set();
                SlotHelper.ALLSLOTS_Update();
                uGUI_SlotTextHandler.Instance?.UpdateSlotText();
            }
        }
    }
}
