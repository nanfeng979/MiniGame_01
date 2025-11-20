# Rhythm Demo (MVP)

This folder hosts the prototype rhythm mini-game built with an MVP-oriented structure.

## Folder Layout

- `Scripts/Model` — Plain data containers for configuration and runtime state.
- `Scripts/View` — MonoBehaviours that directly manipulate Unity UI objects.
- `Scripts/Presenter` — Coordinators that translate player input and timers into model/view operations.
- `Scripts/RhythmGameEntry.cs` — Bootstrap that wires the presenters on scene load.

## Scene Wiring Checklist

1. **Canvas Setup**
   - Ensure the target Canvas is sized 750×1667 (or uses a matching reference resolution on the Canvas Scaler).
   - Reserve top/bottom bands for future buttons; the central area should contain the gameplay layout described below.

2. **Gameplay Area Hierarchy**
   - Create an empty GameObject under the Canvas (e.g. `GameplayArea`) with a `RectTransform` that fills the playable region.
   - Add four child `RectTransform`s representing the track hit zones. These should span the full height of the gameplay area but divide the width equally (or as desired). Assign them to the `trackZones` array in `RhythmGameView`.
   - For each track create a spawn anchor (empty `RectTransform` positioned at the top of the corresponding column) and assign them to `trackSpawnAnchors`. Each spawn anchor should share the same parent (`GameplayArea`).
   - Create a `RectTransform` for the judgement zone near the bottom of the gameplay area and assign it to the `judgementZone` field.

3. **Block Prefab**
   - Create a UI `Image` under the gameplay area, adjust its size, and attach `RhythmBlockView`.
   - Drag this object to the `Prefabs` folder to make a prefab, then remove the scene copy.
   - Assign the prefab to the `blockPrefab` field in `RhythmGameView`.

4. **Score UI**
   - Add a `Text` (or TMP equivalent) to display the score and hook it to `scoreLabel`.

5. **State Control Button**
   - Add a `Button` in the top area of the Canvas for game state control (Start/Pause/Resume).
   - Assign this button to the `stateControlButton` field in `RhythmGameView`.
   - Add a `Text` component as a child of the button to display the button text ("开始", "暂停", "继续").
   - Assign this text component to the `stateButtonText` field in `RhythmGameView`.

6. **Entry Point**
   - Add `RhythmGameEntry` to a GameObject in the scene (e.g. an empty object named `RhythmGameRoot`).
   - Assign the `RhythmGameView` component to the `view` field.
   - Tune the `RhythmGameConfig` values (track count, spawn interval, block size, fall speed) via the inspector as needed.

After these references are set the `RhythmGameEntry` will drive spawning, input, and scoring when you enter Play mode.

## Game State Control

The game now features a proper state management system:

- **Stopped State**: Initial state when the game starts. Button shows "开始".
- **Running State**: Game is actively running. Blocks spawn and fall, input is processed. Button shows "暂停".
- **Paused State**: Game is paused. No new blocks spawn, existing blocks don't move, input is ignored (except for the state button). Button shows "继续".

The state transitions are:
- Stopped → Running (by pressing "开始")
- Running → Paused (by pressing "暂停") 
- Paused → Running (by pressing "继续")

The game uses a state pattern via `GameStateManager` rather than simple boolean flags for robust state control.
