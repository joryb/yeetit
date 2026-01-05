# Unity Setup Guide

This guide will help you complete the YeetItSpaceEdition project in Unity.

## Step 1: Open Project in Unity

1. Open Unity Hub
2. Click "Add" and navigate to this folder
3. Select Unity 2022.3 LTS or 2023.3 LTS
4. Open the project
5. Open `Assets/Scenes/Main.unity`

## Step 2: Configure Character Portraits

The character images are already in `Assets/Sprites/Characters/`. You need to:

1. Select each image in Unity
2. In Inspector, set:
   - **Texture Type**: Sprite (2D and UI)
   - **Sprite Mode**: Single
   - **Pixels Per Unit**: 100
   - **Filter Mode**: Point (no filter)
   - **Compression**: None
3. Click Apply

Then assign portraits to characters:
1. Open `Assets/Data/Characters/Brute.asset`
2. Drag `InShot_20260104_191914544` to the Portrait field
3. Open `Assets/Data/Characters/Balanced.asset`
4. Drag `InShot_20260104_191935495` to the Portrait field
5. Open `Assets/Data/Characters/Pilot.asset`
6. Drag `InShot_20260104_191958388` to the Portrait field

## Step 3: Set Up Main Scene

### Create UI Panels

In the Canvas object, create 5 child panels:

#### LaunchPanel
1. Right-click Canvas → UI → Panel, rename to "LaunchPanel"
2. Add CanvasGroup component
3. Create child: UI → Text, name it "TitleText", text = "YEET IT"
4. Create child: UI → Text, name it "SubtitleText", text = "SPACE EDITION"
5. Create child: UI → Text, name it "TapToStartText", text = "TAP TO START"
6. Add LaunchPanelUI script component
7. Assign TapToStartText field

#### SelectPanel
1. Right-click Canvas → UI → Panel, rename to "SelectPanel"
2. Add CanvasGroup component
3. Create 3 child UI → Image objects for character portraits
4. Create UI → Image for selection cursor
5. Create 3 UI → Slider objects (Strength, Stamina, Intelligence)
6. Create UI → Text for character name
7. Create UI → Button for "Confirm"
8. Add CharacterSelectPanelUI script
9. Assign all fields in Inspector

#### GamePanel
1. Right-click Canvas → UI → Panel, rename to "GamePanel"
2. Add CanvasGroup component
3. Create UI → Text for goal display
4. Create UI → Text for attempts remaining
5. Create UI → Text for distance/height/airtime
6. Create UI → Button for mute toggle
7. Add GamePanelUI script
8. Assign all fields

#### ResultPanel
1. Right-click Canvas → UI → Panel, rename to "ResultPanel"
2. Add CanvasGroup component
3. Create UI → Text for "WIN/FAIL" result
4. Create UI → Text for stats display
5. Create UI → Button "Retry"
6. Create UI → Button "Next"
7. Add ResultPanelUI script
8. Assign all fields

#### WinPanel
1. Right-click Canvas → UI → Panel, rename to "WinPanel"
2. Add CanvasGroup component
3. Create UI → Text "YOU BEAT SPACE"
4. Create UI → Text for achievements
5. Create UI → Text "TAP TO RETURN"
6. Add WinPanelUI script
7. Assign all fields

### Configure GameManager

1. Select the "GameManager" GameObject in the scene
2. Add GameManager script component
3. In Inspector, assign:
   - LaunchPanel → LaunchPanel reference
   - SelectPanel → SelectPanel reference
   - GamePanel → GamePanel reference
   - ResultPanel → ResultPanel reference
   - WinPanel → WinPanel reference
4. Set Planets array size to 4
5. Assign:
   - Element 0: Earth.asset
   - Element 1: Moon.asset
   - Element 2: Mars.asset
   - Element 3: Jupiter.asset

### Create Projectile GameObject

1. Create Empty GameObject, name it "Rocket"
2. Add Sprite Renderer (use a simple square sprite for now)
3. Add Rigidbody2D
4. Add Circle Collider 2D
5. Add ProjectileController script
6. Add InputController script
7. In InputController, assign Rocket Transform

### Add Audio Manager

1. Create Empty GameObject, name it "AudioManager"
2. Add 2 AudioSource components (one for music, one for SFX)
3. Add AudioManager script
4. Assign the AudioSource references

### Add Achievement System

1. Create UI → Panel in Canvas, name it "AchievementToast"
2. Add UI → Text child for achievement text
3. Create Empty GameObject, name it "AchievementSystem"
4. Add AchievementSystem script
5. Assign toast panel and text references

## Step 4: Configure Pixel Perfect Camera

1. Select Main Camera
2. Add Pixel Perfect Camera component (from 2D Pixel Perfect package)
3. Set:
   - Assets Pixels Per Unit: 1
   - Reference Resolution: 256 x 384
   - Upscale Render Texture: checked

## Step 5: Test the Game

1. Press Play in Unity
2. You should see the Launch screen
3. Click to advance to Character Select
4. Select a character and confirm
5. The game should transition to Gameplay

## Step 6: Build for Android

1. File → Build Settings
2. Click "Add Open Scenes" to add Main.unity
3. Select Android platform
4. Click "Switch Platform"
5. Player Settings:
   - Company Name: Your name
   - Product Name: YeetItSpaceEdition
   - Bundle Identifier: com.YourName.YeetItSpaceEdition
   - Minimum API Level: Android 5.1 (API 22)
   - Target API Level: Automatic (highest installed)
6. Graphics Settings:
   - Remove Vulkan if present
   - Ensure OpenGL ES 3 is in the list
7. Click "Build" or "Build And Run"

## Optional: Add Sprites and Audio

- Replace the placeholder rocket sprite with pixel art
- Add background sprites for each planet
- Add audio clips for launch, land, win, fail sounds
- Assign these in the AudioManager component

## Troubleshooting

**Scripts not compiling?**
- Check that all using statements are correct
- Verify namespace declarations match

**UI not showing?**
- Check Canvas render mode is "Screen Space - Overlay"
- Verify CanvasGroup alpha is 1 and blocksRaycasts is true

**Touch not working?**
- Test with mouse clicks in Unity Editor first
- Ensure Input System package is installed
- Check Build Settings → Player Settings → Active Input Handling is set to "Both" or "Input Manager (Old)"

**GameManager not found?**
- GameManager should be set to DontDestroyOnLoad
- Ensure only one GameManager exists in the scene

## Next Steps

1. Create pixel art sprites for characters, rocket, planets
2. Add particle effects for launch/landing
3. Create background music
4. Add sound effects
5. Polish UI with pixel fonts
6. Test on physical Android device
7. Optimize for 60 FPS
