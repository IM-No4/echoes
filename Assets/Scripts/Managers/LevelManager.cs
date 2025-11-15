using UnityEngine;
using UnityEngine.SceneManagement;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Manages level progression and completion
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("Level Settings")]
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private string levelScenePrefix = "Level";
        
        [Header("Level Database")]
        [SerializeField] private LevelDatabase levelDatabase;
        
        private LevelLoader levelLoader;
        
        public static LevelManager Instance { get; private set; }
        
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
        }
        
        private void Start()
        {
            levelLoader = FindObjectOfType<LevelLoader>();
            LoadLevel(currentLevel);
        }
        
        public void CompleteLevel()
        {
            Debug.Log($"Level {currentLevel} completed!");
            
            // Clear echoes
            if (Echo.EchoManager.Instance != null)
            {
                Echo.EchoManager.Instance.DestroyAllEchoes();
            }
            
            // Load next level
            currentLevel++;
            LoadLevel(currentLevel);
        }
        
        public void LoadLevel(int levelNumber)
        {
            currentLevel = levelNumber;
            
            // Try to load from database first
            if (levelDatabase != null && levelLoader != null)
            {
                LevelDefinition levelDef = levelDatabase.GetLevel(levelNumber - 1);
                if (levelDef != null)
                {
                    levelLoader.LoadLevel(levelDef);
                    
                    // Update UI
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.UpdateLevel(levelNumber);
                    }
                    return;
                }
            }
            
            // Fallback to scene loading
            string sceneName = $"{levelScenePrefix}{levelNumber}";
            SceneManager.LoadScene(sceneName);
        }
        
        public void RestartLevel()
        {
            LoadLevel(currentLevel);
        }
        
        public int GetCurrentLevel()
        {
            return currentLevel;
        }
    }
}

