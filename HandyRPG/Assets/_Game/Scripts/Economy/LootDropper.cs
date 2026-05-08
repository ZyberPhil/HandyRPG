using UnityEngine;
using HandyRPG.Data;
using HandyRPG.Economy;
using HandyRPG.Progression;

namespace HandyRPG.Economy
{
    /// <summary>
    /// Loot-Verwaltung.
    /// Berechnet und droppen Gegenstände + Gold bei Gegner-Tod.
    /// </summary>
    public static class LootDropper
    {
        public static void Drop(EnemyData data, Vector3 position, int floorNumber = 1)
        {
            if (data == null) return;

            // Gold droppen (direkt hinzufügen, kein Pickup-Prefab)
            float goldMultiplier = 1f + (floorNumber * 0.1f);
            int gold = Mathf.RoundToInt(Random.Range(data.goldMin, data.goldMax) * goldMultiplier);
            CurrencyManager.Instance?.AddSoftCurrency(gold);

            // Items droppen (basierend auf itemDropChances)
            if (data.possibleDrops != null)
            {
                for (int i = 0; i < data.possibleDrops.Length; i++)
                {
                    if (Random.value < data.itemDropChances[i])
                    {
                        Debug.Log($"[LootDropper] Item dropped: {data.possibleDrops[i].itemName}");
                        // TODO: LootPickup Prefab instantiieren hier
                        // Instantiate(lootPickupPrefab, position, Quaternion.identity);
                    }
                }
            }

            Debug.Log($"[LootDropper] Dropped {gold} gold from {data.enemyName}");
        }
    }
}
