# Echoes of the Grid - Unity 2D Puzzle Game

A minimalist 2D puzzle game where your past moves become future obstacles. Every move you make echoes into a parallel timeline, creating "ghosts" that repeat your exact path.

## Game Concept

- **Grid-based movement**: Navigate through puzzle levels using arrow keys or WASD
- **Echo system**: After a few moves, a ghost echo spawns and repeats your previous path
- **Interactive objects**: Push blocks, activate pressure plates, open doors
- **Time manipulation**: Use time-stop zones to freeze echoes temporarily

## Project Structure

```
Assets/
  Scripts/
    Core/          - Grid system, movement, and base mechanics
    Player/        - Player controller with move recording
    Echo/          - Echo (ghost) system that repeats moves
    Objects/       - Interactive objects (blocks, doors, switches, etc.)
    Managers/      - Game, level, and UI managers
```

## Setup Instructions

### 1. Unity Project Setup

1. Open Unity Hub and create a new 2D project
2. Copy the `Assets/Scripts` folder from this project into your Unity project
3. Ensure you have TextMeshPro imported (Window > TextMeshPro > Import TMP Essential Resources)

### 2. Scene Setup

#### Create the Grid System:
1. Create an empty GameObject named "GridSystem"
2. Add the `GridSystem` component
3. Set the grid size and cell size in the inspector

#### Create the Player:
1. Create a 2D Sprite GameObject (or use a prefab) named "Player"
2. Add a `Rigidbody2D` component (set Gravity Scale to 0, Freeze Rotation)
3. Add a `Collider2D` component (BoxCollider2D or CircleCollider2D)
4. Add the `PlayerController` component
5. Set the move speed and echo spawn settings

#### Create the Echo Manager:
1. Create an empty GameObject named "EchoManager"
2. Add the `EchoManager` component
3. Create an Echo prefab:
   - Create a 2D Sprite GameObject with a semi-transparent sprite
   - Add a `Collider2D` component
   - Add the `EchoController` component
   - Set the echo color to be semi-transparent (alpha ~0.5)
   - Drag this GameObject into the Project window to create a prefab
   - Assign this prefab to the EchoManager's Echo Prefab field

#### Create Game Managers:
1. Create an empty GameObject named "GameManager"
2. Add the `GameManager` component
3. Create an empty GameObject named "LevelManager"
4. Add the `LevelManager` component

#### Create Interactive Objects:

**Pushable Block:**
1. Create a 2D Sprite GameObject
2. Add `Rigidbody2D` (Gravity Scale: 0, Freeze Rotation and Position)
3. Add `Collider2D`
4. Add `PushableBlock` component

**Pressure Plate:**
1. Create a 2D Sprite GameObject
2. Add `Collider2D` (set as Trigger)
3. Add `PressurePlate` component
4. Configure requirements (player, block, echo)

**Door:**
1. Create a 2D Sprite GameObject
2. Add `Collider2D`
3. Add `Door` component
4. Assign connected pressure plates in the inspector

**Exit Point:**
1. Create a 2D Sprite GameObject
2. Add `Collider2D` (set as Trigger)
3. Add `ExitPoint` component

**Time Stop Zone:**
1. Create a 2D Sprite GameObject
2. Add `Collider2D` (set as Trigger)
3. Add `TimeStopZone` component

### 3. UI Setup

1. Create a Canvas (UI > Canvas)
2. Add TextMeshPro text elements for:
   - Move count
   - Echo count
   - Level number
3. Create a Pause Menu panel
4. Add the `UIManager` component to a GameObject
5. Assign all UI references in the inspector

## Controls

- **Arrow Keys** or **WASD**: Move player
- **ESC**: Pause/Resume game
- **R**: Restart current level

## Game Mechanics

### Echo System
- After every N moves (default: 5), an echo spawns
- Echoes repeat your exact previous path
- Echoes can push blocks and interact with objects
- Echoes cannot be directly controlled

### Movement
- Grid-based movement with smooth interpolation
- Can push blocks in the direction of movement
- Cannot move through solid objects

### Interactive Objects
- **Blocks**: Can be pushed by player or echoes
- **Pressure Plates**: Activate when objects stand on them
- **Doors**: Open/close based on pressure plate states
- **Time Stop Zones**: Freeze all echoes while player is inside

## Advanced Features (Future Implementation)

- Time-rewind power-ups
- Cross-dimensional levels
- Puzzle evolution based on echo behavior
- Rogue-puzzle experience

## Scripts Overview

### Core Systems
- `GridSystem`: Manages grid-based positioning and collision
- `MoveDirection`: Enum for movement directions
- `MoveRecord`: Data structure for recording moves

### Player
- `PlayerController`: Handles player movement and move recording

### Echo
- `EchoController`: Controls individual echo behavior
- `EchoManager`: Manages all active echoes

### Objects
- `PushableBlock`: Blocks that can be pushed
- `PressurePlate`: Switches activated by objects
- `Door`: Doors controlled by pressure plates
- `ExitPoint`: Level completion trigger
- `TimeStopZone`: Zones that freeze echoes

### Managers
- `GameManager`: Main game coordination
- `LevelManager`: Level progression
- `UIManager`: UI updates and display

## Tips for Level Design

1. Start simple: Create levels that teach the echo mechanic gradually
2. Use echoes strategically: Design puzzles where echoes help solve problems
3. Create challenges: Later levels should require planning ahead
4. Test thoroughly: Echoes can create unexpected interactions

## License

This project is provided as-is for educational and development purposes.

