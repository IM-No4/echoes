using UnityEngine;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// A zone that freezes echoes when the player enters it
    /// </summary>
    public class TimeStopZone : MonoBehaviour
    {
        [Header("Time Stop Settings")]
        [SerializeField] private bool active = true;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (active && other.GetComponent<Player.PlayerController>() != null)
            {
                Echo.EchoManager.Instance?.FreezeAllEchoes();
            }
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (active && other.GetComponent<Player.PlayerController>() != null)
            {
                Echo.EchoManager.Instance?.UnfreezeAllEchoes();
            }
        }
        
        public void SetActive(bool value)
        {
            active = value;
            if (!active)
            {
                Echo.EchoManager.Instance?.UnfreezeAllEchoes();
            }
        }
    }
}

