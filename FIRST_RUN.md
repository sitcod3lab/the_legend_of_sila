# FIRST_RUN.md — 15-Minute Quickstart

Get from empty repo → playing Level 1 in 15 minutes.

## Prerequisites

- [Unity 6.3 LTS](https://unity.com/releases/editor/whats-new/6003) (6000.3.xf1)
- Git
- ~8 GB free disk space

## Steps

### 1. Clone (2 min)

```bash
git clone https://github.com/sitcod3lab/the_legend_of_sila.git
cd the_legend_of_sila
```

### 2. Open in Unity (3 min)

1. Launch Unity Hub
2. Click **Open** → select the cloned folder
3. Wait for package restore (downloads Input System, Cinemachine, URP, etc.)
4. If prompted, enable **Linux/Mac build modules**

### 3. Verify Configuration (2 min)

1. Go to **Edit → Project Settings → Player**
2. Set **Company Name**: `KageStudio`
3. Set **Product Name**: `KAGE`
4. Set **Scripting Backend**: `IL2CPP` (Android)
5. Set **Api Compatibility Level**: `.NET Standard 2.1`

### 4. Open Boot Scene (1 min)

1. In Project window: `Assets/_Project/Scenes/`
2. Double-click `Boot.unity`

### 5. Create GameConfig Asset (2 min)

1. Right-click in Project window → **Create → Kage → GameConfig**
2. Name it `GameConfig`
3. Select it, verify values in Inspector match [GAMEPLAY_SPEC.md §4.2](Docs/GAMEPLAY_SPEC.md)

### 6. Enter Play Mode (2 min)

1. Press **Play** (▶️ button)
2. Boot scene loads → Main Menu appears
3. Click **Play** → Map Select
4. Select **Chapter 1, Level 1**

### 7. Play! (3 min)

**Controls:**
| Action | Keyboard | Gamepad | Touch |
|--------|----------|---------|-------|
| Move | WASD / Arrows | Left Stick | Virtual D-pad |
| Jump | Space | A / Cross | Jump button |
| Double Jump | Space (again) | A (again) | Jump button |
| Dash | Shift | X / Square | Dash button |
| Shuriken | J | X / Square | Shuriken button |
| Decoy | K | Y / Triangle | Decoy button |
| Pause | ESC | Start | Pause button |

**Objective:** Reach the exit portal. Collect 3 scrolls for 2★. Beat par time for 3★.

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Packages fail to restore | Check internet; delete `Library/` and restart |
| Missing scripts | Ensure `Packages/manifest.json` is present |
| Player doesn't move | Verify Input Actions asset is assigned in Player prefab |
| Save not persisting | Check `Application.persistentDataPath` has write access |

## Next Steps

- Read [BUILD_PLAN.md](Docs/BUILD_PLAN.md) for the full 8-phase development roadmap
- Read [GAMEPLAY_SPEC.md](Docs/GAMEPLAY_SPEC.md) for tuning values
- Run EditMode tests: **Window → General → Test Runner**
