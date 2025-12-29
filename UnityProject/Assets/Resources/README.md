# Resources Folder

## Purpose
Special Unity folder for assets loaded at runtime via code.

## What is Resources?

Assets in `Resources/` can be loaded dynamically:
```csharp
Sprite sprite = Resources.Load<Sprite>("MySprite");
AudioClip clip = Resources.Load<AudioClip>("Audio/MySound");
```

Vs. normal assets (assigned in Inspector).

## When to Use Resources

✅ **Good for:**
- Assets loaded dynamically (don't know which until runtime)
- Optional content (DLC, unlockables)
- Localization files
- Configuration files

❌ **Avoid for:**
- Assets assigned in Inspector (use normal folders)
- Most prefabs (better to use AssetBundles or Addressables)
- Large files (increases app size)

## For This Game

**You probably DON'T need this folder.**

The game uses:
- Inspector-assigned references (preferred)
- Direct prefab references
- No dynamic asset loading

## If You Want to Use It

### Example: Unlockable Player Skins
```
Resources/
  Skins/
    PlayerSkin_Red.png
    PlayerSkin_Blue.png
    PlayerSkin_Gold.png
```

Load in code:
```csharp
string skinName = "PlayerSkin_" + playerChoice;
Sprite skin = Resources.Load<Sprite>("Skins/" + skinName);
player.GetComponent<SpriteRenderer>().sprite = skin;
```

### Example: Rule Configurations
```
Resources/
  Rules/
    EasyRules.json
    HardRules.json
```

Load in code:
```csharp
TextAsset config = Resources.Load<TextAsset>("Rules/EasyRules");
ParseRules(config.text);
```

## Important Notes

### Performance
- Resources assets are always included in build
- Increases app size even if unused
- Not unloaded automatically (use Resources.UnloadUnusedAssets)

### Best Practices
1. **Prefer Inspector references** when possible
2. **Use AssetBundles** for large/optional content
3. **Use Addressables** for complex asset management
4. **Resources is OK** for small, truly dynamic assets

## Folder Structure

If you do use Resources:
```
Resources/
  Audio/
  Sprites/
  Prefabs/
  Data/
```

Organize just like main Assets folder.

## Current Game Status

**Not needed for MVP.**

All assets are:
- Assigned in Inspector
- Referenced directly
- Loaded at scene start

## When You Might Add This

Future features:
- **Unlockable skins** (load skin sprites dynamically)
- **Rule packs** (load rule configs from JSON)
- **Localization** (load translated text files)
- **User-generated content** (load custom rules)

## Alternative: Scriptable Objects

Instead of Resources, consider ScriptableObjects:
```csharp
[CreateAssetMenu]
public class RuleConfig : ScriptableObject {
    public string ruleName;
    public float difficulty;
}
```

Benefits:
- Editable in Inspector
- No runtime loading needed
- Better for most use cases

## Bottom Line

**For MVP: Ignore this folder.**

Use it later for:
- Dynamic content
- Unlockables
- Localization

**Current Status:**
Empty folder, leave it that way for now!
