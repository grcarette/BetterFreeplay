using GameEvent;
using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BetterFreeplayPlugin.Patches
{
    [HarmonyPatch(typeof(FreePlayControl), "Update")]
    public static class ForceNoResetPatch
    {
        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldc_I4_1 && codes[i - 1].ToString().Contains("get_Count"))
                {
                    codes[i].opcode = OpCodes.Ldc_I4_M1;
                }
            }
            return codes;
        }
    }

    [HarmonyPatch(typeof(FreePlayControl))]
    internal class CycleResetShiftPatch
    {
        public static bool SuppressReset = false;

        [HarmonyPatch("ToPlaceMode")]
        [HarmonyPrefix]
        static void PrePlaceMode() => SuppressReset = true;

        [HarmonyPatch("ToPlaceMode")]
        [HarmonyPostfix]
        static void PostPlaceMode() => SuppressReset = false;

        [HarmonyPatch("ToPlayMode")]
        [HarmonyPostfix]
        static void TriggerPlayReset() => GameEventManager.SendEvent(new LevelResetEvent());
    }

    [HarmonyPatch(typeof(GameEventManager), "SendEvent")]
    public static class EventBlocker
    {
        [HarmonyPrefix]
        static bool Prefix(object e)
        {
            if (CycleResetShiftPatch.SuppressReset)
            {
                string eventName = e.GetType().Name;
                if (eventName == "LevelResetEvent" || eventName == "ClearProjectiles") return false;
            }
            return true;
        }
    }
}