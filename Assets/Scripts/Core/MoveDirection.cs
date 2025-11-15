namespace EchoesOfTheGrid.Core
{
    /// <summary>
    /// Represents a move direction in the grid
    /// </summary>
    public enum MoveDirection
    {
        None,
        Up,
        Down,
        Left,
        Right
    }
    
    public static class MoveDirectionExtensions
    {
        public static UnityEngine.Vector2Int ToVector2Int(this MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Up:
                    return new UnityEngine.Vector2Int(0, 1);
                case MoveDirection.Down:
                    return new UnityEngine.Vector2Int(0, -1);
                case MoveDirection.Left:
                    return new UnityEngine.Vector2Int(-1, 0);
                case MoveDirection.Right:
                    return new UnityEngine.Vector2Int(1, 0);
                default:
                    return UnityEngine.Vector2Int.zero;
            }
        }
        
        public static MoveDirection FromVector2Int(UnityEngine.Vector2Int vector)
        {
            if (vector.x > 0) return MoveDirection.Right;
            if (vector.x < 0) return MoveDirection.Left;
            if (vector.y > 0) return MoveDirection.Up;
            if (vector.y < 0) return MoveDirection.Down;
            return MoveDirection.None;
        }
    }
}

