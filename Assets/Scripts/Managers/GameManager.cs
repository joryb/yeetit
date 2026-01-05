using UnityEngine;
using YeetItSpaceEdition.Data;

namespace YeetItSpaceEdition.Managers
{
    public enum GameState
    {
        Launch,
        CharacterSelect,
        Gameplay,
        Result,
        WinGame
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("State Management")]
        [SerializeField] private GameState currentState = GameState.Launch;

        [Header("UI References")]
        [SerializeField] private CanvasGroup launchPanel;
        [SerializeField] private CanvasGroup selectPanel;
        [SerializeField] private CanvasGroup gamePanel;
        [SerializeField] private CanvasGroup resultPanel;
        [SerializeField] private CanvasGroup winPanel;

        [Header("Game Data")]
        [SerializeField] private PlanetData[] planets;

        // Runtime data
        private CharacterData selectedCharacter;
        private int currentPlanetIndex = 0;
        private int currentAttempt = 0;
        private bool levelWon = false;

        // Gameplay stats
        private float lastDistance;
        private float lastHeight;
        private float lastAirtime;

        public CharacterData SelectedCharacter => selectedCharacter;
        public PlanetData CurrentPlanet => planets[currentPlanetIndex];
        public int CurrentAttempt => currentAttempt;
        public int AttemptsRemaining => CurrentPlanet.maxAttempts - currentAttempt;
        public bool LevelWon => levelWon;
        public float LastDistance => lastDistance;
        public float LastHeight => lastHeight;
        public float LastAirtime => lastAirtime;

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
            ChangeState(GameState.Launch);
        }

        public void ChangeState(GameState newState)
        {
            currentState = newState;

            // Hide all panels
            SetPanelActive(launchPanel, false);
            SetPanelActive(selectPanel, false);
            SetPanelActive(gamePanel, false);
            SetPanelActive(resultPanel, false);
            SetPanelActive(winPanel, false);

            // Show appropriate panel
            switch (currentState)
            {
                case GameState.Launch:
                    SetPanelActive(launchPanel, true);
                    break;
                case GameState.CharacterSelect:
                    SetPanelActive(selectPanel, true);
                    break;
                case GameState.Gameplay:
                    SetPanelActive(gamePanel, true);
                    currentAttempt = 0;
                    break;
                case GameState.Result:
                    SetPanelActive(resultPanel, true);
                    break;
                case GameState.WinGame:
                    SetPanelActive(winPanel, true);
                    break;
            }
        }

        private void SetPanelActive(CanvasGroup panel, bool active)
        {
            if (panel == null) return;
            panel.alpha = active ? 1 : 0;
            panel.interactable = active;
            panel.blocksRaycasts = active;
        }

        public void SelectCharacter(CharacterData character)
        {
            selectedCharacter = character;
        }

        public void StartGame()
        {
            currentPlanetIndex = PlayerPrefs.GetInt("LastUnlockedPlanet", 0);
            ChangeState(GameState.Gameplay);
        }

        public void RecordAttempt(float distance, float height, float airtime)
        {
            lastDistance = distance;
            lastHeight = height;
            lastAirtime = airtime;
            currentAttempt++;

            // Check win condition
            bool goalMet = CheckGoalMet();

            if (goalMet)
            {
                levelWon = true;
                UnlockNextPlanet();
                ChangeState(GameState.Result);
            }
            else if (currentAttempt >= CurrentPlanet.maxAttempts)
            {
                levelWon = false;
                ChangeState(GameState.Result);
            }
        }

        private bool CheckGoalMet()
        {
            switch (CurrentPlanet.goalType)
            {
                case GoalType.Distance:
                    return lastDistance >= CurrentPlanet.goalThreshold;
                case GoalType.Height:
                    return lastHeight >= CurrentPlanet.goalThreshold;
                case GoalType.Airtime:
                    return lastAirtime >= CurrentPlanet.goalThreshold;
                case GoalType.TargetZone:
                    // Will be implemented with proper collision detection
                    return false;
                default:
                    return false;
            }
        }

        private void UnlockNextPlanet()
        {
            int nextPlanet = currentPlanetIndex + 1;
            int currentUnlocked = PlayerPrefs.GetInt("LastUnlockedPlanet", 0);
            if (nextPlanet > currentUnlocked)
            {
                PlayerPrefs.SetInt("LastUnlockedPlanet", nextPlanet);
                PlayerPrefs.Save();
            }
        }

        public void RetryLevel()
        {
            currentAttempt = 0;
            levelWon = false;
            ChangeState(GameState.Gameplay);
        }

        public void NextLevel()
        {
            currentPlanetIndex++;
            if (currentPlanetIndex >= planets.Length)
            {
                ChangeState(GameState.WinGame);
            }
            else
            {
                currentAttempt = 0;
                levelWon = false;
                ChangeState(GameState.Gameplay);
            }
        }

        public void ReturnToTitle()
        {
            ChangeState(GameState.Launch);
        }
    }
}
