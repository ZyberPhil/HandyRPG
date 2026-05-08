using System;
using System.Collections.Generic;

namespace HandyRPG.Data
{
    /// <summary>
    /// Serializable Model für alle persistenten Spieler-Daten.
    /// Wird als JSON gespeichert (mit Newtonsoft.Json).
    /// </summary>
    [Serializable]
    public class SaveData
    {
        // Meta
        public string version = "1.0.0";
        public long lastSaveTimestamp;

        // Player Progression
        public string selectedCharacterId;
        public int permanentLevel = 1;
        public int totalGoldEarned;
        public int hardCurrency = 0;   // Premium-Währung (Gems)
        public int softCurrency = 0;   // Gold

        // Permanent Upgrades (unlocked via Meta-Currency)
        public List<string> unlockedSkillIds = new();
        public List<string> unlockedCharacterIds = new();

        // Battle Pass
        public int battlePassTier = 0;
        public bool battlePassPremium = false;
        public int battlePassXP = 0;
        public List<int> claimedRewardTiers = new();

        // Run Statistics (reset each run)
        public int currentFloor = 0;
        public int currentRunGold = 0;

        // Analytics
        public int totalRunsCompleted;
        public int totalBossesDefeated;
        public float totalPlaytimeSeconds;
        public int totalAdsWatched;
        public int totalPurchases;
    }
}
