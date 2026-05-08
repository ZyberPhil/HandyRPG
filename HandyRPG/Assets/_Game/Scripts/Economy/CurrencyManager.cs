using UnityEngine;
using System;
using HandyRPG.Core;
using HandyRPG.Data;

namespace HandyRPG.Economy
{
    /// <summary>
    /// Verwaltet beide Währungen (Soft/Gold und Hard/Gems).
    /// Events für UI-Updates, Persistierung via SaveSystem.
    /// </summary>
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance { get; private set; }

        private int softCurrency = 0;  // Gold
        private int hardCurrency = 0;  // Gems

        public event Action<int, int> OnCurrencyChanged;  // (gold, gems)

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
                softCurrency = data.softCurrency;
                hardCurrency = data.hardCurrency;
            }
            OnCurrencyChanged?.Invoke(softCurrency, hardCurrency);
        }

        public void AddSoftCurrency(int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("[CurrencyManager] Cannot add negative soft currency. Use Spend instead.");
                return;
            }
            softCurrency += amount;
            NotifyChange();
        }

        public bool SpendSoftCurrency(int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("[CurrencyManager] Cannot spend negative amount.");
                return false;
            }
            if (softCurrency < amount)
            {
                Debug.LogWarning($"[CurrencyManager] Not enough gold. Have: {softCurrency}, Need: {amount}");
                return false;
            }
            softCurrency -= amount;
            NotifyChange();
            return true;
        }

        public void AddHardCurrency(int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("[CurrencyManager] Cannot add negative hard currency. Use Spend instead.");
                return;
            }
            hardCurrency += amount;
            NotifyChange();
        }

        public bool SpendHardCurrency(int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("[CurrencyManager] Cannot spend negative amount.");
                return false;
            }
            if (hardCurrency < amount)
            {
                Debug.LogWarning($"[CurrencyManager] Not enough gems. Have: {hardCurrency}, Need: {amount}");
                return false;
            }
            hardCurrency -= amount;
            NotifyChange();
            return true;
        }

        public int GetSoftCurrency() => softCurrency;
        public int GetHardCurrency() => hardCurrency;

        private void NotifyChange()
        {
            OnCurrencyChanged?.Invoke(softCurrency, hardCurrency);
            
            // Update SaveData
            SaveData data = GameManager.Instance.GetSaveData();
            if (data != null)
            {
                data.softCurrency = softCurrency;
                data.hardCurrency = hardCurrency;
                SaveSystem.Save(data);
            }
        }
    }
}
