using UnityEngine;
using HandyRPG.Data;

namespace HandyRPG.Combat
{
    /// <summary>
    /// Verwaltet Spieler-Stats basierend auf CharacterData und Ausrüstung.
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private CharacterData characterData;

        private int level = 1;
        private SkillData[] equippedSkills = new SkillData[3];

        public int Level => level;
        public SkillData[] EquippedSkills => equippedSkills;

        public int Health => Mathf.Max(1, characterData.baseHealth + (level - 1) * characterData.healthPerLevel);
        public int Attack => Mathf.Max(1, characterData.baseAttack + (level - 1) * characterData.attackPerLevel);
        public int Defense => Mathf.Max(0, characterData.baseDefense + (level - 1) * characterData.defensePerLevel);
        public float MoveSpeed => characterData.moveSpeed;
        public float AttackSpeed => characterData.attackSpeed;
        public float AttackRange => characterData.attackRange;

        public void SetLevel(int newLevel)
        {
            level = Mathf.Max(1, newLevel);
        }

        public void EquipSkill(int slot, SkillData skill)
        {
            if (slot >= 0 && slot < equippedSkills.Length)
            {
                equippedSkills[slot] = skill;
            }
        }
    }
}
