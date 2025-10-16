using System.Reflection;
using HarmonyLib;
using GlobalSettings;

namespace BarbedWireUnlocker
{
    public class OnStartManager
    {
        private readonly BepInEx.Logging.ManualLogSource logger;

        

        public OnStartManager(BepInEx.Logging.ManualLogSource logger)
        {
            this.logger = logger;
        }
    }
}