using HarmonyLib;
using SafeLox.Configuration;
using SafeLox.Core;

namespace SafeLox.Patches
{
    [HarmonyPatch(typeof(WearNTear))]
    public static class WearNTearDamagePatches
    {
        [HarmonyPatch(nameof(WearNTear.Damage))]
        [HarmonyPrefix]
        public static bool Damage_Prefix(HitData hit)
        {
            if (!ModConfig.BlockWearNTear.Value || !LoxHelper.ShouldBlockStructureDamage(hit))
            {
                return true;
            }

            if (ModConfig.ZeroOutDamageInsteadOfSkip.Value)
            {
                LoxHelper.ZeroDamage(hit);
                return true;
            }

            return false;
        }

        [HarmonyPatch("RPC_Damage")]
        [HarmonyPrefix]
        public static bool RPC_Damage_Prefix(HitData hit)
        {
            if (!ModConfig.BlockWearNTear.Value || !LoxHelper.ShouldBlockStructureDamage(hit))
            {
                return true;
            }

            if (ModConfig.ZeroOutDamageInsteadOfSkip.Value)
            {
                LoxHelper.ZeroDamage(hit);
                return true;
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(Destructible))]
    public static class DestructibleDamagePatches
    {
        [HarmonyPatch(nameof(Destructible.Damage))]
        [HarmonyPrefix]
        public static bool Damage_Prefix(HitData hit)
        {
            if (!ModConfig.BlockDestructibles.Value || !LoxHelper.ShouldBlockStructureDamage(hit))
            {
                return true;
            }

            if (ModConfig.ZeroOutDamageInsteadOfSkip.Value)
            {
                LoxHelper.ZeroDamage(hit);
                return true;
            }

            return false;
        }

        [HarmonyPatch("RPC_Damage")]
        [HarmonyPrefix]
        public static bool RPC_Damage_Prefix(HitData hit)
        {
            if (!ModConfig.BlockDestructibles.Value || !LoxHelper.ShouldBlockStructureDamage(hit))
            {
                return true;
            }

            if (ModConfig.ZeroOutDamageInsteadOfSkip.Value)
            {
                LoxHelper.ZeroDamage(hit);
                return true;
            }

            return false;
        }
    }
}
