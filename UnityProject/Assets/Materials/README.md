# Materials Folder

## Purpose
This folder contains material assets for rendering.

## For This Game

**You likely DON'T need materials** for this minimalist 2D game.

We're using:
- SpriteRenderer with solid colors
- No textures
- No shaders
- No 3D rendering

Materials are typically used for:
- 3D objects
- Custom shaders
- Special rendering effects

## If You Want to Use Materials

### Particle Materials
Create materials for particle systems:
1. Right-click in Materials folder → Create → Material
2. Name: "ParticleMaterial"
3. Shader: Particles/Standard Unlit
4. Assign to particle system

### UI Materials (Optional)
For special UI effects:
- Blur material
- Outline material
- Glow material

### Screen Effect Materials
For post-processing effects:
- Grayscale shader material
- Screen distortion material

## Current Setup

The game works without materials using:
- Default sprite material (built-in)
- Solid colors via SpriteRenderer.color
- TextMeshPro default materials

## When You Might Add Materials

1. **Glow effect** on player or hazards
2. **Screen effects** for certain rules (grayscale mode)
3. **Particle effects** with custom shading
4. **UI blur** for pause menu background

## Creating a Material

```
1. Right-click → Create → Material
2. Choose shader (Sprites/Default for 2D)
3. Set properties (color, texture, etc.)
4. Drag to object's Material slot
```

## Bottom Line

**For MVP: Leave this folder empty.**
The game works perfectly without materials.
Add later if you want visual polish.
