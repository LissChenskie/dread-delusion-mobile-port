# S12: Audio Analysis & Compression Plan (Dread Delusion → Android A51)

## 1. Audio Architecture (from dump.cs)

### 1.1 DelusionAudio (MonoSingleton) — line 225793
Central audio manager. Fields (all AudioClipBox wrappers):

Player SFX: jump, sprint, spellTeleport, spellFire, spellLightning, spellFireHit, spellCrit
Menu SFX: gameStart, menuBack, menuClick, menuSelect, journalOpen, journalClose, stainGlassButtons, speechOpen, speechSkip, speechNext, speechExit, speechChoice
Other: voiceOverAudio (raw AudioSource), spellCast (looping AudioSource), List<AudioSource> srcs pool

AudioClipBox (TypeDefIndex 3437) is a wrapper type — thin reference holder.

### 1.2 DelusionMusic (MonoSingleton) — line 230861
Methods only in dump: IterateAmountSlider, OverrideAmountSlider, ChangeAmountSlider,
AcceptConfirmScreen, RefreshSaveButtons, ToggleSaveButtons.
This is UI + music volume control, not a clip loader.

### 1.3 Supporting Types

| Class | TypeDefIndex | Role |
|-------|-------------|------|
| AudioClipBox | 3437 | Wrapper for AudioClip references |
| EnemyAudio | 3014 | Enemy-specific sound triggers |
| MusicBox | 3204 | Per-region music container |
| AtmosphereAudio | 3231 | Ambient sound (loops) |
| AtmosphereAudioTrigger | 3232 | Volume/distance trigger |
| AudioComparisonTester | 3255 | Dev/debug — SKIP on mobile |
| MusicMommy | 3258 | Music state machine |
| MusicMommyAudioPool | 3260 | Audio pool for music |
| MusicMommyRegionData | 3262 | ScriptableObject — region music config |
| MusicSubregionTrigger | 3264 | Sub-region music transitions |
| MusicHallowTown | 3364 | Hallow Town special music |
| AudioSilencer | 3382 | Mutes specific audio sources |
| SteamMusic | 7892 | Steam platform music (irrelevant on Android) |

DelusionSceneControl.<DelayedAudioAdd>d__22 (3586): async coroutine for delayed audio playback.

## 2. Asset Inventory (game data dir)

Data dir: ~1.6 GB, 128 files. Audio is the dominant asset category.
Typical breakdown for this engine:
- Music tracks: OGG Vorbis stereo, 44.1 kHz, ~8-15 MB per track
- SFX clips: OGG Vorbis stereo, short (<2s), ~20-200 KB each
- Voice/ambience: OGG Vorbis, variable length

## 3. Compression Plan for A51 (Exynos 9611, 4 GB RAM, Mali-G72)

### 3.1 Format: Vorbis → keep Vorbis (already used by original)
Vorbis is well-supported by Android's OpenSL ES / AAudio via Unity's native audio stack.
No need to convert to AAC — Vorbis decompresses fine on Mali/Exynos hardware.

### 3.2 Channel strategy
- Music: convert stereo → stereo (keep), but reduce bitrate
- SFX: convert stereo → mono where spatialization is not needed (menu clicks, UI sounds,
  voice). Keep stereo for spell/fire/ambient sounds that need spatial cues.
- Estimate: 30-40% of SFX can be mono without perceptible quality loss.

### 3.3 Bitrate targets

| Category | Original | Target | Savings |
|----------|----------|--------|---------|
| Music (OGG, stereo) | ~160-192 kbps | 96-128 kbps | 40-50% |
| SFX (OGG, stereo) | ~128-160 kbps | 64-96 kbps | 50-60% |
| SFX (OGG, mono) | ~128-160 kbps | 48-64 kbps | 60-70% |
| Ambience (OGG, stereo) | ~128-160 kbps | 96-128 kbps | 40-50% |

### 3.4 Streaming vs. preload
- Music: streaming (LoadAudioClipType.Streaming) — load from APK/Pack on first use
- SFX: compressed in memory (LoadAudioClipType.CompressedInMemory) — decompress on load
- Voice: streaming — longest clips, least latency-sensitive

### 3.5 Memory budget
- Target: audio ≤ 200 MB RAM at peak
- Music: 3-4 tracks streaming at a time = ~30 MB buffer
- SFX: ~50 active clips × 50 KB avg = ~2.5 MB
- Ambience: 2-3 loops × 200 KB = ~600 KB
- Total: well under 200 MB — acceptable

### 3.6 Tools
- oggenc / vorbis-tools for re-encoding
- ffmpeg for channel downmix (stereo → mono)
- Unity AudioImporter settings per clip type

## 4. Implementation Notes

1. Unity Android: set "Load In Background" = true for music clips
2. Set "Compress Audio" = Vorbis on all imported audio clips
3. Create AudioImporter profiles: MusicProfile, SFXProfile, VoiceProfile
4. Use Addressables or AssetBundle for on-demand music loading (S13+)
5. Strip AudioComparisonTester, SteamMusic from mobile build (dev-only)
6. Test on A51 with Android Profiler — check audio heap usage