using UnityEngine;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Manages game difficulty settings
    /// </summary>
    public class DifficultyManager : MonoBehaviour
    {
        public enum DifficultyLevel
        {
            Easy,
            Normal,
            Hard,
            Expert
        }
        
        [Header("Difficulty Settings")]
        [SerializeField] private DifficultyLevel currentDifficulty = DifficultyLevel.Normal;
        
        [Header("Easy Settings")]
        [SerializeField] private int easyMovesBeforeEcho = 8;
        [SerializeField] private float easyMoveSpeed = 4f;
        
        [Header("Normal Settings")]
        [SerializeField] private int normalMovesBeforeEcho = 5;
        [SerializeField] private float normalMoveSpeed = 5f;
        
        [Header("Hard Settings")]
        [SerializeField] private int hardMovesBeforeEcho = 3;
        [SerializeField] private float hardMoveSpeed = 6f;
        
        [Header("Expert Settings")]
        [SerializeField] private int expertMovesBeforeEcho = 2;
        [SerializeField] private float expertMoveSpeed = 7f;
        
        public static DifficultyManager Instance { get; private set; }
        
        public System.Action<DifficultyLevel> OnDifficultyChanged;
        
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
            ApplyDifficulty(currentDifficulty);
        }
        
        public void SetDifficulty(DifficultyLevel difficulty)
        {
            if (currentDifficulty != difficulty)
            {
                currentDifficulty = difficulty;
                ApplyDifficulty(difficulty);
                OnDifficultyChanged?.Invoke(difficulty);
            }
        }
        
        private void ApplyDifficulty(DifficultyLevel difficulty)
        {
            int movesBeforeEcho;
            float moveSpeed;
            
            switch (difficulty)
            {
                case DifficultyLevel.Easy:
                    movesBeforeEcho = easyMovesBeforeEcho;
                    moveSpeed = easyMoveSpeed;
                    break;
                case DifficultyLevel.Normal:
                    movesBeforeEcho = normalMovesBeforeEcho;
                    moveSpeed = normalMoveSpeed;
                    break;
                case DifficultyLevel.Hard:
                    movesBeforeEcho = hardMovesBeforeEcho;
                    moveSpeed = hardMoveSpeed;
                    break;
                case DifficultyLevel.Expert:
                    movesBeforeEcho = expertMovesBeforeEcho;
                    moveSpeed = expertMoveSpeed;
                    break;
                default:
                    movesBeforeEcho = normalMovesBeforeEcho;
                    moveSpeed = normalMoveSpeed;
                    break;
            }
            
            // Apply to player
            Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
            if (player != null)
            {
                player.SetMovesBeforeEcho(movesBeforeEcho);
                player.SetMoveSpeed(moveSpeed);
            }
            
            // Apply to level definitions
            if (LevelManager.Instance != null)
            {
                // Level definitions can be updated when loading
            }
        }
        
        public int GetMovesBeforeEcho()
        {
            switch (currentDifficulty)
            {
                case DifficultyLevel.Easy:
                    return easyMovesBeforeEcho;
                case DifficultyLevel.Normal:
                    return normalMovesBeforeEcho;
                case DifficultyLevel.Hard:
                    return hardMovesBeforeEcho;
                case DifficultyLevel.Expert:
                    return expertMovesBeforeEcho;
                default:
                    return normalMovesBeforeEcho;
            }
        }
        
        public float GetMoveSpeed()
        {
            switch (currentDifficulty)
            {
                case DifficultyLevel.Easy:
                    return easyMoveSpeed;
                case DifficultyLevel.Normal:
                    return normalMoveSpeed;
                case DifficultyLevel.Hard:
                    return hardMoveSpeed;
                case DifficultyLevel.Expert:
                    return expertMoveSpeed;
                default:
                    return normalMoveSpeed;
            }
        }
        
        public DifficultyLevel GetCurrentDifficulty()
        {
            return currentDifficulty;
        }
    }
}

