using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

namespace YeetItSpaceEdition.Editor
{
    public class BuildScript
    {
        private static string[] GetScenePaths()
        {
            return new string[]
            {
                "Assets/Scenes/Main.unity"
            };
        }

        [MenuItem("YeetIt/Build Android APK")]
        public static void BuildAndroid()
        {
            string buildPath = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Android", "YeetItSpaceEdition.apk");

            // Ensure directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(buildPath));

            // Configure build settings
            PlayerSettings.productName = "YeetItSpaceEdition";
            PlayerSettings.companyName = "YeetItDev";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.yeetitdev.yeetitspaceedition");

            // Android specific settings
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            Debug.Log($"Starting Android build...");
            Debug.Log($"Build path: {buildPath}");

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = GetScenePaths(),
                locationPathName = buildPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"✅ Android build succeeded! Size: {summary.totalSize} bytes");
                Debug.Log($"APK location: {buildPath}");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError("❌ Android build failed!");
            }
        }

        [MenuItem("YeetIt/Build WebGL")]
        public static void BuildWebGL()
        {
            string buildPath = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "WebGL");

            // Ensure directory exists
            Directory.CreateDirectory(buildPath);

            // Configure build settings
            PlayerSettings.productName = "YeetItSpaceEdition";
            PlayerSettings.companyName = "YeetItDev";

            // WebGL specific settings
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.memorySize = 256;

            Debug.Log($"Starting WebGL build...");
            Debug.Log($"Build path: {buildPath}");

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = GetScenePaths(),
                locationPathName = buildPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"✅ WebGL build succeeded! Size: {summary.totalSize} bytes");
                Debug.Log($"WebGL build location: {buildPath}");
                Debug.Log($"To test: Run 'python3 -m http.server 8000' and open http://localhost:8000/Builds/WebGL/");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError("❌ WebGL build failed!");
            }
        }

        [MenuItem("YeetIt/Build All Platforms")]
        public static void BuildAll()
        {
            Debug.Log("═══════════════════════════════════════════════════════════");
            Debug.Log("  Building YeetItSpaceEdition for All Platforms");
            Debug.Log("═══════════════════════════════════════════════════════════");

            Debug.Log("\n▶️ Building Android...\n");
            BuildAndroid();

            Debug.Log("\n▶️ Building WebGL...\n");
            BuildWebGL();

            Debug.Log("\n✅ All builds complete!");
        }
    }
}
