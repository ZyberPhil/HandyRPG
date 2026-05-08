using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HandyRPG.Core;

namespace HandyRPG.UI
{
    /// <summary>
    /// Death Screen UI.
    /// Zeigt Run-Stats und bietet Optionen zum Neustart oder Continue mit Ad.
    /// </summary>
    public class DeathScreenUI : MonoBehaviour
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private CanvasGroup canvasGroup;

        void Start()
        {
            restartButton.onClick.AddListener(OnRestart);
            gameObject.SetActive(false);
        }

        public void Show(int floor, int goldEarned)
        {
            gameObject.SetActive(true);
            statsText.text = $"Etage {floor} erreicht\n{goldEarned} Gold gesammelt";

            if (canvasGroup != null)
                canvasGroup.alpha = 1f;
        }

        void OnRestart()
        {
            GameManager.Instance.StartNewRun();
            gameObject.SetActive(false);
        }
    }
}
