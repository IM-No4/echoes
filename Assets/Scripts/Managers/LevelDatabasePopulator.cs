using UnityEngine;
using EchoesOfTheGrid.Core;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Helper script to populate LevelDatabase with example levels
    /// Attach to a GameObject and use context menu to populate
    /// </summary>
    public class LevelDatabasePopulator : MonoBehaviour
    {
        [Header("Database to Populate")]
        [SerializeField] private LevelDatabase database;
        
        [ContextMenu("Populate with Example Levels")]
        public void PopulateDatabase()
        {
            if (database == null)
            {
                Debug.LogError("LevelDatabase is not assigned!");
                return;
            }
            
            database.levels.Clear();
            database.levels.AddRange(ExampleLevels.GetAllLevels());
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(database);
            #endif
            
            Debug.Log($"Populated database with {database.levels.Count} example levels!");
        }
    }
}

