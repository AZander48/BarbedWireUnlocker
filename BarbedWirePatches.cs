using HarmonyLib;
using UnityEngine;
using System.Reflection;
using BepInEx.Logging;

namespace BarbedWireUnlocker
{
    [HarmonyPatch]
    public class BarbedWirePatches
    {
        private static ManualLogSource? logger;
        private static bool hasAttemptedUnlock = false;

        public static void SetLogger(ManualLogSource logSource)
        {
            logger = logSource;
        }

        public static void ResetUnlockAttempt()
        {
            hasAttemptedUnlock = false;
            logger?.LogInfo("Reset unlock attempt flag - next unlock attempt will be allowed");
        }

        [HarmonyPatch]
        internal static class HeroController_Start_Patch
        {
            // gets the method that allows the player to start controlling the player
            private static MethodBase TargetMethod()
            {
                System.Type type = AccessTools.TypeByName("HeroController");
                if (type == null)
                {
                    throw new System.Exception("Could not find type HeroController");
                }
                return AccessTools.Method(type, "Start", (System.Type[])null, (System.Type[])null);
            }
            
            // modifies start method after herocontroller initializes
            private static void Postfix(object __instance)
            {
                // Get plugin instance using static reference
                logger?.LogInfo("🔍 HeroController.Start patch triggered!");
                var plugin = BarbedWireUnlocker.Instance;

                if (plugin.configUI.unlockBarbedWireAtStart.Value)
                {
                    plugin.configUI.unlockBarbedWire.Value = true;
                    plugin.UnlockBarbedWireTool();
                    logger?.LogInfo("Barbed wire tool unlocked at start");
                }

                if (plugin.configUI.equipBarbedWireAtStart.Value)
                {

                    plugin.EquipBarbedWireToolAtStart();
                    logger?.LogInfo("Barbed wire tool equipped at start");
                }

                plugin.barbedWireModifier.SetDamageDealtModifier();
                plugin.barbedWireModifier.SetDamageTakenModifier();
            }
        }
    }
}
