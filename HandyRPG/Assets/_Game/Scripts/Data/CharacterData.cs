using UnityEngine;

namespace HandyRPG.Data
{
    /// <summary>
    /// ScriptableObject für Charakterdefinitionen (Spieler-Klassen).
    /// Definiert Basis-Stats, Scaling pro Level und verfügbare Skills.
    /// </summary>
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "DungeonRift/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string characterName;
        public string description;
        public Sprite portrait;
        public GameObject prefab;

        [Header("Base Stats")]
        public int baseHealth = 100;
        public int baseAttack = 15;
        public int baseDefense = 5;
        public float moveSpeed = 5f;
        public float attackSpeed = 1f;   // attacks per second
        public float attackRange = 1.5f;

        [Header("Scaling per Level")]
        public int healthPerLevel = 10;
        public int attackPerLevel = 2;
        public int defensePerLevel = 1;

        [Header("Skills")]
        public SkillData[] startingSkills;  // max 3
        public SkillData ultimateSkill;

        [Header("Lore")]
        [TextArea]
        public string loreText;
    }
}
