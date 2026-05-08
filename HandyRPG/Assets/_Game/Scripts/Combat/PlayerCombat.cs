using UnityEngine;
using System.Collections;
using HandyRPG.Data;

namespace HandyRPG.Combat
{
    /// <summary>
    /// Spieler-Kampflogik: Basis-Angriff, Skill-Aktivierung.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask enemyLayer;

        [Header("Config")]
        [SerializeField] private float attackRadius = 1.5f;

        private PlayerStats stats;
        private float attackCooldown;
        private bool isAttacking;
        private float[] skillCooldowns = new float[3];

        void Awake()
        {
            stats = GetComponent<PlayerStats>();
        }

        void Update()
        {
            attackCooldown = Mathf.Max(0, attackCooldown - Time.deltaTime);
            for (int i = 0; i < skillCooldowns.Length; i++)
                skillCooldowns[i] = Mathf.Max(0, skillCooldowns[i] - Time.deltaTime);
        }

        public void BasicAttack()
        {
            if (attackCooldown > 0 || isAttacking) return;
            attackCooldown = 1f / stats.AttackSpeed;
            StartCoroutine(AttackRoutine());
        }

        private IEnumerator AttackRoutine()
        {
            isAttacking = true;
            yield return new WaitForSeconds(0.15f);  // Hit-Frame timing

            Collider2D[] hits = Physics2D.OverlapCircleAll(
                attackPoint.position, attackRadius, enemyLayer);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<HealthComponent>(out var hp))
                {
                    int def = hit.TryGetComponent<EnemyBase>(out var e) ? e.Defense : 0;
                    DamageSystem.ApplyDamage(hp, stats.Attack, def);
                }
            }

            // Haptic feedback
            if (hits.Length > 0) Handheld.Vibrate();

            yield return new WaitForSeconds(0.2f);
            isAttacking = false;
        }

        public void UseSkill(int slotIndex)
        {
            if (slotIndex >= stats.EquippedSkills.Length) return;
            SkillData skill = stats.EquippedSkills[slotIndex];
            if (skill == null || skillCooldowns[slotIndex] > 0) return;

            skillCooldowns[slotIndex] = skill.cooldownSeconds;
            StartCoroutine(ExecuteSkill(skill));
        }

        private IEnumerator ExecuteSkill(SkillData skill)
        {
            if (skill.castVFX != null)
                Instantiate(skill.castVFX, attackPoint.position, Quaternion.identity);

            yield return new WaitForSeconds(0.1f);

            if (skill.aoeRadius > 0)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(
                    transform.position, skill.aoeRadius + skill.castRange, enemyLayer);
                foreach (var hit in hits)
                {
                    if (hit.TryGetComponent<HealthComponent>(out var hp))
                    {
                        int def = hit.TryGetComponent<EnemyBase>(out var e) ? e.Defense : 0;
                        DamageSystem.ApplyDamage(hp, stats.Attack, def, skill.damageMultiplier);
                    }
                }
            }
            else
            {
                Collider2D nearest = FindNearest(enemyLayer, skill.castRange);
                if (nearest != null && nearest.TryGetComponent<HealthComponent>(out var hp))
                {
                    int def = nearest.TryGetComponent<EnemyBase>(out var e) ? e.Defense : 0;
                    DamageSystem.ApplyDamage(hp, stats.Attack, def, skill.damageMultiplier);
                    if (skill.hitVFX != null)
                        Instantiate(skill.hitVFX, nearest.transform.position, Quaternion.identity);
                }
            }
        }

        private Collider2D FindNearest(LayerMask layer, float radius)
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, radius, layer);
            if (cols.Length == 0) return null;
            Collider2D best = null;
            float bestDist = float.MaxValue;
            foreach (var c in cols)
            {
                float d = Vector2.Distance(transform.position, c.transform.position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            return best;
        }

        public float GetSkillCooldown(int slotIndex)
        {
            return slotIndex < skillCooldowns.Length ? skillCooldowns[slotIndex] : 0;
        }
    }
}
