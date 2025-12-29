using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OneRule.Core
{
    public class UIManager : MonoBehaviour
    {
        [Header("Main Menu")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button playButton;
        [SerializeField] private TextMeshProUGUI titleText;

        [Header("Game UI")]
        [SerializeField] private GameObject gameUIPanel;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI ruleNameText;
        [SerializeField] private TextMeshProUGUI ruleDescriptionText;
        [SerializeField] private GameObject ruleGraceOverlay;
        [SerializeField] private TextMeshProUGUI graceTimerText;
        [SerializeField] private Button pauseButton;

        [Header("Death Screen")]
        [SerializeField] private GameObject deathScreenPanel;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI rulesSurvivedText;
        [SerializeField] private TextMeshProUGUI deathReasonText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        [Header("Pause Menu")]
        [SerializeField] private GameObject pauseMenuPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseMenuButton;

        [Header("Rule Transition")]
        [SerializeField] private Animator ruleTransitionAnimator;
        [SerializeField] private float ruleDisplayDuration = 3f;

        private float graceTimer = 0f;
        private bool inGracePeriod = false;
        private float graceDuration = 0f;

        private void Start()
        {
            SetupButtons();
            ShowMainMenu();
        }

        private void Update()
        {
            UpdateGameUI();
            UpdateGraceTimer();
        }

        private void SetupButtons()
        {
            if (playButton != null)
                playButton.onClick.AddListener(() => GameManager.Instance.StartGame());

            if (restartButton != null)
                restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());

            if (menuButton != null)
                menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());

            if (pauseButton != null)
                pauseButton.onClick.AddListener(() => GameManager.Instance.PauseGame());

            if (resumeButton != null)
                resumeButton.onClick.AddListener(() => GameManager.Instance.ResumeGame());

            if (pauseMenuButton != null)
                pauseMenuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
        }

        public void ShowMainMenu()
        {
            SetPanelActive(mainMenuPanel, true);
            SetPanelActive(gameUIPanel, false);
            SetPanelActive(deathScreenPanel, false);
            SetPanelActive(pauseMenuPanel, false);
        }

        public void ShowGameUI()
        {
            SetPanelActive(mainMenuPanel, false);
            SetPanelActive(gameUIPanel, true);
            SetPanelActive(deathScreenPanel, false);
            SetPanelActive(pauseMenuPanel, false);

            GameManager.Instance.GetComponent<HazardSpawner>().StartSpawning();
        }

        public void ShowDeathScreen(float finalScore, int rulesSurvived, string reason)
        {
            SetPanelActive(deathScreenPanel, true);
            SetPanelActive(ruleGraceOverlay, false);

            if (finalScoreText != null)
                finalScoreText.text = $"SCORE: {Mathf.RoundToInt(finalScore)}";

            if (rulesSurvivedText != null)
                rulesSurvivedText.text = $"RULES SURVIVED: {rulesSurvived}";

            if (deathReasonText != null)
                deathReasonText.text = reason.ToUpper();
        }

        public void ShowPauseMenu()
        {
            SetPanelActive(pauseMenuPanel, true);
        }

        public void HidePauseMenu()
        {
            SetPanelActive(pauseMenuPanel, false);
        }

        public void DisplayNewRule(Rule rule, float gracePeriod)
        {
            if (ruleNameText != null)
                ruleNameText.text = rule.RuleName;

            if (ruleDescriptionText != null)
                ruleDescriptionText.text = rule.RuleDescription;

            // Show grace period overlay
            inGracePeriod = true;
            graceDuration = gracePeriod;
            graceTimer = gracePeriod;
            SetPanelActive(ruleGraceOverlay, true);

            // Trigger animation if available
            if (ruleTransitionAnimator != null)
            {
                ruleTransitionAnimator.SetTrigger("NewRule");
            }
        }

        private void UpdateGameUI()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing &&
                GameManager.Instance.CurrentState != GameManager.GameState.GracePeriod)
                return;

            // Update score
            if (scoreText != null)
            {
                scoreText.text = $"{Mathf.RoundToInt(GameManager.Instance.CurrentScore)}";
            }
        }

        private void UpdateGraceTimer()
        {
            if (!inGracePeriod) return;

            graceTimer -= Time.deltaTime;

            if (graceTimerText != null)
            {
                graceTimerText.text = $"GET READY... {Mathf.CeilToInt(graceTimer)}";
            }

            if (graceTimer <= 0f)
            {
                inGracePeriod = false;
                SetPanelActive(ruleGraceOverlay, false);
            }
        }

        private void SetPanelActive(GameObject panel, bool active)
        {
            if (panel != null)
                panel.SetActive(active);
        }
    }
}
