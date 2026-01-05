# YeetItSpaceEdition

A pixel-art mobile arcade physics game built in Unity 2D.

## 🚀 QUICK START - 3 Minutes to Playable!

1. **Open in Unity 2022/2023 LTS**
2. **In Unity menu: `YeetIt → Setup Everything (Complete Scene)`**
3. **Press Play ▶️**

**Done!** The game is fully playable with auto-generated UI!

👉 **See [QUICK_START.md](QUICK_START.md) for detailed instructions**

---

## Project Structure

```
YeetItSpaceEdition/
├── Assets/
│   ├── Scenes/
│   │   └── Main.unity          # Main game scene (all screens managed here)
│   ├── Scripts/
│   │   ├── Managers/           # GameManager, AudioManager, etc.
│   │   ├── UI/                 # UI panel controllers
│   │   ├── Gameplay/           # ProjectileController, InputController
│   │   └── Data/               # ScriptableObject definitions
│   ├── Data/
│   │   ├── Characters/         # CharacterData ScriptableObject assets
│   │   └── Planets/            # PlanetData ScriptableObject assets
│   ├── Sprites/
│   │   ├── Characters/         # Character portrait images (3 included)
│   │   ├── UI/                 # UI sprites (buttons, panels, etc.)
│   │   └── Backgrounds/        # Planet backgrounds
│   ├── Audio/                  # Sound effects and music
│   └── Prefabs/                # Reusable game objects
├── ProjectSettings/            # Unity project settings
├── Packages/                   # Unity package dependencies
└── CLAUDE.md                   # Development guidelines
```

## Opening the Project

1. Install Unity Hub
2. Install Unity 2022.3 LTS or Unity 2023.3 LTS
3. In Unity Hub, click "Add" and select this project folder
4. Open the project
5. Open `Assets/Scenes/Main.unity`

## Game Architecture

- **Single Scene**: All game states run in Main.unity
- **State Machine**: GameManager controls state transitions (Launch → CharacterSelect → Gameplay → Result → WinGame)
- **UI Panels**: Each screen is a CanvasGroup that gets toggled on/off
- **Data-Driven**: Characters and Planets defined as ScriptableObjects
- **Touch-First**: Optimized for mobile input (mouse support optional)

## Building for Android

1. File → Build Settings
2. Switch Platform to Android
3. Player Settings → Set Bundle Identifier: `com.DefaultCompany.YeetItSpaceEdition`
4. Player Settings → Minimum API Level: Android 5.1 (API 22)
5. Build Settings → Build or Build And Run

## Character Images

Three character portrait images are located in `Assets/Sprites/Characters/`:
- InShot_20260104_191914544.jpg
- InShot_20260104_191935495.jpg
- InShot_20260104_191958388.jpg

These should be configured in Unity with:
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Filter Mode: Point (no filter)
- Compression: None

## Development Notes

- Target resolution: 256×384 (pixel perfect)
- Target framerate: 60 FPS on mid-tier Android devices
- All sprites must use Point filtering for pixel-perfect rendering
- UI follows NES aesthetic (no gradients, glows, or modern effects)
- Mute toggle persists via PlayerPrefs

## Next Steps

1. Create core scripts (GameManager, UIController, etc.)
2. Set up ScriptableObject definitions (CharacterData, PlanetData)
3. Build UI panels for each game state
4. Implement physics and character traits
5. Add audio with persistent mute toggle
6. Implement achievement system
7. Test on Android device

## See CLAUDE.md for detailed development guidelines
