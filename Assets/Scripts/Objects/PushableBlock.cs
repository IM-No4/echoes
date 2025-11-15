using UnityEngine;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// A block that can be pushed by the player or echoes
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PushableBlock : MonoBehaviour, IGridObject
    {
        [Header("Block Settings")]
        [SerializeField] private float moveSpeed = 5f;
        
        private Vector2Int currentGridPosition;
        private Vector2Int targetGridPosition;
        private bool isMoving = false;
        private Rigidbody2D rb;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePosition;
        }
        
        private void Start()
        {
            if (GridSystem.Instance != null)
            {
                currentGridPosition = GridSystem.Instance.WorldToGrid(transform.position);
                targetGridPosition = currentGridPosition;
                GridSystem.Instance.RegisterObject(currentGridPosition, this);
            }
        }
        
        private void Update()
        {
            if (isMoving)
            {
                Vector3 targetWorldPos = GridSystem.Instance.GridToWorld(targetGridPosition);
                transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, moveSpeed * Time.deltaTime);
                
                if (Vector3.Distance(transform.position, targetWorldPos) < 0.01f)
                {
                    transform.position = targetWorldPos;
                    isMoving = false;
                }
            }
        }
        
        // IGridObject implementation
        public Vector2Int GetGridPosition()
        {
            return currentGridPosition;
        }
        
        public bool IsSolid()
        {
            return true;
        }
        
        public bool CanBePushed()
        {
            return !isMoving;
        }
        
        public void OnPushed(Vector2Int direction)
        {
            if (isMoving)
                return;
            
            Vector2Int newPosition = currentGridPosition + direction;
            
            if (!GridSystem.Instance.IsValidPosition(newPosition))
                return;
            
            if (!GridSystem.Instance.IsWalkable(newPosition))
                return;
            
            GridSystem.Instance.MoveObject(this, currentGridPosition, newPosition);
            currentGridPosition = newPosition;
            targetGridPosition = newPosition;
            isMoving = true;
        }
    }
}

