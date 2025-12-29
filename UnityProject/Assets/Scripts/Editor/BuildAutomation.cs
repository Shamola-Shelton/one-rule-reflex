using UnityEditor;
using UnityEngine;
using System;

namespace OneRule.Editor
{
    /// <summary>
    /// Build automation script for ONE RULE
    /// Place in Assets/Scripts/Editor/ folder
    /// </summary>
    public class BuildAutomation
    {
        // Build paths
        private static readonly string AndroidBuildPath = "Builds/Android/";
        private static readonly string APKFileName = "OneRuleReflex.apk";
        private static readonly string AABFileName = "OneRuleReflex.aab";

        // Build menu items
        [MenuItem("ONE RULE/Build Android APK (Development)")]
        public static void BuildAndroidDevelopment()
        {
            BuildAndroid(true, false);
        }

        [MenuItem("ONE RULE/Build Android APK (Release)")]
        public static void BuildAndroidRelease()
        {
            BuildAndroid(false, false);
        }

        [MenuItem("ONE RULE/Build Android AAB (Google Play)")]
        public static void BuildAndroidAAB()
        {
            BuildAndroid(false, true);
        }

        [MenuItem("ONE RULE/Build and Run on Device")]
        public static void BuildAndRun()
        {
            BuildAndroid(true, false, true);
        }

        // Main build function
        private static void BuildAndroid(bool development, bool buildAAB, bool runOnDevice = false)
        {
            // Validate scenes
            string[] scenes = GetScenePaths();
            if (scenes.Length == 0)
            {
                Debug.LogError("No scenes found! Add scenes to build settings.");
                return;
            }

            // Configure build options
            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildAAB
                    ? AndroidBuildPath + AABFileName
                    : AndroidBuildPath + APKFileName,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            // Set development build
            if (development)
            {
                buildOptions.options |= BuildOptions.Development;
                buildOptions.options |= BuildOptions.AllowDebugging;
            }

            // Auto-run on device
            if (runOnDevice)
            {
                buildOptions.options |= BuildOptions.AutoRunPlayer;
            }

            // Configure AAB vs APK
            EditorUserBuildSettings.buildAppBundle = buildAAB;

            // Log build start
            Debug.Log($"Starting {(buildAAB ? "AAB" : "APK")} build...");
            Debug.Log($"Development: {development}");
            Debug.Log($"Path: {buildOptions.locationPathName}");

            // Perform build
            try
            {
                UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
                UnityEditor.Build.Reporting.BuildSummary summary = report.summary;

                if (summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
                {
                    Debug.Log($"✓ Build succeeded! Size: {summary.totalSize / (1024 * 1024)}MB");
                    Debug.Log($"✓ Output: {summary.outputPath}");

                    // Open build folder
                    EditorUtility.RevealInFinder(summary.outputPath);
                }
                else
                {
                    Debug.LogError($"✗ Build failed with {summary.totalErrors} errors");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Build exception: {e.Message}");
            }
        }

        // Get scene paths from build settings
        private static string[] GetScenePaths()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            string[] scenePaths = new string[scenes.Length];

            for (int i = 0; i < scenes.Length; i++)
            {
                scenePaths[i] = scenes[i].path;
            }

            return scenePaths;
        }

        // Quick settings configuration
        [MenuItem("ONE RULE/Configure Build Settings")]
        public static void ConfigureBuildSettings()
        {
            // Switch to Android platform
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                Debug.Log("Switching to Android platform...");
                EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Android,
                    BuildTarget.Android
                );
            }

            // Set recommended settings
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

            // Orientation
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Status bar
            PlayerSettings.Android.showActivityIndicatorOnLoading = AndroidShowActivityIndicatorOnLoading.DontShow;

            // Graphics
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new UnityEngine.Rendering.GraphicsDeviceType[] {
                UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
            });

            PlayerSettings.Android.blitType = AndroidBlitType.Auto;
            PlayerSettings.MTRendering = true;

            Debug.Log("✓ Android build settings configured!");
        }

        // Validate project setup
        [MenuItem("ONE RULE/Validate Project Setup")]
        public static void ValidateProjectSetup()
        {
            bool isValid = true;
            Debug.Log("=== ONE RULE Project Validation ===");

            // Check scenes
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Debug.LogError("✗ No scenes in build settings!");
                isValid = false;
            }
            else
            {
                Debug.Log($"✓ {EditorBuildSettings.scenes.Length} scene(s) in build");
            }

            // Check for GameManager
            GameObject gameManager = GameObject.Find("GameManager");
            if (gameManager == null)
            {
                Debug.LogWarning("⚠ GameManager not found in scene");
                isValid = false;
            }
            else
            {
                if (gameManager.GetComponent<GameManager>() == null)
                {
                    Debug.LogError("✗ GameManager script missing!");
                    isValid = false;
                }
                else
                {
                    Debug.Log("✓ GameManager found");
                }
            }

            // Check for Player
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("⚠ Player not found in scene");
                isValid = false;
            }
            else
            {
                Debug.Log("✓ Player found");
            }

            // Check for UI Canvas
            GameObject canvas = GameObject.Find("UICanvas");
            if (canvas == null)
            {
                Debug.LogWarning("⚠ UICanvas not found in scene");
                isValid = false;
            }
            else
            {
                Debug.Log("✓ UICanvas found");
            }

            // Check for Hazard Spawner
            GameObject spawner = GameObject.Find("HazardSpawner");
            if (spawner == null)
            {
                Debug.LogWarning("⚠ HazardSpawner not found in scene");
                isValid = false;
            }
            else
            {
                Debug.Log("✓ HazardSpawner found");
            }

            // Check platform
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                Debug.LogWarning("⚠ Build target is not Android");
            }
            else
            {
                Debug.Log("✓ Android build target active");
            }

            // Summary
            Debug.Log("=================================");
            if (isValid)
            {
                Debug.Log("✓ Project setup looks good!");
            }
            else
            {
                Debug.LogWarning("⚠ Some issues found. Check messages above.");
            }
        }

        // Increment version
        [MenuItem("ONE RULE/Increment Version")]
        public static void IncrementVersion()
        {
            // Increment bundle version code
            int currentCode = PlayerSettings.Android.bundleVersionCode;
            PlayerSettings.Android.bundleVersionCode = currentCode + 1;

            // Parse and increment version string
            string currentVersion = PlayerSettings.bundleVersion;
            string[] parts = currentVersion.Split('.');

            if (parts.Length == 3)
            {
                int patch = int.Parse(parts[2]);
                patch++;
                PlayerSettings.bundleVersion = $"{parts[0]}.{parts[1]}.{patch}";
            }

            Debug.Log($"✓ Version incremented to {PlayerSettings.bundleVersion} (Code: {PlayerSettings.Android.bundleVersionCode})");
        }

        // Quick package name setup
        [MenuItem("ONE RULE/Set Package Name")]
        public static void SetPackageName()
        {
            string packageName = EditorUtility.DisplayDialogComplex(
                "Set Package Name",
                "Enter package name (e.g., com.yourstudio.onerulereflex)",
                "OK", "Cancel", ""
            ) == 0 ? "com.yourstudio.onerulereflex" : PlayerSettings.applicationIdentifier;

            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, packageName);
            Debug.Log($"✓ Package name set to: {packageName}");
        }

        // Clean builds folder
        [MenuItem("ONE RULE/Clean Builds Folder")]
        public static void CleanBuildsFolder()
        {
            if (System.IO.Directory.Exists(AndroidBuildPath))
            {
                System.IO.Directory.Delete(AndroidBuildPath, true);
                Debug.Log("✓ Builds folder cleaned");
            }
            else
            {
                Debug.Log("Builds folder doesn't exist");
            }
        }
    }
}
