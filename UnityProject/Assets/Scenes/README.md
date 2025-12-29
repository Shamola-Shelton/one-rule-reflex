# Scenes Folder

## Purpose
This folder contains your Unity scene files (.unity).

## What to Create

### MainScene.unity (Required)
Your main game scene containing:
- Main Camera (with CameraShake.cs)
- GameManager
- Player
- HazardSpawner
- UICanvas
- EventSystem (auto-created with UI)

## How to Create

1. In Unity: `File → New Scene`
2. Set up all GameObjects as described in SCENE_SETUP_CHECKLIST.md
3. Save as "MainScene": `File → Save As → Assets/Scenes/MainScene.unity`
4. Add to build: `File → Build Settings → Add Open Scenes`

## Scene Requirements

**Must have these GameObjects:**
- Main Camera
- GameManager
- Player
- HazardSpawner
- UICanvas
- EventSystem

See [SCENE_SETUP_CHECKLIST.md](../../../SCENE_SETUP_CHECKLIST.md) for complete setup.

## Additional Scenes (Optional)

You can add:
- MenuScene (separate main menu)
- LoadingScene
- SettingsScene

But for MVP, one scene (MainScene) is enough!
