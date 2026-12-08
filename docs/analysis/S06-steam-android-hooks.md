# S06: Steam & Android Hooks Analysis

**Status:** COMPLETE
**Date:** 2026-12-08
**Target:** Dread Delusion (Unity IL2CPP)

## Summary
Analyzed the `Kittehface.Framework20` implementation and `DelusionSteam` singleton to determine Android porting requirements, specifically regarding Steam integration and platform-specific hooks.

## Key Findings

### 1. Steam Integration (`DelusionSteam`)
- **Class:** `DelusionSteam` (TypeDefIndex: 3597)
- **Location:** Line 235185 in `dump.cs`
- **Functionality:**
  - Inherits `MonoSingleton<DelusionSteam>`.
  - `Init()`: Initializes Steam API.
  - `CheckSteamAchievement(string)`: Triggers Steam achievements.
  - `OnDestroy()`: Cleanup.
- **Android Strategy:**
  - `DelusionSteam` must be stubbed or disabled on Android.
  - The game likely relies on `Kittehface` for cross-platform achievement abstraction (see below).

### 2. Kittehface Framework Analysis
- **Namespaces:** `Kittehface.Framework20`, `Kittehface.Build`
- **Platform Support:**
  - `SupportedPlatform` enum (TypeDefIndex: 9762) explicitly includes `Android = 12` and `iOS = 13`.
  - `AndroidSKUInfo` (TypeDefIndex: 9759) exists for Android builds, containing `apkName`.
  - `AchievementsImpl` (TypeDefIndex: 9677) handles achievement logic.

### 3. Android Hooks & Abstraction
- **Achievement Data:**
  - `AchievementData` (TypeDefIndex: 9673) contains a specific field for Android: `private string androidID; // 0x70`.
  - This confirms the framework supports mapping achievements to Android IDs natively.
- **Build Configuration:**
  - `Kittehface.Build` handles `BuildConfig` and `SupportedPlatform`.
  - `AndroidSKUInfo` implies existing build pipelines or configurations for Android are present in the project structure.

## Recommendations for S07 (Steam Stubbing)
1.  **Stub `DelusionSteam`:** Replace `Init()` and `CheckSteamAchievement` with no-op implementations or redirect to `Kittehface` if applicable.
2.  **Verify `Kittehface` Init:** Ensure `Kittehface.Framework20` is initialized correctly on Android to handle the `androidID` mapping.
3.  **Check `AchievementsImpl`:** Verify which implementation is selected at runtime (Default vs Steam). On Android, it should select the Default/Android implementation.

## Artifacts
- Analysis file: `docs/analysis/S06-steam-android-hooks.md`