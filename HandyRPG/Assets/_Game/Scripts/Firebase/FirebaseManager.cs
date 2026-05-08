using UnityEngine;
using System;
using System.Collections.Generic;

namespace HandyRPG.Firebase
{
    /// <summary>
    /// Firebase Analytics Manager.
    /// Nur aktiviert NACH GDPR-Consent!
    /// </summary>
    public class FirebaseManager : MonoBehaviour
    {
        public static FirebaseManager Instance { get; private set; }

        private bool isInitialized = false;
        private bool consentGranted = false;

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
            // Firebase SDK Init wäre hier
            isInitialized = true;
            Debug.Log("[FirebaseManager] Initialized (consent required for analytics)");
        }

        public void GrantConsent()
        {
            consentGranted = true;
            Debug.Log("[FirebaseManager] Consent granted. Analytics enabled.");
            // FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        }

        public void LogEvent(string eventName, params (string key, string value)[] parameters)
        {
            if (!isInitialized || !consentGranted) return;
            var msg = $"Event: {eventName}";
            foreach (var (k, v) in parameters) msg += $" | {k}={v}";
            Debug.Log($"[FirebaseManager] {msg}");
        }

        public void LogRunStart(int floor) =>
            LogEvent("run_start", ("floor", floor.ToString()));

        public void LogRunEnd(int floorReached, int goldEarned, bool completed) =>
            LogEvent("run_end",
                ("floor_reached", floorReached.ToString()),
                ("gold_earned", goldEarned.ToString()),
                ("completed", completed.ToString()));

        public void LogBossDefeated(int floor, string bossName) =>
            LogEvent("boss_defeated",
                ("floor", floor.ToString()),
                ("boss_name", bossName));

        public void LogPurchase(string productId, decimal price) =>
            LogEvent("purchase",
                ("product_id", productId),
                ("price", price.ToString()));
    }
}
