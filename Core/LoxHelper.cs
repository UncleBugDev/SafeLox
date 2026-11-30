using SafeLox.Configuration;

namespace SafeLox.Core
{
    public static class LoxHelper
    {
        private const string LoxLocalizedName = "$enemy_lox";
        private const string LoxPrefabName = "Lox";
        private const string LoxCalfPrefabName = "Lox_Calf";

        public static bool ShouldBlockStructureDamage(HitData? hit)
        {
            if (!ModConfig.ModEnabled.Value || hit == null || !hit.HaveAttacker())
            {
                return false;
            }

            Character? attacker = hit.GetAttacker();
            if (attacker == null)
            {
                return false;
            }

            if (!IsLox(attacker))
            {
                return false;
            }

            if (ModConfig.OnlyTamedLox.Value && !attacker.IsTamed())
            {
                return false;
            }

            return true;
        }

        public static bool IsLox(Character attacker)
        {
            if (attacker.m_name == LoxLocalizedName)
            {
                return true;
            }

            string prefabName = Utils.GetPrefabName(attacker.gameObject);
            return prefabName == LoxPrefabName || prefabName == LoxCalfPrefabName;
        }

        public static void ZeroDamage(HitData hit)
        {
            hit.m_damage.Modify(0f);
            hit.m_pushForce = 0f;
            hit.m_staggerMultiplier = 0f;
        }
    }
}
