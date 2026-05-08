using UnityEngine;
using System;

namespace HandyRPG.Progression
{
    /// <summary>
    /// XP/Level-System.
    /// Verwaltet XP-Verdienste und Level-Aufstieg.
    /// </summary>
    public class ExperienceSystem : MonoBehaviour
    {
        public static ExperienceSystem Instance { get; private set; }

        private int totalXP = 0;
        private int currentLevel = 1;
        private int xpForNextLevel = 100;

        public event Action<int> OnLevelUp;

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

        public void AddXP(int amount)
        {
            totalXP += amount;
            CheckLevelUp();
        }

        private void CheckLevelUp()
        {
            while (totalXP >= xpForNextLevel)
            {
                totalXP -= xpForNextLevel;
                currentLevel++;
                xpForNextLevel = Mathf.RoundToInt(xpForNextLevel * 1.1f); // +10% XP pro Level
                OnLevelUp?.Invoke(currentLevel);
                Debug.Log($"[ExperienceSystem] Level Up! Now Level {currentLevel}");
            }
        }

        public int GetLevel() => currentLevel;
        public int GetTotalXP() => totalXP;
        public int GetXPForNextLevel() => xpForNextLevel;
    }
}
