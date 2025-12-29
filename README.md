# ONE RULE - Reflex Survival Game

**A brutally simple, endlessly addictive hyper-casual survival game built in Unity C#**

## 🎮 Game Overview

Every round, obey ONE active rule—or die instantly. Rules change dynamically every 8–12 seconds, forcing split-second adaptation. No levels, no story—just pure reflex chaos.

### Key Features
- ✨ **60 Unique Rules** across 6 categories
- 🎯 **Dynamic Rule Switching** every 8-12 seconds
- 💀 **Instant Death** on rule violation
- 📱 **Mobile-Optimized** touch controls
- ⚡ **Hyper-Casual** gameplay (45-120 second sessions)
- 🎨 **Minimalist** aesthetic with juicy effects
- ♾️ **Endless** procedurally-generated content

## 📁 Project Structure

```
ONE-RULE-REFLEX/
├── OneRuleReflex/
│   └── Scripts/
│       ├── Core/
│       │   ├── GameManager.cs          # Main game loop & state management
│       │   └── RuleManager.cs          # Rule selection & management
│       ├── Rules/
│       │   └── Rule.cs                 # 60 rule implementations
│       ├── Player/
│       │   └── PlayerController.cs     # Touch controls & movement
│       ├── Hazards/
│       │   ├── HazardObject.cs         # Hazard behavior
│       │   └── HazardSpawner.cs        # Object pooling & spawning
│       ├── UI/
│       │   └── UIManager.cs            # All UI management
│       └── Utils/
│           ├── CameraShake.cs          # Screen shake effects
│           ├── ParticleManager.cs      # Particle effects
│           └── AudioManager.cs         # Sound management
├── UNITY_SETUP_GUIDE.md                # Step-by-step Unity setup
├── ANDROID_BUILD_GUIDE.md              # Android build & deployment
└── README.md                           # This file
```

## 🚀 Quick Start

### Prerequisites
- Unity 2021.3 LTS or newer
- Android Build Support (for mobile deployment)
- Basic understanding of Unity Editor

### Setup Steps

1. **Create Unity Project:**
   ```
   - Open Unity Hub
   - Create New 2D Project
   - Name: "OneRuleReflex"
   ```

2. **Import Scripts:**
   - Follow detailed instructions in [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md)

3. **Build for Android:**
   - Follow instructions in [ANDROID_BUILD_GUIDE.md](ANDROID_BUILD_GUIDE.md)

## 🎯 Rule Categories

### 1. Color-Based Rules (15 rules)
- Don't touch specific colors
- Only touch safe colors
- Brightness-based avoidance
- Color matching challenges

**Examples:**
- `DON'T TOUCH RED`
- `ONLY TOUCH BLUE`
- `AVOID BRIGHT COLORS`
- `MATCH YOUR COLOR`

### 2. Movement-Based Rules (15 rules)
- Directional restrictions
- Speed requirements
- Position constraints

**Examples:**
- `STAY STILL`
- `KEEP MOVING`
- `HORIZONTAL ONLY`
- `STAY CENTER`

### 3. Touch/Input Rules (10 rules)
- Touch pattern requirements
- Timing challenges
- Input restrictions

**Examples:**
- `HOLD TO MOVE`
- `RELEASE TO MOVE`
- `NO TAPPING`
- `RHYTHM TAP`

### 4. Object Interaction Rules (12 rules)
- Shape-based avoidance
- Size-based targeting
- Movement-based selection

**Examples:**
- `AVOID LARGEST`
- `CIRCLES ONLY`
- `AVOID MOVING`
- `TOUCH SLOW OBJECTS`

### 5. Screen Effect Rules (8 rules)
- Visual transformations
- Camera manipulations

**Examples:**
- `INVERTED CONTROLS`
- `ROTATED 180°`
- `ZOOMED IN`
- `GRAYSCALE`

## 🎮 Gameplay Mechanics

### Core Loop
```
1. Rule displays (3-4 second grace period)
2. Player controls avatar (drag to move)
3. Hazards spawn procedurally
4. Rule validates every frame
5. Rule switches after 8-12 seconds
6. Difficulty increases (faster spawns, shorter duration)
7. Break rule once → Death
8. Death screen → One-tap restart
```

### Player Controls
- **Primary:** Single-finger drag/swipe to move
- **Platform:** Mobile-optimized touch input
- **Fallback:** Mouse input for Unity Editor testing

### Hazard System
- **Shapes:** Circle, Square, Triangle
- **Movement Patterns:** Static, Linear, Circular, Bouncing, Zigzag, Random
- **Spawning:** Edge-of-screen with procedural variation
- **Pooling:** 30-object pool for performance

### Difficulty Scaling
- **Rule Duration:** Decreases by 5% per rule survived
- **Spawn Rate:** Increases gradually
- **Max Hazards:** Scales from 15 to 30
- **Hazard Speed:** Increases slightly over time

## 🏗️ Architecture Overview

### GameManager.cs
**Responsibilities:**
- Game state management (Menu, Playing, Grace, Dead, Paused)
- Rule timing and transitions
- Score tracking
- Difficulty progression

**Key Methods:**
```csharp
StartGame()           // Initialize new session
SwitchToNextRule()    // Change active rule
PlayerDied()          // Handle death state
ValidateRule()        // Check rule compliance
```

### Rule.cs
**Pattern:** Abstract base class with 60 implementations

**Core Methods:**
```csharp
OnRuleStart()         // Setup when rule activates
OnRuleEnd()           // Cleanup when rule ends
ValidateRule()        // Check player compliance
```

**Example Rule:**
```csharp
public class DontTouchColorRule : Rule
{
    private Color forbiddenColor;

    public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
    {
        return !player.IsTouchingColor(forbiddenColor);
    }
}
```

### PlayerController.cs
**Capabilities:**
- Touch input handling
- Smooth movement with constraints
- Collision detection
- Movement restriction modes
- Control inversions

**Query Methods for Rules:**
```csharp
IsTouchingColor(Color)
GetTouchedObjectShape()
IsTouchingMovingObject()
GetCurrentSpeed()
GetMovementDirection()
```

### HazardSpawner.cs
**Features:**
- Object pooling (30+ hazards)
- Procedural spawning from edges
- Difficulty scaling
- Safe zone management

## 🎨 Visual Design

### Minimalist Aesthetic
- Simple geometric shapes (circles, squares, triangles)
- Bold solid colors
- Dark background (#0A0A0A)
- High contrast for clarity

### "Juice" Effects
- **Screen Shake:** On death (0.3s, 0.5 magnitude)
- **Death Particles:** Color-matched explosion
- **Rule Transition:** Flash/fade animations
- **Trail Particles:** Player movement trail

### UI Design
- Large, bold text (TMP)
- High contrast colors
- Minimalist HUD (score, rule, timer)
- Quick-restart death screen

## 📊 Performance Targets

### Mobile Performance
- **FPS:** Solid 60 FPS on mid-range Android (2019+)
- **Memory:** < 150 MB RAM usage
- **Battery:** Optimized for extended play
- **APK Size:** < 50 MB

### Optimizations Applied
✓ Object pooling for hazards
✓ No shadows or complex lighting
✓ Sprite atlasing
✓ Minimal draw calls
✓ IL2CPP compilation
✓ Managed code stripping

## 🔧 Customization Guide

### Adding New Rules

1. Create new rule class in `Rule.cs`:
```csharp
public class MyNewRule : Rule
{
    public MyNewRule()
    {
        RuleName = "MY RULE";
        RuleDescription = "Do something specific";
        Category = RuleCategory.Movement;
        Difficulty = RuleDifficulty.Medium;
    }

    public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
    {
        // Return true if rule obeyed, false if broken
        return true;
    }
}
```

2. Add to `RuleManager.InitializeRules()`:
```csharp
allRules.Add(new MyNewRule());
```

### Adjusting Difficulty

In `GameManager.cs`:
```csharp
[SerializeField] private float minRuleDuration = 8f;      // Increase for easier
[SerializeField] private float maxRuleDuration = 12f;     // Increase for easier
[SerializeField] private float gracePeriod = 3f;          // Increase for easier
[SerializeField] private float difficultyScaleRate = 0.95f; // Higher = slower scaling
```

In `HazardSpawner.cs`:
```csharp
[SerializeField] private float baseSpawnRate = 1.5f;      // Increase for easier
[SerializeField] private int maxActiveHazards = 15;       // Decrease for easier
[SerializeField] private float maxSpeed = 4f;             // Decrease for easier
```

### Changing Visual Style

- **Colors:** Edit color arrays in `HazardSpawner.GetRandomColor()`
- **Shapes:** Add new sprites and update `HazardObject.HazardShape` enum
- **Particles:** Configure particle systems in Unity Editor
- **UI Fonts:** Replace TextMeshPro fonts in UI elements

## 🧪 Testing Checklist

### Functional Tests
- [ ] All 60 rules trigger correctly
- [ ] Grace period displays properly
- [ ] Death detection is accurate
- [ ] Restart resets all state
- [ ] Score increments correctly
- [ ] UI updates in real-time

### Performance Tests
- [ ] 60 FPS maintained with 30 hazards
- [ ] No memory leaks after 100 sessions
- [ ] Touch input responsive (< 16ms latency)
- [ ] Rule changes are smooth

### Mobile-Specific Tests
- [ ] Touch controls work on actual device
- [ ] Portrait orientation locked
- [ ] No UI overlap on notched screens
- [ ] Battery drain acceptable
- [ ] Works offline

## 📱 Android Studio Integration

### Exporting Gradle Project

When you need custom Android features:

1. Unity: Build Settings → Export Project
2. Open in Android Studio
3. Modify `AndroidManifest.xml`
4. Add custom Java/Kotlin code
5. Build APK from Android Studio

### Common Android Customizations

**Add Vibration:**
```csharp
// In PlayerController.TriggerDeathEffect()
Handheld.Vibrate();
```

**Prevent Screen Sleep:**
```csharp
// In GameManager.StartGame()
Screen.sleepTimeout = SleepTimeout.NeverSleep;
```

**Handle Back Button:**
```csharp
// In Update()
if (Input.GetKeyDown(KeyCode.Escape))
{
    PauseGame();
}
```

## 🚀 Publishing to Google Play

### Pre-Publishing Checklist
- [ ] Signed APK/AAB created
- [ ] Keystore backed up securely
- [ ] Privacy policy written (if collecting data)
- [ ] Screenshots (1080x1920 portrait)
- [ ] Feature graphic (1024x500)
- [ ] App icon (512x512)
- [ ] Store description written
- [ ] Content rating completed
- [ ] Target API level 33+ (Android 13)

### Monetization Strategies
1. **Ads:** Unity Ads (rewarded video for continues)
2. **IAP:** Remove ads, cosmetic skins, score multipliers
3. **Premium:** Paid version with no ads
4. **Hybrid:** Free with ads + IAP to remove

## 🐛 Known Issues & Workarounds

### Issue: Touch Input Lag
**Workaround:** Reduce particle max count, disable post-processing

### Issue: APK Size Too Large
**Workaround:** Enable texture compression, remove unused assets

### Issue: Crashes on Older Devices
**Workaround:** Lower target API level, reduce max hazards

## 📚 Resources & References

### Unity Documentation
- [Unity Android Guide](https://docs.unity3d.com/Manual/android.html)
- [Unity Mobile Optimization](https://docs.unity3d.com/Manual/MobileOptimizationPracticalGuide.html)
- [TextMeshPro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html)

### Android Development
- [Google Play Console](https://play.google.com/console)
- [Android Developer Guides](https://developer.android.com/guide)
- [Material Design](https://material.io/design)

### Game Design References
- Similar games: SUPERHOT, WarioWare, 1010!, The Impossible Game
- Hyper-casual best practices
- Mobile game analytics

## 🤝 Contributing

### Adding Features
1. Fork repository
2. Create feature branch
3. Implement feature
4. Test thoroughly
5. Submit pull request

### Reporting Bugs
- Use GitHub Issues
- Include device info, Unity version
- Provide reproduction steps
- Attach logs if possible

## 📄 License

This project is provided as-is for educational and commercial use.

## 🎯 Roadmap

### Version 1.0 (MVP)
- [x] Core gameplay loop
- [x] 60 rules implemented
- [x] Touch controls
- [x] Android build support
- [ ] Sound effects
- [ ] Background music
- [ ] Particle effects fully tuned

### Version 1.1 (Polish)
- [ ] Unity Ads integration
- [ ] Leaderboards
- [ ] Achievements
- [ ] Daily challenges
- [ ] Player skins (unlockable)

### Version 1.2 (Content)
- [ ] Additional 20 rules
- [ ] Multiple arenas/backgrounds
- [ ] Seasonal events
- [ ] Tutorial mode

### Version 2.0 (Expansion)
- [ ] Multiplayer mode
- [ ] Rule creator (user-generated)
- [ ] Replay system
- [ ] Twitch/YouTube integration

## 👨‍💻 Development Setup

### Recommended Unity Packages
- TextMeshPro (Essential)
- Unity Ads (Monetization)
- Unity Analytics (Metrics)
- Mobile Input Package (Enhanced touch)

### Recommended Tools
- Visual Studio 2022 or VS Code
- Unity Profiler (performance)
- Android Studio (APK testing)
- Logcat viewer (debugging)

## 📞 Support

For setup help or questions:
- Check [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md)
- Check [ANDROID_BUILD_GUIDE.md](ANDROID_BUILD_GUIDE.md)
- Review Unity documentation
- Search Unity forums

---

**Built with Unity C# | Optimized for Android | Ready to Rage Quit** 🎮💀
# one-rule-reflex
