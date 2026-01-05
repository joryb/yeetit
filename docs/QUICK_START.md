# Quick Start - Auto Setup in 3 Minutes!

## Step 1: Open in Unity (30 seconds)

1. Open Unity Hub
2. Click **Add** → Navigate to this folder
3. Select **Unity 2022.3 LTS** or **2023.3 LTS**
4. Open the project
5. Wait for it to import (this may take a minute)

## Step 2: Auto-Build Everything! (10 seconds)

In Unity menu bar, click:

```
YeetIt → Setup Everything (Complete Scene)
```

**That's it!** This ONE command will:
- ✓ Build all 5 UI panels (Launch, Select, Game, Result, Win)
- ✓ Create Rocket GameObject with physics
- ✓ Set up AudioManager
- ✓ Set up AchievementSystem
- ✓ Wire up all references in GameManager
- ✓ Assign all planet data

## Step 3: Press Play! (5 seconds)

1. Open `Assets/Scenes/Main.unity` if not already open
2. Click the **Play** button ▶️
3. Test the game!
   - Click to advance through screens
   - Select a character
   - Drag from the white square rocket to launch
   - Watch it fly!

## Done! 🎉

Your game is now fully playable!

---

## Optional: Assign Character Images (1 minute)

The automated setup already configured the character portraits! But if you want to manually verify:

In Unity menu: `YeetIt → Wire Up Character Portraits`

This will:
- Convert the 3 character JPGs to sprites
- Assign them to Brute, Balanced, and Pilot automatically

---

## Optional: Add Audio (2 minutes)

1. Drag audio clips into `Assets/Audio/`
2. Select **AudioManager** in Hierarchy
3. In Inspector, assign clips to:
   - Launch Sound
   - Land Sound
   - Win Sound
   - Fail Sound
   - Button Click Sound
   - Achievement Sound

---

## Manual Setup Tools (if needed)

If you want to build components individually:

**Build UI Only:**
```
YeetIt → Build Complete UI
```

**Setup Rocket Only:**
```
YeetIt → Setup Rocket GameObject
```

**Setup AudioManager Only:**
```
YeetIt → Setup AudioManager
```

**Setup AchievementSystem Only:**
```
YeetIt → Setup AchievementSystem
```

---

## Testing Controls

**In Unity Editor (Mouse):**
- Click to advance screens
- Drag from rocket to aim and launch

**On Android Device (Touch):**
- Tap to advance screens
- Drag from rocket to aim and launch

---

## Build for Android

1. **File → Build Settings**
2. Select **Android**
3. Click **Switch Platform** (wait for it)
4. **Player Settings:**
   - Company Name: Your name
   - Product Name: YeetItSpaceEdition
   - Bundle Identifier: `com.YourName.YeetItSpaceEdition`
   - Minimum API Level: **Android 5.1 (API 22)**
5. Click **Build** or **Build And Run**

---

## Troubleshooting

### "Setup Everything" menu item not appearing
- Wait for Unity to finish compiling scripts
- Check Console for errors
- Restart Unity

### UI looks wrong
- Select Canvas → Check Canvas Scaler:
  - UI Scale Mode: Scale With Screen Size
  - Reference Resolution: 256 x 384

### Rocket not launching
- Make sure you're dragging FROM the white square (not just clicking)
- Check Console for errors

### Scripts won't compile
- Make sure all `.cs` files are in the correct folders
- Check Console for specific errors
- Try: Assets → Reimport All

---

## What's Next?

Once the basic game works, you can:

1. **Replace Placeholder Art:**
   - Create pixel art sprites for rocket
   - Create background images for planets
   - Add particle effects

2. **Add Audio:**
   - Create/find retro sound effects
   - Add background music

3. **Tune Gameplay:**
   - Edit planet assets in `Assets/Data/Planets/`
   - Adjust gravity, drag, wind, goals
   - Edit character stats in `Assets/Data/Characters/`

4. **Polish UI:**
   - Import a pixel font
   - Adjust colors in UI panels
   - Add animations

5. **Test on Device:**
   - Build for Android
   - Test touch controls
   - Optimize for 60 FPS

---

## File Structure Reference

```
Assets/
├── Scenes/
│   └── Main.unity                 # The one and only scene
├── Scripts/
│   ├── Managers/                  # GameManager, AudioManager, etc.
│   ├── UI/                        # All UI panel controllers
│   ├── Gameplay/                  # Input, Projectile, Planet systems
│   ├── Data/                      # ScriptableObject definitions
│   └── Editor/                    # Auto-setup tools (UIBuilder, etc.)
├── Data/
│   ├── Characters/                # 3 character configs
│   └── Planets/                   # 4 planet configs
└── Sprites/Characters/            # 3 character portrait images
```

---

## Support

If something doesn't work:

1. Check the **Console** window for errors
2. Read `UNITY_SETUP.md` for detailed manual setup
3. Read `PROJECT_SUMMARY.md` for architecture details
4. Read `CLAUDE.md` for development guidelines

**Pro tip:** The auto-setup tools are just menu items that create and wire up GameObjects. You can always inspect what they created and modify it manually!
