using UnityEngine;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// A trap that can harm or destroy objects that step on it
    /// </summary>
    public class Trap : MonoBehaviour
    {
        [Header("Trap Settings")]
        [SerializeField] private bool killsPlayer = true;
        [SerializeField] private bool killsEcho = true;
        [SerializeField] private bool destroysBlocks = false;
        [SerializeField] private float resetDelay = 2f;
        
        [Header("Visual Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color activeColor = Color.red;
        [SerializeField] private Color inactiveColor = Color.gray;
        
        private bool isActive = true;
        
        private void Start()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isActive ? activeColor : inactiveColor;
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActive)
                return;
            
            // Check for player
            if (killsPlayer && other.GetComponent<Player.PlayerController>() != null)
            {
                TriggerTrap();
                if (LevelManager.Instance != null)
                {
                    LevelManager.Instance.RestartLevel();
                }
                return;
            }
            
            // Check for echo
            if (killsEcho && other.GetComponent<Echo.EchoController>() != null)
            {
                Echo.EchoController echo = other.GetComponent<Echo.EchoController>();
                echo.DestroyEcho();
                TriggerTrap();
                return;
            }
            
            // Check for block
            if (destroysBlocks && other.GetComponent<PushableBlock>() != null)
            {
                Destroy(other.gameObject);
                TriggerTrap();
                return;
            }
        }
        
        private void TriggerTrap()
        {
            isActive = false;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = inactiveColor;
            }
            
            if (resetDelay > 0)
            {
                Invoke(nameof(ResetTrap), resetDelay);
            }
        }
        
        private void ResetTrap()
        {
            isActive = true;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activeColor;
            }
        }
        
        public void SetActive(bool active)
        {
            isActive = active;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isActive ? activeColor : inactiveColor;
            }
        }
    }
}

