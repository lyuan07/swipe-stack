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
10. Releasing or cancelling the active pointer clears the selection.

## Acceptance checks

- A tap selects but does not swap.
- A vertical drag does not swap.
- A horizontal drag can swap one cell or traverse several cells.
- The selected block follows the gesture through every successful swap.
- Board edges and locked cells do not corrupt state.
- Touching near a block edge does not cause an unintended immediate swap.
- A second pointer cannot steal the gesture.

## Not yet specified

- Whether settled blocks remain draggable while matches elsewhere are clearing.
- How a selected block behaves when its row rises during a gesture.
- Haptic and audio feedback tuning.
- Accessibility alternatives to drag input.
- Match, gravity, chain, and rising-stack rules.

