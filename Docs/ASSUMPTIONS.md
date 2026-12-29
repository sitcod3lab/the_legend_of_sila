# ASSUMPTIONS.md

Log of all assumptions made during project generation. Update as decisions are made.

## A-001: Unity Version

**Assumption:** Unity 6.3 LTS (6000.3.xf1) is the pinned editor version.
**Reason:** Latest LTS as of generation date; stable 2D URP support.
**Impact:** CI workflows and BUILD_PLAN reference this exact version.
**Status:** ✓ Confirmed in README and CI workflows.

## A-002: Input System

**Assumption:** Unity Input System (com.unity.inputsystem 1.11.0) over legacy Input Manager.
**Reason:** Required for touch + keyboard + gamepad parity; remappable controls.
**Impact:** All input code uses Input System APIs. Legacy `Input.GetAxisRaw` calls
in PlayerController are temporary placeholders pending InputActions asset.
**Status:** ⚠️ Partial — InputActions asset not yet generated.

## A-003: Save Format

**Assumption:** JSON at `Application.persistentDataPath` with SHA-256 checksum.
**Reason:** Simple, debuggable, no external dependencies. Atomic write via temp+rename.
**Impact:** SaveData class uses parallel arrays for JsonUtility compatibility.
Cloud-save interface is a stub for future implementation.
**Status:** ✓ Implemented in SaveSystem.cs.

## A-004: Ads/IAP Integration

**Assumption:** Ads and IAP are behind `#if ADS_ENABLED` / `#if IAP_ENABLED` guards.
**Reason:** Allows debug builds without ad SDK; test ad unit IDs in code.
**Impact:** Monetization code is stubbed; real SDK integration pending.
**Status:** ⚠️ Stub only — no ad/IAP SDK integrated yet.

## A-005: Procedural Art

**Assumption:** SpriteGenerator editor script generates all placeholder art at build time.
**Reason:** Game must be playable with ZERO external art; CC0 fallback.
**Impact:** Art/Generated/ folder is empty until SpriteGenerator runs.
**Status:** ⚠️ SpriteGenerator not yet implemented.

## A-006: Level Content

**Assumption:** 45 level briefs are table-form documentation; actual level scenes
are authored in Unity Editor using Tilemap + LevelData SO.
**Reason:** Docs describe intent; scenes are the source of truth.
**Impact:** LEVEL_BRIEF_01..45.md files describe what to build, not what exists.
**Status:** ⚠️ Docs pending; no level scenes generated.

## A-007: Existing Repo Content

**Assumption:** The pre-existing `index.html` (first-person HTML5 canvas game
"THE LEGEND OF SILA: NEON SHINOBI") is unrelated to this Unity project and
should be preserved untouched.
**Reason:** Different engine, genre, and IP. The Unity project is a new
subdirectory structure within the same repo.
**Impact:** `index.html`, old README content preserved; new Unity files added
alongside. Live preview at GitHub Pages still serves the old game.
**Status:** ✓ Preserved — Unity project in `Assets/`, `Packages/`, `Docs/`.

## A-008: Assembly Definitions

**Assumption:** asmdef files enforce dependency direction (Data ← everything;
UI ← nothing). Not yet generated.
**Reason:** Architectural boundary enforcement per TECH_ARCHITECTURE.md.
**Impact:** All scripts currently in Assembly-CSharp; asmdefs pending.
**Status:** ⚠️ asmdefs not yet generated.

## A-009: Scene Files

**Assumption:** .unity scene files cannot be generated as text; they must be
created manually in Unity Editor following BUILD_PLAN.md guidance.
**Reason:** Binary/YAML scene format is editor-generated.
**Impact:** Scenes/ folder is empty; BUILD_PLAN Phase 0 covers scene creation.
**Status:** ⚠️ Scenes must be created manually in Unity.

## A-010: Prefabs

**Assumption:** Prefabs (Player, enemies, traps, UI) must be created manually
in Unity Editor; scripts provide the logic, prefabs provide the composition.
**Reason:** Prefab YAML references GUIDs that must match generated .meta files.
**Impact:** Prefabs/ folder is empty; scripts are ready to attach.
**Status:** ⚠️ Prefabs must be created manually in Unity.
