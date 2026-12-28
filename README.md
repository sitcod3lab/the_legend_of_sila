# THE LEGEND OF SILA: NEON SHINOBI

A first-person ninja game anchored on the locked character **Sila**.

> "I am Sila. Remember the name."

## The Character (locked)

**Sila** — blond shinobi, young teen. Gunmetal-blue lacquered armor with cyan neon vein accents, crimson-red tattered scarf (his mother's keepsake), armored gauntlets. Carries **Tenrai**, the thunder-forged katana with a glowing cyan edge. A white spirit, **Mochi**, perches on his shoulder.

**Kagen** — the violet shadow shinobi. Sila's dark mirror: long black hair, violet scarf, violet eye-glow. Hunter of the final trial.

## Palette (sampled from reference renders)

| Slot | Color | Hex |
|------|-------|-----|
| Night-navy base | Background | `#0C0C24` |
| Cyan blade | Player VFX | `#58D8D8` → `#88E8E8` |
| Azure circuit | Trial III | `#085898` |
| Lantern gold | Trial II / rewards | `#E8A85C` |
| Scarf crimson | Danger / Trial I | `#B02A2A` |
| Shadow violet | Enemy / Kagen | `#7B3FBF` |
| Spirit white | Mochi / safe | `#FFFFFF` |

**Semantic rule: cyan = player, violet = enemy, gold = reward, crimson = danger, white = Mochi/safe.**

## The Five Trials

| Trial | Form | The Obstacle |
|-------|------|--------------|
| I | High Guard | A corridor of falling blades — block with Tenrai, breathe, wait |
| II | Diagonal Arc | A bridge of hanging lanterns that cut on contact |
| III | Spiral Sweep | A rotating tower that turns your momentum against you |
| IV | Aerial Turn | A vertical ascent with no floor and no handholds |
| V | Final Stillness | Kagen hunts by sound — do nothing, perfectly |

**The thesis: He wins by stillness, not by strength.**

## Controls

- **WASD** — Move
- **Mouse** — Look around
- **Left Click** — Tenrai katana slash (also blocks blades!)
- **Right Click** — Throw shuriken
- **Shift** — Dash (cyan afterimage)
- **Space** — Jump
- **ESC** — Pause

## Run Locally

```bash
python3 -m http.server 8000
```

Then open http://localhost:8000

## Live Preview

https://sitcod3lab.github.io/the_legend_of_sila/

## Tech

- Pure HTML5 Canvas + JavaScript
- No dependencies
- Pseudo-3D first-person projection
- Procedural rain, neon dojo aesthetic
