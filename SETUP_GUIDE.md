# Complete Setup Guide - Echoes of the Grid

## Implementation Complete! ✅

All features from QUICK_START.md have been implemented:

1. ✅ **Pressure plates and doors** - Fully functional with runtime connections
2. ✅ **Multiple levels** - Level database system with 8 example levels
3. ✅ **UI elements** - Real-time move counter, echo count, and level number
4. ✅ **Strategic puzzle design** - 8 example levels showcasing echo mechanics

## New Features Added

### Level System
- **LevelDefinition.cs** - Complete level data structure
- **LevelDatabase.cs** - ScriptableObject for storing levels
- **LevelLoader.cs** - Spawns objects from level definitions
- **ExampleLevels.cs** - 8 pre-designed puzzle levels
- **LevelDatabasePopulator.cs** - Helper to populate database

### Enhanced UI
- **UIManager** - Now updates in real-time:
  - Move count updates automatically when player moves
  - Echo count updates every 0.5 seconds
  - Level number displays current level
  - Singleton pattern for easy access

### Enhanced Objects
- **Door** - Now supports runtime connection to pressure plates
- All objects work with the level loader system

### Editor Tools
- **LevelEditorHelper** - Generate level definitions from scene objects
- **SceneSetupHelper** - Quick scene setup

## Setup Instructions

### Step 1: Create Level Database

1. In Unity, right-click in Project window
2. Create > Echoes of the Grid > Level Database
3. Name it "MainLevelDatabase"
4. Create an empty GameObject named "LevelDatabasePopulator"
5. Add `LevelDatabasePopulator` component
6. Assign the database to it
7. Right-click the component > "Populate with Example Levels"

### Step 2: Setup Scene

1. Create all core managers (GridSystem, EchoManager, GameManager, LevelManager)
2. Create a GameObject named "LevelLoader"
3. Add `LevelLoader` component
4. Create prefabs for:
   - Block (with PushableBlock component)
   - Pressure Plate (with PressurePlate component, Collider2D as Trigger)
   - Door (with Door component)
   - Trap (with Trap component, Collider2D as Trigger)
   - Time Stop Zone (with TimeStopZone component, Collider2D as Trigger)
   - Exit Point (with ExitPoint component, Collider2D as Trigger)
5. Assign all prefabs to LevelLoader
6. Create Player GameObject with PlayerController
7. Assign Player to LevelLoader

### Step 3: Connect Level Manager

1. Select LevelManager GameObject
2. Assign the LevelDatabase to it
3. Set starting level (default: 1)

### Step 4: Setup UI

1. Create Canvas (UI > Canvas)
2. Add TextMeshPro text elements:
   - MoveCountText (for move counter)
   - EchoCountText (for echo count)
   - LevelText (for level number)
3. Create Pause Menu panel with:
   - Restart Button
   - Resume Button
4. Create GameObject "UIManager"
5. Add `UIManager` component
6. Assign all UI references

### Step 5: Test!

Press Play - the first level should load automatically!

## Example Levels Included

1. **First Steps** - Simple block pushing tutorial
2. **Echo Awakening** - Introduction to echo mechanics
3. **Pressure Points** - Basic pressure plate and door
4. **Echo Cooperation** - Echo must activate plate
5. **Echo Symphony** - Multiple echoes and plates
6. **Time Freeze** - Time stop zone mechanics
7. **Dangerous Echoes** - Traps and strategic planning
8. **Echo Master** - Ultimate challenge with all mechanics

## Creating Your Own Levels

### Method 1: Using Level Editor Helper

1. Place objects in scene manually
2. Add `LevelEditorHelper` to a GameObject
3. Assign player and exit references
4. Right-click component > "Snap All Objects to Grid"
5. Right-click component > "Generate Level Definition"
6. Copy the output and add to LevelDatabase

### Method 2: Direct Level Definition

1. Open LevelDatabase asset
2. Add new LevelDefinition
3. Set positions manually
4. Configure door-plate connections

## Tips

- **Grid Alignment**: Always use "Snap All Objects to Grid" before generating level definitions
- **Door Connections**: Set up door-plate connections in the LevelDefinition's doorConnections list
- **Testing**: Use LevelManager's RestartLevel() or press R to restart
- **UI Updates**: UI updates automatically - no manual calls needed

## Troubleshooting

**Levels don't load:**
- Check that LevelDatabase is assigned to LevelManager
- Verify LevelLoader has all prefabs assigned
- Ensure Player is assigned to LevelLoader

**UI doesn't update:**
- Check that UIManager has all text references assigned
- Verify Player has OnMoveCountChanged event working
- Check that EchoManager instance exists

**Doors don't open:**
- Verify pressure plates have Collider2D set as Trigger
- Check door-plate connections in LevelDefinition
- Ensure plates are being activated (check in inspector)

## Next Steps

- Design more levels using the example levels as templates
- Adjust difficulty by changing movesBeforeEcho
- Add visual polish (sprites, animations)
- Implement sound effects and music
- Add particle effects for echo spawning

Enjoy your puzzle game! 🎮

