# ONE RULE - Quick Reference Guide

## 🚀 Fast Setup (15 Minutes)

### 1. Create Unity Project (3 min)
```
Unity Hub → New Project → 2D Template → "OneRuleReflex"
```

### 2. Copy Scripts (2 min)
```
Copy all .cs files to Assets/Scripts/ (maintain folder structure)
```

### 3. Install TextMeshPro (1 min)
```
Window → TextMeshPro → Import TMP Essential Resources
```

### 4. Create Game Objects (5 min)
```
Hierarchy → Create:
- GameManager (empty) + GameManager.cs + RuleManager.cs
- Player (2D Circle) + PlayerController.cs + Rigidbody2D + CircleCollider2D
- HazardSpawner (empty) + HazardSpawner.cs
- UICanvas (UI Canvas) + UIManager.cs
```

### 5. Create Hazard Prefab (2 min)
```
Create 2D Circle → Add HazardObject.cs → Tag "Hazard" → Drag to Prefabs/
```

### 6. Link References (2 min)
```
GameManager: Link Player, HazardSpawner, UICanvas
HazardSpawner: Link HazardPrefab
UIManager: Link all UI elements
```

### 7. Press Play!
```
Test in Unity Editor with mouse
```

---

## 🎮 Essential Unity Settings

### Player Settings (File → Build Settings → Player Settings)
```
Company Name: YourStudio
Product Name: One Rule Reflex
Package Name: com.yourstudio.onerulereflex
Default Orientation: Portrait
API Level: Minimum 24 (Android 7.0)
Scripting Backend: IL2CPP
Target Architectures: ARMv7 ✓, ARM64 ✓
```

### Quality Settings (Edit → Project Settings → Quality)
```
Default: Medium
VSync: Don't Sync
Anti Aliasing: Disabled
Shadows: Disable Shadows
```

---

## 🔧 Component Checklist

### GameManager GameObject:
- [x] GameManager.cs
- [x] RuleManager.cs
- [x] References: PlayerController, HazardSpawner, UIManager

### Player GameObject:
- [x] PlayerController.cs
- [x] Rigidbody2D (Gravity Scale = 0)
- [x] CircleCollider2D (Is Trigger = true)
- [x] SpriteRenderer (Circle)

### HazardSpawner GameObject:
- [x] HazardSpawner.cs
- [x] Reference: HazardPrefab

### HazardPrefab:
- [x] HazardObject.cs
- [x] CircleCollider2D (Is Trigger = true)
- [x] SpriteRenderer
- [x] Tag: "Hazard"

### UICanvas:
- [x] UIManager.cs
- [x] Canvas Scaler (1080x1920)
- [x] All UI panels created
- [x] All buttons linked

### Main Camera:
- [x] CameraShake.cs
- [x] Type: Orthographic
- [x] Size: 5

---

## 📱 Android Build (5 Minutes)

### Quick Build:
```
1. File → Build Settings → Android → Switch Platform (wait)
2. Player Settings → Configure (see above)
3. Add Open Scenes
4. Build → Save as "OneRuleReflex.apk"
5. Install on device via USB
```

### Test on Device:
```
adb install OneRuleReflex.apk
```

---

## 🎯 Key Script Locations

| Feature | File | Location |
|---------|------|----------|
| Game Loop | GameManager.cs | Scripts/Core/ |
| All Rules | Rule.cs | Scripts/Rules/ |
| Rule Selection | RuleManager.cs | Scripts/Rules/ |
| Player Movement | PlayerController.cs | Scripts/Player/ |
| Hazard Behavior | HazardObject.cs | Scripts/Hazards/ |
| Spawning Logic | HazardSpawner.cs | Scripts/Hazards/ |
| UI Control | UIManager.cs | Scripts/UI/ |
| Screen Shake | CameraShake.cs | Scripts/Utils/ |
| Particles | ParticleManager.cs | Scripts/Utils/ |
| Audio | AudioManager.cs | Scripts/Utils/ |

---

## 🐛 Troubleshooting

### Problem: Scripts won't compile
**Fix:** Check namespace is `OneRule.Core` in all files

### Problem: Touch input not working
**Fix:** Test with mouse in editor, deploy to actual device for touch

### Problem: UI not showing
**Fix:** Check Canvas Scaler, verify all panels are assigned in UIManager

### Problem: Hazards not spawning
**Fix:** Check HazardPrefab is assigned in HazardSpawner, verify tag is "Hazard"

### Problem: Rules not changing
**Fix:** Verify RuleManager is on GameManager object, check console for errors

### Problem: Build fails
**Fix:** Switch platform to Android, install Android Build Support in Unity Hub

### Problem: APK won't install
**Fix:** Enable "Install from Unknown Sources" on Android device

---

## ⚙️ Quick Tweaks

### Make Game Easier:
```csharp
// GameManager.cs
minRuleDuration = 10f;        // From 8
maxRuleDuration = 15f;        // From 12
gracePeriod = 5f;             // From 3

// HazardSpawner.cs
baseSpawnRate = 2f;           // From 1.5
maxActiveHazards = 10;        // From 15
```

### Make Game Harder:
```csharp
// GameManager.cs
minRuleDuration = 5f;         // From 8
maxRuleDuration = 8f;         // From 12
gracePeriod = 2f;             // From 3

// HazardSpawner.cs
baseSpawnRate = 1f;           // From 1.5
maxActiveHazards = 25;        // From 15
maxSpeed = 6f;                // From 4
```

### Change Colors:
```csharp
// HazardSpawner.GetRandomColor()
// Add/remove colors from array
```

### Add New Rule (Template):
```csharp
public class MyRule : Rule
{
    public MyRule()
    {
        RuleName = "RULE NAME";
        RuleDescription = "What to do";
        Category = RuleCategory.Movement;
        Difficulty = RuleDifficulty.Medium;
    }

    public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
    {
        return true; // Your logic here
    }
}

// Add to RuleManager.InitializeRules():
allRules.Add(new MyRule());
```

---

## 📊 Performance Monitoring

### In Unity Editor:
```
Window → Analysis → Profiler
Check:
- CPU Usage (should be < 16ms per frame for 60 FPS)
- Memory (should be < 150 MB)
- Rendering (batches should be < 50)
```

### On Android Device:
```
Build with "Development Build" checked
Use Unity Profiler connected via USB/WiFi
Monitor:
- Frame rate
- Battery drain
- Memory usage
```

---

## 🎨 Visual Customization

### Change Player Appearance:
```
Select Player → SpriteRenderer → Sprite (choose different shape)
PlayerController → Sprite Renderer (assign new renderer)
```

### Change Background:
```
Main Camera → Background Color
Or: Add background sprite in scene
```

### Modify Particles:
```
Create particle systems in Unity
Assign to PlayerController.deathParticles
Configure in Inspector
```

---

## 🔊 Adding Audio

### Required Audio Files:
- Background music (looping)
- Death sound effect
- Rule change sound
- Button click sound
- Countdown beep

### Implementation:
```
1. Import audio files to Assets/Audio/
2. Create AudioManager GameObject
3. Add AudioManager.cs component
4. Assign audio clips in Inspector
5. AudioManager will auto-play
```

---

## 📦 Build Variants

### Development Build (Testing):
```
✓ Development Build
✓ Script Debugging
Build → Install → Test
```

### Release Build (Publishing):
```
✗ Development Build
✓ Build App Bundle (Google Play)
Configure signing
Build → Upload to Play Console
```

---

## 🎯 Rule Category Breakdown

| Category | Count | Examples |
|----------|-------|----------|
| Color-Based | 15 | DON'T TOUCH RED, ONLY BLUE |
| Movement | 15 | STAY STILL, HORIZONTAL ONLY |
| Touch/Input | 10 | HOLD TO MOVE, NO TAPPING |
| Object Interaction | 12 | AVOID LARGEST, CIRCLES ONLY |
| Screen Effects | 8 | INVERTED, ROTATED 180° |
| **Total** | **60** | All fully implemented |

---

## 💡 Pro Tips

1. **Test frequently:** Press Play in Unity after every major change
2. **Use Debug.Log:** Add logging to track rule changes and validation
3. **Profile early:** Check performance before adding complex features
4. **Backup keystore:** CRITICAL - Store signing key in safe location
5. **Version control:** Use Git to track changes
6. **Test on real device:** Emulators don't accurately represent performance
7. **Start simple:** Get core loop working before adding juice
8. **Iterate fast:** Quick build → test → adjust cycles

---

## 📞 Help Resources

- Full setup: [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md)
- Android build: [ANDROID_BUILD_GUIDE.md](ANDROID_BUILD_GUIDE.md)
- Complete docs: [README.md](README.md)
- Unity docs: https://docs.unity3d.com
- Unity forums: https://forum.unity.com

---

**Get building! 🚀**
