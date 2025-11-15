using UnityEngine;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Player;
using EchoesOfTheGrid.Echo;
using EchoesOfTheGrid.Objects;

namespace EchoesOfTheGrid.Managers
{
    /// <summary>
    /// Helper script to quickly set up a basic game scene
    /// Attach this to a GameObject and use the context menu to set up the scene
    /// </summary>
    public class SceneSetupHelper : MonoBehaviour
    {
        [ContextMenu("Setup Basic Scene")]
        public void SetupBasicScene()
        {
            // Create Grid System
            GameObject gridObj = GameObject.Find("GridSystem");
            if (gridObj == null)
            {
                gridObj = new GameObject("GridSystem");
                gridObj.AddComponent<GridSystem>();
            }
            
            // Create Echo Manager
            GameObject echoManagerObj = GameObject.Find("EchoManager");
            if (echoManagerObj == null)
            {
                echoManagerObj = new GameObject("EchoManager");
                echoManagerObj.AddComponent<EchoManager>();
            }
            
            // Create Game Manager
            GameObject gameManagerObj = GameObject.Find("GameManager");
            if (gameManagerObj == null)
            {
                gameManagerObj = new GameObject("GameManager");
                gameManagerObj.AddComponent<GameManager>();
            }
            
            // Create Level Manager
            GameObject levelManagerObj = GameObject.Find("LevelManager");
            if (levelManagerObj == null)
            {
                levelManagerObj = new GameObject("LevelManager");
                levelManagerObj.AddComponent<LevelManager>();
            }
            
            Debug.Log("Basic scene setup complete! Remember to:");
            Debug.Log("1. Create a Player GameObject with PlayerController");
            Debug.Log("2. Create an Echo prefab and assign it to EchoManager");
            Debug.Log("3. Set up your level with blocks, doors, and exit points");
        }
    }
}

