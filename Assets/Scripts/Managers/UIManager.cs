using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Manages UI elements and displays game information
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI moveCountText;
        [SerializeField] private TextMeshProUGUI echoCountText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject gameOverMenu;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button resumeButton;
        
        private GameManager gameManager;
        private Player.PlayerController player;
        private Echo.EchoManager echoManager;
        
        public static UIManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            player = FindObjectOfType<Player.PlayerController>();
            echoManager = Echo.EchoManager.Instance;
            
            if (gameManager != null)
            {
                gameManager.OnPauseChanged += OnPauseChanged;
            }
            
            if (player != null)
            {
                player.OnMoveCountChanged += UpdateMoveCount;
            }
            
            if (echoManager != null)
            {
                // Subscribe to echo events if available
                InvokeRepeating(nameof(UpdateEchoCountPeriodic), 0.5f, 0.5f);
            }
            
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }
            
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(OnResumeClicked);
            }
            
            UpdateUI();
        }
        
        private void UpdateEchoCountPeriodic()
        {
            if (echoManager != null)
            {
                UpdateEchoCount(echoManager.GetActiveEchoCount());
            }
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnPauseChanged -= OnPauseChanged;
            }
        }
        
        public void UpdateMoveCount(int count)
        {
            if (moveCountText != null)
            {
                moveCountText.text = $"Moves: {count}";
            }
        }
        
        public void UpdateEchoCount(int count)
        {
            if (echoCountText != null)
            {
                echoCountText.text = $"Echoes: {count}";
            }
        }
        
        public void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Level {level}";
            }
        }
        
        private void OnPauseChanged(bool paused)
        {
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(paused);
            }
        }
        
        private void OnRestartClicked()
        {
            if (gameManager != null)
            {
                gameManager.RestartLevel();
            }
        }
        
        private void OnResumeClicked()
        {
            if (gameManager != null)
            {
                gameManager.ResumeGame();
            }
        }
        
        public void UpdateUI()
        {
            if (LevelManager.Instance != null)
            {
                UpdateLevel(LevelManager.Instance.GetCurrentLevel());
            }
            
            if (Echo.EchoManager.Instance != null)
            {
                UpdateEchoCount(Echo.EchoManager.Instance.GetActiveEchoCount());
            }
        }
    }
}

