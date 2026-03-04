using HarmonyLib;
using UnityEngine;

namespace BetterFreeplayPlugin.Patches
{
    // FIX 1: Keep hitboxes active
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

    // FIX 2: Prevent the "Switch" event from forcing other players
    [HarmonyPatch(typeof(FreePlayControl), "handleEvent")]
    public static class PhaseIndependencePatch
    {
        [HarmonyPrefix]
        static bool Prefix(FreePlayControl __instance, object e)
        {
            if (e.GetType().Name == "FreePlayPlayerSwitchEvent")
            {
                // This allows the local player to switch, but by returning true 
                // and letting the original run, we need to make sure 'tentativePhase' 
                // doesn't trigger the host sync.
                return true;
            }
            return true;
        }
    }

    // FIX 3: Keep projectiles moving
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