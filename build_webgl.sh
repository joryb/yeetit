#!/bin/bash

# YeetItSpaceEdition - WebGL Build Script
# This script builds the game for WebGL using Unity command line

# Find Unity installation
UNITY_PATH="/usr/bin/unity-editor"  # Linux default

# Alternative paths (uncomment the one that matches your system):
# UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.10f1/Unity.app/Contents/MacOS/Unity"  # macOS
# UNITY_PATH="C:/Program Files/Unity/Hub/Editor/2022.3.10f1/Editor/Unity.exe"  # Windows

PROJECT_PATH="$(pwd)"
BUILD_PATH="$(pwd)/Builds/WebGL"

echo "═══════════════════════════════════════════════════════════"
echo "  Building YeetItSpaceEdition for WebGL"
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
    -buildTarget WebGL \
    -executeMethod BuildScript.BuildWebGL \
    -logFile "$(pwd)/build_webgl.log"

BUILD_EXIT_CODE=$?

echo ""
if [ $BUILD_EXIT_CODE -eq 0 ]; then
    echo "✅ Build completed successfully!"
    echo "WebGL build location: $BUILD_PATH"
    echo ""
    echo "To test locally, run: python3 -m http.server 8000"
    echo "Then open: http://localhost:8000/Builds/WebGL/"
else
    echo "❌ Build failed! Check build_webgl.log for details"
    echo "Log: $(pwd)/build_webgl.log"
fi

exit $BUILD_EXIT_CODE
