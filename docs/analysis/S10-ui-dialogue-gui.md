# S10 — UI Analysis: DelusionGUI and DialogueTree

**Date:** 2026-12-08  
**Session:** S10  
**Task:** UI/UX analysis of core GUI classes

## 1. DialogueTree (TypeDefIndex 2982)

### Overview
- **Base class:** `NodeGraph`
- **Location:** `dump.cs` lines 209641-209649
- **Purpose:** Core dialogue system using XNode graph-based approach

### Methods
- `GetRootNode(): DialogueGraphNode` — Retrieves the root node of the dialogue graph
- `.ctor()` — Default constructor

### Architecture Notes
- Uses XNode library for visual dialogue graph editing
- `DialogueGraphNode` represents individual dialogue nodes
- Graph-based structure allows complex branching dialogues
- Likely serialized as asset (ScriptableObject or MonoBehaviour)

## 2. DelusionGUI System

### 2.1 MenuState Enum (TypeDefIndex 3479)

```csharp
public enum DelusionGUI.MenuState {
    inactive = 0,    // No menu active
    pause = 1,       // Pause menu
    title = 2,       // Title screen
    cinematic = 3    // Cinematic mode
}
```

**Usage:** Controls which canvas is active and input routing.

### 2.2 GamePanelState Enum (TypeDefIndex 3480)

```csharp
public enum DelusionGUI.GamePanelState {
    inactive = 0,           // No panel
    activePanel = 1,        // General panel
    activeSpeech = 2,       // Dialogue/speech panel
    activeChoice = 3,       // Choice selection
    activeRoll = 4,         // Dice/roll UI
    activeRest = 5,         // Rest interface
    activeShop = 6,         // Shop/trading
    activeCraft = 7,        // Crafting
    activeBook = 8,         // Book/lore reading
    activeQuestNote = 9,    // Quest notes
    activeCharCreation = 10,// Character creation
    cinematic = 11,         // Cinematic UI
    playerHouse = 12,       // Player house UI
    debugSpawn = 13         // Debug spawn menu
}
```

**Usage:** Manages game panel overlays during gameplay.

### 2.3 DelusionGUI Class (TypeDefIndex 3482)

#### Base Class
- `MonoSingleton<DelusionGUI>` — Singleton pattern

#### Key Fields

**State Management:**
- `menuState: MenuState` — Current menu state
- `gamePanelState: GamePanelState` — Current game panel state
- `hideUseIcon: bool` — Hide interaction icon
- `cursorEnabled: bool` — Mouse cursor visibility

**Canvas Management:**
- `menuCanvas: GameObject` — Main menu canvas
- `gamePanelCanvas: GameObject` — In-game panel canvas
- `hudCanvas: GameObject` — Heads-up display canvas
- `hudToggle: GameObject` — HUD toggle reference

**HUD Objects:**
- `flashScript: HUDFlashScript` — Damage/status flash effects
- `enemyHealthBar: EnemyHealthBar` — Enemy health display
- `scopeScreen: GameObject` — Sniper scope overlay
- `fadeCanvasScript: FadeCanvas` — Screen fade transitions
- `hideWhileOnAirship: GameObject[]` — Objects hidden during airship mode

**Managers:**
- `delusionCinematics: DelusionCinematics` — Cinematics manager
- `controls: DelusionInputAsset` — Input configuration

**Events (CompilerGenerated Actions):**
- `OnGUIExit: Action` — Fired when GUI closes
- `OnScreenFadeComplete: Action` — Fired when screen fade completes
- `OnGUIChange: Action` — Fired on any GUI state change

**Static:**
- `instance: DelusionGUI` — Singleton instance
- `UseConsoleLayout: bool` — Console layout flag (readonly)

#### Key Methods

**Lifecycle:**
- `Init()` — Initialize GUI system
- `OnEnable()` — Setup on enable
- `OnDestroy()` — Cleanup on destroy
- `Restart()` — Reset GUI state

**Menu Control:**
- `ToggleMenuCanvas(MenuState, bool)` — Switch menu canvas with optional sound
- `ToggleCinematics(bool, MenuState)` — Toggle cinematic mode

**Input Handling:**
- `MenuInput(bool fromSystem)` — Handle menu input
- `CancelInput()` — Cancel current input
- `TryCloseConfirmScreen(): bool` — Attempt to close confirmation dialog
- `InventoryInput()` — Handle inventory input
- `InventoryIsActive(): bool` — Check if inventory is open

**Inventory:**
- `TriggerInventory()` — Open/inventory toggle

**Audio Journal:**
- `PlayAudioJournalOpen()` — Audio journal opened sound
- `PlayAudioJournalClose()` — Audio journal closed sound

**Screen Effects:**
- `ScreenFadeCompleted()` — Called when fade animation completes

#### Internal Coroutine
- `<DelayedGUIChange>d__47` — Async GUI state change with frame delay
  - `delayFrames: int` — Number of frames to delay
  - Used for smooth transitions

## 3. Mobile Porting Implications

### 3.1 Canvas Architecture
**Current:** Three separate canvases (menu, gamePanel, hud)  
**Mobile Consideration:**
- Canvas culling is important for performance
- Consider merging canvases if possible, or ensure proper layer ordering
- CanvasScaler needs adjustment for 1080x2400 resolution (Samsung A51)

### 3.2 Input System
**Current:** Complex input handling with action maps (from S05)  
**Mobile Consideration:**
- Touch input needs virtual joysticks and buttons
- Menu navigation must work with touch
- Cinematic mode needs touch skip functionality

### 3.3 UI Scaling
**Current:** Likely designed for 16:9 or 16:10  
**Mobile Target:** 20:9 aspect ratio (1080x2400)
- Need CanvasScaler with "Scale With Screen Size"
- Reference resolution should be 1080x2400 or 720x1600
- Match mode: Width or Height+Width (0.5)

### 3.4 Performance
**Concerns:**
- Multiple canvases = multiple rebuilds
- `ActiveSpeech`, `ActiveChoice`, `ActiveShop` states may have complex layouts
- Fade transitions use CanvasGroup (alpha manipulation) — acceptable

**Recommendations:**
- Use Canvas Group culling when panels inactive
- Consider object pooling for frequently toggled UI elements
- Test on Mali-G72 for fill-rate bottlenecks

### 3.5 Dialogue System
**XNode Integration:**
- Graph-based dialogues are serialized assets
- Should work on Android without changes
- Memory footprint: graph nodes stored in memory during dialogue

## 4. Dependencies

- **XNode** — Dialogue graph system
- **TextMeshPro** — Text rendering (mentioned in FACTS.md stack)
- **Unity UI (uGUI)** — Canvas-based UI system
- **Cinemachine** — May be used for cinematic camera during `cinematic` states
- **DelusionInput** — Input system integration
- **DelusionCinematics** — Cinematic sequence management

## 5. Next Steps for Implementation

1. **Canvas Setup:**
   - Create CanvasScaler configurations for mobile resolutions
   - Test safe areas (notch handling for Android 13)

2. **Input Bridge:**
   - Map touch controls to existing action maps (S05)
   - Implement virtual joystick for movement during gameplay
   - Touch-friendly menu navigation

3. **Performance Testing:**
   - Profile canvas rebuilds with multiple panels active
   - Test memory usage with dialogue graphs loaded

4. **Safe Area Support:**
   - Implement notch/safe area handling for 1080x2400 display
   - Ensure HUD elements don't conflict with system UI

5. **Dialogue UI:**
   - Verify XNode graphs load correctly on Android
   - Test dialogue pacing and touch interaction

---

**Extracted from:** `dump.cs` lines 209641-209649, 228047-228218  
**Analysis file:** `tmp/S10-ui-extract.txt`  
**Related sessions:** S05 (Input), S04 (DelusionManager), S07 (Settings)