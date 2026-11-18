# Swipe Stack instructions

## Purpose

Build and test an original, mobile-first rising-stack puzzle game. The defining interaction is direct block manipulation through touch. Do not add virtual directional controls or a movable board cursor.

## Current milestone

Validate the touch interaction before implementing the full puzzle loop:

- Portrait 6×12 board.
- Touch a block to select it.
- Drag horizontally to swap it with adjacent blocks.
- Continue dragging to move it through multiple cells.
- Ignore vertical motion and unrelated pointers.
- Use original placeholder visuals.

Matching, gravity, rising rows, scoring, characters, progression, advertising, online play, and licensed assets are out of scope for this milestone.

## Engineering rules

- Keep board and gesture rules independent of Unity.
- Use deterministic state and dependency-free tests where practical.
- Do not use Pokémon, Nintendo, Puzzle League, Panel de Pon, or Tetris names, art, sounds, characters, or branding in the product.
- Record actual tests, failures, manual work, costs, and unverified claims in a dated build log.

