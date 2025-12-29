# ONE RULE - Unity Setup Guide

## Prerequisites
- Unity 2021.3 LTS or newer (recommended: Unity 2022.3 LTS)
- Android Build Support module installed in Unity Hub
- Android SDK and NDK (will be prompted by Unity if missing)
- Java JDK 11 or newer

## Step 1: Create New Unity Project

1. Open Unity Hub
2. Click "New Project"
3. Select "2D" template
4. Name: `OneRuleReflex`
5. Click "Create Project"

## Step 2: Import C# Scripts

1. In your Unity project, navigate to `Assets/`
2. Create folder structure:
   ```
   Assets/
   ├── Scripts/
   │   ├── Core/
   │   ├── Rules/
   │   ├── Player/
   │   ├── Hazards/
   │   ├── UI/
   │   └── Utils/
   ├── Scenes/
   ├── Prefabs/
   ├── Materials/
   └── Sprites/
   ```

3. Copy all C# scripts from the `OneRuleReflex/Scripts/` directory into corresponding folders:
   - Copy `GameManager.cs` → `Assets/Scripts/Core/`
   - Copy `Rule.cs` → `Assets/Scripts/Rules/`
   - Copy `RuleManager.cs` → `Assets/Scripts/Rules/`
   - Copy `PlayerController.cs` → `Assets/Scripts/Player/`
   - Copy `HazardObject.cs` → `Assets/Scripts/Hazards/`
   - Copy `HazardSpawner.cs` → `Assets/Scripts/Hazards/`
   - Copy `UIManager.cs` → `Assets/Scripts/UI/`
   - Copy `CameraShake.cs` → `Assets/Scripts/Utils/`
   - Copy `ParticleManager.cs` → `Assets/Scripts/Utils/`
   - Copy `AudioManager.cs` → `Assets/Scripts/Utils/`

## Step 3: Install TextMeshPro

1. Go to `Window` → `TextMeshPro` → `Import TMP Essential Resources`
2. Click "Import" in the popup window
3. This is required for UI text rendering

## Step 4: Create Game Objects & Scene Setup

### Main Camera Setup:
1. Select Main Camera in Hierarchy
2. Set Camera type to **Orthographic**
3. Set Size to **5**
4. Set Background color to dark (e.g., #0A0A0A)
5. Add `CameraShake.cs` component to Main Camera

### Create Game Manager:
1. Right-click Hierarchy → Create Empty → Name: "GameManager"
2. Add Components:
   - Add `GameManager.cs`
   - Add `RuleManager.cs`
3. Reset Transform to (0, 0, 0)

### Create Player:
1. Right-click Hierarchy → 2D Object → Sprites → Circle → Name: "Player"
2. Set Position to (0, 0, 0)
3. Set Scale to (0.5, 0.5, 1)
4. Add Components:
   - Add `PlayerController.cs`
   - Add `Rigidbody2D`:
     - Set Gravity Scale to **0**
     - Freeze Rotation Z
   - Add `Circle Collider 2D`:
     - Set "Is Trigger" to **checked**
5. Set Layer to "Player" (create if doesn't exist)
6. Set the Sprite Renderer color to White

### Create Hazard Prefab:
1. Right-click Hierarchy → 2D Object → Sprites → Circle → Name: "HazardPrefab"
2. Set Scale to (1, 1, 1)
3. Add Components:
   - Add `HazardObject.cs`
   - Add `Circle Collider 2D`:
     - Set "Is Trigger" to **checked**
4. Set Tag to "Hazard" (create tag if needed)
5. Drag to `Assets/Prefabs/` to create prefab
6. Delete from Hierarchy

### Create Hazard Spawner:
1. Right-click Hierarchy → Create Empty → Name: "HazardSpawner"
2. Add `HazardSpawner.cs` component
3. In Inspector, drag the HazardPrefab from Assets/Prefabs to the "Hazard Prefab" field
4. Set Pool Size to **30**

### Create UI Canvas:
1. Right-click Hierarchy → UI → Canvas → Name: "UICanvas"
2. Set Canvas Scaler:
   - UI Scale Mode: **Scale With Screen Size**
   - Reference Resolution: **1080 x 1920** (portrait)
   - Match: **0.5**
3. Add `UIManager.cs` component to Canvas

### Create UI Elements:

**Main Menu Panel:**
1. Right-click UICanvas → UI → Panel → Name: "MainMenuPanel"
2. Add Button (Right-click MainMenuPanel → UI → Button - TextMeshPro):
   - Name: "PlayButton"
   - Text: "PLAY"
   - Font Size: **48**
3. Add Text (UI → Text - TextMeshPro):
   - Name: "TitleText"
   - Text: "ONE RULE"
   - Font Size: **72**
   - Alignment: Center

**Game UI Panel:**
1. Right-click UICanvas → UI → Panel → Name: "GameUIPanel"
2. Set active to **false** initially
3. Add TextMeshPro elements:
   - "ScoreText" (top center, large)
   - "RuleNameText" (top, bold, size 36)
   - "RuleDescriptionText" (below rule name, size 24)
4. Add "PauseButton" (top-right corner)

**Grace Period Overlay:**
1. Right-click GameUIPanel → UI → Panel → Name: "RuleGraceOverlay"
2. Set color to semi-transparent (alpha 0.7)
3. Add TextMeshPro:
   - Name: "GraceTimerText"
   - Font Size: **48**
   - Alignment: Center

**Death Screen Panel:**
1. Right-click UICanvas → UI → Panel → Name: "DeathScreenPanel"
2. Set active to **false**
3. Add TextMeshPro elements:
   - "FinalScoreText"
   - "RulesSurvivedText"
   - "DeathReasonText"
4. Add Buttons:
   - "RestartButton" → Text: "TRY AGAIN"
   - "MenuButton" → Text: "MENU"

**Pause Menu Panel:**
1. Right-click UICanvas → UI → Panel → Name: "PauseMenuPanel"
2. Set active to **false**
3. Add Buttons:
   - "ResumeButton"
   - "PauseMenuButton"

### Link UI References:
1. Select UICanvas
2. In UIManager component, drag and drop all UI elements to their corresponding fields:
   - Main Menu Panel → mainMenuPanel
   - Play Button → playButton
   - Title Text → titleText
   - Game UI Panel → gameUIPanel
   - Score Text → scoreText
   - Rule Name Text → ruleNameText
   - Rule Description Text → ruleDescriptionText
   - Rule Grace Overlay → ruleGraceOverlay
   - Grace Timer Text → graceTimerText
   - Pause Button → pauseButton
   - Death Screen Panel → deathScreenPanel
   - Final Score Text → finalScoreText
   - Rules Survived Text → rulesSurvivedText
   - Death Reason Text → deathReasonText
   - Restart Button → restartButton
   - Menu Button → menuButton
   - Pause Menu Panel → pauseMenuPanel
   - Resume Button → resumeButton
   - Pause Menu Button → pauseMenuButton

### Link Game Manager References:
1. Select GameManager
2. In GameManager component Inspector:
   - Drag Player to "Player Controller"
   - Drag HazardSpawner to "Hazard Spawner"
   - Drag UICanvas to "UI Manager"

### Create Particle Systems (Optional but Recommended):
1. Right-click Hierarchy → Effects → Particle System → Name: "DeathParticles"
2. Configure:
   - Duration: 0.5
   - Start Lifetime: 1
   - Start Speed: 5
   - Emission Rate: 50
3. Disable "Play On Awake"
4. Create prefab and link to Player's "Death Particles" field

## Step 5: Create Sprite Shapes (Simple Geometric Shapes)

Since we need circles, squares, and triangles:

1. Create circle sprite: Already using default Unity circle
2. For Square:
   - Right-click Assets/Sprites → Create → Sprites → Square
3. For Triangle:
   - Use Asset Store or create simple triangle sprite

## Step 6: Configure Tags and Layers

1. Go to Edit → Project Settings → Tags and Layers
2. Add Tags:
   - "Hazard"
   - "Player"
3. Add Layers:
   - "Player"
   - "Hazard"

## Step 7: Test in Unity Editor

1. Save Scene as "MainScene" in Assets/Scenes/
2. Press Play button
3. Test basic controls with mouse
4. Check console for errors

## Common Issues & Fixes:

**Missing References:**
- Check all Inspector fields are filled
- Make sure prefabs are assigned

**Touch Input Not Working:**
- Test with Unity Remote on Android device
- Mouse input should work in Editor

**Particles Not Showing:**
- Check particle system settings
- Ensure "Play On Awake" is disabled for death particles

**UI Text Not Visible:**
- Make sure TextMeshPro is imported
- Check text color vs background color

## Next: Android Build Setup →

Once Unity project is working in Editor, proceed to `ANDROID_BUILD_GUIDE.md`
