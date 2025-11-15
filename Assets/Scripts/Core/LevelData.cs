using UnityEngine;
using System;

namespace EchoesOfTheGrid.Core
{
    /// <summary>
    /// Data structure for level information
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public string levelName;
        public Vector2Int gridSize;
        public Vector2Int playerStartPosition;
        public Vector2Int exitPosition;
        public int movesBeforeEcho = 5;
    }
}

