using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SafeLox.Configuration;

namespace SafeLox
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SafeLoxPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = "com.unclebug.safelox";
        public const string PluginName = "SafeLox";
        public const string PluginVersion = "1.0.0";

        public static SafeLoxPlugin Instance { get; private set; } = null!;
        public static ManualLogSource Log { get; private set; } = null!;

        private Harmony? _harmony;

        private void Awake()
        {
            Instance = this;
            Log = Logger;

            ModConfig.Initialize(Config);

            try
            {
                _harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGUID);
                Log.LogInfo($"{PluginName} v{PluginVersion} loaded. Lox structure damage is now blocked!");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to patch {PluginName}: {ex}");
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
            Log.LogInfo($"{PluginName} unloaded.");
        }
    }
}
