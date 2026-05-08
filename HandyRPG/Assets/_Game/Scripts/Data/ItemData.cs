using UnityEngine;

namespace HandyRPG.Data
{
    /// <summary>
    /// Enums für Item-Klassifizierung und Seltenheit.
    /// </summary>
    public enum ItemType { Weapon, Armor, Ring, Consumable }
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary }

    /// <summary>
    /// ScriptableObject für Item-Definitionen.
    /// Definiert Stat-Boni und spezielle Effekte.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "DungeonRift/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        public string itemName;
        public string description;
        public Sprite icon;
        public ItemType type;
        public ItemRarity rarity;

        [Header("Stat Modifiers")]
        public int bonusHealth;
        public int bonusAttack;
        public int bonusDefense;
        public float bonusMoveSpeed;
        public float bonusAttackSpeed;

        [Header("Special Effect")]
        public bool hasSpecialEffect;
        [TextArea]
        public string specialEffectDescription;
        // Implementierung: IItemEffect Interface (für später)
    }
}
