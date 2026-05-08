using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HandyRPG.Core;

namespace HandyRPG.UI
{
    /// <summary>
    /// Zentrale HUD-Manager für In-Game UI.
    /// Zeigt Health, Gold, Floor-Info und verwaltet Skill-Icons.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance { get; private set; }

        [Header("Health")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("Currency")]
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI hardCurrencyText;

        [Header("Floor")]
        [SerializeField] private TextMeshProUGUI floorText;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            // Events abonnieren
            var healthComponent = FindObjectOfType<Combat.HealthComponent>();
            if (healthComponent != null)
            {
                healthComponent.OnHealthChanged += UpdateHealthBar;
                UpdateHealthBar(healthComponent.CurrentHealth, healthComponent.maxHealth);
            }

            var currencyManager = CurrencyManager.Instance;
            if (currencyManager != null)
            {
                currencyManager.OnCurrencyChanged += UpdateCurrency;
                UpdateCurrency(currencyManager.GetSoftCurrency(), currencyManager.GetHardCurrency());
            }

            SetFloor(1);
        }

        public void UpdateHealthBar(int current, int max)
        {
            if (healthBar != null)
                healthBar.value = (float)current / max;
            if (healthText != null)
                healthText.text = $"{current} / {max}";
        }

        public void UpdateCurrency(int gold, int hard)
        {
            if (goldText != null)
                goldText.text = gold.ToString("N0");
            if (hardCurrencyText != null)
                hardCurrencyText.text = hard.ToString();
        }

        public void SetFloor(int floor)
        {
            if (floorText != null)
                floorText.text = $"Etage {floor}";
        }
    }
}
