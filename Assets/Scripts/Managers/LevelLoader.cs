using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Player;
using EchoesOfTheGrid.Objects;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Loads levels from LevelDefinition data
    /// </summary>
    public class LevelLoader : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject blockPrefab;
        [SerializeField] private GameObject pressurePlatePrefab;
        [SerializeField] private GameObject doorPrefab;
        [SerializeField] private GameObject trapPrefab;
        [SerializeField] private GameObject timeStopZonePrefab;
        [SerializeField] private GameObject exitPointPrefab;
        
        [Header("References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform levelContainer;
        
        private List<GameObject> spawnedObjects = new List<GameObject>();
        private List<PressurePlate> spawnedPlates = new List<PressurePlate>();
        private List<Door> spawnedDoors = new List<Door>();
        
        public void LoadLevel(LevelDefinition levelDef)
        {
            // Clear previous level
            ClearLevel();
            
            // Set grid size
            if (GridSystem.Instance != null)
            {
                // Grid size is set in inspector, but we can validate it matches
            }
            
            // Spawn blocks
            foreach (var pos in levelDef.blockPositions)
            {
                SpawnBlock(pos);
            }
            
            // Spawn pressure plates
            foreach (var pos in levelDef.pressurePlatePositions)
            {
                SpawnPressurePlate(pos);
            }
            
            // Spawn doors
            foreach (var pos in levelDef.doorPositions)
            {
                SpawnDoor(pos);
            }
            
            // Spawn traps
            foreach (var pos in levelDef.trapPositions)
            {
                SpawnTrap(pos);
            }
            
            // Spawn time stop zones
            foreach (var pos in levelDef.timeStopZonePositions)
            {
                SpawnTimeStopZone(pos);
            }
            
            // Spawn exit point
            SpawnExitPoint(levelDef.exitPosition);
            
            // Connect doors to pressure plates
            ConnectDoorsToPlates(levelDef.doorConnections);
            
            // Position player
            if (player != null)
            {
                player.SetPosition(levelDef.playerStartPosition);
                player.ClearMoveHistory();
            }
            
            // Clear echoes
            if (Echo.EchoManager.Instance != null)
            {
                Echo.EchoManager.Instance.DestroyAllEchoes();
            }
            
            Debug.Log($"Loaded level: {levelDef.levelName}");
        }
        
        private void SpawnBlock(Vector2Int gridPos)
        {
            if (blockPrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject block = Instantiate(blockPrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(block);
        }
        
        private void SpawnPressurePlate(Vector2Int gridPos)
        {
            if (pressurePlatePrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject plate = Instantiate(pressurePlatePrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(plate);
            
            PressurePlate plateComponent = plate.GetComponent<PressurePlate>();
            if (plateComponent != null)
            {
                spawnedPlates.Add(plateComponent);
            }
        }
        
        private void SpawnDoor(Vector2Int gridPos)
        {
            if (doorPrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject door = Instantiate(doorPrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(door);
            
            Door doorComponent = door.GetComponent<Door>();
            if (doorComponent != null)
            {
                spawnedDoors.Add(doorComponent);
            }
        }
        
        private void SpawnTrap(Vector2Int gridPos)
        {
            if (trapPrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject trap = Instantiate(trapPrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(trap);
        }
        
        private void SpawnTimeStopZone(Vector2Int gridPos)
        {
            if (timeStopZonePrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject zone = Instantiate(timeStopZonePrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(zone);
        }
        
        private void SpawnExitPoint(Vector2Int gridPos)
        {
            if (exitPointPrefab == null) return;
            
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            GameObject exit = Instantiate(exitPointPrefab, worldPos, Quaternion.identity, levelContainer);
            spawnedObjects.Add(exit);
        }
        
        private void ConnectDoorsToPlates(List<DoorPlateConnection> connections)
        {
            foreach (var connection in connections)
            {
                if (connection.doorIndex >= 0 && connection.doorIndex < spawnedDoors.Count)
                {
                    Door door = spawnedDoors[connection.doorIndex];
                    List<PressurePlate> plates = new List<PressurePlate>();
                    
                    foreach (int plateIndex in connection.plateIndices)
                    {
                        if (plateIndex >= 0 && plateIndex < spawnedPlates.Count)
                        {
                            plates.Add(spawnedPlates[plateIndex]);
                        }
                    }
                    
                    if (plates.Count > 0)
                    {
                        door.ConnectPlates(plates.ToArray());
                    }
                }
            }
        }
        
        public void ClearLevel()
        {
            foreach (var obj in spawnedObjects)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
            spawnedObjects.Clear();
            spawnedPlates.Clear();
            spawnedDoors.Clear();
        }
    }
}

