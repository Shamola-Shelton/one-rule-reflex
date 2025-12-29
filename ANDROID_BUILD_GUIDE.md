# Android Build & Deployment Guide

## Prerequisites
- Unity project setup complete (see UNITY_SETUP_GUIDE.md)
- Android Studio installed
- Android device or emulator for testing

## Part 1: Unity Android Build Configuration

### Step 1: Switch Platform to Android

1. Go to **File → Build Settings**
2. Select **Android** from Platform list
3. Click **Switch Platform** (this may take a few minutes)
4. Wait for Unity to re-import assets

### Step 2: Configure Player Settings

1. In Build Settings window, click **Player Settings**
2. Configure the following:

**Company & Product:**
- Company Name: `YourStudioName`
- Product Name: `One Rule Reflex`

**Icon:**
- Default Icon: Create/import a 512x512 icon image
- Adaptive Icons: Create separate foreground/background if needed

**Resolution and Presentation:**
- Default Orientation: **Portrait**
- Allowed Orientations for Auto Rotation: **Portrait only**
- Status Bar Hidden: **Checked**
- Render Outside Safe Area: **Checked**

**Other Settings:**

**Identification:**
- Package Name: `com.yourstudio.onerulereflex`
  - Use lowercase, no spaces
  - Format: com.companyname.gamename
- Version: `1.0.0`
- Bundle Version Code: `1`
- Minimum API Level: **Android 7.0 'Nougat' (API level 24)**
- Target API Level: **Automatic (highest installed)**

**Configuration:**
- Scripting Backend: **IL2CPP** (better performance)
- API Compatibility Level: **.NET Standard 2.1**
- Target Architectures:
  - ✓ ARMv7 (for older devices)
  - ✓ ARM64 (required for Google Play)
  - ✗ x86 (optional, for some emulators)

**Optimization:**
- Managed Stripping Level: **Medium**
- Vertex Compression: Use defaults
- Optimize Mesh Data: **Checked**

**Graphics:**
- Graphics API: **OpenGLES3** (remove Vulkan if present)
- Multithreaded Rendering: **Checked**

### Step 3: Configure Quality Settings

1. Go to **Edit → Project Settings → Quality**
2. Select **Medium** as default quality for Android
3. Adjust settings:
   - VSync Count: **Don't Sync**
   - Anti Aliasing: **Disabled** or **2x** (for performance)
   - Shadows: **Disable Shadows** (not needed for this game)
   - Texture Quality: **Full Res**

### Step 4: Input System Configuration

1. Go to **Edit → Project Settings → Player → Other Settings**
2. Active Input Handling: **Input Manager (Old)** or **Both**
   - The game uses legacy Input for touch

### Step 5: Build the APK

1. Return to **File → Build Settings**
2. Click **Add Open Scenes** to add your MainScene
3. **Build System:**
   - Select **Gradle**
4. **Build:**
   - For testing: Check **Development Build**
   - For release: Uncheck Development Build
5. Click **Build**
6. Choose output location (e.g., `Builds/Android/`)
7. Name: `OneRuleReflex.apk`
8. Wait for build to complete (5-15 minutes first time)

## Part 2: Testing APK on Android Device

### Method 1: Direct Install via USB

1. Enable **Developer Options** on Android device:
   - Go to Settings → About Phone
   - Tap "Build Number" 7 times
   - Go back to Settings → Developer Options
   - Enable **USB Debugging**

2. Connect device via USB
3. In File Explorer, navigate to your APK
4. Use ADB to install:
   ```bash
   adb install OneRuleReflex.apk
   ```
   Or simply drag APK to device and install

### Method 2: Build and Run from Unity

1. Connect Android device via USB
2. In Unity: **File → Build Settings**
3. Click **Build And Run**
4. Unity will build and automatically install on device

### Method 3: Transfer APK

1. Email APK to yourself
2. Download on Android device
3. Open file and install (may need to enable "Install from Unknown Sources")

## Part 3: Android Studio Integration (Optional)

If you want to modify Android-specific code or add features:

### Export Gradle Project:

1. In Unity Build Settings
2. Check **Export Project** instead of Build
3. Click Export
4. Choose output folder

### Open in Android Studio:

1. Open Android Studio
2. File → Open
3. Navigate to exported project folder
4. Wait for Gradle sync
5. You can now modify:
   - AndroidManifest.xml
   - Add Android plugins
   - Customize splash screen
   - Add permissions

### Build from Android Studio:

1. Build → Build Bundle(s) / APK(s) → Build APK(s)
2. Find APK in `app/build/outputs/apk/`

## Part 4: Customizing Android Manifest

Create a custom manifest at `Assets/Plugins/Android/AndroidManifest.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<manifest
    xmlns:android="http://schemas.android.com/apk/res/android"
    package="com.yourstudio.onerulereflex"
    android:versionCode="1"
    android:versionName="1.0">

    <supports-screens
        android:smallScreens="true"
        android:normalScreens="true"
        android:largeScreens="true"
        android:xlargeScreens="true"
        android:anyDensity="true"/>

    <uses-permission android:name="android.permission.INTERNET"/>
    <uses-permission android:name="android.permission.VIBRATE"/>

    <application
        android:theme="@style/UnityThemeSelector"
        android:icon="@mipmap/app_icon"
        android:label="@string/app_name"
        android:isGame="true"
        android:allowBackup="false">

        <activity android:name="com.unity3d.player.UnityPlayerActivity"
            android:configChanges="mcc|mnc|locale|touchscreen|keyboard|keyboardHidden|navigation|orientation|screenLayout|uiMode|screenSize|smallestScreenSize|fontScale|layoutDirection|density"
            android:screenOrientation="portrait"
            android:launchMode="singleTask">
            <intent-filter>
                <action android:name="android.intent.action.MAIN" />
                <category android:name="android.intent.category.LAUNCHER" />
            </intent-filter>
        </activity>
    </application>
</manifest>
```

## Part 5: Optimizations for Android

### Performance Optimizations:

1. **Reduce Draw Calls:**
   - Use sprite atlases
   - Batch similar objects

2. **Object Pooling:**
   - Already implemented in HazardSpawner
   - Reuses objects instead of instantiating

3. **Frame Rate:**
   - Set target frame rate in GameManager:
   ```csharp
   Application.targetFrameRate = 60;
   ```

4. **Reduce Particle Effects:**
   - Limit max particles
   - Use simpler particle systems

5. **Audio:**
   - Compress audio files
   - Use OGG format for music
   - Use WAV for short SFX

### Battery Optimization:

```csharp
// In GameManager.cs Start()
Screen.sleepTimeout = SleepTimeout.NeverSleep; // During gameplay
// Reset when paused:
// Screen.sleepTimeout = SleepTimeout.SystemSetting;
```

## Part 6: Creating App Bundle for Google Play

### Build App Bundle (.aab):

1. File → Build Settings
2. Build App Bundle (Google Play): **Checked**
3. Click Build
4. Output: `OneRuleReflex.aab`

### Sign the App Bundle:

1. Go to **Publish Settings** in Player Settings
2. Keystore Manager → Create New:
   - **Keystore Path:** Choose location
   - **Keystore Password:** Create strong password
   - **Key Alias:** `onerulereflex`
   - **Key Password:** Create password
3. Save keystore file safely (backup!)
4. Build signed app bundle

### Upload to Google Play Console:

1. Create developer account ($25 one-time fee)
2. Create New App
3. Upload .aab file
4. Fill in store listing
5. Set content rating
6. Upload screenshots/videos
7. Submit for review

## Part 7: Testing Checklist

Before publishing, test:

- ✓ Touch controls responsive
- ✓ All 60 rules working
- ✓ Death screen displays correctly
- ✓ Restart works
- ✓ Score counts properly
- ✓ No crashes on rule changes
- ✓ Performance smooth (60 FPS)
- ✓ Portrait orientation locked
- ✓ Audio plays correctly
- ✓ Pause/resume works
- ✓ Back button behavior
- ✓ Multiple sessions work
- ✓ Memory doesn't leak (play 50+ sessions)

## Part 8: Common Android Issues & Fixes

**Issue: Touch not working**
- Solution: Check Input.touchCount in PlayerController
- Ensure Canvas has GraphicRaycaster component

**Issue: Low FPS**
- Disable shadows completely
- Reduce max hazards
- Simplify particle effects
- Use IL2CPP backend

**Issue: App crashes on startup**
- Check logcat: `adb logcat -s Unity`
- Usually missing permissions or wrong API level

**Issue: UI elements misaligned**
- Check Canvas Scaler settings
- Use SafeArea component for notched devices

**Issue: Audio crackling**
- Lower audio quality/sample rate
- Use compressed formats

## Part 9: Analytics & Monetization (Future)

Once core game works:

### Add Unity Ads:

1. Window → Package Manager
2. Install "Advertisements" package
3. Implement rewarded ads for continues
4. Interstitial ads between sessions

### Add Unity Analytics:

1. Window → Package Manager
2. Install "Analytics" package
3. Track:
   - Session length
   - Rules survived
   - Death reasons
   - Retention rate

### In-App Purchases (optional):

- Remove ads
- Unlock skins
- Double score multiplier

## Part 10: Build Commands Reference

### Using Unity Command Line:

```bash
# Build APK via command line
/path/to/Unity -quit -batchmode -buildTarget Android -executeMethod BuildScript.PerformBuild

# Build with specific settings
/path/to/Unity -quit -batchmode -projectPath /path/to/project -buildTarget Android -executeMethod BuildScript.PerformBuild
```

Create `Assets/Editor/BuildScript.cs`:

```csharp
using UnityEditor;
using UnityEngine;

public class BuildScript
{
    static void PerformBuild()
    {
        string[] scenes = { "Assets/Scenes/MainScene.unity" };

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = scenes;
        buildPlayerOptions.locationPathName = "Builds/Android/OneRuleReflex.apk";
        buildPlayerOptions.target = BuildTarget.Android;
        buildPlayerOptions.options = BuildOptions.None;

        BuildPipeline.BuildPlayer(buildPlayerOptions);
    }
}
```

## Support & Resources

- Unity Android Documentation: https://docs.unity3d.com/Manual/android.html
- Android Developer Guide: https://developer.android.com/
- Unity Forums: https://forum.unity.com/

---

**Ready to Deploy!** 🚀

Your game is now ready for Android. Follow Google Play Store guidelines for publishing.
