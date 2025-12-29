# Unity Scene Setup Checklist

Use this checklist to ensure your Unity scene is configured correctly.

## ✅ Scene Objects Checklist

### Main Camera
- [ ] Name: "Main Camera"
- [ ] Tag: "MainCamera"
- [ ] Type: **Orthographic**
- [ ] Size: **5**
- [ ] Position: (0, 0, -10)
- [ ] Background Color: Dark (e.g., #0A0A0A)
- [ ] Component: **CameraShake.cs** attached

---

### GameManager
- [ ] Name: "GameManager"
- [ ] Position: (0, 0, 0)
- [ ] Component: **GameManager.cs** attached
- [ ] Component: **RuleManager.cs** attached

**GameManager.cs Inspector:**
- [ ] Min Rule Duration: **8**
- [ ] Max Rule Duration: **12**
- [ ] Grace Period: **3**
- [ ] Difficulty Scale Rate: **0.95**
- [ ] Player Controller: **Player** (drag from Hierarchy)
- [ ] Hazard Spawner: **HazardSpawner** (drag from Hierarchy)
- [ ] UI Manager: **UICanvas** (drag from Hierarchy)

---

### Player
- [ ] Name: "Player"
- [ ] Position: (0, 0, 0)
- [ ] Scale: (0.5, 0.5, 1)
- [ ] Tag: "Player"
- [ ] Layer: "Player" (create if needed)

**Components:**
- [ ] **SpriteRenderer**
  - Sprite: Circle (built-in)
  - Color: White
  - Sorting Layer: Default
  - Order in Layer: 10

- [ ] **PlayerController.cs**
  - Move Speed: **5**
  - Smooth Time: **0.1**
  - Constrain To Bounds: **✓**
  - Sprite Renderer: (auto-assigned)

- [ ] **Rigidbody2D**
  - Body Type: Dynamic
  - Gravity Scale: **0**
  - Constraints: Freeze Rotation Z **✓**

- [ ] **CircleCollider2D**
  - Is Trigger: **✓**
  - Radius: **0.5**

---

### HazardSpawner
- [ ] Name: "HazardSpawner"
- [ ] Position: (0, 0, 0)
- [ ] Component: **HazardSpawner.cs** attached

**HazardSpawner.cs Inspector:**
- [ ] Hazard Prefab: **HazardPrefab** (drag from Assets/Prefabs)
- [ ] Base Spawn Rate: **1.5**
- [ ] Max Active Hazards: **15**
- [ ] Min Spawn Rate: **0.3**
- [ ] Min Size: **0.5**
- [ ] Max Size: **2**
- [ ] Min Speed: **1**
- [ ] Max Speed: **4**
- [ ] Pool Size: **30**

---

### UICanvas
- [ ] Name: "UICanvas"
- [ ] Component: **Canvas**
- [ ] Component: **CanvasScaler**
- [ ] Component: **GraphicRaycaster**
- [ ] Component: **UIManager.cs** attached

**Canvas Settings:**
- [ ] Render Mode: **Screen Space - Overlay**
- [ ] Pixel Perfect: **✓**

**Canvas Scaler Settings:**
- [ ] UI Scale Mode: **Scale With Screen Size**
- [ ] Reference Resolution: **1080 x 1920**
- [ ] Screen Match Mode: Match Width Or Height
- [ ] Match: **0.5**

---

## 🎨 UI Elements Checklist

### MainMenuPanel (child of UICanvas)
- [ ] Component: Panel
- [ ] Active: **✓** (enabled by default)
- [ ] Anchors: Stretch to fill screen

**Children:**
- [ ] **TitleText** (TextMeshPro)
  - Text: "ONE RULE"
  - Font Size: **72**
  - Alignment: Center
  - Position: Top center

- [ ] **PlayButton** (Button - TMP)
  - Text: "PLAY"
  - Font Size: **48**
  - Position: Center

---

### GameUIPanel (child of UICanvas)
- [ ] Component: Panel
- [ ] Active: **✗** (disabled by default)
- [ ] Anchors: Stretch to fill screen

**Children:**
- [ ] **ScoreText** (TextMeshPro)
  - Text: "0"
  - Font Size: **64**
  - Position: Top center
  - Alignment: Center

- [ ] **RuleNameText** (TextMeshPro)
  - Text: "RULE NAME"
  - Font Size: **36**
  - Position: Upper third
  - Alignment: Center
  - Color: Yellow

- [ ] **RuleDescriptionText** (TextMeshPro)
  - Text: "Rule description"
  - Font Size: **24**
  - Position: Below rule name
  - Alignment: Center

- [ ] **PauseButton** (Button)
  - Text: "||"
  - Position: Top-right corner
  - Size: 80x80

---

### RuleGraceOverlay (child of GameUIPanel)
- [ ] Component: Image
- [ ] Active: **✗** (disabled by default)
- [ ] Color: Black with alpha 0.7
- [ ] Anchors: Stretch to fill screen

**Children:**
- [ ] **GraceTimerText** (TextMeshPro)
  - Text: "GET READY... 3"
  - Font Size: **48**
  - Position: Center
  - Alignment: Center
  - Color: White

---

### DeathScreenPanel (child of UICanvas)
- [ ] Component: Panel
- [ ] Active: **✗** (disabled by default)
- [ ] Color: Dark semi-transparent

**Children:**
- [ ] **FinalScoreText** (TextMeshPro)
  - Text: "SCORE: 0"
  - Font Size: **56**
  - Position: Upper third

- [ ] **RulesSurvivedText** (TextMeshPro)
  - Text: "RULES SURVIVED: 0"
  - Font Size: **36**
  - Position: Below score

- [ ] **DeathReasonText** (TextMeshPro)
  - Text: "RULE BROKEN!"
  - Font Size: **42**
  - Position: Middle
  - Color: Red

- [ ] **RestartButton** (Button - TMP)
  - Text: "TRY AGAIN"
  - Font Size: **36**
  - Position: Lower third

- [ ] **MenuButton** (Button - TMP)
  - Text: "MENU"
  - Font Size: **28**
  - Position: Bottom

---

### PauseMenuPanel (child of UICanvas)
- [ ] Component: Panel
- [ ] Active: **✗** (disabled by default)

**Children:**
- [ ] **ResumeButton** (Button - TMP)
  - Text: "RESUME"
  - Position: Center

- [ ] **PauseMenuButton** (Button - TMP)
  - Text: "MAIN MENU"
  - Position: Below resume

---

## 🔗 UIManager References Checklist

Select UICanvas and verify UIManager.cs has these references:

### Main Menu Section
- [ ] Main Menu Panel → **MainMenuPanel**
- [ ] Play Button → **PlayButton**
- [ ] Title Text → **TitleText**

### Game UI Section
- [ ] Game UI Panel → **GameUIPanel**
- [ ] Score Text → **ScoreText**
- [ ] Rule Name Text → **RuleNameText**
- [ ] Rule Description Text → **RuleDescriptionText**
- [ ] Rule Grace Overlay → **RuleGraceOverlay**
- [ ] Grace Timer Text → **GraceTimerText**
- [ ] Pause Button → **PauseButton**

### Death Screen Section
- [ ] Death Screen Panel → **DeathScreenPanel**
- [ ] Final Score Text → **FinalScoreText**
- [ ] Rules Survived Text → **RulesSurvivedText**
- [ ] Death Reason Text → **DeathReasonText**
- [ ] Restart Button → **RestartButton**
- [ ] Menu Button → **MenuButton**

### Pause Menu Section
- [ ] Pause Menu Panel → **PauseMenuPanel**
- [ ] Resume Button → **ResumeButton**
- [ ] Pause Menu Button → **PauseMenuButton**

---

## 📦 Prefabs Checklist

### HazardPrefab (in Assets/Prefabs/)
- [ ] Name: "HazardPrefab"
- [ ] Tag: **"Hazard"**
- [ ] Scale: (1, 1, 1)

**Components:**
- [ ] **SpriteRenderer**
  - Sprite: Circle
  - Color: Red (default)

- [ ] **HazardObject.cs**
  - Shape: Circle
  - Movement Pattern: Linear
  - Move Speed: **2**
  - Hazard Color: Red

- [ ] **CircleCollider2D**
  - Is Trigger: **✓**
  - Radius: **0.5**

---

## ⚙️ Project Settings Checklist

### Tags & Layers (Edit → Project Settings → Tags and Layers)
- [ ] Tag: "Player" exists
- [ ] Tag: "Hazard" exists
- [ ] Layer: "Player" exists
- [ ] Layer: "Hazard" exists

### Quality Settings (Edit → Project Settings → Quality)
- [ ] Default Quality Level: **Medium** (for Android)
- [ ] VSync Count: **Don't Sync**
- [ ] Anti Aliasing: **Disabled** or **2x**
- [ ] Shadows: **Disable Shadows**
- [ ] Texture Quality: **Full Res**

### Physics 2D (Edit → Project Settings → Physics 2D)
- [ ] Gravity Y: **0** (or default, we set player's gravity to 0)
- [ ] Check collision matrix:
  - [ ] Player layer collides with Hazard layer

### Audio (Edit → Project Settings → Audio)
- [ ] Global Volume: **1**
- [ ] Disable Audio: **✗** (unchecked)

---

## 🎯 Build Settings Checklist

### Scenes in Build (File → Build Settings)
- [ ] Scene 0: **MainScene** (or your scene name)
- [ ] Only one scene required for MVP

### Platform
- [ ] Platform: **Android** selected
- [ ] **Switch Platform** completed

---

## 🧪 Pre-Play Test Checklist

Before pressing Play for the first time:

**Console Checks:**
- [ ] No red error messages
- [ ] No yellow warning messages (or only minor ones)

**Inspector Checks:**
- [ ] All public fields assigned (no "None (Object)" references)
- [ ] All prefabs have required components
- [ ] All tags and layers exist

**Hierarchy Checks:**
- [ ] All required GameObjects present
- [ ] No duplicate objects
- [ ] Active/inactive states correct

---

## ▶️ First Play Test

After pressing Play:

**Immediate Checks (First 5 seconds):**
- [ ] Main menu displays
- [ ] Title text visible
- [ ] Play button visible and clickable
- [ ] No error messages in Console

**Gameplay Checks:**
- [ ] Click Play → Game starts
- [ ] Player visible in center
- [ ] Can move player with mouse/touch
- [ ] Hazards spawn from edges
- [ ] Rule name displays at top
- [ ] Grace period countdown shows
- [ ] Score increments

**Rule Change Checks:**
- [ ] Rule changes after 8-12 seconds
- [ ] New rule name displays
- [ ] Grace period shows again

**Death Checks:**
- [ ] Break rule → Death screen appears
- [ ] Score displays correctly
- [ ] "Try Again" button works
- [ ] Game restarts properly

---

## 🚨 Common Issues & Fixes

### Issue: Player doesn't move
**Fix:** Check Rigidbody2D gravity is 0, PlayerController script attached

### Issue: No hazards spawn
**Fix:** Verify HazardPrefab is assigned in HazardSpawner Inspector

### Issue: UI text is invisible
**Fix:** Check text color vs background color, ensure TextMeshPro imported

### Issue: Touch doesn't work
**Fix:** Test with mouse in Editor (touch only works on device), check EventSystem exists

### Issue: Death doesn't trigger
**Fix:** Verify both Player and Hazards have "Is Trigger" enabled on colliders

### Issue: Console errors on Play
**Fix:** Read error message, check all references are assigned in Inspectors

---

## ✅ Final Verification

Once everything works in Unity Editor:

- [ ] Save Scene (Ctrl+S)
- [ ] Save Project (File → Save Project)
- [ ] Test 5 full gameplay sessions
- [ ] Verify all 10-15 rules you encounter work correctly
- [ ] Check performance (should be 60+ FPS)
- [ ] No errors or warnings in Console
- [ ] Ready to build for Android!

---

**Scene setup complete!** 🎉

Next step: [ANDROID_BUILD_GUIDE.md](ANDROID_BUILD_GUIDE.md)
