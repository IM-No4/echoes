using UnityEngine;
using System.Collections.Generic;

namespace EchoesOfTheGrid.Core
{
    /// <summary>
    /// Manages the grid-based movement system for the game
    /// </summary>
    public class GridSystem : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector2Int gridSize = new Vector2Int(10, 10);
        
        private Dictionary<Vector2Int, List<IGridObject>> gridObjects = new Dictionary<Vector2Int, List<IGridObject>>();
        
        public static GridSystem Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Converts world position to grid coordinates
        /// </summary>
        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            return new Vector2Int(
                Mathf.RoundToInt(worldPos.x / cellSize),
                Mathf.RoundToInt(worldPos.y / cellSize)
            );
        }
        
        /// <summary>
        /// Converts grid coordinates to world position
        /// </summary>
        public Vector3 GridToWorld(Vector2Int gridPos)
        {
            return new Vector3(gridPos.x * cellSize, gridPos.y * cellSize, 0);
        }
        
        /// <summary>
        /// Checks if a grid position is valid
        /// </summary>
        public bool IsValidPosition(Vector2Int gridPos)
        {
            return gridPos.x >= 0 && gridPos.x < gridSize.x &&
                   gridPos.y >= 0 && gridPos.y < gridSize.y;
        }
        
        /// <summary>
        /// Gets all objects at a grid position
        /// </summary>
        public List<IGridObject> GetObjectsAt(Vector2Int gridPos)
        {
            if (gridObjects.ContainsKey(gridPos))
            {
                return new List<IGridObject>(gridObjects[gridPos]);
            }
            return new List<IGridObject>();
        }
        
        /// <summary>
        /// Checks if a position is walkable (no solid obstacles)
        /// </summary>
        public bool IsWalkable(Vector2Int gridPos)
        {
            if (!IsValidPosition(gridPos))
                return false;
                
            var objects = GetObjectsAt(gridPos);
            foreach (var obj in objects)
            {
                if (obj.IsSolid())
                    return false;
            }
            return true;
        }
        
        /// <summary>
        /// Registers an object at a grid position
        /// </summary>
        public void RegisterObject(Vector2Int gridPos, IGridObject obj)
        {
            if (!gridObjects.ContainsKey(gridPos))
            {
                gridObjects[gridPos] = new List<IGridObject>();
            }
            
            if (!gridObjects[gridPos].Contains(obj))
            {
                gridObjects[gridPos].Add(obj);
            }
        }
        
        /// <summary>
        /// Unregisters an object from a grid position
        /// </summary>
        public void UnregisterObject(Vector2Int gridPos, IGridObject obj)
        {
            if (gridObjects.ContainsKey(gridPos))
            {
                gridObjects[gridPos].Remove(obj);
                if (gridObjects[gridPos].Count == 0)
                {
                    gridObjects.Remove(gridPos);
                }
            }
        }
        
        /// <summary>
        /// Moves an object from one grid position to another
        /// </summary>
        public void MoveObject(IGridObject obj, Vector2Int from, Vector2Int to)
        {
            UnregisterObject(from, obj);
            RegisterObject(to, obj);
        }
    }
    
    /// <summary>
    /// Interface for objects that exist on the grid
    /// </summary>
    public interface IGridObject
    {
        Vector2Int GetGridPosition();
        bool IsSolid();
        bool CanBePushed();
        void OnPushed(Vector2Int direction);
    }
}

