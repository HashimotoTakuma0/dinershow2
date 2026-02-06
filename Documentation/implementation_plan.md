# Implementation Plan - Dinershow (MVP)

This plan outlines the minimal viable product for "dinershow", a gyro-based rhythm game.

## Goal Description
Create a prototype where 5 radial lanes rotate based on device gyro input. Notes travel down these lanes towards a central Dinosaur. The player must rotate the "stage" so that the lane carrying the note is aligned vertically (Up) when the note reaches the center.

## User Review Required
> [!NOTE]
> Gyro input is difficult to simulate in the Unity Editor. The `GyroRotator` will include a fallback control scheme (Left/Right Arrow keys) for editor testing.

## Proposed Changes

We will create a standard Unity script structure.

### Scripts

#### [NEW] [GameManager.cs](file:///Users/thashimoto/.gemini/antigravity/scratch/dinershow/Assets/Scripts/GameManager.cs)
- Manages game state (Playing, GameOver).
- Tracks Score.
- Singleton pattern.

#### [NEW] [GyroRotator.cs](file:///Users/thashimoto/.gemini/antigravity/scratch/dinershow/Assets/Scripts/GyroRotator.cs)
- Attached to the "Stage Pivot" object.
- **Responsibility**: Rotates the Z-axis of the object based on `Input.gyro.attitude`.
- **Editor Fallback**: Use Arrow Keys to rotate for debugging.
- **Math**: Convert Gyro attitude to 2D Z-rotation.
    - Unity Gyro is right-handed, Unity World is left-handed.
    - Need to remap coordinate systems.
    - Target behavior: Tilting phone left rotates lanes right (so the one on the left comes up)? Or natural rotation?
    - *Requirement*: "Tilting matches lane to vertical". If I have a lane at -30 (left), I need to tilt my phone to the *right* (clockwise) to bring that -30 lane to 0 (up). Wait, if I tilt phone right, the screen elements usually rotate left relative to device up.
    - Let's assume standard behavior: The virtual world stabilizes against gravity. If I tilt phone right, the horizon tilts left.
    - We will implement a direct mapping to start.

#### [NEW] [LaneManager.cs](file:///Users/thashimoto/.gemini/antigravity/scratch/dinershow/Assets/Scripts/LaneManager.cs)
- Manages the 5 Lane GameObjects.
- Lane Angles: -60, -30, 0, +30, +60.
- **Spawning**: Instantiates notes at a fixed distance from center on a random lane.
- References to the "Lane" transforms to pass to notes.

#### [NEW] [NoteController.cs](file:///Users/thashimoto/.gemini/antigravity/scratch/dinershow/Assets/Scripts/NoteController.cs)
- Moves locally towards the center (0,0,0) of the lane (or Stage Pivot).
- **Update**: `transform.Translate(Vector3.down * speed * Time.deltaTime)` (Assumes Note is child of Lane and Lane is rotated, or Note moves in World Space towards center).
    - *Better approach*: Note is child of the specific Lane object. Moves along local Y or X.
- **Hit Detection**:
    - When distance to center < threshold (e.g., 0.5f).
    - Check Lane Angle Logic.
    - `Vector3.Angle(currentLane.up, Vector3.up)` (assuming Lane Up is the radial direction).
    - If Angle < 15 degrees: Success.
    - Else: Fail.

## Verification Plan

### Manual Verification
1.  **Editor Play Mode**:
    -   Use Left/Right arrows to rotate the stage.
    -   Observe notes spawning and moving.
    -   Align lane with vertical arrow when note arrives.
    -   Check Console logs for "Hit" vs "Miss".
