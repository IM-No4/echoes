using System;
using UnityEngine;

namespace EchoesOfTheGrid.Core
{
    /// <summary>
    /// Represents a single move in the game
    /// </summary>
    [Serializable]
    public class MoveRecord
    {
        public MoveDirection direction;
        public Vector2Int fromPosition;
        public Vector2Int toPosition;
        public float timestamp;
        
        public MoveRecord(MoveDirection dir, Vector2Int from, Vector2Int to, float time)
        {
            direction = dir;
            fromPosition = from;
            toPosition = to;
            timestamp = time;
        }
    }
}

