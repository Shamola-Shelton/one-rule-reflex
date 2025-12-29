# Prefabs Folder

## Purpose
This folder contains reusable GameObject prefabs.

## What to Create

### HazardPrefab.prefab (Required)
The hazard object that gets spawned and pooled.

**How to create:**
1. In Hierarchy: Right-click → 2D Object → Sprites → Circle
2. Rename to "HazardPrefab"
3. Add components:
   - HazardObject.cs
   - CircleCollider2D (Is Trigger: checked)
   - SpriteRenderer (has circle sprite)
4. Set Tag to "Hazard"
5. Drag from Hierarchy to Assets/Prefabs/ folder
6. Delete from Hierarchy
7. Assign in HazardSpawner Inspector

**Prefab Settings:**
- Transform: Position (0, 0, 0), Scale (1, 1, 1)
- Tag: "Hazard"
- Layer: Default (or create "Hazard" layer)
- Collider: Is Trigger = true

## Optional Prefabs

### Particle Effect Prefabs
- DeathExplosion.prefab
- RuleChange.prefab
- PlayerTrail.prefab

Create particle systems in scene, configure, then drag to Prefabs.

### UI Prefabs (Optional)
- RuleTextPopup.prefab
- ScoreParticle.prefab

## Shape Variants (Optional)

You can create multiple hazard prefabs:
- HazardCircle.prefab (circle sprite)
- HazardSquare.prefab (square sprite)
- HazardTriangle.prefab (triangle sprite)

Or use one prefab and change sprite at runtime (current approach).

## Using Prefabs

Prefabs are assigned in Inspector:
- HazardSpawner.cs → "Hazard Prefab" field → Drag HazardPrefab here
- ParticleManager.cs → Particle prefab fields → Drag particle prefabs

## Notes

- Prefabs let you reuse configured GameObjects
- Changes to prefab affect all instances
- Use "Apply" to save changes to prefab
- Use "Revert" to undo instance changes
