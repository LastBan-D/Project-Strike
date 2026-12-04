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

Status: Week 20 — Bomb planting and round flow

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
| Plant bomb | F (hold in site A) |
| Release cursor | Escape |

## Screenshots

### Main menu

![Main menu](Assets/Screenshots/week9_menu.png)

### Training arena

![Training arena](Assets/Screenshots/week14_arena.png)

### Weapon HUD

![Weapon HUD](Assets/Screenshots/week18_hud.png)

## Current state

- Main menu loads the training arena.
- First-person character with movement, look, jump, sprint and crouch.
- Hitscan rifle with fire rate, spread, recoil recovery, reload and ammo reserve.
- Damage, target destruction and player death/respawn.
- HUD with health, ammo, weapon state and crosshair.
- Single-player bomb round: pick up the bomb, plant it on site A, defend it until it
  explodes or let the training defender defuse it.
- Round states: freeze time, live, bomb planted, round over; automatic restart.

## Known issues

- The training arena is a blockout: no final art yet.
- Weapon audio is a generated placeholder sound.
- The defender bot is a simple training target, not real AI.
- Crouch and jump still need a full manual regression pass.
- Round flow is single-player only; networking starts in week 23.
