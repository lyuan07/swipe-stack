# Touch interaction contract

## Goal

Let a player manipulate a block directly with one finger. The game must not require a virtual directional pad, face button, or independently moved board cursor.

## Behavior

1. A pointer press on an eligible block selects it.
2. The selected block keeps its horizontal offset from the pointer, preventing an immediate swap when the player touches near an edge.
3. When the dragged block's center crosses the midpoint between cells, it swaps with the adjacent block.
4. Continuing across more cells performs successive swaps without requiring the player to lift their finger.
5. Vertical pointer movement does not change the selected row or trigger a swap.
6. Movement outside the board clamps to the nearest valid column.
7. Empty or locked cells cannot begin a gesture.
8. A locked neighboring cell blocks the drag path.
9. Additional pointers are ignored until the active gesture ends.
10. Releasing the active pointer clears the selection and resolves matches. Cancelling clears the selection without resolving.
11. The automatic rise timer pauses during an active gesture. Raising the stack cancels any selection before the board moves.
12. If a horizontal swap moves the selected block over an empty space, the gesture ends and the block visibly falls. A fast swipe stops at the first unsupported column rather than carrying the block across the gap.
13. Game over blocks board input. **Restart** creates a fresh run and restores input.

## Acceptance checks

- A tap selects but does not swap.
- A vertical drag does not swap.
- A horizontal drag can swap one cell or traverse several cells.
- The selected block follows the gesture through every successful swap.
- Board edges and locked cells do not corrupt state.
- Touching near a block edge does not cause an unintended immediate swap.
- A second pointer cannot steal the gesture.
- A block moved into an unsupported column visibly falls, even when no match is made.
- A fast multi-cell swipe cannot skip over an unsupported column.
- The game-over dialog prevents board manipulation, and **Restart** clears the terminal state.

## Not yet specified

- Whether settled blocks remain draggable while matches elsewhere are clearing.
- Haptic and audio feedback tuning.
- Accessibility alternatives to drag input.

## Current resolution behavior

The board state resolves immediately after release or a completed row transition, but falling blocks animate from their prior rows to their settled rows. Input and rising pause during that animation. Chain waves are still calculated together rather than shown as separate timed events. This is a deliberate prototype simplification, not the final Puzzle League-style timing model.

