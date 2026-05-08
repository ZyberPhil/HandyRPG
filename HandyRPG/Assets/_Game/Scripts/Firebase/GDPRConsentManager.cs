using UnityEngine;

namespace HandyRPG.Firebase
{
    /// <summary>
    /// GDPR Consent Manager.
    /// Speichert Nutzer-Zustimmung in PlayerPrefs.
    /// Wird MUSS beim allerersten App-Start erscheinen.
    /// </summary>
    public class GDPRConsentManager : MonoBehaviour
    {
        public static GDPRConsentManager Instance { get; private set; }

        private const string CONSENT_KEY = "GDPR_Consent";
        private const string CONSENT_ACCEPTED = "accepted";
        private const string CONSENT_DECLINED = "declined";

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

        public bool HasConsent()
        {
            string consent = PlayerPrefs.GetString(CONSENT_KEY, "");
            return consent == CONSENT_ACCEPTED;
        }

        public bool ConsentDecided()
        {
            string consent = PlayerPrefs.GetString(CONSENT_KEY, "");
            return !string.IsNullOrEmpty(consent);
        }

        public void Accept()
        {
            PlayerPrefs.SetString(CONSENT_KEY, CONSENT_ACCEPTED);
            PlayerPrefs.Save();
            FirebaseManager.Instance?.GrantConsent();
            Debug.Log("[GDPRConsentManager] User accepted.");
        }

        public void Decline()
        {
            PlayerPrefs.SetString(CONSENT_KEY, CONSENT_DECLINED);
            PlayerPrefs.Save();
            Debug.Log("[GDPRConsentManager] User declined.");
        }

        public void ShowConsentBanner()
        {
            if (ConsentDecided()) return;
            // TODO: UI-Panel für Banner einblenden
            Debug.Log("[GDPRConsentManager] Show consent banner");
        }
    }
}
