# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

YeetItSpaceEdition is a pixel-art mobile arcade physics game built in Unity 2D. Players use slingshot mechanics to launch objects across different planets, each with unique physics properties. Character selection affects launch behavior through strength, stamina, and intelligence traits.

## Unity Project Requirements

**Unity Version**: Unity 2022 LTS or 2023 LTS (2D template)
**Target Platform**: Android (touch-first, 60fps on mid-tier devices)
**Rendering**: Pixel Perfect Camera with 256×384 internal resolution, Point filtering, no compression

## Architecture

### State Machine
All game logic flows through a central GameState enum:
- Launch (title screen)
- CharacterSelect
- Gameplay
- Result
- WinGame

GameManager owns state transitions and activates/deactivates UI panels via CanvasGroup.

### Single Scene Design
Everything runs in Main.unity. No scene loading. All screens are canvas panels toggled on/off.

### Data-Driven Design
Use ScriptableObjects for:
- **PlanetData**: gravity, drag, wind, goal type/threshold, attempts
- **CharacterData**: strength (0.8-1.4), stamina (0.7-1.2), intelligence (0.6-1.3)

### Physics Application
Character traits modify gameplay:
```
initialVelocity *= character.strength
effectiveDrag = baseDrag + (1 - character.stamina) * dragPenalty
windEffect *= (1 - character.intelligence * 0.4)
```

### Planet Definitions
Minimum 4 planets with distinct goals:
- Earth: distance ≥ 500m
- Moon: height ≥ 280m
- Mars: land in target zone
- Jupiter: airtime ≥ 8 seconds

## Core Scripts Structure

**GameManager**: State machine, panel coordination
**UIController**: Panel show/hide logic
**InputController**: Touch drag-to-aim, tap-to-advance
**ProjectileController**: Physics simulation during flight
**PlanetSystem**: Planet configuration and goal evaluation
**AchievementSystem**: Unlock tracking with toast animations
**AudioManager**: Sound playback with persistent mute via PlayerPrefs

## Visual Requirements (NES Aesthetic)

**Palette**: Deep black/brown space, bright blue titles, orange subtitles, white/gold stars
**Fonts**: Pixel font preferred, Unity default acceptable if rendered crisp
**UI**: No gradients, glows, or modern frameworks. Pure pixel art.
**Animations**: 1px title bob, 0.5s blink on "TAP TO START", subtle slingshot sway

## Input System

Use Unity's New Input System or Input.touches.
- Gameplay: drag from rocket to aim, release to launch
- Menus: tap to select/advance

## Persistence

PlayerPrefs stores:
- Mute setting (must persist across sessions)
- Unlocked achievements
- Last unlocked planet
- Best scores per planet (optional)

## Achievements

- First Yeet (first launch)
- Over Yeet (distance > 800m)
- Air Jordan (airtime > 5s)
- Missed Everything (fail a level)
- Beat Space (complete final planet)
- Optional: character-specific achievements

All achievements show pixel toast on unlock and display on WinPanel.

## Non-Negotiables

1. Full game loop must work: Launch → Select → Play → Result → Next/Retry → Win → Title
2. No placeholders, TODOs, or stubs. Every screen must function.
3. Touch-first controls (mouse optional).
4. Mute toggle persists between sessions.
5. All sprites use Point filter, no blur.
6. Target 60fps on mid-tier Android.
7. Player can always retry (never trapped).

## UI Panels

**LaunchPanel**: "YEET IT" / "SPACE EDITION" title, slingshot sprite, blinking "TAP TO START"
**SelectPanel**: 3 character portraits, stat bars (STR/STA/INT), highlight cursor, confirm action
**GamePanel**: Minimal HUD (attempts, goal, distance/height/time), mute button, background, projectile
**ResultPanel**: WIN/FAIL text, result stats, Retry/Next buttons
**WinPanel**: "YOU BEAT SPACE", achievement summary, tap to return

## HUD Philosophy

Show minimal text. One line for goal is enough:
```
GOAL: REACH 500m
```
or
```
GOAL: STAY AIRBORNE 8s
```

Make the first action obvious: "Drag → release → see what happens." No tutorials. No text dumps.

## Character Images

Three character portrait images are in the root directory (InShot_*.jpg). Use or reference these for character art.

## Development Notes

When building Unity project:
1. Create 2D template project
2. Install 2D Pixel Perfect package
3. Set up Main.unity scene first
4. Create ScriptableObject assets before writing gameplay code
5. Build UI panels with CanvasGroup for toggle behavior
6. Test on Android device early and often (target 60fps)
