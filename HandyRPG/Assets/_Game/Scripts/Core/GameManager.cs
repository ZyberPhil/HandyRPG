using UnityEngine;
using System;
using HandyRPG.Data;

namespace HandyRPG.Core
{
    /// <summary>
    /// Zentrale Game-Manager Singleton.
    /// Verwaltet Game-States (MainMenu, InRun, Dead) und delegiert an Subsysteme.
    /// </summary>
    public enum GameState { MainMenu, InRun, Dead, BattlePass, Shop }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private float autoSaveInterval = 30f;

        private GameState currentState = GameState.MainMenu;
        private SaveData currentSaveData;
        private float autoSaveTimer;

        // Events
        public event Action<GameState> OnStateChanged;
        public event Action OnRunStart;
        public event Action<int, int> OnRunEnd;  // (floor, goldEarned)
        public event Action OnPlayerDeath;
        public event Action<int> OnFloorComplete;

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
            // Lade SaveData
            currentSaveData = SaveSystem.Load();
            if (currentSaveData == null)
            {
                currentSaveData = new SaveData();
                SaveSystem.Save(currentSaveData);
            }

            SetState(GameState.MainMenu);
            autoSaveTimer = autoSaveInterval;
        }

        void Update()
        {
            // AutoSave Ticker
            autoSaveTimer -= Time.deltaTime;
            if (autoSaveTimer <= 0)
            {
                SaveSystem.Save(currentSaveData);
                autoSaveTimer = autoSaveInterval;
            }
        }

        public void SetState(GameState newState)
        {
            if (currentState == newState) return;
            currentState = newState;
            OnStateChanged?.Invoke(newState);
        }

        public GameState GetState() => currentState;

        public void StartNewRun()
        {
            currentSaveData.currentFloor = 1;
            currentSaveData.currentRunGold = 0;
            SetState(GameState.InRun);
            OnRunStart?.Invoke();
        }

        public void OnDeath()
        {
            SetState(GameState.Dead);
            currentSaveData.totalRunsCompleted++;
            SaveSystem.Save(currentSaveData);
            OnPlayerDeath?.Invoke();
        }

        public void CompleteFloor(int goldEarned)
        {
            currentSaveData.currentRunGold += goldEarned;
            currentSaveData.currentFloor++;
            OnFloorComplete?.Invoke(currentSaveData.currentFloor);
        }

        public SaveData GetSaveData() => currentSaveData;
        public void SetSaveData(SaveData data) => currentSaveData = data;
    }
}
