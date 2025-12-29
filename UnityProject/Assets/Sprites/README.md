# Sprites Folder

## Purpose
This folder contains 2D sprite images for your game.

## What Unity Provides (Built-in)

Unity has built-in sprites you can use:
- **Circle** (use for player and hazards)
- **Square** (use for hazards)
- **Triangle** (use for hazards)

To access: Hierarchy → 2D Object → Sprites → Circle/Square/etc.

## What to Create/Add

### App Icon (Required for Publishing)
- **File:** AppIcon.png
- **Size:** 512x512 pixels
- **Format:** PNG with transparency
- **Design:** Simple, bold, recognizable
- **Color:** High contrast (e.g., white "1" on dark background)

**How to add:**
1. Create icon in image editor (Photoshop, GIMP, Figma, etc.)
2. Export as PNG
3. Import to Unity (drag to Sprites folder)
4. Configure: Player Settings → Icon → Default Icon

### Adaptive Icon (Android)
For Android, also create:
- **AppIcon_Foreground.png** (512x512, transparent)
- **AppIcon_Background.png** (512x512, solid color or simple)

### Optional Shape Sprites

If you want custom shapes instead of Unity built-ins:

**Circle.png**
- 256x256 pixels
- White circle on transparent background

**Square.png**
- 256x256 pixels
- White square on transparent background

**Triangle.png**
- 256x256 pixels
- White triangle on transparent background

### Background Sprite (Optional)
- **Background.png**
- Seamless texture or gradient
- 1024x1024 or larger

### UI Elements (Optional)
- Button backgrounds
- Panel decorations
- Icons for pause/sound/etc.

## Current Game Needs

**Minimum (MVP):**
- ✅ Use Unity built-in shapes (already available)
- ❌ No custom sprites needed for gameplay

**For Publishing:**
- ✅ App icon (512x512)
- ✅ Adaptive icon (Android)

**For Polish:**
- ☐ Custom hazard shapes
- ☐ Background image
- ☐ UI decorations

## Sprite Import Settings

When you import sprites:

1. Select sprite in Project window
2. Inspector → Texture Type: **Sprite (2D and UI)**
3. Pixels Per Unit: **100**
4. Filter Mode: **Point (no filter)** for pixel art, **Bilinear** for smooth
5. Compression: **Normal Quality**
6. Click "Apply"

## Creating Sprites

### Method 1: Image Editor
1. Use Photoshop, GIMP, Aseprite, etc.
2. Create transparent PNG
3. Import to Unity

### Method 2: Vector Graphics
1. Use Figma, Illustrator, Inkscape
2. Export as high-res PNG
3. Import to Unity

### Method 3: Asset Store
- Search Unity Asset Store for free sprite packs
- Import directly to project

### Method 4: AI Generation
- Use DALL-E, Midjourney, etc.
- Create simple geometric designs
- Clean up and export

## Using Sprites in Code

```csharp
// Assign sprite to SpriteRenderer
SpriteRenderer sr = GetComponent<SpriteRenderer>();
sr.sprite = Resources.Load<Sprite>("Sprites/Circle");

// Or via Inspector
[SerializeField] private Sprite circleSprite;
```

## Sprite Atlas (Performance)

For better performance, create a sprite atlas:
1. Window → 2D → Sprite Atlas
2. Add sprites to atlas
3. Unity automatically batches draw calls

*Not critical for this game's small sprite count.*

## Bottom Line

**For MVP:**
- Use Unity built-in shapes ✓
- Add app icon before publishing ✓

**For Polish:**
- Create custom sprites
- Add background image
- Design UI elements

**Current Status:**
Folder ready, add sprites as needed!
