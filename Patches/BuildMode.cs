using HarmonyLib;
using UnityEngine;

namespace BetterFreeplayPlugin.Patches
{
    [HarmonyPatch(typeof(Placeable), "EnablePlaced")]
    public static class KeepHitboxesDangerousPatch
    {
        [HarmonyPrefix]
        static bool Prefix(Placeable __instance)
        {
            if (GameSettings.GetInstance()?.GameMode == GameState.GameMode.FREEPLAY)
            {
                __instance.Enable();
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(FreePlayControl), "handleEvent")]
    public static class PhaseIndependencePatch
    {
        [HarmonyPrefix]
        static bool Prefix(FreePlayControl __instance, object e)
        {
            if (e.GetType().Name == "FreePlayPlayerSwitchEvent")
            {
                return true;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ActiveBlock), "set_Active")]
    public static class TrapPersistencePatch
    {
        [HarmonyPrefix]
        static void Prefix(ref bool value)
        {
            if (GameSettings.GetInstance()?.GameMode == GameState.GameMode.FREEPLAY)
            {
                value = true;
            }
        }
    }
    [HarmonyPatch(typeof(ColliderModeControl), "SwitchToMode")]
    public static class WireColliderPatch
    {
        [HarmonyPrefix]
        static bool Prefix(ColliderModeControl __instance, ref ColliderModeEnum newPhase)
        {
            if (GameSettings.GetInstance()?.GameMode == GameState.GameMode.FREEPLAY && newPhase == ColliderModeEnum.PlacedPhase)
            {
                var placeable = __instance.GetComponentInParent<Placeable>();
                if (placeable != null && placeable.Name != null && placeable.Name.Contains("Barbed Wire"))
                {
                    newPhase = ColliderModeEnum.RunPhase;
                }
            }
            return true;
        }
    }
}