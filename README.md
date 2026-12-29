# KAGE: Ashes of the Storm

A production-ready 2D silhouette action-platformer with RPG progression, built in Unity 6.3 LTS.

> **Working title — flag for trademark clearance.**

## Quickstart (15 minutes to play Level 1)

1. Install [Unity 6.3 LTS](https://unity.com/releases/editor/whats-new/6003) (6000.3.x)
2. Clone this repo
3. Open the folder as a Unity project
4. Wait for package restore
5. Open `Assets/_Project/Scenes/Boot.unity`
6. Press Play → Main Menu → Map Select → Level 1

See [FIRST_RUN.md](FIRST_RUN.md) for the detailed checklist.

## Tech Stack

- **Engine:** Unity 6.3 LTS (6000.3.x), 2D URP
- **Language:** C# (file-scoped namespaces)
- **Input:** Unity Input System (touch + keyboard + gamepad)
- **Camera:** Cinemachine 2D
- **UI:** Unity UI + TextMeshPro
- **Save:** Versioned JSON at `Application.persistentDataPath`
- **CI:** GameCI (GitHub Actions)

## Platform Targets

| Platform | Status | Notes |
|----------|--------|-------|
| Android | Primary | minSdk 24, targetSdk 36+, IL2CPP/ARM64 |
| iOS | Secondary | TestFlight appendix in release runbook |
| Windows | Demo | Standalone build |
| WebGL | Demo | Experimental |

## Content Scope

- 3 chapters × 15 levels = 45 levels + 3 bosses
- 6 enemy archetypes
- 12 trap types (4 classes)
- 12-node skill tree (3 branches)
- 6 artifacts, 6 costumes
- Offline-first, single-player

## Documentation

All design docs live in [/Docs](Docs/):

- [PROJECT_CHARTER.md](Docs/PROJECT_CHARTER.md) — Scope contract + legal guardrail
- [GAMEPLAY_SPEC.md](Docs/GAMEPLAY_SPEC.md) — FSM, tuning, state diagrams
- [TECH_ARCHITECTURE.md](Docs/TECH_ARCHITECTURE.md) — Patterns + ADRs
- [PROGRESSION_ECONOMY.md](Docs/PROGRESSION_ECONOMY.md) — Currencies + skill tree
- [BUILD_PLAN.md](Docs/BUILD_PLAN.md) — Phase-by-phase walkthrough

## License

- Code: MIT
- Placeholder assets: CC0
- See [LICENSE](LICENSE) for details.

## Legal Guardrail

This project is benchmarked against Ninja Arashi (Black Panther). Mechanics and genre are fair game; expression is not. No ripped assets, names, characters, story, level layouts, UI art, or audio from any reference. All code is original. All placeholder assets are procedurally generated or CC0. See [PROJECT_CHARTER.md](Docs/PROJECT_CHARTER.md#legal-guardrail) for the IP-clearance checklist.
