using UnityEngine;
using EchoesOfTheGrid.Player;
using EchoesOfTheGrid.Echo;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Main game manager that coordinates all systems
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Game Settings")]
        [SerializeField] private bool pauseOnStart = false;
        
        [Header("References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private EchoManager echoManager;
        [SerializeField] private Core.GridSystem gridSystem;
        
        private bool isPaused = false;
        private bool gameStarted = false;
        
        public System.Action<bool> OnPauseChanged;
        public System.Action OnGameStart;
        
        private void Awake()
        {
            // Initialize systems
            if (gridSystem == null)
            {
                gridSystem = FindObjectOfType<Core.GridSystem>();
            }
            
            if (echoManager == null)
            {
                echoManager = FindObjectOfType<EchoManager>();
            }
            
            if (player == null)
            {
                player = FindObjectOfType<PlayerController>();
            }
        }
        
        private void Start()
        {
            if (pauseOnStart)
            {
                PauseGame();
            }
            else
            {
                StartGame();
            }
        }
        
        private void Update()
        {
            // Handle pause input
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
            
            // Handle restart input
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartLevel();
            }
        }
        
        public void StartGame()
        {
            gameStarted = true;
            ResumeGame();
            OnGameStart?.Invoke();
        }
        
        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0f;
            OnPauseChanged?.Invoke(true);
        }
        
        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;
            OnPauseChanged?.Invoke(false);
        }
        
        public void TogglePause()
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
        
        public void RestartLevel()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RestartLevel();
            }
            else
            {
                // Fallback: reload current scene
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
                );
            }
        }
        
        public bool IsPaused()
        {
            return isPaused;
        }
        
        public bool IsGameStarted()
        {
            return gameStarted;
        }
    }
}

