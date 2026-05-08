using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HandyRPG.Core;

namespace HandyRPG.UI
{
    /// <summary>
    /// Hauptmenü UI.
    /// Zeigt New Game, Continue, Settings Buttons.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        void Start()
        {
            newGameButton.onClick.AddListener(OnNewGame);
            continueButton.onClick.AddListener(OnContinue);
            settingsButton.onClick.AddListener(OnSettings);
            quitButton.onClick.AddListener(OnQuit);

            // Prüfe, ob Save-Datei existiert
            SaveData saveData = SaveSystem.Load();
            continueButton.interactable = (saveData != null);
        }

        void OnNewGame()
        {
            SaveSystem.Delete();
            GameManager.Instance.StartNewRun();
        }

        void OnContinue()
        {
            SaveData saveData = SaveSystem.Load();
            if (saveData != null)
            {
                GameManager.Instance.SetSaveData(saveData);
                GameManager.Instance.SetState(GameState.InRun);
            }
        }

        void OnSettings()
        {
            Debug.Log("[MainMenuUI] Settings panel not yet implemented.");
        }

        void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
