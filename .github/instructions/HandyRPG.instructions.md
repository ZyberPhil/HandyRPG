---
description: Describe when these instructions should be loaded by the agent based on task context
# applyTo: 'Describe when these instructions should be loaded by the agent based on task context' # when provided, instructions will automatically be added to the request context when the pattern matches an attached file
---

import { useState } from "react";

// ─── TABS ───────────────────────────────────────────────────────────────────
const TABS = [
  { id: "setup",     icon: "📁", label: "Projektstruktur" },
  { id: "data",      icon: "🔷", label: "Datenmodelle" },
  { id: "combat",    icon: "⚔️",  label: "Kampfsystem" },
  { id: "dungeon",   icon: "🏗️",  label: "Dungeon-Generator" },
  { id: "ui",        icon: "🖼️",  label: "UI-System" },
  { id: "mono",      icon: "💰",  label: "Monetarisierung" },
  { id: "firebase",  icon: "🔥",  label: "Firebase & Analytics" },
  { id: "aiprompts", icon: "🤖",  label: "Cursor AI Prompts" },
  { id: "assets",    icon: "🎨",  label: "Asset-Prompts" },
  { id: "release",   icon: "🚀",  label: "Release-Checkliste" },
];

const ACCENT = {
  setup:     "#7eb8d4",
  data:      "#a78bd4",
  combat:    "#e05a5a",
  dungeon:   "#6dcc8a",
  ui:        "#d4a84b",
  mono:      "#c8a96e",
  firebase:  "#e07b5a",
  aiprompts: "#5abde0",
  assets:    "#cc8ad4",
  release:   "#6dcc8a",
};

// ─── HELPERS ─────────────────────────────────────────────────────────────────
function Code({ lang = "csharp", children }) {
  const [copied, setCopied] = useState(false);
  const copy = () => {
    navigator.clipboard.writeText(children.trim());
    setCopied(true);
    setTimeout(() => setCopied(false), 1500);
  };
  return (
    <div style={{ position: "relative", margin: "12px 0" }}>
      <div style={{
        display: "flex", justifyContent: "space-between", alignItems: "center",
        background: "#0a0906", borderRadius: "8px 8px 0 0",
        padding: "5px 12px", borderBottom: "1px solid #ffffff15",
      }}>
        <span style={{ fontSize: "0.68rem", color: "#7a7060", textTransform: "uppercase", letterSpacing: "0.1em" }}>{lang}</span>
        <button onClick={copy} style={{
          background: copied ? "#6dcc8a22" : "#ffffff10", border: "none",
          color: copied ? "#6dcc8a" : "#8a8070", fontSize: "0.7rem",
          padding: "2px 10px", borderRadius: 4, cursor: "pointer", fontFamily: "inherit",
        }}>{copied ? "✓ Kopiert" : "Kopieren"}</button>
      </div>
      <pre style={{
        background: "#0d0b08", margin: 0, padding: "14px 16px",
        borderRadius: "0 0 8px 8px", overflowX: "auto",
        fontSize: "0.75rem", lineHeight: 1.7, color: "#c8c0b0",
        border: "1px solid #ffffff12", borderTop: "none",
        fontFamily: "'Courier New', monospace",
      }}><code>{children.trim()}</code></pre>
    </div>
  );
}

function H2({ color, children }) {
  return (
    <h2 style={{
      color, fontSize: "1rem", fontWeight: 700, margin: "22px 0 10px",
      paddingBottom: 6, borderBottom: `1px solid ${color}33`,
    }}>{children}</h2>
  );
}

function H3({ children }) {
  return <h3 style={{ color: "#e8e0d0", fontSize: "0.88rem", fontWeight: 700, margin: "16px 0 6px" }}>{children}</h3>;
}

function P({ children }) {
  return <p style={{ color: "#b0a898", fontSize: "0.83rem", lineHeight: 1.75, margin: "6px 0 10px" }}>{children}</p>;
}

function Alert({ type = "info", children }) {
  const s = {
    info:    { bg: "#7eb8d418", border: "#7eb8d433", icon: "ℹ️" },
    tip:     { bg: "#6dcc8a18", border: "#6dcc8a33", icon: "💡" },
    warning: { bg: "#d4a84b18", border: "#d4a84b33", icon: "⚠️" },
    critical:{ bg: "#e05a5a18", border: "#e05a5a33", icon: "🔴" },
  }[type];
  return (
    <div style={{
      background: s.bg, border: `1px solid ${s.border}`, borderRadius: 8,
      padding: "10px 14px", margin: "10px 0", fontSize: "0.8rem",
      color: "#c8c0b0", display: "flex", gap: 8,
    }}>
      <span style={{ flexShrink: 0 }}>{s.icon}</span><div>{children}</div>
    </div>
  );
}

function Table({ headers, rows, accent }) {
  return (
    <div style={{ overflowX: "auto", margin: "10px 0" }}>
      <table style={{ width: "100%", borderCollapse: "collapse", fontSize: "0.78rem" }}>
        <thead>
          <tr>{headers.map((h, i) => (
            <th key={i} style={{
              background: accent + "18", color: accent, padding: "7px 10px",
              textAlign: "left", fontWeight: 700, borderBottom: `1px solid ${accent}44`,
              whiteSpace: "nowrap",
            }}>{h}</th>
          ))}</tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr key={i} style={{ background: i % 2 === 0 ? "#ffffff06" : "transparent" }}>
              {row.map((cell, j) => (
                <td key={j} style={{
                  padding: "6px 10px", borderBottom: "1px solid #ffffff10",
                  color: j === 0 ? "#d8d0c0" : "#908880", fontWeight: j === 0 ? 600 : 400,
                  fontSize: "0.77rem",
                }}>{cell}</td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function Tree({ items }) {
  return (
    <pre style={{
      background: "#0d0b08", border: "1px solid #ffffff12", borderRadius: 8,
      padding: 14, fontSize: "0.75rem", color: "#c0b8a8", lineHeight: 1.8,
      overflowX: "auto", fontFamily: "'Courier New', monospace", margin: "10px 0",
    }}>{items}</pre>
  );
}

// ─── SECTION CONTENTS ────────────────────────────────────────────────────────

function SSetup() {
  const a = ACCENT.setup;
  return (
    <div>
      <P>Komplette Unity 6 Projektstruktur. Exakt so anlegen – die KI-Prompts in Tab 8 referenzieren diese Pfade direkt.</P>
      <H2 color={a}>Unity 6 Projekt-Setup (Schritt für Schritt)</H2>
      <Table accent={a}
        headers={["Schritt", "Aktion", "Einstellung / Wert"]}
        rows={[
          ["1", "Unity Hub → New Project", "Unity 6 (6000.x) · 3D URP Template"],
          ["2", "Project Name", "DungeonRift"],
          ["3", "Build Target sofort wechseln", "File → Build Settings → Android → Switch Platform"],
          ["4", "URP Asset Quality", "Project Settings → Quality → URP Asset: erstelle 'Mobile_URP'"],
          ["5", "Player Settings – Android", "Min. API Level: 24 · Target: 34 · IL2CPP · ARM64"],
          ["6", "Player Settings – Graphics", "Auto Graphics API deaktivieren · nur OpenGLES3"],
          ["7", "Scripting Backend", "IL2CPP (PFLICHT für Performance)"],
          ["8", "Company Name", "YourStudio · Package: com.yourstudio.dungeonrift"],
        ]}
      />
      <H2 color={a}>Ordnerstruktur (Assets/)</H2>
      <Tree items={`Assets/
├── _Game/
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs
│   │   │   ├── SceneLoader.cs
│   │   │   └── ServiceLocator.cs
│   │   ├── Player/
│   │   │   ├── PlayerController.cs
│   │   │   ├── PlayerStats.cs
│   │   │   ├── PlayerCombat.cs
│   │   │   └── PlayerInventory.cs
│   │   ├── Combat/
│   │   │   ├── DamageSystem.cs
│   │   │   ├── HealthComponent.cs
│   │   │   ├── HitBox.cs
│   │   │   └── StatusEffects.cs
│   │   ├── Enemy/
│   │   │   ├── EnemyBase.cs
│   │   │   ├── EnemyAI.cs
│   │   │   └── EnemySpawner.cs
│   │   ├── Dungeon/
│   │   │   ├── DungeonGenerator.cs
│   │   │   ├── RoomTemplate.cs
│   │   │   └── DoorController.cs
│   │   ├── Progression/
│   │   │   ├── ExperienceSystem.cs
│   │   │   ├── SkillTree.cs
│   │   │   └── PermanentUpgrades.cs
│   │   ├── Economy/
│   │   │   ├── CurrencyManager.cs
│   │   │   ├── LootTable.cs
│   │   │   └── ShopSystem.cs
│   │   ├── Monetization/
│   │   │   ├── IAPManager.cs
│   │   │   ├── AdsManager.cs
│   │   │   └── BattlePassManager.cs
│   │   ├── Data/
│   │   │   ├── SaveSystem.cs
│   │   │   └── FirebaseManager.cs
│   │   └── UI/
│   │       ├── HUDController.cs
│   │       ├── MainMenuUI.cs
│   │       ├── PauseMenuUI.cs
│   │       ├── DeathScreenUI.cs
│   │       ├── ShopUI.cs
│   │       └── BattlePassUI.cs
│   ├── ScriptableObjects/
│   │   ├── Characters/         ← CharacterData.asset Dateien
│   │   ├── Enemies/            ← EnemyData.asset Dateien
│   │   ├── Items/              ← ItemData.asset Dateien
│   │   ├── Skills/             ← SkillData.asset Dateien
│   │   └── Dungeons/           ← BiomeData.asset Dateien
│   ├── Prefabs/
│   │   ├── Player/
│   │   ├── Enemies/
│   │   ├── Rooms/              ← 20-30 Room-Template Prefabs
│   │   ├── UI/
│   │   └── VFX/
│   ├── Scenes/
│   │   ├── Boot.unity          ← Nur ServiceLocator + Loader
│   │   ├── MainMenu.unity
│   │   ├── Dungeon.unity       ← Haupt-Spielszene
│   │   └── BattlePass.unity
│   ├── Art/
│   │   ├── Sprites/
│   │   │   ├── Player/
│   │   │   ├── Enemies/
│   │   │   ├── Items/
│   │   │   ├── UI/
│   │   │   └── Tiles/
│   │   ├── VFX/
│   │   │   ├── HitEffects/
│   │   │   └── LevelUp/
│   │   └── UI/
│   │       ├── Icons/
│   │       └── Backgrounds/
│   └── Audio/
│       ├── Music/
│       └── SFX/
└── Plugins/
    ├── Firebase/
    └── LevelPlay/              ← IronSource Ads SDK`}
      />
      <H2 color={a}>Package Manager – Required Packages</H2>
      <Table accent={a}
        headers={["Package", "Version", "Zweck", "Installation"]}
        rows={[
          ["Universal RP", "17.x", "Mobile Rendering", "Bereits im Template"],
          ["Unity UI Toolkit", "2.0+", "UI Panels", "Package Manager"],
          ["DOTween (HOTween v2)", "1.2.765", "UI Animationen", "Asset Store (Free)"],
          ["Unity IAP", "4.x", "In-App Purchases", "Package Manager → Services"],
          ["Unity Ads / LevelPlay SDK", "8.x", "Rewarded Ads", "Download von ironSource"],
          ["Firebase SDK Unity", "12.x", "Analytics + Config", "Firebase Console Download"],
          ["Newtonsoft JSON", "3.2.1", "Save System JSON", "Package Manager"],
          ["Input System", "1.8+", "Touch Controls", "Package Manager"],
        ]}
      />
    </div>
  );
}

function SData() {
  const a = ACCENT.data;
  return (
    <div>
      <P>Alle ScriptableObject-Definitionen und Kern-Datenklassen. Exakt so implementieren – alle anderen Systeme bauen darauf auf.</P>
      <H2 color={a}>CharacterData.cs – ScriptableObject</H2>
      <Code lang="csharp">{`
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "DungeonRift/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Identity")]
    public string characterName;
    public string description;
    public Sprite portrait;
    public GameObject prefab;

    [Header("Base Stats")]
    public int baseHealth       = 100;
    public int baseAttack       = 15;
    public int baseDefense      = 5;
    public float moveSpeed      = 5f;
    public float attackSpeed    = 1f;   // attacks per second
    public float attackRange    = 1.5f;

    [Header("Scaling per Level")]
    public int healthPerLevel   = 10;
    public int attackPerLevel   = 2;
    public int defensePerLevel  = 1;

    [Header("Skills")]
    public SkillData[] startingSkills;  // max 3
    public SkillData ultimateSkill;

    [Header("Lore")]
    [TextArea] public string loreText;
}
`}</Code>

      <H2 color={a}>EnemyData.cs – ScriptableObject</H2>
      <Code lang="csharp">{`
using UnityEngine;

public enum EnemyTier { Common, Elite, Boss }
public enum EnemyBehavior { Melee, Ranged, Charger, Summoner }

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
    public float attackRange     = 1.2f;
    public float attackCooldown  = 1.5f;

    [Header("Rewards")]
    public int goldMin;
    public int goldMax;
    public int xpReward;
    public float[] itemDropChances;  // parallel zu ItemData[]
    public ItemData[] possibleDrops;

    [Header("Scaling (Dungeon Floor Multiplier)")]
    public float healthScalePerFloor  = 0.12f; // +12% pro Etage
    public float attackScalePerFloor  = 0.08f;
}
`}</Code>

      <H2 color={a}>ItemData.cs – ScriptableObject</H2>
      <Code lang="csharp">{`
using UnityEngine;

public enum ItemType    { Weapon, Armor, Ring, Consumable }
public enum ItemRarity  { Common, Uncommon, Rare, Epic, Legendary }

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
    [TextArea] public string specialEffectDescription;
    // Implementierung: IItemEffect Interface
}
`}</Code>

      <H2 color={a}>SkillData.cs – ScriptableObject</H2>
      <Code lang="csharp">{`
using UnityEngine;

public enum SkillType { ActiveDamage, ActiveBuff, Passive, Ultimate }
public enum DamageType { Physical, Fire, Ice, Lightning, Poison }

[CreateAssetMenu(fileName = "NewSkill", menuName = "DungeonRift/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("Identity")]
    public string skillName;
    [TextArea] public string description;
    public Sprite icon;
    public SkillType skillType;

    [Header("Combat Values")]
    public float damageMultiplier = 1.5f;  // % of base attack
    public DamageType damageType;
    public float cooldownSeconds  = 3f;
    public float castRange        = 5f;
    public float aoeRadius        = 0f;   // 0 = single target

    [Header("VFX / Audio")]
    public GameObject castVFX;
    public GameObject hitVFX;
    public AudioClip castSound;

    [Header("Unlock")]
    public int levelRequired;
    public int goldCost;
    public SkillData prerequisiteSkill;
}
`}</Code>

      <H2 color={a}>SaveData.cs – Serializable Save Model</H2>
      <Code lang="csharp">{`
using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // Meta
    public string version        = "1.0.0";
    public long lastSaveTimestamp;

    // Player Progression
    public string selectedCharacterId;
    public int permanentLevel    = 1;
    public int totalGoldEarned;
    public int hardCurrency      = 0;   // Premium-Währung
    public int softCurrency      = 0;   // Gold

    // Permanent Upgrades (unlocked via Meta-Currency)
    public List<string> unlockedSkillIds = new();
    public List<string> unlockedCharacterIds = new();

    // Battle Pass
    public int battlePassTier    = 0;
    public bool battlePassPremium= false;
    public int battlePassXP      = 0;
    public List<int> claimedRewardTiers = new();

    // Run Statistics (reset each run)
    public int currentFloor      = 0;
    public int currentRunGold    = 0;

    // Analytics
    public int totalRunsCompleted;
    public int totalBossesDefeated;
    public float totalPlaytimeSeconds;
    public int totalAdsWatched;
    public int totalPurchases;
}
`}</Code>
    </div>
  );
}

function SCombat() {
  const a = ACCENT.combat;
  return (
    <div>
      <P>Vollständiges Kampfsystem. Direktes Copy-Paste in Unity. Cursor AI kann darauf aufbauend alle fehlenden Teile ergänzen.</P>

      <H2 color={a}>HealthComponent.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using System;

public class HealthComponent : MonoBehaviour
{
    [Header("Config")]
    public int maxHealth = 100;

    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, int> OnHealthChanged;   // (current, max)
    public event Action<int, bool> OnDamageTaken;    // (amount, isCrit)
    public event Action OnDeath;

    void Awake() => CurrentHealth = maxHealth;

    public void Initialize(int hp)
    {
        maxHealth = hp;
        CurrentHealth = hp;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount, bool isCrit = false)
    {
        if (IsDead) return;
        amount = Mathf.Max(1, amount);
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnDamageTaken?.Invoke(amount, isCrit);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
`}</Code>

      <H2 color={a}>DamageSystem.cs – Zentrale Schadensberechnung</H2>
      <Code lang="csharp">{`
using UnityEngine;

public static class DamageSystem
{
    private const float CRIT_CHANCE_BASE    = 0.10f;  // 10%
    private const float CRIT_MULTIPLIER     = 2.0f;
    private const float MIN_DAMAGE_FRACTION = 0.05f;  // immer min 5% Schaden

    /// <summary>
    /// Berechnet Schaden nach Formel: Damage = (Attack - Defense * 0.5) * Multiplier
    /// Gibt (finalDamage, isCritical) zurück.
    /// </summary>
    public static (int damage, bool isCrit) Calculate(
        int attackerAtk, int defenderDef,
        float multiplier = 1f, float critChanceBonus = 0f)
    {
        float rawDamage  = Mathf.Max(attackerAtk - defenderDef * 0.5f, 1f);
        float scaled     = rawDamage * multiplier;

        bool isCrit = Random.value < (CRIT_CHANCE_BASE + critChanceBonus);
        if (isCrit) scaled *= CRIT_MULTIPLIER;

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(scaled));
        return (finalDamage, isCrit);
    }

    /// <summary>Wendet Schaden auf ein HealthComponent an und zeigt Damage-Zahl.</summary>
    public static void ApplyDamage(
        HealthComponent target, int attackerAtk, int defenderDef,
        float multiplier = 1f, float critChanceBonus = 0f)
    {
        if (target == null || target.IsDead) return;
        var (dmg, isCrit) = Calculate(attackerAtk, defenderDef, multiplier, critChanceBonus);
        target.TakeDamage(dmg, isCrit);
        DamageNumberPool.Instance?.ShowNumber(target.transform.position, dmg, isCrit);
    }
}
`}</Code>

      <H2 color={a}>PlayerCombat.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using System.Collections;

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

    // Skill Cooldowns
    private float[] skillCooldowns = new float[3];

    void Awake() => stats = GetComponent<PlayerStats>();

    void Update()
    {
        attackCooldown  = Mathf.Max(0, attackCooldown - Time.deltaTime);
        for (int i = 0; i < skillCooldowns.Length; i++)
            skillCooldowns[i] = Mathf.Max(0, skillCooldowns[i] - Time.deltaTime);
    }

    /// <summary>Basis-Angriff. Wird vom UI-Button aufgerufen.</summary>
    public void BasicAttack()
    {
        if (attackCooldown > 0 || isAttacking) return;
        attackCooldown = 1f / stats.AttackSpeed;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        // Animation Trigger hier: GetComponent<Animator>().SetTrigger("Attack");

        // Hitbox-Frame: nach 0.15s (Animation Timing)
        yield return new WaitForSeconds(0.15f);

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

        // Haptisches Feedback (Android)
        if (hits.Length > 0) Handheld.Vibrate();

        yield return new WaitForSeconds(0.2f);
        isAttacking = false;
    }

    /// <summary>Skill aktivieren (0=Skill1, 1=Skill2, 2=Skill3).</summary>
    public void UseSkill(int slotIndex)
    {
        if (slotIndex >= stats.equippedSkills.Length) return;
        SkillData skill = stats.equippedSkills[slotIndex];
        if (skill == null || skillCooldowns[slotIndex] > 0) return;

        skillCooldowns[slotIndex] = skill.cooldownSeconds;
        StartCoroutine(ExecuteSkill(skill));
    }

    private IEnumerator ExecuteSkill(SkillData skill)
    {
        // VFX spawnen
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
            // Nächsten Feind treffen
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
}
`}</Code>

      <H2 color={a}>EnemyAI.cs – Basis-KI für alle Gegner</H2>
      <Code lang="csharp">{`
using UnityEngine;
using System.Collections;

public enum AIState { Idle, Chase, Attack, Dead }

[RequireComponent(typeof(HealthComponent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Data")]
    public EnemyData data;

    public int Defense { get; private set; }

    private AIState state = AIState.Idle;
    private Transform player;
    private HealthComponent health;
    private Rigidbody2D rb;
    private float attackTimer;

    void Awake()
    {
        health = GetComponent<HealthComponent>();
        rb     = GetComponent<Rigidbody2D>();
        health.OnDeath += OnDeath;
        // Stats aus ScriptableObject initialisieren
        Defense = data.defense;
        health.Initialize(data.health);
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
                if (dist < data.detectionRadius) state = AIState.Chase;
                break;
            case AIState.Chase:
                if (dist <= data.attackRange) state = AIState.Attack;
                else MoveTowards(player.position);
                break;
            case AIState.Attack:
                if (dist > data.attackRange * 1.2f) { state = AIState.Chase; break; }
                if (attackTimer <= 0) PerformAttack();
                break;
        }
    }

    void MoveTowards(Vector2 target)
    {
        Vector2 dir = ((Vector2)player.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * data.moveSpeed * Time.fixedDeltaTime);
    }

    void PerformAttack()
    {
        attackTimer = data.attackCooldown;
        if (player.TryGetComponent<HealthComponent>(out var ph))
        {
            int playerDef = player.GetComponent<PlayerStats>()?.Defense ?? 0;
            DamageSystem.ApplyDamage(ph, data.attack, playerDef);
        }
        // Attack Animation Trigger hier
    }

    void OnDeath()
    {
        state = AIState.Dead;
        rb.velocity = Vector2.zero;
        // Loot droppen
        LootDropper.Drop(data, transform.position);
        // XP geben
        ExperienceSystem.Instance?.AddXP(data.xpReward);
        // Death VFX + 0.5s Delay dann Destroy
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        // GetComponent<Animator>().SetTrigger("Die");
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
`}</Code>
    </div>
  );
}

function SDungeon() {
  const a = ACCENT.dungeon;
  return (
    <div>
      <P>Prozeduraler Dungeon-Generator nach dem "Room-Template + Graph"-Verfahren. Realistisch für Solo-Dev – 20–30 handgemachte Room-Prefabs genügen.</P>

      <H2 color={a}>Dungeon-Konzept: Room-Template-System</H2>
      <Alert type="info">
        <strong>Kernidee:</strong> Der Generator baut einen Graphen aus vordefinierten Räumen. Jeder Raum ist ein eigenes Prefab mit definierten "Exit-Points" (Norden, Süden, Osten, Westen). Der Generator wählt zufällig Raum-Typen und verbindet deren Exits mit Türen.
      </Alert>
      <Table accent={a}
        headers={["Raum-Typ", "Anzahl Prefabs", "Inhalt", "Spawn-Gewicht"]}
        rows={[
          ["Combat_Small", "8", "2–4 Common Enemies", "40 %"],
          ["Combat_Medium", "5", "4–6 Enemies + Obstacle", "25 %"],
          ["Elite_Room", "4", "1 Elite Enemy + Loot Chest", "10 %"],
          ["Treasure_Room", "3", "Gold + Item Chest (keine Enemies)", "8 %"],
          ["Shop_Room", "2", "NPC Händler", "5 %"],
          ["Trap_Room", "3", "Fallen + kleines Gold-Reward", "7 %"],
          ["Boss_Room", "3", "1 Boss + Boss-Loot", "1 (immer Etage-Ende)"],
          ["Start_Room", "2", "Spawn-Punkt, keine Enemies", "1 (immer Anfang)"],
        ]}
      />

      <H2 color={a}>DungeonGenerator.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using System.Collections.Generic;

public class DungeonGenerator : MonoBehaviour
{
    public static DungeonGenerator Instance { get; private set; }

    [Header("Config")]
    [SerializeField] private int roomsPerFloor  = 8;
    [SerializeField] private float roomSpacing  = 18f; // Einheiten zwischen Raum-Centern
    [SerializeField] private int currentFloor   = 1;

    [Header("Room Templates")]
    [SerializeField] private RoomTemplate[] combatSmall;
    [SerializeField] private RoomTemplate[] combatMedium;
    [SerializeField] private RoomTemplate[] eliteRooms;
    [SerializeField] private RoomTemplate[] treasureRooms;
    [SerializeField] private RoomTemplate[] shopRooms;
    [SerializeField] private RoomTemplate[] trapRooms;
    [SerializeField] private RoomTemplate[] bossRooms;
    [SerializeField] private RoomTemplate[] startRooms;

    [Header("Door Prefab")]
    [SerializeField] private GameObject doorPrefab;

    private List<GeneratedRoom> rooms = new();
    private GeneratedRoom currentRoom;

    void Awake() { Instance = this; }

    public void GenerateFloor(int floor)
    {
        currentFloor = floor;
        ClearFloor();

        var layout = BuildLayout(roomsPerFloor);
        InstantiateRooms(layout);
        ConnectDoors();

        // Spieler in Start-Raum setzen
        TeleportPlayerToStart();
    }

    private List<(Vector2Int pos, RoomType type)> BuildLayout(int count)
    {
        var result = new List<(Vector2Int, RoomType)>();
        var occupied = new HashSet<Vector2Int>();
        var queue    = new Queue<Vector2Int>();

        Vector2Int start = Vector2Int.zero;
        result.Add((start, RoomType.Start));
        occupied.Add(start);
        queue.Enqueue(start);

        int placed = 1;
        while (placed < count - 1 && queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down,
                                  Vector2Int.left, Vector2Int.right };
            Shuffle(dirs);

            foreach (var d in dirs)
            {
                if (placed >= count - 1) break;
                Vector2Int next = cur + d;
                if (!occupied.Contains(next) && Random.value > 0.35f)
                {
                    occupied.Add(next);
                    result.Add((next, PickRandomType()));
                    queue.Enqueue(next);
                    placed++;
                }
            }
        }
        // Letzter Raum = Boss
        result.Add((FindFurthest(result) + Vector2Int.up, RoomType.Boss));
        return result;
    }

    private RoomType PickRandomType()
    {
        float r = Random.value;
        if (r < 0.40f) return RoomType.CombatSmall;
        if (r < 0.65f) return RoomType.CombatMedium;
        if (r < 0.75f) return RoomType.Elite;
        if (r < 0.83f) return RoomType.Treasure;
        if (r < 0.88f) return RoomType.Shop;
        return RoomType.Trap;
    }

    private void InstantiateRooms(List<(Vector2Int pos, RoomType type)> layout)
    {
        foreach (var (pos, type) in layout)
        {
            RoomTemplate template = GetTemplate(type);
            Vector3 worldPos = new Vector3(pos.x * roomSpacing, pos.y * roomSpacing, 0);
            GameObject go = Instantiate(template.gameObject, worldPos, Quaternion.identity);

            var genRoom = go.GetComponent<GeneratedRoom>() ?? go.AddComponent<GeneratedRoom>();
            genRoom.Initialize(pos, type, currentFloor);
            rooms.Add(genRoom);
        }
    }

    private void ConnectDoors()
    {
        var roomDict = new Dictionary<Vector2Int, GeneratedRoom>();
        foreach (var r in rooms) roomDict[r.GridPos] = r;

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down,
                              Vector2Int.left, Vector2Int.right };
        foreach (var room in rooms)
        {
            foreach (var d in dirs)
            {
                Vector2Int neighbor = room.GridPos + d;
                if (roomDict.ContainsKey(neighbor))
                {
                    room.OpenExit(d);
                }
            }
        }
    }

    private RoomTemplate GetTemplate(RoomType type) => type switch
    {
        RoomType.Start         => startRooms[Random.Range(0, startRooms.Length)],
        RoomType.CombatSmall   => combatSmall[Random.Range(0, combatSmall.Length)],
        RoomType.CombatMedium  => combatMedium[Random.Range(0, combatMedium.Length)],
        RoomType.Elite         => eliteRooms[Random.Range(0, eliteRooms.Length)],
        RoomType.Treasure      => treasureRooms[Random.Range(0, treasureRooms.Length)],
        RoomType.Shop          => shopRooms[Random.Range(0, shopRooms.Length)],
        RoomType.Trap          => trapRooms[Random.Range(0, trapRooms.Length)],
        RoomType.Boss          => bossRooms[Random.Range(0, bossRooms.Length)],
        _                      => combatSmall[0],
    };

    private void ClearFloor()
    {
        foreach (var r in rooms) if (r != null) Destroy(r.gameObject);
        rooms.Clear();
    }

    private void TeleportPlayerToStart()
    {
        var startRoom = rooms.Find(r => r.Type == RoomType.Start);
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && startRoom != null)
            player.transform.position = startRoom.transform.position;
    }

    private Vector2Int FindFurthest(List<(Vector2Int pos, RoomType)> list)
    {
        Vector2Int best = Vector2Int.zero;
        float bestDist = 0;
        foreach (var (pos, _) in list)
        {
            float d = pos.magnitude;
            if (d > bestDist) { bestDist = d; best = pos; }
        }
        return best;
    }

    private void Shuffle<T>(T[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }
}

public enum RoomType { Start, CombatSmall, CombatMedium, Elite, Treasure, Shop, Trap, Boss }
`}</Code>
    </div>
  );
}

function SUI() {
  const a = ACCENT.ui;
  return (
    <div>
      <P>Vollständige HUD- und UI-Implementierung mit DOTween-Animationen. Alle Buttons liegen in der Daumen-Zone.</P>
      <H2 color={a}>HUD-Layout (Canvas Hierarchy)</H2>
      <Tree items={`Canvas (Screen Space - Overlay, Scale: Scale With Screen Size 1080x1920)
├── HUD_Root
│   ├── TopBar
│   │   ├── HealthBar (Slider, oben links)
│   │   ├── FloorText (TextMeshPro "Etage 3")
│   │   └── GoldDisplay (Icon + Text)
│   ├── BottomBar (Thumb Zone – untere 30% des Screens)
│   │   ├── AttackButton (rechts unten, 120x120px)
│   │   ├── Skill1Button (rechts unten +140px, 90x90px)
│   │   ├── Skill2Button (rechts unten +260px, 90x90px)
│   │   ├── Skill3Button (rechts unten +360px, 90x90px)
│   │   └── Joystick (links unten, FloatingJoystick)
│   └── TopRight
│       └── PauseButton (30x30px)
└── Popup_Root (z-order über HUD)
    ├── DeathScreen (initial inactive)
    ├── LevelUpPanel (initial inactive)
    ├── ShopPanel (initial inactive)
    └── BattlePassPanel (initial inactive)`}
      />

      <H2 color={a}>HUDController.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    [Header("Health")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Currency")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI hardCurrencyText;

    [Header("Skills")]
    [SerializeField] private SkillSlotUI[] skillSlots; // Array of 3

    [Header("Floor")]
    [SerializeField] private TextMeshProUGUI floorText;

    void Awake() { Instance = this; }

    void Start()
    {
        // Events abonnieren
        if (FindObjectOfType<HealthComponent>() is { } hp)
        {
            hp.OnHealthChanged += UpdateHealthBar;
            UpdateHealthBar(hp.CurrentHealth, hp.maxHealth);
        }
        CurrencyManager.Instance.OnCurrencyChanged += UpdateCurrency;
    }

    public void UpdateHealthBar(int current, int max)
    {
        float target = (float)current / max;

        // Flüssige Animation mit DOTween
        healthBar.DOValue(target, 0.25f).SetEase(Ease.OutCubic);
        healthText.text = $"{current} / {max}";

        // Rotes Blinken bei wenig HP
        if (target < 0.25f)
            healthBar.fillRect.GetComponent<Image>()
                .DOColor(Color.red, 0.3f)
                .SetLoops(-1, LoopType.Yoyo);
        else
            healthBar.fillRect.GetComponent<Image>().DOKill();
    }

    public void UpdateCurrency(int gold, int hard)
    {
        goldText.text = gold.ToString("N0");
        hardCurrencyText.text = hard.ToString();
        // Kurzes Scale-Bounce für Gold
        goldText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 0.5f);
    }

    public void ShowLevelUp()
    {
        // Panel von unten einfliegen
        var panel = transform.Find("Popup_Root/LevelUpPanel");
        panel.gameObject.SetActive(true);
        panel.localPosition = new Vector3(0, -300, 0);
        panel.DOLocalMoveY(0, 0.4f).SetEase(Ease.OutBack);
    }

    public void SetFloor(int floor) => floorText.text = $"Etage {floor}";
}
`}</Code>

      <H2 color={a}>DeathScreenUI.cs – Mit Rewarded Ad Option</H2>
      <Code lang="csharp">{`
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class DeathScreenUI : MonoBehaviour
{
    [SerializeField] private Button continueWithAdButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private CanvasGroup canvasGroup;

    private bool adOfferUsed = false; // Nur 1× pro Run!

    void Start()
    {
        continueWithAdButton.onClick.AddListener(OnContinueWithAd);
        restartButton.onClick.AddListener(OnRestart);
        gameObject.SetActive(false);
    }

    public void Show(int floor, int goldEarned)
    {
        gameObject.SetActive(true);
        statsText.text = $"Etage {floor} erreicht\\n{goldEarned} Gold gesammelt";

        // Ad-Button nur zeigen wenn noch nicht genutzt und Ad verfügbar
        continueWithAdButton.gameObject.SetActive(
            !adOfferUsed && AdsManager.Instance.IsRewardedAdReady());

        // Fade-In
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1f, 0.4f);
    }

    void OnContinueWithAd()
    {
        adOfferUsed = true;
        AdsManager.Instance.ShowRewardedAd(OnAdCompleted);
    }

    void OnAdCompleted(bool success)
    {
        if (success)
        {
            // Spieler wiederbeleben mit 30% HP
            FindObjectOfType<HealthComponent>().Heal(
                FindObjectOfType<HealthComponent>().maxHealth / 3);
            FirebaseManager.Instance.LogEvent("rewarded_ad_continue");
            gameObject.SetActive(false);
        }
    }

    void OnRestart()
    {
        FirebaseManager.Instance.LogEvent("run_restart");
        GameManager.Instance.StartNewRun();
        gameObject.SetActive(false);
    }
}
`}</Code>
    </div>
  );
}

function SMono() {
  const a = ACCENT.mono;
  return (
    <div>
      <P>Vollständige IAP + Rewarded Ads Integration. GDPR-konform für DACH-Markt.</P>
      <H2 color={a}>IAP Produkte (Google Play)</H2>
      <Table accent={a}
        headers={["Product ID", "Typ", "Preis", "Inhalt", "Platzierung"]}
        rows={[
          ["starter_pack_199", "Non-Consumable", "1,99 €", "500 Gold + Seltenes Item + 50 Gems", "Tag 1, nach erstem Tod"],
          ["gems_small", "Consumable", "0,99 €", "100 Premium-Gems", "Shop jederzeit"],
          ["gems_medium", "Consumable", "2,99 €", "350 Premium-Gems", "Shop jederzeit"],
          ["battle_pass_season", "Non-Consumable (pro Season)", "3,99 €", "Premium Battle Pass Track", "Battle Pass UI"],
          ["remove_ads", "Non-Consumable", "2,49 €", "Interstitials weg (Rewarded bleiben)", "Settings / Death Screen"],
        ]}
      />

      <H2 color={a}>IAPManager.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using System;

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    public static IAPManager Instance { get; private set; }

    private IStoreController storeController;
    private IExtensionProvider extensions;

    // Product IDs – müssen EXAKT mit Google Play Console übereinstimmen
    public const string STARTER_PACK    = "starter_pack_199";
    public const string GEMS_SMALL      = "gems_small";
    public const string GEMS_MEDIUM     = "gems_medium";
    public const string BATTLE_PASS     = "battle_pass_season";
    public const string REMOVE_ADS      = "remove_ads";

    void Awake()
    {
        Instance = this;
        InitializePurchasing();
    }

    void InitializePurchasing()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(STARTER_PACK, ProductType.NonConsumable);
        builder.AddProduct(GEMS_SMALL,   ProductType.Consumable);
        builder.AddProduct(GEMS_MEDIUM,  ProductType.Consumable);
        builder.AddProduct(BATTLE_PASS,  ProductType.NonConsumable);
        builder.AddProduct(REMOVE_ADS,   ProductType.NonConsumable);
        UnityPurchasing.Initialize(this, builder);
    }

    public void BuyProduct(string productId, Action<bool> callback = null)
    {
        if (!IsInitialized()) { callback?.Invoke(false); return; }
        storeController.InitiatePurchase(productId);
        _pendingCallback = callback;
    }

    private Action<bool> _pendingCallback;

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        string id = args.purchasedProduct.definition.id;

        switch (id)
        {
            case STARTER_PACK:
                CurrencyManager.Instance.AddSoftCurrency(500);
                CurrencyManager.Instance.AddHardCurrency(50);
                // Item grant
                break;
            case GEMS_SMALL:
                CurrencyManager.Instance.AddHardCurrency(100);
                break;
            case GEMS_MEDIUM:
                CurrencyManager.Instance.AddHardCurrency(350);
                break;
            case BATTLE_PASS:
                BattlePassManager.Instance.ActivatePremium();
                break;
            case REMOVE_ADS:
                PlayerPrefs.SetInt("RemoveAds", 1);
                break;
        }

        FirebaseManager.Instance.LogPurchase(id, args.purchasedProduct.metadata.localizedPrice);
        SaveSystem.Save();
        _pendingCallback?.Invoke(true);
        _pendingCallback = null;
        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription desc)
    {
        Debug.LogWarning($"Purchase failed: {product.definition.id} – {desc.reason}");
        _pendingCallback?.Invoke(false);
        _pendingCallback = null;
    }

    bool IsInitialized() => storeController != null && extensions != null;
    public bool IsProductOwned(string id) =>
        IsInitialized() && storeController.products.WithID(id)?.hasReceipt == true;

    public void OnInitialized(IStoreController ctrl, IExtensionProvider ext)
    {
        storeController = ctrl; extensions = ext;
    }
    public void OnInitializeFailed(InitializationFailureReason error) =>
        Debug.LogError($"IAP Init failed: {error}");
    public void OnInitializeFailed(InitializationFailureReason error, string msg) =>
        Debug.LogError($"IAP Init failed: {error} – {msg}");
}
`}</Code>

      <H2 color={a}>AdsManager.cs – Unity LevelPlay (IronSource)</H2>
      <Code lang="csharp">{`
using UnityEngine;
using System;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [SerializeField] private string appKey = "YOUR_IRONSOURCE_APP_KEY"; // aus IronSource Dashboard

    private Action<bool> _rewardedCallback;
    private int _adsWatchedToday = 0;
    private const int MAX_ADS_PER_DAY = 20; // Nicht überschreiten – GDPR

    void Awake() { Instance = this; }

    void Start()
    {
        // IronSource SDK initialisieren (NACH GDPR Consent!)
        IronSource.Agent.init(appKey, IronSourceAdUnits.REWARDED_VIDEO);
        IronSource.Agent.loadRewardedVideo();

        IronSourceRewardedVideoEvents.onAdRewardedEvent += OnRewarded;
        IronSourceRewardedVideoEvents.onAdShowFailedEvent += OnAdFailed;
    }

    /// <summary>Zeigt Rewarded Ad. Callback: true = Belohnung verdient, false = abgebrochen/Fehler.</summary>
    public void ShowRewardedAd(Action<bool> callback)
    {
        if (!IsRewardedAdReady()) { callback?.Invoke(false); return; }
        if (_adsWatchedToday >= MAX_ADS_PER_DAY) { callback?.Invoke(false); return; }

        _rewardedCallback = callback;
        IronSource.Agent.showRewardedVideo();
        _adsWatchedToday++;

        FirebaseManager.Instance.LogEvent("rewarded_ad_shown",
            ("count", _adsWatchedToday.ToString()));
    }

    public bool IsRewardedAdReady() =>
        IronSource.Agent.isRewardedVideoAvailable() &&
        PlayerPrefs.GetInt("RemoveAds", 0) == 0 == false; // Remove Ads check

    void OnRewarded(IronSourcePlacement placement, IronSourceAdInfo info)
    {
        _rewardedCallback?.Invoke(true);
        _rewardedCallback = null;
        // Nächste Ad vorladen
        IronSource.Agent.loadRewardedVideo();
    }

    void OnAdFailed(IronSourceError err, IronSourceAdInfo info)
    {
        _rewardedCallback?.Invoke(false);
        _rewardedCallback = null;
    }

    void OnDestroy()
    {
        IronSourceRewardedVideoEvents.onAdRewardedEvent  -= OnRewarded;
        IronSourceRewardedVideoEvents.onAdShowFailedEvent -= OnAdFailed;
    }
}
`}</Code>
    </div>
  );
}

function SFirebase() {
  const a = ACCENT.firebase;
  return (
    <div>
      <P>Firebase Analytics + Remote Config. GDPR-konformes Setup für Deutschland.</P>
      <H2 color={a}>Firebase Setup Checkliste</H2>
      <Table accent={a}
        headers={["Schritt", "Aktion", "Wo"]}
        rows={[
          ["1", "Firebase Console → Neues Projekt erstellen", "console.firebase.google.com"],
          ["2", "Android App hinzufügen (Package: com.yourstudio.dungeonrift)", "Firebase Console"],
          ["3", "google-services.json herunterladen → Assets/ einfügen", "Unity Projekt Root"],
          ["4", "Firebase Unity SDK v12+ herunterladen", "firebase.google.com/docs/unity/setup"],
          ["5", "Packages importieren: FirebaseAnalytics.unitypackage + FirebaseRemoteConfig.unitypackage", "Unity → Assets → Import"],
          ["6", "GDPR: Analytics nur nach Consent aktivieren!", "FirebaseManager.cs"],
          ["7", "Remote Config Parameter anlegen (siehe unten)", "Firebase Console → Remote Config"],
          ["8", "DebugView aktivieren für Testing", "Firebase Console → Analytics → DebugView"],
        ]}
      />

      <H2 color={a}>Remote Config Parameter</H2>
      <Table accent={a}
        headers={["Parameter", "Default-Wert", "Zweck"]}
        rows={[
          ["battle_pass_price", "3.99", "A/B Test: 2.99 vs 3.99 vs 4.99"],
          ["rewarded_ad_max_per_day", "20", "Limit anpassen ohne Update"],
          ["starter_pack_trigger_floor", "2", "Ab welchem Floor anzeigen"],
          ["xp_multiplier_event", "1.0", "Für Wochenend-Events: 2.0 setzen"],
          ["gold_drop_multiplier", "1.0", "Saisonale Boosts"],
          ["show_interstitial_ads", "false", "Für DACH immer false lassen!"],
          ["ftue_tutorial_enabled", "true", "Tutorial A/B Test"],
        ]}
      />

      <H2 color={a}>FirebaseManager.cs</H2>
      <Code lang="csharp">{`
using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.RemoteConfig;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    private bool isInitialized = false;
    private bool consentGranted = false;

    void Awake() { Instance = this; DontDestroyOnLoad(gameObject); }

    void Start() => StartCoroutine(InitializeFirebase());

    IEnumerator InitializeFirebase()
    {
        var task = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result == DependencyStatus.Available)
        {
            isInitialized = true;

            // Remote Config holen
            FetchRemoteConfig();

            // Analytics erst nach GDPR-Consent aktivieren
            // Wird von ConsentManager aufgerufen:
            // FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        }
        else
        {
            Debug.LogError($"Firebase nicht verfügbar: {task.Result}");
        }
    }

    /// <summary>Nach GDPR-Consent aufrufen!</summary>
    public void GrantConsent()
    {
        consentGranted = true;
        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        FirebaseAnalytics.SetSessionTimeoutDuration(System.TimeSpan.FromMinutes(30));
    }

    // ─── ANALYTICS EVENTS ─────────────────────────────────────────────────

    public void LogEvent(string eventName, params (string key, string value)[] parameters)
    {
        if (!isInitialized || !consentGranted) return;
        var pList = new List<Parameter>();
        foreach (var (k, v) in parameters) pList.Add(new Parameter(k, v));
        FirebaseAnalytics.LogEvent(eventName, pList.ToArray());
    }

    // Wichtigste Events – diese MÜSSEN getrackt werden:

    public void LogTutorialComplete() =>
        LogEvent(FirebaseAnalytics.EventTutorialComplete);

    public void LogRunStart(int floor) =>
        LogEvent("run_start", ("floor", floor.ToString()));

    public void LogRunEnd(int floorReached, int goldEarned, bool completed) =>
        LogEvent("run_end",
            ("floor_reached", floorReached.ToString()),
            ("gold_earned", goldEarned.ToString()),
            ("completed", completed.ToString()));

    public void LogPurchase(string productId, decimal price) =>
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchase,
            new Parameter(FirebaseAnalytics.ParameterItemId, productId),
            new Parameter(FirebaseAnalytics.ParameterValue, (double)price),
            new Parameter(FirebaseAnalytics.ParameterCurrency, "EUR"));

    public void LogBossDefeated(int floor, string bossName) =>
        LogEvent("boss_defeated",
            ("floor", floor.ToString()),
            ("boss_name", bossName));

    public void LogSkillUnlocked(string skillId) =>
        LogEvent("skill_unlocked", ("skill_id", skillId));

    public void LogSessionLength(float seconds) =>
        LogEvent("session_length", ("seconds", seconds.ToString("F0")));

    // ─── REMOTE CONFIG ────────────────────────────────────────────────────

    public float XPMultiplier      { get; private set; } = 1f;
    public float GoldMultiplier    { get; private set; } = 1f;
    public float BattlePassPrice   { get; private set; } = 3.99f;
    public bool  ShowInterstitials { get; private set; } = false;

    async void FetchRemoteConfig()
    {
        await FirebaseRemoteConfig.DefaultInstance.FetchAsync(System.TimeSpan.Zero);
        await FirebaseRemoteConfig.DefaultInstance.ActivateAsync();

        var cfg = FirebaseRemoteConfig.DefaultInstance;
        XPMultiplier      = (float)cfg.GetValue("xp_multiplier_event").DoubleValue;
        GoldMultiplier    = (float)cfg.GetValue("gold_drop_multiplier").DoubleValue;
        BattlePassPrice   = (float)cfg.GetValue("battle_pass_price").DoubleValue;
        ShowInterstitials = cfg.GetValue("show_interstitial_ads").BooleanValue;
    }
}
`}</Code>
    </div>
  );
}

function SAIPrompts() {
  const a = ACCENT.aiprompts;
  return (
    <div>
      <P>Exakte Cursor AI / Claude Prompts für jedes System. Reihenfolge einhalten – spätere Prompts bauen auf früheren auf.</P>
      <Alert type="warning">
        <strong>Workflow:</strong> Öffne Cursor AI. Wähle das jeweilige leere .cs-File. Drücke Cmd+K (Mac) oder Ctrl+K (Win). Paste den Prompt. Cursor generiert den vollständigen Code.
      </Alert>

      <H2 color={a}>Prompt 1 – GameManager (Erstes File – Fundament)</H2>
      <Code lang="text">{`
Du bist ein Unity 6 C# Experte. Erstelle GameManager.cs als Singleton.

ANFORDERUNGEN:
- Singleton-Pattern mit DontDestroyOnLoad
- States: MainMenu, InRun, Dead, BattlePass, Shop
- Events: OnRunStart, OnRunEnd, OnPlayerDeath, OnFloorComplete
- Referenzen auf: DungeonGenerator, SaveSystem, FirebaseManager
- StartNewRun(): setzt Run-Variablen zurück, ruft DungeonGenerator.GenerateFloor(1)
- OnPlayerDeath(): zeigt DeathScreenUI, loggt Firebase-Event
- OnFloorComplete(): generiert nächste Etage, erhöht Floor-Counter
- Namespace: DungeonRift
- XML-Dokumentationskommentare für alle public Methoden

Das Projekt heißt DungeonRift und nutzt Unity 6 mit URP.
Alle anderen Manager werden als Singletons in Start() über FindObjectOfType gefunden.
`}</Code>

      <H2 color={a}>Prompt 2 – Save System (nach GameManager)</H2>
      <Code lang="text">{`
Erstelle SaveSystem.cs für Unity 6.

KONTEXT: Wir haben bereits SaveData.cs (serializable class).

ANFORDERUNGEN:
- Statische Klasse (kein Singleton-Objekt nötig)
- Save(SaveData data): JSON serialisierung via Newtonsoft.Json → Application.persistentDataPath/save.json
- Load(): Deserialisiert save.json, gibt SaveData zurück (null wenn nicht vorhanden)
- Delete(): Löscht save.json (für Neu-Spielen)
- AutoSave alle 30 Sekunden via Coroutine (im GameManager aufgerufen)
- Encryption: einfaches XOR mit hardcoded key (anti-cheat, nicht perfekt aber ausreichend)
- Backup: zweite Backup-Datei save_backup.json mit je dem letzten Save

Namespace: DungeonRift
`}</Code>

      <H2 color={a}>Prompt 3 – PlayerController (Bewegung)</H2>
      <Code lang="text">{`
Erstelle PlayerController.cs für ein 2D Action-RPG in Unity 6.

KONTEXT:
- 2D Top-Down Perspektive
- Mobile Input via Unity Input System (Touch/Virtual Joystick)
- Bereits vorhanden: PlayerStats.cs, PlayerCombat.cs, HealthComponent.cs

ANFORDERUNGEN:
- Rigidbody2D-basierte Bewegung (MovePosition, nicht direkte Transform-Manipulation)
- FloatingJoystick-Klasse für Mobile Input (kompatibel mit der "Joystick Pack" Asset Store Struktur)
- Animator-Integration: float "MoveX", "MoveY", bool "IsMoving" Parameter setzen
- Invincibility Frames nach Schaden: 0.8s blinkendes Sprite (SpriteRenderer alpha)
- Wand-Kollision: durch Physics2D Layers gehandelt, nichts extra nötig
- Bei Tod (HealthComponent.OnDeath): Bewegung deaktivieren

Namespace: DungeonRift
`}</Code>

      <H2 color={a}>Prompt 4 – Loot & Economy (nach EnemyAI)</H2>
      <Code lang="text">{`
Erstelle drei zusammenhängende Scripts:

1. LootDropper.cs (statische Klasse)
   - Drop(EnemyData data, Vector3 position): 
     Berechnet Drops basierend auf data.itemDropChances[], instanziiert LootPickup-Prefabs
   - Gold wird direkt hinzugefügt (kein Pickup-Prefab), Betrag = Random.Range(data.goldMin, data.goldMax)
   - Floor-Scaling: multipliziere Goldwert mit (1 + currentFloor * 0.1f)

2. LootPickup.cs (MonoBehaviour auf Item-Drop-Prefab)
   - Animiertes Erscheinen (DOTween Scale von 0 auf 1)
   - Bei Spieler-Kollision: zum Inventar hinzufügen, Pickup-Sound, Destroy

3. CurrencyManager.cs (Singleton)
   - SoftCurrency (Gold) und HardCurrency (Gems) als Properties
   - AddSoftCurrency(int), SpendSoftCurrency(int): bool (gibt false wenn nicht genug)
   - AddHardCurrency(int), SpendHardCurrency(int): bool
   - Event OnCurrencyChanged(int gold, int gems)
   - Persistenz via SaveSystem

Namespace: DungeonRift, Unity 6, DOTween verfügbar
`}</Code>

      <H2 color={a}>Prompt 5 – Battle Pass System</H2>
      <Code lang="text">{`
Erstelle BattlePassManager.cs und die zugehörigen Datenstrukturen.

KONZEPT:
- 30-Tage Saison, 30 Tiers
- Jeder Tier hat: free reward (ResourceReward) und premium reward (ResourceReward)
- ResourceReward: enum ResourceType (Gold, Gems, Item, Skin) + int amount + ItemData item (nullable)
- BP-XP wird verdient durch: runs abschließen (+50), bosses besiegen (+100), tägliche Quests (+200)

ANFORDERUNGEN BattlePassManager (Singleton):
- int CurrentTier, int CurrentXP, int XPForNextTier (= 500 per Tier)
- bool IsPremium (gesetzt durch IAPManager)
- AddXP(int amount): erhöht XP, prüft Tier-Aufstieg, feuert Event
- ClaimReward(int tier, bool premium): gibt Reward aus, validiert ob Spieler Recht hat
- void ActivatePremium(): wird von IAPManager aufgerufen
- Event: OnTierUnlocked(int newTier)
- Persistenz via SaveSystem (SaveData.battlePassTier, battlePassXP etc.)

ANFORDERUNGEN BattlePassUI:
- ScrollView mit 30 Tier-Einträgen
- Jeder Eintrag: Tier-Nummer, Free-Reward (immer sichtbar), Premium-Reward (grau wenn nicht premium)
- Claim-Button pro Reward, deaktiviert wenn schon geclaimed oder noch nicht erreicht
- "Premium kaufen" Button (ruft IAPManager.BuyProduct(BATTLE_PASS) auf)

Namespace: DungeonRift, DOTween verfügbar, TMPro für Text
`}</Code>

      <H2 color={a}>Prompt 6 – GDPR Consent Banner</H2>
      <Code lang="text">{`
Erstelle GDPRConsentManager.cs und ConsentUI.cs für den deutschen Markt.

RECHTLICHE ANFORDERUNGEN:
- Muss beim allerersten App-Start erscheinen, BEVOR Firebase oder Ads initialisiert werden
- Nutzer muss aktiv zustimmen (kein Pre-Checked)
- "Ablehnen"-Option muss gleichwertig sichtbar sein (kein Dark Pattern!)
- Entscheidung wird in PlayerPrefs gespeichert (Key: "GDPR_Consent", Values: "accepted"/"declined")

ANFORDERUNGEN GDPRConsentManager (Singleton):
- bool HasConsent: prüft PlayerPrefs
- bool ConsentDecided: ob Nutzer bereits Entscheidung getroffen hat
- void Accept(): speichert "accepted", ruft FirebaseManager.GrantConsent() auf, aktiviert IronSource mit Consent
- void Decline(): speichert "declined", deaktiviert Analytics, zeigt nur non-personalisierte Ads

ANFORDERUNGEN ConsentUI:
- Einfaches Modal-Panel
- Text: "DungeonRift nutzt Daten für Analytics und personalisierte Werbung. Weitere Infos: [Link zu Datenschutz]"
- Zwei gleichgroße Buttons: "Zustimmen" (grün) und "Ablehnen" (grau, gleiche Größe!)
- Datenschutz-Link öffnet Application.OpenURL() zur Datenschutzerklärung

Namespace: DungeonRift
`}</Code>
    </div>
  );
}

function SAssets() {
  const a = ACCENT.assets;
  return (
    <div>
      <P>Exakte Prompts für Leonardo.AI (kostenlos, 150 Credits/Tag) und Hinweise für andere kostenlose Tools.</P>
      <Alert type="info">
        <strong>Tool-Setup:</strong> leonardo.ai → Kostenlos registrieren → 150 Gratis-Credits/Tag → "Image Generation" → Style: "Pixel Art" oder "Illustration" → Dimensions: 512×512 (Sprites) oder 1024×1024 (UI)
      </Alert>

      <H2 color={a}>Spieler-Charakter Sprites</H2>
      <Code lang="text">{`
LEONARDO.AI PROMPT – Hauptcharakter (Krieger-Klasse):

"2D game character sprite sheet, warrior knight in dark dungeon armor,
pixel art style, 16x16 pixels scaled up, top-down perspective,
idle animation 4 frames, walk animation 8 frames,
dark fantasy aesthetic, blue glowing sword, black background,
clean edges, no anti-aliasing, crisp pixel art"

NEGATIVE PROMPT: "3D, realistic, blurry, shadows, gradient background,
photographic, anime, cartoon, western style"

EINSTELLUNGEN: Pixel Art Style · 512×512 · Alchemy off · Prompt Magic v3

─────────────────────────────────────────────────────────────────────

PROMPT VARIATION – Magier-Klasse:

"2D pixel art game sprite, mage character top-down view,
purple robes, glowing staff, dark fantasy, 16x16 scaled,
sprite sheet 4 directions idle + walk, black background,
crisp pixel edges, game ready asset"
`}</Code>

      <H2 color={a}>Enemy Sprites</H2>
      <Code lang="text">{`
COMMON ENEMY – Goblin:
"2D pixel art enemy sprite, small green goblin monster,
top-down dungeon game, 16x16 pixels, idle + attack animation,
red eyes, rusty dagger, dark dungeon lighting atmosphere,
black background, sprite sheet format, crisp pixels"

ELITE ENEMY – Skeleton Knight:
"2D pixel art elite skeleton warrior, armored skeleton enemy,
top-down RPG game sprite, glowing yellow eyes, ancient sword and shield,
16x16 pixel art, 6 frame attack animation, black background"

BOSS – Dark Lich:
"2D pixel art boss monster, dark lich sorcerer,
large imposing figure 32x32 pixels, floating dark robes,
glowing purple magic, skull face, idle animation 4 frames,
attack animation 8 frames, top-down dungeon RPG, black background"
`}</Code>

      <H2 color={a}>Dungeon Tileset</H2>
      <Code lang="text">{`
DUNGEON FLOOR TILES:
"2D pixel art dungeon floor tileset, dark stone floor,
seamless tiling texture 16x16, dungeon crawler RPG,
variations: clean stone, cracked stone, mossy stone,
dark fantasy, orthographic top-down view, no shadows,
black grout lines, crisp pixel art"

DUNGEON WALLS:
"2D pixel art dungeon wall tiles 16x16, dark grey stone bricks,
seamless tileset, variations: normal wall, wall with torch sconce,
wall with cracks, corner pieces, top-down RPG dungeon,
dark fantasy aesthetic, crisp pixel edges"

PROPS (Chests, Doors):
"2D pixel art dungeon props sprite sheet, wooden treasure chest closed,
treasure chest open with glow, wooden door closed, door open,
barrel, torch on wall, all 16x16 pixels, dark fantasy RPG,
black background, top-down view"
`}</Code>

      <H2 color={a}>UI / HUD Assets</H2>
      <Code lang="text">{`
HUD FRAME / HEALTH BAR:
"Dark fantasy mobile game UI elements, health bar frame,
ornate stone border, dark grey with gold trim,
flat design for game HUD, mobile game interface component,
1024x128 pixels, transparent background PNG style,
gothic RPG aesthetic, no gradients that suggest 3D"

SKILL BUTTON ICONS (je einzeln):
Skill 1 – Fireball: "pixel art skill icon 64x64, fireball magic spell,
orange red fire ball, dark background, RPG game icon, flat pixel art"

Skill 2 – Ice Shard: "pixel art skill icon 64x64, ice shard projectile,
blue crystal spike, magical glow, RPG game HUD icon, dark background"

Skill 3 – Lightning Strike: "pixel art skill icon 64x64, lightning bolt spell,
yellow electric strike, RPG skill icon, dark background, 64x64 pixels"
`}</Code>

      <H2 color={a}>KI-Audio (ElevenLabs + Suno.ai)</H2>
      <Table accent={a}
        headers={["Asset", "Tool", "Prompt", "Dauer"]}
        rows={[
          ["Hauptmenü Musik", "Suno.ai (kostenlos)", '"dark fantasy dungeon, epic orchestral, minor key, loop-ready, no vocals, 120 BPM"', "2–3 Min"],
          ["Kampf-Musik", "Suno.ai", '"intense dungeon battle music, fast tempo 140 BPM, dark fantasy, drums and strings, loop"', "2 Min"],
          ["Sieg-Jingle", "Suno.ai", '"short victory fanfare, 5 seconds, fantasy RPG, triumphant brass, pixel game style"', "5 Sek"],
          ["Attack SFX", "ElevenLabs SFX", '"sword swing whoosh, medium weight metallic, 0.3 seconds"', "0.3 Sek"],
          ["Hit SFX", "ElevenLabs SFX", '"flesh impact hit sound, sword hit on armor, short 0.2 seconds"', "0.2 Sek"],
          ["Level Up SFX", "ElevenLabs SFX", '"level up chime, magical sparkle ascending tone, RPG game, 1 second"', "1 Sek"],
          ["Gold Pickup", "ElevenLabs SFX", '"gold coins pickup sound, jingling metallic, bright, 0.3 seconds"', "0.3 Sek"],
        ]}
      />

      <Alert type="tip">
        <strong>Aseprite (9€) für Sprite-Finalisierung:</strong> Leonardo generiert Konzepte, Aseprite macht daraus saubere Pixel-Art-Sprites mit korrekten Animations-Frames. Alternativ komplett kostenlos: LibreSprite (Aseprite Fork).
      </Alert>
    </div>
  );
}

function SRelease() {
  const a = ACCENT.release;
  return (
    <div>
      <P>Vollständige Release-Checkliste für den deutschen Google Play Market. In dieser Reihenfolge abarbeiten.</P>

      <H2 color={a}>Pre-Release Technisch</H2>
      <Table accent={a}
        headers={["✓", "Aufgabe", "Detail", "Zeitaufwand"]}
        rows={[
          ["□", "Target API 34 gesetzt", "Player Settings → Android → Target API Level: 34", "5 Min"],
          ["□", "IL2CPP + ARM64 aktiv", "Player Settings → Scripting Backend: IL2CPP · Target: ARM64", "5 Min"],
          ["□", "Keystore erstellt", "Build Settings → Keystore erstellen + sicher speichern!", "15 Min"],
          ["□", "ProGuard/R8 aktiviert", "Publishing Settings → Minify: Release + Debug", "10 Min"],
          ["□", "GDPR Banner getestet", "Auf echtem Gerät testen, nicht nur im Editor", "30 Min"],
          ["□", "AAB Format", "Build Settings → Build App Bundle (Google Play)", "5 Min"],
          ["□", "Crash-Test", "Mindestens 30 Min auf 3 verschiedenen Geräten spielen", "2 Std"],
          ["□", "Battery/Performance Check", "Android Profiler: <4W Energieverbrauch im Spiel", "1 Std"],
          ["□", "Alle TODO-Kommentare entfernt", "Ctrl+Shift+F → 'TODO' suchen", "30 Min"],
          ["□", "Firebase DebugView deaktiviert", "FirebaseAnalytics.SetAnalyticsCollectionEnabled nur mit Consent", "15 Min"],
        ]}
      />

      <H2 color={a}>Google Play Console Einrichtung</H2>
      <Table accent={a}
        headers={["Schritt", "Inhalt", "DACH-spezifisch"]}
        rows={[
          ["Store-Eintrag DE", "Titel (max 30 Zeichen): 'DungeonRift – Action RPG'", "Deutsch als primäre Sprache!"],
          ["Kurzbeschreibung", "Max 80 Zeichen: 'Dunkles Roguelite-RPG. Kein Pay-to-Win. Faire Preise.'", "Explizit 'kein P2W' erwähnen!"],
          ["Lange Beschreibung", "500–700 Wörter, Keywords: RPG, Dungeon, Roguelite, Strategie", "GDPR-Hinweis am Ende"],
          ["Screenshots", "8 Screenshots (1080×1920) · 1 Feature Graphic (1024×500)", "Daumen-Zone sichtbar zeigen"],
          ["Content Rating", "PEGI-Rating beantragen auf pegi.info (kostenlos, ~4 Wochen)", "Pflicht für EU!"],
          ["Datenschutz URL", "Link zur Datenschutzerklärung (z. B. iubenda.com kostenlose Version)", "PFLICHT für Google Play"],
          ["Kontakt E-Mail", "Echte erreichbare E-Mail angeben", "Pflicht (Deutschland: Impressum!)"],
          ["Preis-Einstellung", "Kostenlos + In-App-Käufe", "IAP-Preise in EUR einstellen"],
        ]}
      />

      <H2 color={a}>Post-Launch Woche 1 – Aktionsplan</H2>
      <Code lang="text">{`
TAG 1 (Launch):
□ Reddit Post in r/androidgaming: "I made a dungeon RPG as a solo dev – first release!"
□ TikTok Video: 30-Sek Gameplay Highlight (dramatischster Moment)
□ Discord Server erstellen + Link in Play Store Beschreibung
□ Firebase Dashboard checken: First Day Events tracken

TAG 2-3:
□ Alle Play Store Reviews beantworten (auch negative!)
□ Crash-Reports in Google Play Console prüfen
□ Firebase: D1 Retention prüfen. Ziel: >35%

TAG 4-7:
□ Erstes Update vorbereiten (die 3 häufigsten Beschwerden fixen)
□ TikTok Video 2: "Hinter den Kulissen – so entstand das Spiel"
□ Reddit r/indiegaming: Devlog-Post

WOCHE 2:
□ Update 1.0.1 mit Bug-Fixes pushen
□ Erstes Community-Event ankündigen (Doppeltes Gold-Wochenende via Remote Config)
□ D7 Retention in Firebase checken. Ziel: >15%

MONAT 1 ZIEL: 500 Downloads, 10+ Bewertungen ≥4★, ARPDAU >0.03€
`}</Code>

      <H2 color={a}>KPI-Tracking Dashboard (Firebase Custom Events)</H2>
      <Table accent={a}
        headers={["KPI", "Firebase Event", "Gut", "Kritisch"]}
        rows={[
          ["D1 Retention", "session_start am Tag 1 vs Tag 0", "> 38 %", "< 25 %"],
          ["D7 Retention", "session_start am Tag 7 vs Tag 0", "> 16 %", "< 10 %"],
          ["Tutorial Completion", "tutorial_complete / tutorial_start", "> 70 %", "< 50 %"],
          ["Rewarded Ad CTR", "rewarded_ad_shown vs offer_shown", "> 35 %", "< 20 %"],
          ["IAP Conversion", "in_app_purchase / session_start unique", "> 2 %", "< 0.5 %"],
          ["Battle Pass Adoption", "battle_pass_purchased / 7d_active_users", "> 8 %", "< 3 %"],
          ["Session Length", "session_length Event · Avg", "> 12 Min", "< 5 Min"],
          ["Crash Rate", "Google Play Console → Android Vitals", "< 1 %", "> 2 %"],
        ]}
      />

      <Alert type="tip">
        <strong>Wichtigster Post-Launch-Tipp:</strong> Wenn D1 Retention unter 25% liegt: STOPPE alle UA-Maßnahmen sofort und fixe das FTUE (First-Time-User-Experience). Kein anderer Wert ist kritischer. Alles andere kann warten.
      </Alert>
    </div>
  );
}

// ─── MAIN COMPONENT ──────────────────────────────────────────────────────────
export default function GameBible() {
  const [active, setActive] = useState("setup");
  const acc = ACCENT[active];

  const renderContent = () => {
    switch (active) {
      case "setup":     return <SSetup />;
      case "data":      return <SData />;
      case "combat":    return <SCombat />;
      case "dungeon":   return <SDungeon />;
      case "ui":        return <SUI />;
      case "mono":      return <SMono />;
      case "firebase":  return <SFirebase />;
      case "aiprompts": return <SAIPrompts />;
      case "assets":    return <SAssets />;
      case "release":   return <SRelease />;
      default:          return null;
    }
  };

  return (
    <div style={{
      minHeight: "100vh",
      background: "#0a0806",
      fontFamily: "'Courier New', monospace",
      color: "#d8d0c0",
    }}>
      {/* Header */}
      <div style={{
        background: "linear-gradient(180deg, #141008 0%, #0e0c08 100%)",
        borderBottom: "1px solid #ffffff18",
        padding: "20px 20px 14px",
      }}>
        <div style={{ maxWidth: 900, margin: "0 auto" }}>
          <div style={{ fontSize: "0.65rem", color: "#7a7060", letterSpacing: "0.25em", textTransform: "uppercase", marginBottom: 4 }}>
            DungeonRift · KI-Implementierungs-Bibel · Unity 6 · 2026
          </div>
          <h1 style={{ fontSize: "clamp(1.2rem, 3.5vw, 1.8rem)", fontWeight: 700, color: "#f0e8d8", margin: 0, lineHeight: 1.2 }}>
            ⚔️ Vollständiger Game-Dev-Blueprint
          </h1>
          <div style={{ marginTop: 8, fontSize: "0.72rem", color: "#7a7060" }}>
            Alle Systeme · Echter C#-Code · KI-Prompts · Asset-Prompts · Release-Checkliste
          </div>
        </div>
      </div>

      {/* Tab Bar */}
      <div style={{
        background: "#0d0b07",
        borderBottom: "1px solid #ffffff10",
        overflowX: "auto",
        WebkitOverflowScrolling: "touch",
        scrollbarWidth: "none",
      }}>
        <div style={{ display: "flex", minWidth: "max-content", padding: "0 6px" }}>
          {TABS.map(t => (
            <button key={t.id} onClick={() => setActive(t.id)} style={{
              background: active === t.id ? ACCENT[t.id] + "15" : "transparent",
              border: "none",
              borderBottom: active === t.id ? `2px solid ${ACCENT[t.id]}` : "2px solid transparent",
              color: active === t.id ? ACCENT[t.id] : "#5a5248",
              padding: "9px 8px 7px",
              cursor: "pointer",
              fontSize: "0.68rem",
              fontFamily: "inherit",
              whiteSpace: "nowrap",
              fontWeight: active === t.id ? 700 : 400,
              transition: "all 0.12s",
              display: "flex",
              flexDirection: "column",
              alignItems: "center",
              gap: 2,
            }}>
              <span style={{ fontSize: "0.9rem" }}>{t.icon}</span>
              <span>{t.label}</span>
            </button>
          ))}
        </div>
      </div>

      {/* Content */}
      <div style={{ maxWidth: 900, margin: "0 auto", padding: "18px 14px 50px" }}>
        <div style={{
          background: "#0f0d09",
          border: `1px solid ${acc}20`,
          borderRadius: 10,
          padding: "18px 16px",
        }}>
          <div style={{
            color: acc, fontSize: "0.9rem", fontWeight: 700,
            marginBottom: 14, display: "flex", gap: 8, alignItems: "center",
            borderBottom: `1px solid ${acc}22`, paddingBottom: 10,
          }}>
            <span>{TABS.find(t => t.id === active)?.icon}</span>
            <span>{TABS.find(t => t.id === active)?.label}</span>
          </div>
          {renderContent()}
        </div>
      </div>
    </div>
  );
}