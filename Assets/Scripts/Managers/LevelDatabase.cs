using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Database of all level definitions
    /// </summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "Echoes of the Grid/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        public List<LevelDefinition> levels = new List<LevelDefinition>();
        
        public LevelDefinition GetLevel(int index)
        {
            if (index >= 0 && index < levels.Count)
            {
                return levels[index];
            }
            return null;
        }
        
        public int GetLevelCount()
        {
            return levels.Count;
        }
    }
}

