using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Microsoft.CodeAnalysis;
using UnityEngine;

namespace BarbedWireUnlocker;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class BarbedWireUnlocker : BaseUnityPlugin
{
    // Use the inherited Logger property instead of hiding it
    private Harmony harmony = null!;
    
    // Make Logger accessible to managers
    public new BepInEx.Logging.ManualLogSource Logger => base.Logger;

    public static BarbedWireUnlocker Instance { get; private set; } = null!;

    // Manager instances
    public ConfigUI configUI = null!;
    public BarbedWireModifier barbedWireModifier;

    private void Awake()
    {
        try
        {
            // Put your initialization logic here
            Logger.LogInfo($"=== {PluginInfo.PLUGIN_NAME} v{PluginInfo.PLUGIN_VERSION} Starting ===");
            Logger.LogInfo($"Plugin GUID: {PluginInfo.PLUGIN_GUID}");
            
            // Initialize Harmony
            harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            harmony.PatchAll();
            Logger.LogInfo("Harmony patches applied successfully!");

            // Set the static instance for patches to access
            Instance = this;

            // Initialize managers
            configUI = new ConfigUI(Logger, this);
            barbedWireModifier = new BarbedWireModifier(Logger, this);

            // Initialize config UI
            configUI.InitializeConfigUI(Config);

            // Set up the logger for patches
            BarbedWirePatches.SetLogger(Logger);

            // Log config file location for debugging
            if (configUI.debugMode.Value) Logger.LogInfo($"Config file location: {Config.ConfigFilePath}");
            
            Logger.LogInfo($"=== {PluginInfo.PLUGIN_NAME} initialization COMPLETED ===");
        }
        catch (Exception ex)
        {
            Logger.LogError($"❌ ERROR during {PluginInfo.PLUGIN_NAME} initialization: {ex.Message}");
            Logger.LogError($"Stack trace: {ex.StackTrace}");
        }
    }

    
    private void OnDestroy()
    {
        // Clean up Harmony patches when mod is unloaded
        harmony?.UnpatchSelf();
    }

    public void UnlockBarbedWireTool()
    {
        Logger.LogInfo("Manual unlock requested for barbedWire tool...");
        try
        {
            // Find the barbedWire tool item
            var toolItem = GlobalSettings.Gameplay.BarbedWireTool;
            if (toolItem != null)
            {
                if (configUI.debugMode.Value) Logger.LogInfo("Found barbedWire tool, unlocking and equipping...");

                // First unlock the tool
                toolItem.Unlock(null, ToolItem.PopupFlags.Default);
                Logger.LogInfo("BarbedWire tool unlocked successfully!");
            }
            else
            {
                Logger.LogWarning("Could not find barbedWire tool item");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error unlocking/equipping barbedWire tool: {ex.Message}");
        }
    }
    

    public void LockBarbedWire()
    {
        Logger.LogInfo("Manual unlock requested for barbedWire tool...");
        try
        {
            // Find the barbedWire tool item
            var toolItem = GlobalSettings.Gameplay.BarbedWireTool;
            if (toolItem != null && toolItem.IsUnlocked)
            {
                if (configUI.debugMode.Value) Logger.LogInfo("Found barbedWire tool, unlocking and equipping...");
                toolItem.Lock();
                Logger.LogInfo("BarbedWire tool unlocked successfully!");
            }
            else
            {
                Logger.LogWarning("Could not find barbedWire tool item");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error unlocking/equipping barbedWire tool: {ex.Message}");
        }
    }

    public void ResetUnlockAttempt()
    {
        BarbedWirePatches.ResetUnlockAttempt();
    }

    public void EquipBarbedWireTool()
    {
        try
        {
            var toolItem = GlobalSettings.Gameplay.BarbedWireTool;
            if (toolItem != null)
            {
                if (!configUI.unlockBarbedWire.Value) configUI.unlockBarbedWire.Value = true;

                if (!toolItem.IsUnlockedNotHidden)
                {
                    if (configUI.debugMode.Value) Logger.LogInfo($"{toolItem.name} is not unlocked! Unlocking now...");
                    UnlockBarbedWireTool();
                    if (configUI.debugMode.Value) Logger.LogInfo($"{toolItem.name} is now unlocked.");
                }

                ToolItemManager.SetExtraEquippedTool("0", toolItem);
                ToolItemManager.SendEquippedChangedEvent();
                Logger.LogInfo("BarbedWire tool equipped successfully!");
            }
            else
            {
                Logger.LogWarning("Could not find barbedWire tool item");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error equipping barbedWire tool: {ex.Message}");
        }
    }


    public void EquipBarbedWireToolAtStart()
    {
        try
        {
            var toolItem = GlobalSettings.Gameplay.BarbedWireTool;
            if (toolItem != null)
            {
                if (!configUI.unlockBarbedWireAtStart.Value) configUI.unlockBarbedWireAtStart.Value = true;

                if (!toolItem.IsUnlockedNotHidden)
                {
                    if (configUI.debugMode.Value) Logger.LogInfo($"{toolItem.name} is not unlocked! Unlocking now...");
                    UnlockBarbedWireTool();
                    if (configUI.debugMode.Value) Logger.LogInfo($"{toolItem.name} is now unlocked.");
                }

                ToolItemManager.AutoEquip(toolItem);
                ToolItemManager.SendEquippedChangedEvent();
                Logger.LogInfo("BarbedWire tool equipped successfully!");
            }
            else
            {
                Logger.LogWarning("Could not find barbedWire tool item");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error equipping barbedWire tool: {ex.Message}");
        }
    }


    public void UnequipBarbedWireTool()
    {
        try
        {
            var toolItem = GlobalSettings.Gameplay.BarbedWireTool;
            if (toolItem != null)
            {
                if (toolItem.IsUnlockedNotHidden)
                {
                    ToolItemManager.UnequipTool(toolItem);
                    Logger.LogInfo("BarbedWire tool unequipped successfully!");
                    ToolItemManager.SendEquippedChangedEvent();
                }
                else
                {
                    Logger.LogInfo("BarbedWire tool is not equiped!");
                }

            }
            else
            {
                Logger.LogWarning("Could not find barbedWire tool item");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error equipping barbedWire tool: {ex.Message}");
        }
    }

    public void ReadtoolItems()
    {
        var toolItems = ToolItemManager.GetAllTools();
        foreach (var toolItem in toolItems)
        {
            Logger.LogInfo($"ToolItem: {toolItem.name}");
        }
    }

}