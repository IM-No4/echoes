using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Audio;
using EchoesOfTheGrid.Visual;

namespace EchoesOfTheGrid.Player
{
    /// <summary>
    /// Controls the player character and records all moves for echo system
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IGridObject
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float moveCooldown = 0.2f;
        
        [Header("Echo Settings")]
        [SerializeField] private int movesBeforeEcho = 5;
        
        [Header("Audio")]
        [SerializeField] private string moveSound = "PlayerMove";
        [SerializeField] private string pushSound = "BlockPush";
        
        [Header("Visual")]
        [SerializeField] private AnimationController animationController;
        [SerializeField] private VisualFeedback visualFeedback;
        
        private Vector2Int currentGridPosition;
        private Vector2Int targetGridPosition;
        private bool isMoving = false;
        private float lastMoveTime = 0f;
        
        private List<MoveRecord> moveHistory = new List<MoveRecord>();
        private Rigidbody2D rb;
        
        public System.Action<MoveRecord> OnMoveCompleted;
        public System.Action<int> OnMoveCountChanged;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            
            if (animationController == null)
            {
                animationController = GetComponent<AnimationController>();
            }
            
            if (visualFeedback == null)
            {
                visualFeedback = GetComponent<VisualFeedback>();
            }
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
            HandleInput();
            UpdateMovement();
        }
        
        private void HandleInput()
        {
            if (isMoving || Time.time - lastMoveTime < moveCooldown)
                return;
            
            MoveDirection direction = MoveDirection.None;
            
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                direction = MoveDirection.Up;
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                direction = MoveDirection.Down;
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                direction = MoveDirection.Left;
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                direction = MoveDirection.Right;
            
            if (direction != MoveDirection.None)
            {
                TryMove(direction);
            }
        }
        
        private void TryMove(MoveDirection direction)
        {
            Vector2Int directionVector = direction.ToVector2Int();
            Vector2Int newPosition = currentGridPosition + directionVector;
            
            if (!GridSystem.Instance.IsValidPosition(newPosition))
                return;
            
            // Check if we can move to the new position
            if (!GridSystem.Instance.IsWalkable(newPosition))
            {
                // Try to push a block
                var objectsAtPosition = GridSystem.Instance.GetObjectsAt(newPosition);
                foreach (var obj in objectsAtPosition)
                {
                    if (obj.CanBePushed())
                    {
                        Vector2Int pushTarget = newPosition + directionVector;
                        if (GridSystem.Instance.IsValidPosition(pushTarget) && 
                            GridSystem.Instance.IsWalkable(pushTarget))
                        {
                            obj.OnPushed(directionVector);
                            
                            // Play push sound
                            if (SoundEffectManager.Instance != null)
                            {
                                SoundEffectManager.Instance.PlaySound(pushSound);
                            }
                            
                            ExecuteMove(direction, newPosition);
                            return;
                        }
                    }
                }
                return;
            }
            
            ExecuteMove(direction, newPosition);
        }
        
        private void ExecuteMove(MoveDirection direction, Vector2Int newPosition)
        {
            Vector2Int oldPosition = currentGridPosition;
            
            GridSystem.Instance.MoveObject(this, currentGridPosition, newPosition);
            currentGridPosition = newPosition;
            targetGridPosition = newPosition;
            isMoving = true;
            lastMoveTime = Time.time;
            
            // Play move sound
            if (SoundEffectManager.Instance != null)
            {
                SoundEffectManager.Instance.PlaySound(moveSound);
            }
            
            // Update animation
            if (animationController != null)
            {
                Vector2 dirVector = direction.ToVector2Int();
                animationController.SetMovementDirection(dirVector);
                animationController.SetIsMoving(true);
            }
            
            // Visual feedback
            if (visualFeedback != null)
            {
                visualFeedback.Flash();
            }
            
            // Record the move
            MoveRecord move = new MoveRecord(direction, oldPosition, newPosition, Time.time);
            moveHistory.Add(move);
            
            OnMoveCompleted?.Invoke(move);
            OnMoveCountChanged?.Invoke(moveHistory.Count);
            
            // Check if we should spawn an echo
            if (moveHistory.Count % movesBeforeEcho == 0 && moveHistory.Count > 0)
            {
                Echo.EchoManager.Instance?.SpawnEcho(moveHistory, oldPosition);
            }
        }
        
        private void UpdateMovement()
        {
            if (isMoving)
            {
                Vector3 targetWorldPos = GridSystem.Instance.GridToWorld(targetGridPosition);
                transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, moveSpeed * Time.deltaTime);
                
                if (Vector3.Distance(transform.position, targetWorldPos) < 0.01f)
                {
                    transform.position = targetWorldPos;
                    isMoving = false;
                    
                    // Update animation
                    if (animationController != null)
                    {
                        animationController.SetIsMoving(false);
                    }
                }
            }
        }
        
        public void SetPosition(Vector2Int gridPos)
        {
            currentGridPosition = gridPos;
            targetGridPosition = gridPos;
            transform.position = GridSystem.Instance.GridToWorld(gridPos);
            GridSystem.Instance.RegisterObject(gridPos, this);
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
            return false;
        }
        
        public void OnPushed(Vector2Int direction)
        {
            // Player cannot be pushed
        }
        
        public List<MoveRecord> GetMoveHistory()
        {
            return new List<MoveRecord>(moveHistory);
        }
        
        public void ClearMoveHistory()
        {
            moveHistory.Clear();
        }
        
        public void SetMovesBeforeEcho(int moves)
        {
            movesBeforeEcho = Mathf.Max(1, moves);
        }
        
        public void SetMoveSpeed(float speed)
        {
            moveSpeed = Mathf.Max(0.1f, speed);
        }
        
        public int GetMovesBeforeEcho()
        {
            return movesBeforeEcho;
        }
    }
}

