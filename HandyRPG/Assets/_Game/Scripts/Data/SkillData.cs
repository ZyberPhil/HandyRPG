using UnityEngine;

namespace HandyRPG.Data
{
    /// <summary>
    /// Enums für Skill-Klassifizierung und Schadenstyp.
    /// </summary>
    public enum SkillType { ActiveDamage, ActiveBuff, Passive, Ultimate }
    public enum DamageType { Physical, Fire, Ice, Lightning, Poison }

    /// <summary>
    /// ScriptableObject für Skill-Definitionen.
    /// Speichert Cooldown, Schadensberechnung, VFX und Unlock-Bedingungen.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSkill", menuName = "DungeonRift/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("Identity")]
        public string skillName;
        [TextArea]
        public string description;
        public Sprite icon;
        public SkillType skillType;

        [Header("Combat Values")]
        public float damageMultiplier = 1.5f;  // % of base attack
        public DamageType damageType;
        public float cooldownSeconds = 3f;
        public float castRange = 5f;
        public float aoeRadius = 0f;   // 0 = single target

        [Header("VFX / Audio")]
        public GameObject castVFX;
        public GameObject hitVFX;
        public AudioClip castSound;

        [Header("Unlock")]
        public int levelRequired;
        public int goldCost;
        public SkillData prerequisiteSkill;
    }
}
