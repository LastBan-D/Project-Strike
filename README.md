# Project Strike

Educational tactical FPS built with Unity and C#.

## Project Goals

- 2–4 multiplayer players
- Two opposing teams
- One playable map
- One rifle
- Bomb planting and defusing
- Round-based gameplay
- Online sessions with join codes

## Development

Status: Week 22 — single-player bomb prototype

Engine: Unity 6.3 LTS  
Language: C#  
Input: Unity Input System  
Render pipeline: URP

Start date: 2026-11-13

## Controls

| Action | Key |
| --- | --- |
| Move | WASD |
| Look | Mouse |
| Fire | Left mouse button |
| Jump | Space |
| Sprint | Left Shift |
| Crouch | C / Left Ctrl |
| Reload | R |
| Interact / open door | E |
| Plant / defuse bomb | F (hold) |
| Release cursor | Escape |
| Debug self-damage | K (25 damage, testing only) |

## Rules

- The player starts as an attacker and spawns at `Spawn_Attackers`.
- Pick up the bomb and hold F inside site A to plant it.
- The bomb has a 40-second timer after planting.
- The defender bot tries to defuse the bomb after it is planted.
- Defenders win if the bomb is defused, the round timer expires, or the
  attacker is eliminated before the plant.
- Attackers win if the bomb explodes.
- Round wins are shown in the HUD and survive the automatic scene reload.
- After a round, use **Следующий раунд** or wait for the automatic restart.

## Weapon parameters

| Parameter | Value |
| --- | --- |
| Damage | 25 |
| Fire rate | 8 rounds/second |
| Magazine | 30 |
| Reserve | 90 |
| Reload duration | 1.5 s |
| Range | 100 m |
| Spread | 0.5° |
| Recoil per shot | 0.8° |

## Screenshots

### Main menu

![Main menu](Assets/Screenshots/week9_menu.png)

### Training arena

![Training arena](Assets/Screenshots/week14_arena.png)

### HUD with round timer and score

![HUD](Assets/Screenshots/week22_hud.png)

### Round result screen

![Round result](Assets/Screenshots/week22_result.png)

## Current state

- Main menu loads the training arena.
- First-person character with movement, look, jump, sprint and crouch.
- Hitscan rifle with fire rate, spread, recoil, reload, ammo reserve and hit marker.
- Damage, target destruction, explosion damage and player death/respawn.
- HUD with health, ammo, weapon state, crosshair, team, round timer, bomb timer
  and round score.
- Single-player bomb round: pick up the bomb, plant it on site A, defend it until
  it explodes or let the training defender defuse it.
- Round states: freeze time, live, bomb planted, round over; result screen and
  automatic restart.
- The player can only defuse the opposing team's bomb; in the default attacker
  setup the defender bot is responsible for defusing.

## Known issues

- The training arena is a blockout: no final art yet.
- Weapon audio is a generated placeholder sound; plant/defuse/explosion audio is
  not implemented yet.
- The defender bot is a simple training target, not real AI.
- There is no attacker bot, so a manually selected defender side cannot be played
  as a complete round yet.
- Crouch, jump, door interaction and ramp traversal still need a full manual
  regression pass.
- Round flow is single-player only; networking starts in week 23.
- HUD uses legacy uGUI Text; TextMeshPro migration is deferred to the polish stage.
- A 10-second gameplay GIF/video is not recorded yet.
