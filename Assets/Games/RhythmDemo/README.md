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

5. **Entry Point**
   - Add `RhythmGameEntry` to a GameObject in the scene (e.g. an empty object named `RhythmGameRoot`).
   - Assign the `RhythmGameView` component to the `view` field.
   - Tune the `RhythmGameConfig` values (track count, spawn interval, block size, fall speed) via the inspector as needed.

After these references are set the `RhythmGameEntry` will drive spawning, input, and scoring when you enter Play mode.
