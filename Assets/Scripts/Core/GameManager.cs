using System;
using UnityEngine;

namespace DetectiveGame.Core
{
    public enum GameState
    {
        MainMenu,
        Exploring,      // Player is searching for clues in the scene
        Interrogating,  // Player is talking/interrogating a suspect
        Puzzle,         // Player is solving a minigame/puzzle
        Notebook,       // Player is reviewing clues/evidence
        Paused
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("State Settings")]
        [SerializeField] private GameState currentState = GameState.MainMenu;

        public event Action<GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            ChangeState(GameState.Exploring); // Default state for gameplay demo
        }

        public GameState CurrentState => currentState;

        public void ChangeState(GameState newState)
        {
            if (currentState == newState) return;

            currentState = newState;
            Debug.Log($"Game State Changed to: {newState}");

            OnStateChanged?.Invoke(newState);

            // Handle state transition logic here
            switch (newState)
            {
                case GameState.MainMenu:
                    // Load main menu, reset states
                    break;
                case GameState.Exploring:
                    // Enable player movement/interaction
                    break;
                case GameState.Interrogating:
                    // Lock movement, trigger dialogue UI
                    break;
                case GameState.Puzzle:
                    // Pause main timeline, open puzzle canvas
                    break;
                case GameState.Notebook:
                    // Open notebook UI, pause physical actions
                    break;
                case GameState.Paused:
                    // Freeze time, show pause menu
                    Time.timeScale = 0f;
                    break;
            }

            if (newState != GameState.Paused)
            {
                Time.timeScale = 1f;
            }
        }
    }
}
