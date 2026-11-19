# Playable-loop contract

## Current rules

- The board is 6 columns by 12 rows and starts with 7 filled rows.
- Dragging swaps a selected block horizontally through one or more cells.
- Three or more matching blocks clear horizontally or vertically.
- Blocks fall to fill empty space, even when no match is made. Dragging a block over a gap ends that gesture, then the block visibly falls into place. Input pauses during the short fall animation. New matches caused by falling count as another chain wave.
- Each wave scores `cleared blocks × 10 × chain depth`.
- The board moves upward continuously, revealing the next row from below over 6 seconds. **Raise row** accelerates the current transition to 0.45 seconds instead of moving the board instantly.
- Automatic rising pauses while a block is selected.
- Entering the top row triggers a ceiling warning rather than an immediate loss. The run ends after that row travels another 0.25 cell into the ceiling, about 1.5 seconds at normal speed. A modal then says **Game over** and offers **Restart**.
- **Reset** starts a new deterministic board with score zero.
- **Restart** closes the game-over modal and resets the board, score, rise, pending row, fall animation, and interaction state.

New rows avoid creating an immediate horizontal or vertical three-block match. Matches created by the existing board after the rise still resolve normally.

## Deliberate prototype limits

Match and chain state still resolves immediately. Remaining blocks use a short fall animation, with board backgrounds drawn in a separate pass so they cannot cover a moving tile. Chain waves are not animated separately, and the player cannot move blocks during a fall. The timing is therefore not yet faithful to Pokémon Puzzle League. The rise speed and 0.25-cell ceiling distance are prototype tuning values. A home action is deferred until there is a home screen. Combo bonuses, sound, haptics, local best score, accessibility alternatives, CPU opponents, garbage attacks, and online play remain out of scope.
