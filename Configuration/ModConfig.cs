using BepInEx.Configuration;

namespace SafeLox.Configuration
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> ModEnabled { get; private set; } = null!;
        public static ConfigEntry<bool> OnlyTamedLox { get; private set; } = null!;
        public static ConfigEntry<bool> BlockWearNTear { get; private set; } = null!;
        public static ConfigEntry<bool> BlockDestructibles { get; private set; } = null!;
        public static ConfigEntry<bool> ZeroOutDamageInsteadOfSkip { get; private set; } = null!;

        public static void Initialize(ConfigFile config)
        {
            ModEnabled = config.Bind(
                "General",
                "Enabled",
                true,
                "Enable or disable SafeLox completely."
            );

            OnlyTamedLox = config.Bind(
                "Behavior",
                "OnlyTamedLox",
                false,
                "If true, only tamed Loxes are prevented from damaging structures. If false, ALL Loxes (wild and tamed) deal 0 structure damage."
            );

            BlockWearNTear = config.Bind(
                "Protection",
                "BlockPlayerStructures",
                true,
                "Prevent Loxes from damaging any player-built structures, walls, roofs, chests, crafting stations, and wards (WearNTear)."
            );

            BlockDestructibles = config.Bind(
                "Protection",
                "BlockDestructibles",
                true,
                "Prevent Loxes from damaging world destructible props/objects (Destructible)."
            );

            ZeroOutDamageInsteadOfSkip = config.Bind(
                "Visuals",
                "ShowZeroDamageText",
                false,
                "If false (recommended), completely cancels structure hits with no sparks/sound/0-text spam. If true, lets the hit pass with 0 damage."
            );
        }
    }
}
