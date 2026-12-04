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

Status: Week 14 — Player prototype and training arena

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
| Crouch | C |
| Reload | R |
| Interact / plant | E |
| Release cursor | Escape |

## Screenshots

### Main menu

![Main menu](Assets/Screenshots/week9_menu.png)

### Training arena

![Training arena](Assets/Screenshots/week14_arena.png)

## Current state

- Main menu loads the training arena.
- First-person character with movement, look, jump, sprint and crouch.
- Training room with cover, ramp, platform and bomb site marker.
- Hitscan weapon and round mode are the next milestones.

## Known issues

- The training arena is a blockout: no final art or audio yet.
- Jump and crouch still need a full manual regression pass.
- The bomb site is currently only a visual marker.
