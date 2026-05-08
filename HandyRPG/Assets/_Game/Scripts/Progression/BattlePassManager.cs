using UnityEngine;
using System;
using System.Collections.Generic;
using HandyRPG.Core;
using HandyRPG.Data;

namespace HandyRPG.Progression
{
    /// <summary>
    /// Battle Pass Singleton.
    /// Verwaltet BP-Tier, BP-XP, Premium-Status und Rewards.
    /// </summary>
    public class BattlePassManager : MonoBehaviour
    {
        public static BattlePassManager Instance { get; private set; }

        [SerializeField] private int maxTiers = 30;
        [SerializeField] private int xpPerTier = 500;

        private int currentTier = 0;
        private int currentXP = 0;
        private bool isPremium = false;
        private HashSet<int> claimedRewards = new();

        public event Action<int> OnTierUnlocked;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            // Lade aus SaveData
            SaveData data = GameManager.Instance.GetSaveData();
            if (data != null)
            {
                currentTier = data.battlePassTier;
                currentXP = data.battlePassXP;
                isPremium = data.battlePassPremium;
                claimedRewards = new HashSet<int>(data.claimedRewardTiers);
            }
        }

        public void AddXP(int amount)
        {
            currentXP += amount;
            CheckTierUp();
        }

        private void CheckTierUp()
        {
            while (currentXP >= xpPerTier && currentTier < maxTiers)
            {
                currentXP -= xpPerTier;
                currentTier++;
                OnTierUnlocked?.Invoke(currentTier);
                SaveProgress();
                Debug.Log($"[BattlePassManager] Tier {currentTier} unlocked!");
            }
        }

        public void ClaimReward(int tier, bool premium)
        {
            if (tier <= currentTier && !claimedRewards.Contains(tier))
            {
                if (premium && !isPremium)
                {
                    Debug.LogWarning("[BattlePassManager] Premium reward claimed without premium pass!");
                    return;
                }
                claimedRewards.Add(tier);
                SaveProgress();
                Debug.Log($"[BattlePassManager] Claimed reward for tier {tier}");
            }
        }

        public void ActivatePremium()
        {
            isPremium = true;
            SaveProgress();
        }

        private void SaveProgress()
        {
            SaveData data = GameManager.Instance.GetSaveData();
            if (data != null)
            {
                data.battlePassTier = currentTier;
                data.battlePassXP = currentXP;
                data.battlePassPremium = isPremium;
                data.claimedRewardTiers = new List<int>(claimedRewards);
                SaveSystem.Save(data);
            }
        }

        public int GetTier() => currentTier;
        public int GetXP() => currentXP;
        public bool IsPremium() => isPremium;
        public bool HasClaimedReward(int tier) => claimedRewards.Contains(tier);
    }
}
