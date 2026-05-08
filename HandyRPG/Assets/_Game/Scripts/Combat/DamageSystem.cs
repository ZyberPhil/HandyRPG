using UnityEngine;

namespace HandyRPG.Combat
{
    /// <summary>
    /// Zentrale Schadensberechnung und Anwendung.
    /// Formel: Damage = (Attack - Defense * 0.5) * Multiplier
    /// Mit Kritischen Treffern (10% Chance, 2x Multiplikator)
    /// </summary>
    public static class DamageSystem
    {
        private const float CRIT_CHANCE_BASE = 0.10f;  // 10%
        private const float CRIT_MULTIPLIER = 2.0f;
        private const float MIN_DAMAGE_FRACTION = 0.05f;

        /// <summary>
        /// Berechnet Schaden nach Formel.
        /// Gibt (finalDamage, isCritical) zurück.
        /// </summary>
        public static (int damage, bool isCrit) Calculate(
            int attackerAtk, int defenderDef,
            float multiplier = 1f, float critChanceBonus = 0f)
        {
            float rawDamage = Mathf.Max(attackerAtk - defenderDef * 0.5f, 1f);
            float scaled = rawDamage * multiplier;

            bool isCrit = Random.value < (CRIT_CHANCE_BASE + critChanceBonus);
            if (isCrit) scaled *= CRIT_MULTIPLIER;

            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(scaled));
            return (finalDamage, isCrit);
        }

        /// <summary>Wendet Schaden auf HealthComponent an.</summary>
        public static void ApplyDamage(
            HealthComponent target, int attackerAtk, int defenderDef,
            float multiplier = 1f, float critChanceBonus = 0f)
        {
            if (target == null || target.IsDead) return;
            var (dmg, isCrit) = Calculate(attackerAtk, defenderDef, multiplier, critChanceBonus);
            target.TakeDamage(dmg, isCrit);
        }
    }
}
