# Playable-loop contract

## Current rules

- The board is 6 columns by 12 rows and starts with 7 filled rows.
- Dragging swaps a selected block horizontally through one or more cells.
- Three or more matching blocks clear horizontally or vertically.
- Blocks fall to fill empty space, even when no match is made. Dragging a block over a gap makes it fall immediately and ends that gesture. New matches caused by falling count as another chain wave.
- Each wave scores `cleared blocks × 10 × chain depth`.
- A full row rises automatically every 6 seconds. **Raise row** advances it immediately.
- Automatic rising pauses while a block is selected.
- A rise is rejected, and the run ends, when any block occupies the top row.
- **Reset** starts a new deterministic board with score zero.

New rows avoid creating an immediate horizontal or vertical three-block match. Matches created by the existing board after the rise still resolve normally.

## Deliberate prototype limits

Clears and gravity resolve instantly. There are no falling animations or windows for moving blocks during another match, so the timing is not yet faithful to Pokémon Puzzle League. The rise speed is fixed. Combo bonuses, top-out grace time, sound, haptics, local best score, accessibility alternatives, CPU opponents, garbage attacks, and online play remain out of scope.
