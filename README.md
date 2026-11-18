# Swipe Stack

Swipe Stack is a working title for an original, mobile-first rising-stack puzzle experiment. Its first question is narrow: can direct touch manipulation feel substantially better than the virtual directional controls common in console-style mobile ports?

## Current milestone

The repository contains:

- A Unity-independent C# board and continuous-drag interaction core.
- A dependency-free executable specification suite.
- A portrait Unity prototype that consumes the same interaction core.
- A small browser sandbox for inspecting the gesture without opening Unity.

The sandbox intentionally excludes matching, gravity, rising rows, scoring, progression, advertising, and licensed assets.

## Interaction

1. Touch or press a block to select it.
2. Drag horizontally across the midpoint between cells to swap with the neighbor.
3. Continue dragging to perform successive swaps.
4. Release to end the gesture.

Vertical movement does not swap blocks. A second pointer is ignored while a gesture is active.

## Run the checks

```sh
./scripts/test.sh
./scripts/validate-unity.sh
./scripts/build-macos-prototype.sh
./scripts/build-android-prototype.sh
```

Build outputs stay under the ignored `unity/Builds/` directory. Do not commit APKs or desktop applications.

The Unity project targets editor `6000.3.28f1` and lives in `unity/`. Open `unity/Assets/SwipeStack/Scenes/TouchPrototype.unity`, enter Play Mode, then drag any numbered block horizontally. The scene is presentation-only; the board and gesture rules come from the local `SwipeStack.Core` package.

## Open the sandbox

Serve the repository with any static HTTP server, then open `prototype/` in a browser. For example:

```sh
python3 -m http.server 4173
```

Then visit `http://localhost:4173/prototype/`.

## Status

This is an input prototype, not a playable game. The interaction core passes 11 executable specifications, and the browser harness has been checked at a 390×844 viewport. The Unity scene is validated in batch mode. Touch feel on a physical phone is not yet verified.

