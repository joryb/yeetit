#!/bin/bash

# YeetItSpaceEdition - Android Build Script
# This script builds the game for Android using Unity command line

# Find Unity installation
UNITY_PATH="/usr/bin/unity-editor"  # Linux default
# OR try: which unity-editor

# Alternative paths (uncomment the one that matches your system):
# UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.10f1/Unity.app/Contents/MacOS/Unity"  # macOS
# UNITY_PATH="C:/Program Files/Unity/Hub/Editor/2022.3.10f1/Editor/Unity.exe"  # Windows

PROJECT_PATH="$(pwd)"
BUILD_PATH="$(pwd)/Builds/Android"

echo "═══════════════════════════════════════════════════════════"
echo "  Building YeetItSpaceEdition for Android"
echo "═══════════════════════════════════════════════════════════"
echo ""
echo "Project Path: $PROJECT_PATH"
echo "Build Path: $BUILD_PATH"
echo "Unity Path: $UNITY_PATH"
echo ""

# Create build directory
mkdir -p "$BUILD_PATH"

# Build the project
$UNITY_PATH \
    -quit \
    -batchmode \
    -nographics \
    -projectPath "$PROJECT_PATH" \
    -buildTarget Android \
    -executeMethod BuildScript.BuildAndroid \
    -logFile "$(pwd)/build_android.log"

BUILD_EXIT_CODE=$?

echo ""
if [ $BUILD_EXIT_CODE -eq 0 ]; then
    echo "✅ Build completed successfully!"
    echo "APK location: $BUILD_PATH/YeetItSpaceEdition.apk"
    echo ""
    echo "Install with: adb install $BUILD_PATH/YeetItSpaceEdition.apk"
else
    echo "❌ Build failed! Check build_android.log for details"
    echo "Log: $(pwd)/build_android.log"
fi

exit $BUILD_EXIT_CODE
