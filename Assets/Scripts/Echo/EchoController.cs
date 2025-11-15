using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Echo
{
    /// <summary>
    /// Controls an echo (ghost) that repeats past moves
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class EchoController : MonoBehaviour, IGridObject
    {
        [Header("Echo Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float moveDelay = 0.2f;
        [SerializeField] private Color echoColor = new Color(1f, 1f, 1f, 0.5f);
        
        private List<MoveRecord> movesToRepeat;
        private int currentMoveIndex = 0;
        private Vector2Int currentGridPosition;
        private Vector2Int targetGridPosition;
        private bool isMoving = false;
        private bool isActive = false;
        private bool isFrozen = false;
        
        private SpriteRenderer spriteRenderer;
        private Coroutine moveCoroutine;
        
        public System.Action<EchoController> OnEchoCompleted;
        public System.Action<EchoController> OnEchoDestroyed;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = echoColor;
            }
        }
        
        public void Initialize(List<MoveRecord> moves, Vector2Int startPosition)
        {
            movesToRepeat = new List<MoveRecord>(moves);
            currentMoveIndex = 0;
            currentGridPosition = startPosition;
            targetGridPosition = startPosition;
            
            transform.position = GridSystem.Instance.GridToWorld(startPosition);
            GridSystem.Instance.RegisterObject(startPosition, this);
            
            isActive = true;
            StartRepeatingMoves();
        }
        
        private void StartRepeatingMoves()
        {
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }
            moveCoroutine = StartCoroutine(RepeatMovesCoroutine());
        }
        
        private IEnumerator RepeatMovesCoroutine()
        {
            while (currentMoveIndex < movesToRepeat.Count && isActive)
            {
                if (isFrozen)
                {
                    yield return new WaitForSeconds(0.1f);
                    continue;
                }
                
                yield return new WaitForSeconds(moveDelay);
                
                if (currentMoveIndex < movesToRepeat.Count)
                {
                    MoveRecord move = movesToRepeat[currentMoveIndex];
                    ExecuteMove(move);
                    currentMoveIndex++;
                }
            }
            
            // Echo completed its sequence
            OnEchoCompleted?.Invoke(this);
        }
        
        private void ExecuteMove(MoveRecord move)
        {
            if (isMoving)
                return;
            
            Vector2Int newPosition = move.toPosition;
            
            if (!GridSystem.Instance.IsValidPosition(newPosition))
            {
                DestroyEcho();
                return;
            }
            
            // Check if we can move to the new position
            if (!GridSystem.Instance.IsWalkable(newPosition))
            {
                // Try to push a block
                var objectsAtPosition = GridSystem.Instance.GetObjectsAt(newPosition);
                foreach (var obj in objectsAtPosition)
                {
                    if (obj.CanBePushed())
                    {
                        Vector2Int directionVector = move.direction.ToVector2Int();
                        Vector2Int pushTarget = newPosition + directionVector;
                        if (GridSystem.Instance.IsValidPosition(pushTarget) && 
                            GridSystem.Instance.IsWalkable(pushTarget))
                        {
                            obj.OnPushed(directionVector);
                            PerformMove(newPosition);
                            return;
                        }
                    }
                }
                // Can't move, echo stops
                DestroyEcho();
                return;
            }
            
            PerformMove(newPosition);
        }
        
        private void PerformMove(Vector2Int newPosition)
        {
            GridSystem.Instance.MoveObject(this, currentGridPosition, newPosition);
            currentGridPosition = newPosition;
            targetGridPosition = newPosition;
            isMoving = true;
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
        
        public void Freeze()
        {
            isFrozen = true;
        }
        
        public void Unfreeze()
        {
            isFrozen = false;
        }
        
        public void DestroyEcho()
        {
            if (isActive)
            {
                isActive = false;
                if (moveCoroutine != null)
                {
                    StopCoroutine(moveCoroutine);
                }
                
                GridSystem.Instance.UnregisterObject(currentGridPosition, this);
                OnEchoDestroyed?.Invoke(this);
                Destroy(gameObject);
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
            return false;
        }
        
        public void OnPushed(Vector2Int direction)
        {
            // Echoes cannot be pushed
        }
    }
}

