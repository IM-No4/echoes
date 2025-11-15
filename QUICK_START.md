# Quick Start Guide - Echoes of the Grid

## Minimum Setup (5 minutes)

### Step 1: Create Core Objects
1. **GridSystem**: Empty GameObject → Add `GridSystem` component
2. **EchoManager**: Empty GameObject → Add `EchoManager` component  
3. **GameManager**: Empty GameObject → Add `GameManager` component
4. **LevelManager**: Empty GameObject → Add `LevelManager` component

### Step 2: Create Player
1. Create a 2D Sprite (or use a simple colored square)
2. Add `Rigidbody2D`:
   - Gravity Scale: 0
   - Freeze Rotation: X, Y
3. Add `Collider2D` (BoxCollider2D)
4. Add `PlayerController` component

### Step 3: Create Echo Prefab
1. Duplicate your Player GameObject
2. Make it semi-transparent (alpha ~0.5 in SpriteRenderer)
3. Add `EchoController` component
4. Drag to Project window to create prefab
5. Assign prefab to EchoManager's "Echo Prefab" field

### Step 4: Create a Simple Level
1. **Exit Point**: 2D Sprite with Trigger Collider + `ExitPoint` component
2. **Block**: 2D Sprite with Collider + `PushableBlock` component
3. Position objects on the grid

### Step 5: Test!
- Press Play
- Use Arrow Keys or WASD to move
- After 5 moves, an echo should spawn and repeat your path!

## Common Issues

**Echo doesn't spawn:**
- Check that EchoManager has the Echo Prefab assigned
- Verify PlayerController's "Moves Before Echo" setting

**Can't move:**
- Ensure GridSystem exists in scene
- Check that Rigidbody2D has Gravity Scale = 0

**Objects don't interact:**
- Make sure all objects have Collider2D components
- For triggers (pressure plates, exit), enable "Is Trigger"

## Next Steps

- Add pressure plates and doors for more complex puzzles
- Create multiple levels
- Add UI elements (move counter, level number)
- Design challenging puzzles that use echoes strategically

