using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CompassAlways
{
    [BepInPlugin("com.Brigtopian.compassalways", "Compass Always", "1.2.1")]
    public class CompassMod : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;

        private void Awake()
        {
            Logger = base.Logger;
            Logger.LogInfo("Compass Always mod loaded and patching.");
            
            Harmony harmony = new Harmony("com.Brigtopian.compassalways");
            harmony.PatchAll();
        }
    }

    // This class patches the notch cost
    [HarmonyPatch(typeof(PlayerData))]
    public static class CompassCostPatch
    {
        // This patch targets the "SetupNewPlayerData" method.
        [HarmonyPatch("SetupNewPlayerData")]
        [HarmonyPostfix]
        private static void Postfix(PlayerData __instance)
        {
            // Set the Wayward Compass notch cost to 0.
            __instance.CharmCost_2 = 0;
        }
    }

    // This class patches the charm's equipped state
    [HarmonyPatch(typeof(GameManager))]
    public static class CompassEquipPatch
    {
        // This patch targets the "GetCurrentMapZone" method.
        [HarmonyPatch("GetCurrentMapZone")]
        [HarmonyPrefix]
        private static void Prefix(GameManager __instance)
        {
            // Force the Wayward Compass to be equipped by setting its flag to true.
            __instance.playerData.equippedCharm_2 = true;
        }
    }
}