using UnityEngine;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// The exit point that completes the level when the player reaches it
    /// </summary>
    public class ExitPoint : MonoBehaviour
    {
        [Header("Exit Settings")]
        [SerializeField] private bool requiresAllEchoes = false;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Player.PlayerController>() != null)
            {
                if (requiresAllEchoes)
                {
                    if (Echo.EchoManager.Instance != null && 
                        Echo.EchoManager.Instance.GetActiveEchoCount() == 0)
                    {
                        LevelManager.Instance?.CompleteLevel();
                    }
                }
                else
                {
                    LevelManager.Instance?.CompleteLevel();
                }
            }
        }
    }
}

