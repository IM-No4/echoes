using UnityEngine;

namespace EchoesOfTheGrid.Visual
{
    /// <summary>
    /// Handles animations for game objects
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AnimationController : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private Animator animator;
        
        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int TriggerActivate = Animator.StringToHash("Activate");
        private static readonly int TriggerDeactivate = Animator.StringToHash("Deactivate");
        
        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
        }
        
        public void SetMovementDirection(Vector2 direction)
        {
            if (animator != null)
            {
                animator.SetFloat(MoveX, direction.x);
                animator.SetFloat(MoveY, direction.y);
            }
        }
        
        public void SetIsMoving(bool moving)
        {
            if (animator != null)
            {
                animator.SetBool(IsMoving, moving);
            }
        }
        
        public void TriggerActivate()
        {
            if (animator != null)
            {
                animator.SetTrigger(TriggerActivate);
            }
        }
        
        public void TriggerDeactivate()
        {
            if (animator != null)
            {
                animator.SetTrigger(TriggerDeactivate);
            }
        }
    }
}

