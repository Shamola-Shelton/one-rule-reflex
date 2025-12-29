using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace OneRule.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private float minRuleDuration = 8f;
        [SerializeField] private float maxRuleDuration = 12f;
        [SerializeField] private float gracePeriod = 3f;
        [SerializeField] private float difficultyScaleRate = 0.95f; // Reduces rule duration over time

        [Header("References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private HazardSpawner hazardSpawner;
        [SerializeField] private UIManager uiManager;

        // Game State
        public GameState CurrentState { get; private set; }
        public Rule CurrentRule { get; private set; }
        public float CurrentScore { get; private set; }
        public int RulesSurvived { get; private set; }

        private float currentRuleDuration;
        private float ruleTimer;
        private bool inGracePeriod;
        private RuleManager ruleManager;

        public enum GameState
        {
            MainMenu,
            Playing,
            GracePeriod,
            Dead,
            Paused
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            ruleManager = GetComponent<RuleManager>();
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            SetGameState(GameState.MainMenu);
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing || CurrentState == GameState.GracePeriod)
            {
                UpdateGameLoop();
            }
        }

        private void UpdateGameLoop()
        {
            ruleTimer += Time.deltaTime;
            CurrentScore += Time.deltaTime * 10f; // 10 points per second

            // Check if rule duration expired
            if (ruleTimer >= currentRuleDuration)
            {
                SwitchToNextRule();
            }

            // End grace period
            if (inGracePeriod && ruleTimer >= gracePeriod)
            {
                inGracePeriod = false;
                SetGameState(GameState.Playing);
            }

            // Validate current rule
            if (!inGracePeriod && CurrentRule != null)
            {
                if (!CurrentRule.ValidateRule(playerController, hazardSpawner))
                {
                    PlayerDied("Rule Broken!");
                }
            }
        }

        public void StartGame()
        {
            // Reset game state
            CurrentScore = 0;
            RulesSurvived = 0;
            playerController.ResetPlayer();
            hazardSpawner.ClearAllHazards();

            // Start first rule
            SwitchToNextRule();
            SetGameState(GameState.GracePeriod);
            inGracePeriod = true;

            uiManager.ShowGameUI();
        }

        private void SwitchToNextRule()
        {
            RulesSurvived++;
            ruleTimer = 0f;

            // Get next rule
            CurrentRule = ruleManager.GetNextRule();

            // Calculate rule duration with difficulty scaling
            float scaleFactor = Mathf.Pow(difficultyScaleRate, RulesSurvived);
            currentRuleDuration = Random.Range(minRuleDuration, maxRuleDuration) * Mathf.Max(scaleFactor, 0.5f);

            // Update UI
            uiManager.DisplayNewRule(CurrentRule, gracePeriod);

            // Apply rule setup
            CurrentRule.OnRuleStart(playerController, hazardSpawner);

            // Set grace period
            inGracePeriod = true;
            SetGameState(GameState.GracePeriod);

            // Increase hazard difficulty
            hazardSpawner.IncreaseDifficulty(RulesSurvived);
        }

        public void PlayerDied(string reason)
        {
            SetGameState(GameState.Dead);

            // Stop hazards
            hazardSpawner.StopSpawning();

            // Show death screen
            uiManager.ShowDeathScreen(CurrentScore, RulesSurvived, reason);

            // Trigger death effects
            playerController.TriggerDeathEffect();
            CameraShake.Instance?.Shake(0.3f, 0.5f);
        }

        public void RestartGame()
        {
            StartGame();
        }

        public void ReturnToMenu()
        {
            SetGameState(GameState.MainMenu);
            hazardSpawner.ClearAllHazards();
            uiManager.ShowMainMenu();
        }

        private void SetGameState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;
        }

        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                SetGameState(GameState.Paused);
                uiManager.ShowPauseMenu();
            }
        }

        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
                uiManager.HidePauseMenu();
            }
        }
    }
}
