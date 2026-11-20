# Swipe Stack

Swipe Stack is a working title for an original, mobile-first rising-stack puzzle experiment. Its first question is narrow: can direct touch manipulation feel substantially better than the virtual directional controls common in console-style mobile ports?

## Current milestone

The repository contains:

- A Unity-independent C# board and continuous-drag interaction core.
- A dependency-free executable specification suite.
- A portrait Unity prototype with matching, gravity, chains, rising rows, score, game over, and seeded run generation.
- A small browser sandbox for inspecting the gesture without opening Unity.

The browser sandbox remains input-only. The Unity prototype is the playable slice.

## Interaction

1. Touch or press a block to select it.
2. Drag horizontally across the midpoint between cells to swap with the neighbor.
3. Continue dragging to perform successive swaps.
4. If the block enters an unsupported column, the gesture ends and the block visibly falls.
5. Otherwise, release to end the gesture.

Vertical movement does not swap blocks. A second pointer is ignored while a gesture is active.

## Run the checks

```sh
./scripts/test.sh
./scripts/validate-unity.sh
./scripts/build-macos-prototype.sh
./scripts/build-android-prototype.sh
```

Build outputs stay under the ignored `unity/Builds/` directory. Do not commit APKs or desktop applications.

The Unity project targets editor `6000.3.28f1` and lives in `unity/`. Open `unity/Assets/SwipeStack/Scenes/TouchPrototype.unity`, enter Play Mode, then drag numbered blocks horizontally to make matches. The stack moves upward continuously, revealing one row every six seconds. **Raise row** accelerates that transition. When the stack reaches the ceiling, a **Game over** dialog pauses play and **Restart** starts a fresh randomized run. Each run stores a seed; replaying that seed reproduces the opening board and every rising row. The board, run generation, gesture, match, gravity, chain, and rising rules come from the local `SwipeStack.Core` package.

## Open the sandbox

Serve the repository with any static HTTP server, then open `prototype/` in a browser. For example:

```sh
python3 -m http.server 4173
```

Then visit `http://localhost:4173/prototype/`.

## Status

This is a small playable loop, not a production game. The core passes 24 executable specifications. Unity import, scene validation, desktop rendering, continuous rising, ceiling collision, seeded replay, and Android compilation pass. The user verified that movement works on a physical Android phone, then supplied a recording showing that cell backgrounds hid most of a falling tile. The renderer now draws every board background before drawing any tile, so a falling block remains whole. The latest build also enlarges and restyles the main controls and game-over dialog for mobile pixel densities. The new APK still needs a phone test of the visual changes and restart flow.

