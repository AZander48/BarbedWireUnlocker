using BepInEx.Configuration;
using UnityEngine;
using BepInEx;
using System.Reflection;
using System.Linq;
using GlobalSettings;
using System;
using System.Runtime.CompilerServices;

namespace BarbedWireUnlocker
{
    public class ConfigUI
    {
        private readonly BepInEx.Logging.ManualLogSource logger;
        private readonly BarbedWireUnlocker barbedWireUnlocker;

        public ConfigEntry<bool> debugMode = null!;
        public ConfigEntry<bool> unlockBarbedWire = null!;
        public ConfigEntry<bool> unlockBarbedWireAtStart = null!;
        public ConfigEntry<bool> equipBarbedWire = null!;
        public ConfigEntry<bool> equipBarbedWireAtStart = null!;
        public ConfigEntry<float> damageDealtMultipler = null!;
        public ConfigEntry<float> damageTakenMultipler = null!;
        public ConfigEntry<bool> readAllTools = null!;

        public ConfigUI(BepInEx.Logging.ManualLogSource logger, BarbedWireUnlocker barbedWireUnlocker)
        {
            this.logger = logger;
            this.barbedWireUnlocker = barbedWireUnlocker;
        }

        public void InitializeConfigUI(BepInEx.Configuration.ConfigFile config)
        {
            debugMode = config.Bind("Debug", "DebugMode", false);
            unlockBarbedWireAtStart = config.Bind("Unlock", "Unlock Barbed Wire At Start", false);
            unlockBarbedWire = config.Bind("Unlock", "Unlock Barbed Wire", false);
            equipBarbedWireAtStart = config.Bind("Equip", "Equip Barbed Wire At Start", false);
            equipBarbedWire = config.Bind("Equip", "Equip Barbed Wire", false);
            damageDealtMultipler = config.Bind("Modifier", "Modifies Damage Dealt Multiplaer", 1.5f);
            damageTakenMultipler = config.Bind("Modifier", "Modifies Damage Taken Multiplaer", 2.0f);

            readAllTools = config.Bind(
                new ConfigDefinition("Barbed Wire Unlocker", "Read All Tools"),
                false,
                new ConfigDescription("Click to read all tools")
            );

            // Add event handler for the read all tools button
            readAllTools.SettingChanged += (sender, args) =>
            {
                if (readAllTools.Value)
                {
                    logger.LogInfo("Read All Tools button clicked!");
                    barbedWireUnlocker.ReadtoolItems();
                    // Reset the value so it can be clicked again
                    readAllTools.Value = false;
                }
            };

            unlockBarbedWire.SettingChanged += (sender, args) =>
            {
                if (unlockBarbedWire.Value)
                {
                    barbedWireUnlocker.UnlockBarbedWireTool();
                }
                else
                {
                    barbedWireUnlocker.LockBarbedWire();
                }
            };

            equipBarbedWire.SettingChanged += (sender, args) =>
            {
                if (equipBarbedWire.Value)
                {
                    barbedWireUnlocker.EquipBarbedWireTool();
                }
                else
                {
                    barbedWireUnlocker.UnequipBarbedWireTool();
                }
            };

            damageDealtMultipler.SettingChanged += (sender, args) =>
            {
                barbedWireUnlocker.barbedWireModifier.SetDamageDealtModifier();
            };

            damageTakenMultipler.SettingChanged += (sender, args) =>
            {
                barbedWireUnlocker.barbedWireModifier.SetDamageTakenModifier();
            };
        }
    }
}
