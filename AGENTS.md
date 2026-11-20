# Swipe Stack instructions

## Purpose

Build and test an original, mobile-first rising-stack puzzle game. The defining interaction is direct block manipulation through touch. Do not add virtual directional controls or a movable board cursor.

## Current milestone

Polish and phone-test the playable loop:

- Keep direct touch movement as the defining interaction.
- Make controls and terminal states readable at mobile pixel densities.
- Give each new run a different seeded board and rising-row sequence.
- Preserve exact seed replay so a future multiplayer mode can give both players the same board and row stream.
- Keep original placeholder visuals until the interaction and product gap are validated.

Online play, characters, progression, advertising, and licensed assets remain out of scope.

## Engineering rules

- Keep board and gesture rules independent of Unity.
- Use deterministic state and dependency-free tests where practical.
- Do not use Pokémon, Nintendo, Puzzle League, Panel de Pon, or Tetris names, art, sounds, characters, or branding in the product.
- Record actual tests, failures, manual work, costs, and unverified claims in a dated build log.

