using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FreeplayRespawnMod
{
    [BepInPlugin("com.Bojack.uch.BetterFreeplay", "BetterFreeplay", "1.0.0")]
    public class BetterFreeplayPlugin : BaseUnityPlugin
    {
        public static ConfigEntry<KeyCode> SetSpawnKey;
        public static ConfigEntry<KeyCode> ResetSpawnKey;
        public static ConfigEntry<bool> EnableInvincibility;

        private void Awake()
        {
            SetSpawnKey = Config.Bind("Controls", "SetSpawnKey", KeyCode.P, "Move spawn");
            ResetSpawnKey = Config.Bind("Controls", "ResetSpawnKey", KeyCode.O, "Reset spawn");
            EnableInvincibility = Config.Bind("General", "EnableInvincibility", false, "Toggle respawn invincibility");

            var harmony = new Harmony("com.Bojack.uch.BetterFreeplay");
            harmony.PatchAll();
        }
    }
}