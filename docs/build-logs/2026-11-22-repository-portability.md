# Build log — 2026-11-22 — Swipe Stack — Private repository portability

- **Status:** Verified for source portability
- **Customer/problem and hypothesis:** Swipe Stack existed only as a local Git repository, so a new Mac could not reconstruct the project. A private GitHub remote should preserve the complete source history without uploading generated builds or private test evidence.
- **What changed:** Created the private [Swipe Stack repository](https://github.com/lyuan07/swipe-stack), added it as `origin`, pushed the complete local `main` history, and configured the local branch to track `origin/main`.
- **What was requested but not shipped:** No gameplay, Unity, Android package, visual design, product status, or public release changed.
- **Decision/tradeoffs (and why):** Kept the repository private. Preserved the existing ignore rules for Unity caches, build outputs, recordings, and operating-system files instead of treating generated artifacts as durable source.
- **Human work/time:** Not measured
- **Agent work/time:** Not measured
- **Model/API costs, infra costs, other:** No new paid infrastructure was added. Other costs: Not measured.
- **Tests actually run/results:** `git fsck --full` reported no repository corruption. A filename and history audit found no tracked APK, signing key, environment file, credential file, log, recording, or screenshot path. The largest historical blob was 26,567 bytes. A fresh clone from GitHub reproduced commit `25679a2`, and `./scripts/test.sh` passed 24/24 specifications.
- **What failed/rework/risks:** The fresh-clone test emitted a macOS `CSSM_ModuleLoad()` warning but exited successfully. Unity validation and Android packaging were not rerun because no project or gameplay files changed.
- **Business/user effect and baseline:** The project can now be cloned onto the Mac Studio from a private remote. Product demand and gameplay outcomes remain Not measured.
- **Evidence:** [Private GitHub repository](https://github.com/lyuan07/swipe-stack), pushed source commit `25679a2`, fresh-clone test output, and this build log.
- **Confidentiality/publishing limits:** Private by default. Do not commit APKs, Unity caches, device logs, private recordings, or sensitive screenshots. Do not use licensed puzzle-game assets or branding.
- **Next smallest experiment:** Clone the repository on the Mac Studio, install Unity `6000.3.28f1`, and run the repository's .NET, Unity validation, macOS, and Android build checks.
- **Notion scorecard updated?** Yes. The project home now links the private repository, the versions page records the remote and fresh-clone evidence, and both pages were fetched after the write.
