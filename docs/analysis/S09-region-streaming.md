# S09: RegionSceneManager / RegionSceneLoader — Schema of Streaming

## RegionSceneLoader (TypeDefIndex 3002)

Static methods:
- `SceneFromMasterRegion(DreadMasterRegions region)` -> string
- `SceneFromSubRegion(DreadSubRegions region)` -> string

## RegionLoadingState (TypeDefIndex 3003)

Enum for region load state:
- `Unloaded = 0`
- `Loading = 1`
- `Loaded = 2`
- `Unloading = 3`

## RegionScene (TypeDefIndex 3004)

Nested private class of `RegionSceneManager`. Fields:
- `region`: `DreadMasterRegions`
- `scene`: `Scene`
- `state`: `RegionLoadingState`
- `needsLoading`: bool
- `needsUnloading`: bool
- `op`: `AsyncOperation`

Methods:
- `Load()`
- `Unload()`
- `SceneUnloaded(Scene s)`
- `SceneLoaded(Scene s, LoadSceneMode mode)`

## RegionSceneManager (TypeDefIndex 3006)

Inherits: `MonoSingleton<RegionSceneManager>`.

### Fields
- `regions`: `List<RegionScene>`
- `allowLoading`: bool
- `allowUnloading`: bool
- `initialLoadComplete`: bool
- `firstUpdateCountdown`: int
- `exceptionallyAllowedRegion`: `DreadMasterRegions`

### Methods
- `IsLoadingOrUnloading()` -> bool
- `AllowLoadingRegions(bool v)`
- `AllowLoadingRegions(bool load, bool unload)`
- `DisallowLoadingExcept(DreadMasterRegions region)`
- `IsLoadingAllowed(DreadMasterRegions region)` -> bool
- `IsLoadingAllowed()` -> bool
- `IsUnloadingAllowed()` -> bool
- `ResetRegions()`
- `OnEnable()`
- `OnRegionChanged()`
- `IsInitialLoadDone()` -> bool
- `Update()`

### Logic (inferred)
- `regions` list tracks all loaded/needed regions.
- `Update()` likely checks `needsLoading`/`needsUnloading` flags on `RegionScene` objects and calls `Load()`/`Unload()`.
- `OnRegionChanged()` triggered when player changes region (via event or property change).
- `AllowLoadingRegions` acts as a gate (e.g., during cutscenes or fast travel).
- `exceptionallyAllowedRegion` allows loading specific regions even if general loading is disabled.

## DreadMasterRegions (TypeDefIndex 3572)

25 values mapping to main map areas:
`None`, `Hallowshire`, `Endless`, `Clockwork`, `Starting`, `Underlands`, `VelaShip`, `MushroomIsle`, `ObservatoryIsle`, `DemoIsle`, `WikkanIsle`, `MinesHallow`, `MinesEndless`, `MinesClockwork`, `PlayerHouse`, `DungeonEmberian`, `DungeonEndless`, `DungeonClockwork`, `DesertIsland`, `GodWarIsland`, `CreatureIsland`, `Cradle`, `TinyIslands`, `CombatTestQuestionMark`, `CombatTestFortress`.

## DreadSubRegions (TypeDefIndex 3573)

23 values mapping to sub-areas (interiors/towns):
`None`, `HallowTown`, `EndlessTown`, `ClockworkTown`, `HallowCastle`, `PaeguthRuins`, `BigOlSphere`, `Pwyll_Tutorial`, `Pwyll_BlindingLight`, `Pwyll_Town`, `endgame_GodWarMech`, `endgame_CrashedEmberianShip`, `CombatTestQuestionMark`, `CombatTestFortress`, `EmberianHideout`, `DuchessIsland`, `UnderlandsCity`, `ClockworkRuins`, `ClockworkCorrupt`, `EndlessExIsle`, `UnderlandsCradle`, `Creature_Town`, `Creature_Intestines`.

## Streaming Schema for Android Port

1.  **Scene Mapping**: `RegionSceneLoader.SceneFromMasterRegion` maps enum to scene name (e.g., `REGION_Hallowshire`).
2.  **Async Loading**: Uses `AsyncOperation` (`RegionScene.op`). Should be tuned for 30fps on A51 (loading screen vs background streaming).
3.  **Memory Management**: `RegionSceneManager` unloads old regions (`needsUnloading`). For A51 (4GB RAM), strict unloading is critical.
4.  **State Gating**: Use `AllowLoadingRegions(false)` during heavy events (combat start, cutscenes) to prevent hitches.