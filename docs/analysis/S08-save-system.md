# S08: Save System Analysis

## Overview

The save system in Dread Delusion is built around three layers:

1. **`DelusionSave`** — the central MonoBehaviour singleton that orchestrates all save/load operations.
2. **`ISaveable`** — an interface implemented by ~15+ scene objects that each capture/restore their own state.
3. **Kittehface Framework 20** — a third-party save framework providing file I/O, encryption, and cloud sync via `UserData`, `Profiles`, and related classes.

---

## 1. `DelusionSave` (TypeDefIndex: 3581)

### Class Signature

```csharp
public class DelusionSave : MonoSingleton<DelusionSave>
```

`MonoSingleton<T>` is a generic singleton pattern for MonoBehaviour, ensuring exactly one instance per scene.

### Key Fields

| Field | Type | Purpose |
|-------|------|---------|
| `saveSlot` | `SaveSlot` | Currently active save slot |
| `saveGameName` | `string` | Name of the save game |
| `demoSaveGameName` | `string` | Name for demo saves |
| `InitialFactsDB` | `FactDB` | Default facts loaded at game start |
| `saveIconScript` | `SaveIcon` | UI component for save slot icons |
| `loadedState` | `Dictionary<string, object>` | Captured state from all `ISaveable` objects |
| `m_facts` | `FactDB` | Current runtime facts database |
| `OnFactChange` | `Action` | Fired when a fact changes |
| `OnLoad` | `Action` | Fired after a save is loaded |

### Key Methods

#### Core Save/Load Flow

```csharp
public void Save()                    // Trigger save to current slot
public void Load()                    // Load from current slot
public void SaveFile(object data)     // Save arbitrary object data
public void LoadFile()                // Load arbitrary object data
```

#### State Capture/Restore

```csharp
public void CaptureState(Dictionary<string, object> state)   // Collect state from all ISaveable
public void RestoreState(Dictionary<string, object> state, bool restoreSaveables = true)
public Dictionary<string, object> GetLoadedState()
```

#### File Management

```csharp
public string GetPathFromSaveFile(SaveSlot slot)    // Resolve file path for a slot
public void ChangeSaveSlot(SaveSlot slot)            // Switch active save slot
public void EraseData(SaveSlot slot)                  // Delete a save slot
public void CheckFile(SaveSlot slot)                  // Check if save file exists
public bool CheckDataIsCorrupt_Error(SaveSlot slot)   // Validate save file integrity
```

#### Iterator Methods

```csharp
// DelayedRestoreSaveable uses an iterator state machine (<DelayedRestoreSaveable>d__44)
// to restore ISaveable objects over multiple frames
public void DelayedRestoreSaveable()
```

#### Demo Level Helpers

```csharp
public void DemoLevelOne()
public void DemoLevelTwo()
public void SaveSlo...   // Save slot related
```

### Data Flow

```
[User Action]
     |
     v
DelusionSave.Save()
     |
     +---> CaptureState() -> populates loadedState dict from all ISaveable objects
     |
     +---> SaveFile() -> serializes loadedState via UserData to disk
     |
     +---> SaveActions(PlayerData) -> triggers per-object save hooks
     |
     v
[Disk File]
```

```
[User Action: Load]
     |
     v
DelusionSave.Load()
     |
     +---> LoadFile() -> deserializes file into loadedState dict
     |
     +---> RestoreState() -> restores each ISaveable from loadedState
     |        |
     |        +---> ImmediateRestoreAirship()
     |        +---> DelayedRestoreSaveable() (iterator)
     |
     +---> LoadActions(PlayerData) -> triggers per-object load hooks
     |
     +---> OnLoad.Invoke()
     |
     v
[Game State Restored]
```

---

## 2. `ISaveable` Interface (TypeDefIndex: 3121)

```csharp
public interface ISaveable
{
    object CaptureState();
    void RestoreState(object state);
}
```

Two methods only. Every implementer captures its own state into a serializable object and restores from that object.

### Implementers (from dump.cs)

| Class | TypeDefIndex | Line |
|-------|-------------|------|
| `AirshipController` | 2873 | 209078 |
| `EnemySpawner` | 2950 | 211774 |
| `EnemyFactionChanger` | 2955 | 212477 |
| `PlayerHouse` | 3021 | 213305 |
| `PlayerHouseTrophy` | 3024 | 213665 |
| `PlayerHouseWeapon` | 3025 | 213776 |
| `RestableBed` | 3031 | 213881 |
| ... | | |

Additional implementers were found across the dump — the pattern is consistent: each MonoBehaviour that holds mutable world state implements `ISaveable` to participate in the save/load cycle.

### Design Pattern

- Each object serializes its state into a plain serializable object (often a `Dictionary<string, object>` or a custom data class).
- `DelusionSave` calls `CaptureState()` on each `ISaveable` via `FindObjectsOfType<ISaveable>()` and stores results in `loadedState` keyed by object name or path.
- On load, `RestoreState()` is called in reverse — some objects restore immediately (`ImmediateRestoreAirship`), others are deferred through the `DelayedRestoreSaveable` iterator to spread the work across frames.

---

## 3. `SaveSlot` Enum (TypeDefIndex: 3578)

```csharp
public enum SaveSlot
{
    None = 0,
    Save1 = 1,
    Save2 = 2,
    Save3 = 3
}
```

A plain serializable int-valued enum. Three save slots plus `None` (no active save). The enum value is what gets stored in save files and used for file path resolution.

---

## 4. `PlayerData` (Internal Class)

`PlayerData` is a private nested class within `DelusionSave`:

```csharp
private class PlayerData
{
    public SaveSlot dataSaveSlot;
    public CharacterStats savedStats;
    public InventoryData savedInventory;
}
```

Holds the per-save data bundle: which slot, the player's stats, and their inventory. Used internally by `SaveActions(PlayerData)` and `LoadActions(PlayerData)` to coordinate the save/load of player-specific data.

---

## 5. `FactDB` (TypeDefIndex: 3583)

### Purpose

Stores boolean and integer facts that track game state (quest completion, world changes, NPC states, etc.).

### Fields

```csharp
public class FactDB
{
    private Dictionary<string, bool> m_boolFacts;
    private Dictionary<string, int>  m_intFacts;
}
```

### Key Methods

```csharp
public void SetBool(string key, bool value)
public bool GetBool(string key)
public void SetInt(string key, int value)
public int  GetInt(string key)
public void AddBoolFact(FactDB factDB)       // Merge another FactDB's bool facts
public void AddIntFact(FactDB factDB)         // Merge another FactDB's int facts
public FactSaveData GetSaveData()             // Serialize to FactSaveData
public void LoadFromSaveData(FactSaveData data) // Deserialize from FactSaveData
```

### `FactSaveData` (TypeDefIndex: 3584)

```csharp
public class FactSaveData
{
    public List<string> keys;
    public List<bool>   boolValues;
    public List<int>    intValues;
}
```

Parallel lists for serialization — keys, bool values, and int values stored as separate lists for BinaryFormatter-friendly serialization.

### Role in Save System

- `DelusionSave.InitialFactsDB` holds default facts (fresh game state).
- `DelusionSave.m_facts` holds the current runtime facts.
- On save: facts are merged and serialized via `FactSaveData`.
- On load: facts are restored from `FactSaveData`.
- `OnFactChange` action fires when any fact changes, allowing UI/systems to react.

---

## 6. `CharacterStats` (ScriptableObject)

### Purpose

Holds all player state as a ScriptableObject — stats, inventory references, buffs, alchemy knowledge, world state, and progression.

### Key Fields (from dump)

| Field | Type | Purpose |
|-------|------|---------|
| Core stats | `int` | might, guile, wisdom, persona |
| `health`, `maxHealth` | `int` | Player health |
| `mana`, `maxMana` | `int` | Player mana |
| `stamina`, `maxStamina` | `int` | Player stamina |
| `inventoryQuickslots` | `List<...>` | Quickslot item references |
| `alchemyCombos` | `List<...>` | Discovered alchemy recipes |
| `buffs` | `List<...>` | Active buffs/debuffs |
| `worldState` | `FactDB` or similar | World state tracking |
| `daysPlayed` | `int` | Total days in game |
| `difficulty` | `int` | Current difficulty setting |
| `savedInventory` | `InventoryData` | Reference to inventory |

### Role in Save System

- `CharacterStats` is a ScriptableObject created at game start.
- On save: `DelusionSave` captures `CharacterStats` state and stores it in `PlayerData`.
- On load: `CharacterStats` is restored from saved data.
- The ScriptableObject pattern allows easy reference sharing between save/load and runtime.

---

## 7. `InventoryData` (ScriptableObject)

### Purpose

Holds the player's inventory as a ScriptableObject.

### Key Fields

| Field | Type | Purpose |
|-------|------|---------|
| `items` | `List<ItemInstance>` | All items in inventory |

### `ItemInstance`

Each `ItemInstance` represents a single inventory item with:
- Item reference (what kind of item)
- Quantity
- Stack state
- Any per-instance modifications (enchantments, etc.)

### Role in Save System

- `InventoryData` is referenced by `CharacterStats.savedInventory`.
- On save: inventory items are captured and serialized.
- On load: inventory is restored from saved `ItemInstance` data.
- `RefreshItemFacts()` in `DelusionSave` likely syncs item-related facts after load.

---

## 8. `SaveData` (Generic Container)

### Purpose

A generic serializable container for storing arbitrary key-value pairs with activation tracking.

### Key Fields/Methods

- Stores `int`, `float`, `bool` values
- Tracks which values are "activated" (i.e., have been set/used)
- Used as a lower-level storage mechanism within the save system

---

## 9. Kittehface Framework 20 — `UserData` Backend

### `UserData` (Static Class)

The core file I/O layer. Handles:

| Feature | Detail |
|---------|--------|
| **Async I/O** | All file operations are queued via `currentOperation` / `pendingOperations` |
| **Encryption** | `SupportsEncryption` flag; per-file `useEncryption` setting |
| **Cloud Sync** | `cloudEnabled` per file |
| **Subdirectories** | `SAVE_SUBDIRECTORY_SEPARATOR = "KFSUBDIR"` for nested save paths |
| **Registration** | `RegisterDataType(Type)` registers serializable types |
| **Profiles** | Per-profile file mounts via `MountedUserDataFiles` |

### Key Static Fields

```csharp
private static string PersistentDataPath;          // Base save directory
private static bool   SupportsEncryption;
private static List<Type> RegisteredDataTypes;
public static WriteMode SystemWriteMode;
private static Dictionary<Profiles.Profile, Dictionary<string, OperableFile>> MountedUserDataFiles;
private static Operation currentOperation;
private static Queue<Operation> pendingOperations;
private const string SAVE_SUBDIRECTORY_SEPARATOR = "KFSUBDIR";
```

### `UserData.OperableFile`

Backing fields for individual save files:

| Field | Purpose |
|-------|---------|
| `useEncryption` | Whether this file is encrypted |
| `cloudEnabled` | Whether this file syncs to cloud |
| `prettyPrint` | JSON formatting |
| `useBinarySerialization` | Binary vs JSON |
| `saveSubdirectory` | Use KFSUBDIR subdirectory |
| `directoryName` | Target directory |
| `fileRequiredBlocks` | Required data blocks |
| `screenshotBytes` | Attached screenshot data |
| `fileDateTime` | Last modified timestamp |

### `UserDataInterface` (TypeDefIndex: 9670)

Higher-level wrapper:

```csharp
public static class UserDataInterface
{
    public static bool Initialized { get; set; }
    public static UserData.File SaveDataFile { get; set; }
    private const string PlatformPrefsKey = "platformPrefs";
    private const string ApplicationTitle = "Dread Delusion";
}
```

- Uses `Application.persistentDataPath` (via `GetPersistentDataPathApplicationSpecific` free function) as the base directory.
- Manages initialization lifecycle and platform-specific preferences.

### `Profiles` System

```csharp
public class Profiles.Profile
{
    public bool isEmulated;
    public bool isDummy;
    public long? LoginJoystickSystemID;  // Platform login ID (Steam, PSN, etc.)
}
```

- `StandaloneProfile` / `StandaloneProfilesImpl` for standalone (non-console) platforms.
- Profiles determine which `OperableFile` mounts are active — on mobile, this maps to a single local profile.
- `LoginJoystickSystemID` (Nullable\<long\>) supports platform-specific user identification.

---

## 10. Mobile Port Implications

### What Works As-Is

- The core `DelusionSave` / `ISaveable` / `FactDB` / `CharacterStats` / `InventoryData` architecture is platform-agnostic.
- `Application.persistentDataPath` works on Android (maps to `/data/data/<package>/files` or app-specific external storage).
- The save file format (JSON or BinaryFormatter via `UserData`) is platform-independent.

### What Needs Attention

| Area | Issue | Mitigation |
|------|-------|------------|
| **Encryption** | `SupportsEncryption` may rely on platform APIs | Verify on Android; fall back to unencrypted if needed |
| **Cloud Sync** | `cloudEnabled` depends on platform services (Steam Cloud, PSN, etc.) | Disable for Android; implement Google Play Games save or local-only |
| **Profiles** | `LoginJoystickSystemID` is platform-specific | Use standalone profile on Android |
| **Binary Serialization** | `BinaryFormatter` is deprecated in .NET 8+ | Consider switching to JSON (`useBinarySerialization = false`) |
| **File I/O** | Async operation queue may need thread safety review on Android | Test with concurrent save/load scenarios |
| **Save Slot Naming** | `GetPathFromSaveFile` uses `PersistentDataPath` + slot | Ensure Android storage permissions are handled |

### Recommended Approach

1. **Keep the existing save architecture** — it's well-structured and platform-agnostic.
2. **Use `StandaloneProfile`** for Android — no platform login required.
3. **Switch to JSON serialization** (`useBinarySerialization = false`) for forward compatibility.
4. **Implement local-only saves** — disable cloud sync for Android launch.
5. **Test encryption** on Android — if unavailable, use `SupportsEncryption = false`.
6. **Verify `persistentDataPath`** resolves correctly on Android's scoped storage model.