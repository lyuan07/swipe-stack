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
- **New game** and **Restart** choose a fresh run seed, reset the score and motion state, and create a different starting board and future row stream.

## Seeded run generation

The run seed determines the complete starting board and an action-independent stream of rising rows. Starting two boards with the same seed reproduces the same opening state and future row order, even if the players later make different moves. This is the fairness hook for a future multiplayer mode; networking and multiplayer rules are not implemented.

Generated starting boards and row streams avoid prebuilt horizontal or vertical three-tile matches. The active seed is retained in memory and logged for test replay.

Player moves can still create a position where a later row completes a match. Matches present after a rise resolve normally.

## Deliberate prototype limits

Match and chain state still resolves immediately. Remaining blocks use a short fall animation, with board backgrounds drawn in a separate pass so they cannot cover a moving tile. Chain waves are not animated separately, and the player cannot move blocks during a fall. The timing is therefore not yet faithful to Pokémon Puzzle League. The rise speed and 0.25-cell ceiling distance are prototype tuning values. A home action is deferred until there is a home screen. Combo bonuses, sound, haptics, local best score, accessibility alternatives, CPU opponents, garbage attacks, and online play remain out of scope.
