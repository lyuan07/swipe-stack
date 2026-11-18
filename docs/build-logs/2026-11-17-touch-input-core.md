# Build log — 2026-11-17 — Swipe Stack — touch-input core

- **Status:** Verified
- **Customer/problem and hypothesis:** Console-style virtual controls are clumsy on a phone. Directly selecting and horizontally dragging a block may create a faster, more legible one-handed interaction.
- **What changed:** Created a separate local repository. Added a Unity-independent C# board and continuous-drag controller, dependency-free executable specifications, an explicit interaction contract, and a mobile browser sandbox with original placeholder visuals.
- **What was requested but not shipped:** No Unity scene or Android package was produced because Unity is not installed. Matching, gravity, rising rows, scoring, progression, CPU opponents, online play, and final art remain out of scope.
- **Decision/tradeoffs (and why):** Implemented continuous multi-cell dragging rather than one-swap-per-gesture to preserve direct manipulation and reduce repeated gestures. Added a browser harness so the gesture can be inspected before installing a large game engine; it is not a platform decision.
- **Human work/time:** Not measured
- **Agent work/time:** Not measured
- **Model/API costs, infra costs, other:** Not measured
- **Tests actually run/results:** The offline C# executable specification suite passed 11/11 cases. JavaScript syntax validation passed. Browser QA at a 390×844 viewport confirmed that a horizontal drag moved the selected block through four cells and that a vertical drag left the row unchanged. The layout fit the mobile viewport without scrolling. Physical-phone touch feel remains unverified.
- **What failed/rework/risks:** The first .NET run tried to write outside the workspace and contact NuGet. The test script now uses a temporary writable CLI home and an offline NuGet configuration. A nullable-cell comparison failed compilation and was corrected by adding value equality operators. Unity is unavailable locally. GitHub CLI authentication is expired, so the repository has not been created or pushed remotely. Physical-phone touch feel is not verified.
- **Business/user effect and baseline:** Not measured
- **Evidence (commits/PR/issues/screenshots/user feedback):** Local commit `fdaeef1`, executable specification output, browser QA, and the verified [Notion project record](https://app.notion.com/p/41b1a8cbee9381818054c16c66cde10e). Private GitHub remote pending authorization.
- **Confidentiality/publishing limits:** Private by default. Do not use Pokémon or Nintendo assets or branding.
- **Next smallest experiment:** Run the automated checks, inspect the browser sandbox, then test the gesture on a physical phone before implementing matching rules.
- **Notion scorecard updated?** Yes — re-fetched after the write. Status is `In progress`, priority is `Next`, and the page distinguishes the verified interaction slice from unverified Unity, phone, player, cost, and operating evidence.

