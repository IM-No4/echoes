using UnityEngine;
using System;
using System.Collections.Generic;

namespace EchoesOfTheGrid.Core
{
    /// <summary>
    /// Complete level definition with all objects and their positions
    /// </summary>
    [Serializable]
    public class LevelDefinition
    {
        public string levelName;
        public Vector2Int gridSize = new Vector2Int(10, 10);
        public Vector2Int playerStartPosition = new Vector2Int(1, 1);
        public Vector2Int exitPosition = new Vector2Int(8, 8);
        public int movesBeforeEcho = 5;
        
        [Header("Object Positions")]
        public List<Vector2Int> blockPositions = new List<Vector2Int>();
        public List<Vector2Int> pressurePlatePositions = new List<Vector2Int>();
        public List<Vector2Int> doorPositions = new List<Vector2Int>();
        public List<Vector2Int> trapPositions = new List<Vector2Int>();
        public List<Vector2Int> timeStopZonePositions = new List<Vector2Int>();
        
        [Header("Door-Plate Connections")]
        public List<DoorPlateConnection> doorConnections = new List<DoorPlateConnection>();
        
        [Header("Level Description")]
        public string description = "";
    }
    
    [Serializable]
    public class DoorPlateConnection
    {
        public int doorIndex;
        public List<int> plateIndices = new List<int>();
    }
}

