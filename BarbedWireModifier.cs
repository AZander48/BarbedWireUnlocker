


using BepInEx.Logging;
using GlobalSettings;

namespace BarbedWireUnlocker
{
    public class BarbedWireModifier
    {
        private readonly BepInEx.Logging.ManualLogSource logger;
        private readonly BarbedWireUnlocker barbedWireUnlocker;


        public BarbedWireModifier(BepInEx.Logging.ManualLogSource logger, BarbedWireUnlocker barbedWireUnlocker)
        {
            this.logger = logger;
            this.barbedWireUnlocker = barbedWireUnlocker;
        }

        public void SetDamageDealtModifier()
        {
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageDealtMultiplier before: "+ Gameplay.Get().barbedWireDamageDealtMultiplier);
            Gameplay.Get().barbedWireDamageDealtMultiplier = barbedWireUnlocker.configUI.damageDealtMultipler.Value;
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageDealtMultiplier after: "+ Gameplay.Get().barbedWireDamageDealtMultiplier);
        }
        
        public void SetDamageDealtModifier(int value)
        {
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageDealtMultiplier before: "+ Gameplay.Get().barbedWireDamageDealtMultiplier);
            Gameplay.Get().barbedWireDamageDealtMultiplier = value;
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageDealtMultiplier after: "+ Gameplay.Get().barbedWireDamageDealtMultiplier);

        }
        public void SetDamageTakenModifier()
        {
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageTakenMultiplier before: "+ Gameplay.Get().barbedWireDamageTakenMultiplier);
            Gameplay.Get().barbedWireDamageTakenMultiplier = barbedWireUnlocker.configUI.damageTakenMultipler.Value;
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageTakenMultiplier after: "+ Gameplay.Get().barbedWireDamageTakenMultiplier);
        }
        
        public void SetDamageTakenModifier(int value)
        {
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageTakenMultiplier before: "+ Gameplay.Get().barbedWireDamageTakenMultiplier);
            Gameplay.Get().barbedWireDamageTakenMultiplier = value;
            if (barbedWireUnlocker.configUI.debugMode.Value) logger.LogInfo("barbedWireDamageTakenMultiplier after: "+ Gameplay.Get().barbedWireDamageTakenMultiplier);
        }
    }
}