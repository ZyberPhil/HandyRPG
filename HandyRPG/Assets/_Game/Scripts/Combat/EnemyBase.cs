using UnityEngine;
using HandyRPG.Data;

namespace HandyRPG.Combat
{
    /// <summary>
    /// Basis-Gegner-Komponente. Speichert EnemyData-Referenz und Defense-Stat.
    /// </summary>
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] public EnemyData data;

        private int defense;
        private HealthComponent health;

        public int Defense => defense;

        void Awake()
        {
            health = GetComponent<HealthComponent>();
        }

        void Start()
        {
            if (data != null)
            {
                defense = data.defense;
                health.Initialize(data.health);
            }
        }

        public int GetAttack() => data ? data.attack : 0;
    }
}
