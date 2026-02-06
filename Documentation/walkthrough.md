# Walkthrough - Dinershow Setup

This guide explains how to set up the Unity scene to test the generated scripts.

## Scene Setup

1.  **Create GameManager:**
    -   Create an Empty GameObject named `GameManager`.
    -   Attach `GameManager.cs`.

2.  **Create Stage:**
    -   Create an Empty GameObject named `StagePivot`. Position at `(0, 0, 0)`.
    -   Attach `GyroRotator.cs`.
    -   Attach `LaneManager.cs`.

3.  **Configuring LaneManager:**
    -   **Center Point**: Assign the `StagePivot` itself (or a child object representing the Dinosaur).
    -   **Spawn Distance**: Set to `6`.
    -   **Note Prefab**: 
        -   Create a Sphere or Cube GameObject.
        -   Scale it to `(0.5, 0.5, 0.5)`.
        -   Attach `NoteController.cs`.
        -   Make it a Prefab and delete from scene.
        -   Assign this Prefab to `LaneManager`'s **Note Prefab** field.

4.  **Dinosaur Visual (Optional):**
    -   Create a visual object (e.g., Cylinder) at `(0, 0, 0)` named "Dinosaur".
    -   Ensure it is NOT a child of `StagePivot` if it should remain static? 
    -   *Correction*: The prompt says "Dinosaur (Player)... fixed at bottom center.... lanes rotate". 
    -   So the Dinosaur should be a separate object at the root, or the Camera should stay fixed while `StagePivot` rotates.
    -   Ideally, keep Dinosaur outside `StagePivot`.

## Verification Steps (Editor)

1.  Press **Play**.
2.  Lanes should generate automatically (invisible unless you add sprites, but accessible in Hierarchy).
3.  Notes should spawn every 2 seconds.
4.  Use **Left/Right Arrow Keys** to rotate the `StagePivot`.
    -   *Goal*: Rotate the stage so the lane coming down is vertical (at 12 o'clock, or 0 degrees).
5.  Watch the **Console**:
    -   `EAT!` = Success (Lane was vertical).
    -   `SPILL...` = Fail (Lane was tilted).

## Verification Steps (Device)

1.  Build and Run on Android/iOS.
2.  Tilt the phone left/right.
3.  The lanes should rotate to maintain "Gravity" orientation or respond to tilt.
4.  Align the note's lane with the device's Up vector (usually physically Up/Gravity Up) to score.
