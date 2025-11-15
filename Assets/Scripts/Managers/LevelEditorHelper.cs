using UnityEngine;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Objects;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Helper script for creating levels in the Unity Editor
    /// Place objects in scene, then use context menu to generate level definition
    /// </summary>
    public class LevelEditorHelper : MonoBehaviour
    {
        [Header("Level Settings")]
        [SerializeField] private string levelName = "New Level";
        [SerializeField] private Vector2Int gridSize = new Vector2Int(10, 10);
        [SerializeField] private int movesBeforeEcho = 5;
        
        [Header("References")]
        [SerializeField] private Player.PlayerController player;
        [SerializeField] private ExitPoint exitPoint;
        
        [ContextMenu("Generate Level Definition")]
        public void GenerateLevelDefinition()
        {
            if (GridSystem.Instance == null)
            {
                Debug.LogError("GridSystem not found in scene!");
                return;
            }
            
            LevelDefinition levelDef = new LevelDefinition
            {
                levelName = levelName,
                gridSize = gridSize,
                movesBeforeEcho = movesBeforeEcho
            };
            
            // Get player start position
            if (player != null)
            {
                levelDef.playerStartPosition = GridSystem.Instance.WorldToGrid(player.transform.position);
            }
            
            // Get exit position
            if (exitPoint != null)
            {
                levelDef.exitPosition = GridSystem.Instance.WorldToGrid(exitPoint.transform.position);
            }
            
            // Find all objects in scene
            PushableBlock[] blocks = FindObjectsOfType<PushableBlock>();
            foreach (var block in blocks)
            {
                Vector2Int pos = GridSystem.Instance.WorldToGrid(block.transform.position);
                levelDef.blockPositions.Add(pos);
            }
            
            PressurePlate[] plates = FindObjectsOfType<PressurePlate>();
            foreach (var plate in plates)
            {
                Vector2Int pos = GridSystem.Instance.WorldToGrid(plate.transform.position);
                levelDef.pressurePlatePositions.Add(pos);
            }
            
            Door[] doors = FindObjectsOfType<Door>();
            foreach (var door in doors)
            {
                Vector2Int pos = GridSystem.Instance.WorldToGrid(door.transform.position);
                levelDef.doorPositions.Add(pos);
                
                // Try to find connected plates
                // Note: This requires manual setup or reflection to get private fields
                // For now, connections should be set up manually in the level definition
            }
            
            Trap[] traps = FindObjectsOfType<Trap>();
            foreach (var trap in traps)
            {
                Vector2Int pos = GridSystem.Instance.WorldToGrid(trap.transform.position);
                levelDef.trapPositions.Add(pos);
            }
            
            TimeStopZone[] zones = FindObjectsOfType<TimeStopZone>();
            foreach (var zone in zones)
            {
                Vector2Int pos = GridSystem.Instance.WorldToGrid(zone.transform.position);
                levelDef.timeStopZonePositions.Add(pos);
            }
            
            // Output to console (can be copied to LevelDatabase)
            Debug.Log($"Level Definition Generated: {levelDef.levelName}");
            Debug.Log($"Player Start: {levelDef.playerStartPosition}");
            Debug.Log($"Exit: {levelDef.exitPosition}");
            Debug.Log($"Blocks: {levelDef.blockPositions.Count}");
            Debug.Log($"Pressure Plates: {levelDef.pressurePlatePositions.Count}");
            Debug.Log($"Doors: {levelDef.doorPositions.Count}");
            Debug.Log($"Traps: {levelDef.trapPositions.Count}");
            Debug.Log($"Time Stop Zones: {levelDef.timeStopZonePositions.Count}");
            Debug.Log("Note: Door-Plate connections must be set up manually in the LevelDatabase");
        }
        
        [ContextMenu("Snap All Objects to Grid")]
        public void SnapAllObjectsToGrid()
        {
            if (GridSystem.Instance == null)
            {
                Debug.LogError("GridSystem not found in scene!");
                return;
            }
            
            // Snap player
            if (player != null)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(player.transform.position);
                player.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            // Snap exit
            if (exitPoint != null)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(exitPoint.transform.position);
                exitPoint.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            // Snap all grid objects
            PushableBlock[] blocks = FindObjectsOfType<PushableBlock>();
            foreach (var block in blocks)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(block.transform.position);
                block.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            PressurePlate[] plates = FindObjectsOfType<PressurePlate>();
            foreach (var plate in plates)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(plate.transform.position);
                plate.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            Door[] doors = FindObjectsOfType<Door>();
            foreach (var door in doors)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(door.transform.position);
                door.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            Trap[] traps = FindObjectsOfType<Trap>();
            foreach (var trap in traps)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(trap.transform.position);
                trap.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            TimeStopZone[] zones = FindObjectsOfType<TimeStopZone>();
            foreach (var zone in zones)
            {
                Vector2Int gridPos = GridSystem.Instance.WorldToGrid(zone.transform.position);
                zone.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            }
            
            Debug.Log("All objects snapped to grid!");
        }
    }
}

