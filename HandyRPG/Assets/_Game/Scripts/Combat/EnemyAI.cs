using UnityEngine;
using System.Collections;

namespace HandyRPG.Combat
{
    /// <summary>
    /// Gegner-KI mit Idle, Chase, Attack States.
    /// </summary>
    public enum AIState { Idle, Chase, Attack, Dead }

    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyAI : MonoBehaviour
    {
        private AIState state = AIState.Idle;
        private Transform player;
        private HealthComponent health;
        private Rigidbody2D rb;
        private EnemyBase enemy;
        private float attackTimer;

        void Awake()
        {
            health = GetComponent<HealthComponent>();
            rb = GetComponent<Rigidbody2D>();
            enemy = GetComponent<EnemyBase>();
            health.OnDeath += OnDeath;
        }

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        void Update()
        {
            if (state == AIState.Dead || player == null) return;
            attackTimer -= Time.deltaTime;

            float dist = Vector2.Distance(transform.position, player.position);

            switch (state)
            {
                case AIState.Idle:
                    if (dist < enemy.data.detectionRadius) state = AIState.Chase;
                    break;
                case AIState.Chase:
                    if (dist <= enemy.data.attackRange) state = AIState.Attack;
                    else MoveTowards(player.position);
                    break;
                case AIState.Attack:
                    if (dist > enemy.data.attackRange * 1.2f) { state = AIState.Chase; break; }
                    if (attackTimer <= 0) PerformAttack();
                    break;
            }
        }

        void MoveTowards(Vector2 target)
        {
            Vector2 dir = ((Vector2)player.position - rb.position).normalized;
            rb.MovePosition(rb.position + dir * enemy.data.moveSpeed * Time.fixedDeltaTime);
        }

        void PerformAttack()
        {
            attackTimer = enemy.data.attackCooldown;
            if (player.TryGetComponent<HealthComponent>(out var ph))
            {
                int playerDef = player.GetComponent<PlayerStats>()?.Defense ?? 0;
                DamageSystem.ApplyDamage(ph, enemy.GetAttack(), playerDef);
            }
        }

        void OnDeath()
        {
            state = AIState.Dead;
            rb.velocity = Vector2.zero;
            StartCoroutine(DeathRoutine());
        }

        IEnumerator DeathRoutine()
        {
            yield return new WaitForSeconds(0.5f);
            Destroy(gameObject);
        }
    }
}
