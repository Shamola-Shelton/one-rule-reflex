# Audio Folder

## Purpose
This folder contains sound effects and music files.

## What to Add

### Sound Effects (Required for Polish)

**1. Death Sound** (death.wav)
- Type: Short explosion/crash sound
- Duration: 0.3-0.5 seconds
- Format: WAV (uncompressed) or OGG
- Use: When player dies

**2. Rule Change Sound** (rule_change.wav)
- Type: Whoosh or ping sound
- Duration: 0.2-0.4 seconds
- Format: WAV or OGG
- Use: When new rule appears

**3. Button Click** (button_click.wav)
- Type: Short click/tap sound
- Duration: 0.1 seconds
- Format: WAV or OGG
- Use: All button presses

**4. Countdown Beep** (countdown.wav)
- Type: Beep or tick sound
- Duration: 0.1 seconds
- Format: WAV or OGG
- Use: Grace period countdown

### Music (Optional)

**5. Background Music** (bgm_loop.ogg)
- Type: Fast-paced, minimal, electronic
- Duration: 1-2 minutes (looping)
- Format: OGG (compressed)
- Use: During gameplay
- Style: Tense, energetic, simple

### Additional Sounds (Optional)

**6. Grace Period Start** (grace_start.wav)
- Signals start of new rule

**7. Pause Sound** (pause.wav)
- When game pauses

**8. Unpause Sound** (unpause.wav)
- When game resumes

## Audio Format Recommendations

| Type | Format | Why |
|------|--------|-----|
| Sound Effects | WAV | High quality, short duration |
| Music | OGG | Compressed, smaller file size |
| Voice | OGG | Good compression for speech |

## Where to Get Audio

### Free Sound Libraries
1. **Freesound.org** - Huge collection, CC licenses
2. **OpenGameArt.org** - Game-specific sounds
3. **Zapsplat.com** - Free with attribution
4. **Mixkit.co** - Free sound effects

### Create Your Own
1. **Audacity** (free) - Record and edit
2. **SFXR** - Generate retro game sounds
3. **Bfxr** - Browser-based sound generator
4. **Mouth sounds + Audacity** - Record your own!

### AI Generation
1. **ElevenLabs** - AI voice/sound
2. **Soundraw** - AI music
3. **AIVA** - AI composition

### Asset Store
- Unity Asset Store has free sound packs
- Search "UI sounds" or "game effects"

## Unity Import Settings

When you import audio:

### Sound Effects (Short)
1. Select audio file
2. Inspector → Force To Mono: **checked**
3. Load Type: **Decompress On Load**
4. Compression Format: **PCM** (uncompressed)
5. Quality: **100%**
6. Click "Apply"

### Music (Long)
1. Select audio file
2. Inspector → Force To Mono: **unchecked** (keep stereo)
3. Load Type: **Streaming**
4. Compression Format: **Vorbis**
5. Quality: **70-100%**
6. Click "Apply"

## Using Audio in Code

The AudioManager.cs script expects these files:

```csharp
// In AudioManager Inspector:
Death Sound → death.wav
Rule Change Sound → rule_change.wav
Button Click Sound → button_click.wav
Countdown Sound → countdown.wav

// Background music (if added)
Background Music → bgm_loop.ogg
```

## File Naming Convention

Use lowercase with underscores:
- ✅ `death.wav`
- ✅ `rule_change.wav`
- ✅ `button_click.wav`
- ❌ `Death Sound.wav`
- ❌ `RuleChange.wav`

## Audio Volume Guidelines

When creating/editing:
- **Sound Effects:** -6dB to -3dB peak
- **Music:** -12dB to -6dB peak
- Normalize to prevent clipping
- Leave headroom for mixing

## Quick Sound Creation

### Using BFXR (Free, Browser-Based)
1. Go to bfxr.net
2. Choose sound type (explosion, pickup, etc.)
3. Click "Randomize" until you like it
4. Tweak parameters
5. Export as WAV
6. Import to Unity

### Using Audacity (Free Desktop)
1. Generate → Tone/Noise
2. Apply effects (reverb, distortion, etc.)
3. Fade in/out
4. Export as WAV or OGG
5. Import to Unity

## Current Game Integration

AudioManager.cs is ready to use. Just:
1. Add audio files to this folder
2. Drag files to AudioManager component in Inspector
3. Audio plays automatically at correct times

## Priority

**High Priority (Do Before Publishing):**
- [ ] Death sound
- [ ] Button click sound

**Medium Priority (Polish):**
- [ ] Rule change sound
- [ ] Countdown beep

**Low Priority (Nice to Have):**
- [ ] Background music
- [ ] Additional UI sounds

## Testing Audio

In Unity:
1. Select audio file
2. Inspector → Play button (preview)
3. Adjust volume in AudioManager settings
4. Test in-game

On Device:
- Test with headphones
- Test with device speakers
- Test with volume at different levels
- Ensure sounds don't overlap badly

## Bottom Line

**For MVP:**
- ☐ Add death sound (critical for game feel)
- ☐ Add button click (polish)

**For Launch:**
- ☐ All 4 basic sounds
- ☐ Optional background music

**Current Status:**
Folder ready, AudioManager.cs ready, just add files!

**Estimated Time:**
- Finding/creating sounds: 30 min - 1 hour
- Importing and setting up: 15 minutes
- Testing and adjusting: 15 minutes
- **Total: 1-2 hours**
