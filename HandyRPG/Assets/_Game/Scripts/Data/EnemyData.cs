using UnityEngine;

namespace HandyRPG.Data
{
    /// <summary>
    /// Enums für Enemy-Klassifizierung und Verhalten.
    /// </summary>
    public enum EnemyTier { Common, Elite, Boss }
    public enum EnemyBehavior { Melee, Ranged, Charger, Summoner }

    /// <summary>
    /// ScriptableObject für Gegner-Definitionen.
    /// Speichert Stats, Belohnungen und Skalierung nach Dungeon-Etage.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEnemy", menuName = "DungeonRift/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        public string enemyName;
        public EnemyTier tier;
        public EnemyBehavior behavior;
        public GameObject prefab;

        [Header("Stats")]
        public int health;
        public int attack;
        public int defense;
        public float moveSpeed;
        public float detectionRadius = 8f;
        public float attackRange = 1.2f;
        public float attackCooldown = 1.5f;

        [Header("Rewards")]
        public int goldMin;
        public int goldMax;
        public int xpReward;
        public float[] itemDropChances;  // parallel zu ItemData[]
        public ItemData[] possibleDrops;

        [Header("Scaling (Dungeon Floor Multiplier)")]
        public float healthScalePerFloor = 0.12f; // +12% pro Etage
        public float attackScalePerFloor = 0.08f;
    }
}
