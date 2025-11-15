using UnityEngine;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Example level definitions - can be used to populate LevelDatabase
    /// </summary>
    public static class ExampleLevels
    {
        /// <summary>
        /// Level 1: Simple introduction - push block to exit
        /// </summary>
        public static LevelDefinition CreateLevel1()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "First Steps",
                gridSize = new Vector2Int(8, 8),
                playerStartPosition = new Vector2Int(1, 1),
                exitPosition = new Vector2Int(6, 6),
                movesBeforeEcho = 8,
                description = "Push the block out of the way and reach the exit."
            };
            
            // Block blocking the path
            level.blockPositions.Add(new Vector2Int(4, 4));
            
            return level;
        }
        
        /// <summary>
        /// Level 2: Introduction to echoes - echo will push block back
        /// </summary>
        public static LevelDefinition CreateLevel2()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Echo Awakening",
                gridSize = new Vector2Int(10, 8),
                playerStartPosition = new Vector2Int(1, 4),
                exitPosition = new Vector2Int(8, 4),
                movesBeforeEcho = 5,
                description = "Your echo will repeat your moves. Plan ahead!"
            };
            
            // Block that echo will push
            level.blockPositions.Add(new Vector2Int(5, 4));
            
            return level;
        }
        
        /// <summary>
        /// Level 3: Pressure plate and door puzzle
        /// </summary>
        public static LevelDefinition CreateLevel3()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Pressure Points",
                gridSize = new Vector2Int(10, 10),
                playerStartPosition = new Vector2Int(1, 5),
                exitPosition = new Vector2Int(8, 5),
                movesBeforeEcho = 6,
                description = "Step on the pressure plate to open the door."
            };
            
            // Pressure plate
            level.pressurePlatePositions.Add(new Vector2Int(5, 5));
            
            // Door blocking the exit
            level.doorPositions.Add(new Vector2Int(7, 5));
            
            // Connect door to plate
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Level 4: Echo must activate pressure plate
        /// </summary>
        public static LevelDefinition CreateLevel4()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Echo Cooperation",
                gridSize = new Vector2Int(12, 10),
                playerStartPosition = new Vector2Int(1, 5),
                exitPosition = new Vector2Int(10, 5),
                movesBeforeEcho = 5,
                description = "Your echo must step on the pressure plate while you go through the door."
            };
            
            // Pressure plate (echo will step on it)
            level.pressurePlatePositions.Add(new Vector2Int(6, 5));
            
            // Door
            level.doorPositions.Add(new Vector2Int(8, 5));
            
            // Block to guide echo path
            level.blockPositions.Add(new Vector2Int(5, 4));
            level.blockPositions.Add(new Vector2Int(5, 6));
            
            // Connect door to plate
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Level 5: Complex puzzle with multiple plates and echoes
        /// </summary>
        public static LevelDefinition CreateLevel5()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Echo Symphony",
                gridSize = new Vector2Int(15, 12),
                playerStartPosition = new Vector2Int(2, 6),
                exitPosition = new Vector2Int(13, 6),
                movesBeforeEcho = 4,
                description = "Multiple echoes, multiple plates. Coordinate them all!"
            };
            
            // Multiple pressure plates
            level.pressurePlatePositions.Add(new Vector2Int(6, 6));
            level.pressurePlatePositions.Add(new Vector2Int(9, 6));
            
            // Door requiring both plates
            level.doorPositions.Add(new Vector2Int(11, 6));
            
            // Blocks to guide paths
            level.blockPositions.Add(new Vector2Int(5, 5));
            level.blockPositions.Add(new Vector2Int(5, 7));
            level.blockPositions.Add(new Vector2Int(8, 5));
            level.blockPositions.Add(new Vector2Int(8, 7));
            
            // Connect door to both plates
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0, 1 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Level 6: Time stop zone puzzle
        /// </summary>
        public static LevelDefinition CreateLevel6()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Time Freeze",
                gridSize = new Vector2Int(12, 10),
                playerStartPosition = new Vector2Int(1, 5),
                exitPosition = new Vector2Int(10, 5),
                movesBeforeEcho = 5,
                description = "Use time stop zones to control when echoes move."
            };
            
            // Time stop zone
            level.timeStopZonePositions.Add(new Vector2Int(6, 5));
            
            // Block that echo would push
            level.blockPositions.Add(new Vector2Int(7, 5));
            
            // Pressure plate
            level.pressurePlatePositions.Add(new Vector2Int(8, 5));
            
            // Door
            level.doorPositions.Add(new Vector2Int(9, 5));
            
            // Connect door to plate
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Level 7: Trap puzzle - avoid traps while echo helps
        /// </summary>
        public static LevelDefinition CreateLevel7()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Dangerous Echoes",
                gridSize = new Vector2Int(14, 10),
                playerStartPosition = new Vector2Int(1, 5),
                exitPosition = new Vector2Int(12, 5),
                movesBeforeEcho = 5,
                description = "Navigate traps while your echo activates switches."
            };
            
            // Traps
            level.trapPositions.Add(new Vector2Int(5, 5));
            level.trapPositions.Add(new Vector2Int(6, 5));
            
            // Pressure plate (echo will activate)
            level.pressurePlatePositions.Add(new Vector2Int(8, 5));
            
            // Door
            level.doorPositions.Add(new Vector2Int(10, 5));
            
            // Blocks to create safe path
            level.blockPositions.Add(new Vector2Int(4, 4));
            level.blockPositions.Add(new Vector2Int(4, 6));
            
            // Connect door to plate
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Level 8: Master puzzle - everything combined
        /// </summary>
        public static LevelDefinition CreateLevel8()
        {
            LevelDefinition level = new LevelDefinition
            {
                levelName = "Echo Master",
                gridSize = new Vector2Int(16, 12),
                playerStartPosition = new Vector2Int(2, 6),
                exitPosition = new Vector2Int(14, 6),
                movesBeforeEcho = 4,
                description = "The ultimate challenge. Use all mechanics together!"
            };
            
            // Multiple pressure plates
            level.pressurePlatePositions.Add(new Vector2Int(6, 6));
            level.pressurePlatePositions.Add(new Vector2Int(9, 6));
            level.pressurePlatePositions.Add(new Vector2Int(11, 6));
            
            // Doors
            level.doorPositions.Add(new Vector2Int(7, 6));
            level.doorPositions.Add(new Vector2Int(12, 6));
            
            // Traps
            level.trapPositions.Add(new Vector2Int(5, 5));
            level.trapPositions.Add(new Vector2Int(5, 7));
            
            // Time stop zone
            level.timeStopZonePositions.Add(new Vector2Int(8, 6));
            
            // Blocks
            level.blockPositions.Add(new Vector2Int(4, 4));
            level.blockPositions.Add(new Vector2Int(4, 8));
            level.blockPositions.Add(new Vector2Int(10, 5));
            level.blockPositions.Add(new Vector2Int(10, 7));
            
            // Connect doors to plates
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 0,
                plateIndices = new System.Collections.Generic.List<int> { 0 }
            });
            
            level.doorConnections.Add(new DoorPlateConnection
            {
                doorIndex = 1,
                plateIndices = new System.Collections.Generic.List<int> { 1, 2 }
            });
            
            return level;
        }
        
        /// <summary>
        /// Get all example levels
        /// </summary>
        public static LevelDefinition[] GetAllLevels()
        {
            return new LevelDefinition[]
            {
                CreateLevel1(),
                CreateLevel2(),
                CreateLevel3(),
                CreateLevel4(),
                CreateLevel5(),
                CreateLevel6(),
                CreateLevel7(),
                CreateLevel8()
            };
        }
    }
}

