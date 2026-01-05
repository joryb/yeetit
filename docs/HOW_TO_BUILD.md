# How to Build YeetItSpaceEdition

There are **3 ways** to build this game. Choose the one that works best for you:

---

## Method 1: Unity Editor GUI (Easiest - RECOMMENDED) ⭐

This is the simplest method and works on all platforms.

### Step 1: Open Project in Unity

1. Open **Unity Hub**
2. Click **Add** → Navigate to this folder (`/home/jb/apps/yeetit`)
3. Click **Open**
4. Wait for Unity to import everything (first time takes 2-3 minutes)

### Step 2: Auto-Setup the Scene

In Unity menu bar:
```
YeetIt → Setup Everything (Complete Scene)
```

This creates all UI panels and GameObjects automatically in about 10 seconds.

### Step 3: Build Android APK

1. **File → Build Settings**
2. Click **Add Open Scenes** (adds Main.unity)
3. Select **Android**
4. Click **Switch Platform** (wait for it to finish)
5. Click **Build**
6. Choose where to save the APK (e.g., `Builds/Android/YeetIt.apk`)
7. Wait for build to complete

**Done!** Your APK is ready to install.

### Step 3 Alternative: Build WebGL

1. **File → Build Settings**
2. Click **Add Open Scenes**
3. Select **WebGL**
4. Click **Switch Platform** (wait for it to finish)
5. Click **Build**
6. Choose folder (e.g., `Builds/WebGL`)
7. Wait for build to complete

To test WebGL build:
```bash
cd Builds/WebGL
python3 -m http.server 8000
# Open browser to: http://localhost:8000
```

---

## Method 2: Unity Menu Commands (In Unity Editor)

Once the project is open in Unity, you can use the built-in menu commands:

### Build Android
```
YeetIt → Build Android APK
```

### Build WebGL
```
YeetIt → Build WebGL
```

### Build Both
```
YeetIt → Build All Platforms
```

These commands:
- Automatically configure build settings
- Create the Builds folder
- Build to `Builds/Android/` or `Builds/WebGL/`
- Show progress in Unity Console

---

## Method 3: Command Line Build Scripts

If you want to automate builds without opening Unity Editor:

### Prerequisites

1. Unity Editor must be installed (not just Unity Hub)
2. Know your Unity installation path
3. Edit the build scripts to set the correct Unity path

### Edit the Script

Open `build_android.sh` or `build_webgl.sh` and set your Unity path:

**Linux:**
```bash
UNITY_PATH="/usr/bin/unity-editor"
```

**macOS:**
```bash
UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.10f1/Unity.app/Contents/MacOS/Unity"
```

**Windows (Git Bash):**
```bash
UNITY_PATH="C:/Program Files/Unity/Hub/Editor/2022.3.10f1/Editor/Unity.exe"
```

### Run the Build

**Android:**
```bash
./build_android.sh
```

**WebGL:**
```bash
./build_webgl.sh
```

The scripts will:
- Build the project in batch mode
- Create `Builds/Android/` or `Builds/WebGL/`
- Generate a log file (`build_android.log` or `build_webgl.log`)
- Exit with success/failure status

---

## Finding Your Unity Installation

### Linux
```bash
which unity-editor
# OR
ls /usr/bin/unity-editor
# OR (from Unity Hub)
ls ~/.config/UnityHub/editors/
```

### macOS
```bash
ls /Applications/Unity/Hub/Editor/
# Look for version folders like: 2022.3.10f1/
```

### Windows
```
C:\Program Files\Unity\Hub\Editor\2022.3.10f1\Editor\Unity.exe
```

---

## Build Output Locations

After building, you'll find:

**Android APK:**
```
Builds/Android/YeetItSpaceEdition.apk
```

**WebGL:**
```
Builds/WebGL/
├── Build/
├── TemplateData/
└── index.html
```

---

## Installing the Android APK

### On Device via USB

1. Enable **Developer Options** on your Android device
2. Enable **USB Debugging**
3. Connect device to computer via USB
4. Install with ADB:

```bash
adb install Builds/Android/YeetItSpaceEdition.apk
```

### On Device via File Transfer

1. Copy the APK to your device
2. Open the APK file on your device
3. Allow installation from unknown sources if prompted
4. Install

---

## Testing WebGL Build

After building for WebGL:

```bash
cd Builds/WebGL
python3 -m http.server 8000
```

Then open your browser to:
```
http://localhost:8000
```

The game will load and you can play with mouse controls.

---

## Build Settings Reference

These are automatically configured by the build scripts, but here's what they do:

### Android
- **Package Name:** com.yeetitdev.yeetitspaceedition
- **Min API Level:** Android 5.1 (API 22)
- **Target API:** Auto (latest)
- **Scripting Backend:** IL2CPP (for ARM64)

### WebGL
- **Compression:** Gzip
- **Memory Size:** 256 MB
- **Template:** Default

---

## Troubleshooting

### "Unity not found" when running scripts

Edit the script and set the correct `UNITY_PATH` for your system.

### "No scenes in build"

The build scripts automatically add `Assets/Scenes/Main.unity`. If this fails:
1. Open Unity Editor
2. File → Build Settings
3. Click "Add Open Scenes"
4. Try building again

### "Android SDK not found"

1. Open Unity Hub
2. Installs → Android Build Support
3. Make sure Android SDK & NDK are installed

### "WebGL build support not installed"

1. Open Unity Hub
2. Installs → Click the gear icon on your Unity version
3. Add Modules → Check "WebGL Build Support"
4. Apply

### Build fails with errors

Check the log file:
- `build_android.log` for Android builds
- `build_webgl.log` for WebGL builds

Or check Unity Console if building from Editor.

---

## Build Times (Approximate)

First build is slowest, subsequent builds are faster:

| Platform | First Build | Subsequent |
|----------|-------------|------------|
| Android | 5-10 min | 2-3 min |
| WebGL | 10-15 min | 3-5 min |

---

## File Sizes (Approximate)

| Platform | Size |
|----------|------|
| Android APK | 25-35 MB |
| WebGL (uncompressed) | 15-20 MB |
| WebGL (gzipped) | 5-8 MB |

---

## Recommended: Method 1 (Unity Editor GUI)

For first-time building, I **strongly recommend Method 1** because:
- ✅ You can see the build progress
- ✅ Unity automatically handles dependencies
- ✅ Easy to fix any issues that come up
- ✅ Can test the game in editor before building
- ✅ Build settings GUI is straightforward

Once you're comfortable, you can use Method 2 or 3 for faster iteration.

---

## Next Steps After Building

### Android
1. Install APK on device
2. Test touch controls
3. Check performance (should be 60 FPS)
4. Test all game features
5. If good → Submit to Google Play Store

### WebGL
1. Test locally with http.server
2. Upload to hosting (itch.io, GitHub Pages, etc.)
3. Share the link!

---

## Questions?

- Check `QUICK_START.md` for project setup
- Check `UNITY_SETUP.md` for detailed Unity configuration
- Check `BUILD_STATUS.md` for project status
- Check Unity Console for build errors
