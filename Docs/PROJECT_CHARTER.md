# PROJECT_CHARTER.md

## 1. Vision

**KAGE: Ashes of the Storm** is a 2D silhouette action-platformer with RPG progression,
benchmarked against Ninja Arashi (Black Panther) for production quality.

**Story:** Ren, a retired shadow-blade, crosses a cursed province to rescue his
kidnapped sister from the Eclipse Shogun.

## 2. Scope Contract

| Dimension | Decision |
|-----------|----------|
| Genre | 2D side-scrolling action-platformer + ARPG progression |
| Engine | Unity 6.3 LTS (6000.3.x), 2D URP, C# |
| Platforms | Android primary (minSdk 24, targetSdk 36+), iOS secondary, Windows/WebGL demo |
| Orientation | Landscape locked |
| Session | Offline-first, single-player; network only for ads/IAP/cloud-save |
| Monetization | F2P: rewarded + interstitial ads, IAP (remove-ads, diamond packs, costume bundle) |
| Perf target | 60 fps on Snapdragon 665 / Helio G80 class, 3 GB RAM |
| Content scope | 3 chapters × 15 levels = 45 levels + 3 bosses; 6 enemy archetypes; 12 traps; 12-node skill tree; 6 artifacts; 6 costumes |
| Team | Solo dev + AI agent; ~8 weeks guided plan |

## 3. Legal Guardrail (MANDATORY)

### Reference Benchmark

This project is benchmarked against **Ninja Arashi** (Black Panther) and
**Ninja Arashi 2** for mechanics, production values, and genre conventions.

### What is Fair Game

- Genre conventions (2D action-platformer)
- High-level mechanics (double jump, dash, shuriken, stealth decoy)
- General difficulty curve patterns
- UI/UX patterns (HUD layout, menu flow)

### What is NOT Fair Game

- ❌ Ripped assets (sprites, audio, fonts)
- ❌ Names, characters, or story elements
- ❌ Specific level layouts
- ❌ UI art or color schemes copied from reference
- ❌ Audio tracks or sound effects
- ❌ Code decompiled or reverse-engineered from reference

### IP-Clearance Checklist

- [ ] All code written from scratch (no decompiled reference code)
- [ ] All placeholder art procedurally generated or CC0
- [ ] All audio from CC0 sources or original composition
- [ ] Character designs original (not copies of reference characters)
- [ ] Story original (not derived from reference)
- [ ] Level designs original layouts
- [ ] UI/UX original implementation
- [ ] Name "KAGE: Ashes of the Storm" cleared for trademark
- [ ] No reference to "Ninja Arashi", "Black Panther", or similar in shipped build

### Attribution

If any CC0 assets are used, include attribution in `Docs/ART_AUDIO_BIBLE.md`.

## 4. Definition of Done

- [ ] Project compiles on pinned Unity LTS (6000.3.x) with pinned packages
- [ ] Level 1 playable start→finish with touch OR keyboard/gamepad
- [ ] Save survives app restart
- [ ] All EditMode tests pass
- [ ] CI pipeline green on PR
- [ ] Android AAB builds successfully via release workflow
