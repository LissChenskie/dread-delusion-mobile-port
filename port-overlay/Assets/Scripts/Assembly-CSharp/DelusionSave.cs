using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class DelusionSave : MonoSingleton<DelusionSave>
{
	[CompilerGenerated]
	private sealed class _003CDelayedRestoreSaveable_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Dictionary<string, object> state;

		public Dictionary<string, object> restoreState;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedRestoreSaveable_003Ed__44(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public SaveSlot saveSlot;

	public string saveGameName;

	public string demoSaveGameName;

	public InitialFacts InitialFactsDB;

	public SaveIcon saveIconScript;

	private Dictionary<string, object> loadedState;

	// Порт: слот, чьё состояние сейчас лежит в памяти. Нужен, чтобы при смене слота не тащить чужой прогресс в пустой слот.
	private SaveSlot loadedSlot = SaveSlot.Save1;

	private FactDB m_facts;

	public Action OnFactChange;

	public Action OnLoad;

	// Порт (batch26): минимальный сейв на PlayerPrefs (JSON фактов + позиция игрока).
	// Формат НЕ совместим с оригинальным шифрованным UserData — это срез до порта формата.
	public FactDB Facts
	{
		get
		{
			if (m_facts == null)
			{
				m_facts = new FactDB();
			}
			return m_facts;
		}
	}

	private void Start()
	{
	}

	public override void Init()
	{
		if (m_facts == null)
		{
			m_facts = new FactDB();
		}
		loadedSlot = saveSlot;
		if (UnityEngine.PlayerPrefs.HasKey(PortSaveSlots.Key("PortSaveFacts")))
		{
			Load();
		}
		UnityEngine.Debug.Log("[DelusionSave] Init (port)");
	}

	public override void OnDestroy()
	{
	}

	// Защита от повторного входа: обработчики OnFactChange (DelusionCharPanels.RefreshStats, DelusionMenu.RefreshSaveButtons)
	// сами вызывают DelusionStats.RefreshStats -> FactDB.SetFact -> TriggerFactEvent. Без защиты это бесконечная рекурсия,
	// которая на заглавном экране заканчивалась переполнением стека (лог устройства: тысячи вложенных вызовов за одну мс).
	private bool inFactEvent;

	public void TriggerFactEvent()
	{
		if (inFactEvent)
		{
			return;
		}
		inFactEvent = true;
		try
		{
			OnFactChange?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] OnFactChange failed: {ex.Message}");
		}
		finally
		{
			inFactEvent = false;
		}
	}

	public void ChangeSaveSlot(SaveSlot slot)
	{
		saveSlot = slot;
	}

	public void DemoLevelOne()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.demoLevel = DelusionManager.DemoLevel.OpenWorldDemo;
		saveSlot = SaveSlot.Save1;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void DemoLevelTwo()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.demoLevel = DelusionManager.DemoLevel.PlayerHouseDemo;
		saveSlot = SaveSlot.Save1;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	// ISIL SaveSlotOne/Two/Three: quickStartingGame=false, выбор слота; пустой слот -> экран сложности,
	// занятый -> сразу загрузка игры. Раньше порт только запоминал номер слота, и нажатие на слот ничего не делало.
	public void SaveSlotOne()
	{
		SelectSlot(SaveSlot.Save1);
	}

	public void SaveSlotTwo()
	{
		SelectSlot(SaveSlot.Save2);
	}

	public void SaveSlotThree()
	{
		SelectSlot(SaveSlot.Save3);
	}

	private void SelectSlot(SaveSlot slot)
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.quickStartingGame = false;
		saveSlot = slot;
		bool exists = CheckFile(slot);
		UnityEngine.Debug.Log($"[DelusionSave] slot {slot} selected, has save={exists}");
		if (!exists)
		{
			// Пустой слот = новая игра: убрать остатки позиции/статов и сбросить персонажа в памяти.
			PortPositionStore.Clear(slot);
			UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveStats", slot));
			var freshStats = DelusionStats.Instance;
			if (freshStats != null && freshStats.characterStats != null) freshStats.characterStats.ResetStats();
			var menu = DelusionMenu.Instance;
			if (menu != null)
			{
				menu.ActivateDifficultyScreen();
				return;
			}
			UnityEngine.Debug.LogError("[DelusionSave] DelusionMenu missing: difficulty screen unavailable, starting with current difficulty");
		}
		StartNewGame(slot);
	}

	public void StartNormalMode()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.SetHardMode(DifficultyMode.NormalMode);
		// PS5ProgressActivity.Start() в оригинале — PS5-only, на Android пропущен.
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void StartHardMode()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.SetHardMode(DifficultyMode.HardMode);
		// PS5ProgressActivity.Start() в оригинале — PS5-only, на Android пропущен.
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void QuickSaveSlotOne()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.quickStartingGame = true;
		saveSlot = SaveSlot.Save1;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void QuickSaveSlotTwo()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.quickStartingGame = true;
		saveSlot = SaveSlot.Save2;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void QuickSaveSlotThree()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.quickStartingGame = true;
		saveSlot = SaveSlot.Save3;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.mainPlayScene : null);
	}

	public void DebugSlotOne()
	{
		saveSlot = SaveSlot.Save1;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.debugScene : null);
	}

	public void DebugSlotTwo()
	{
		saveSlot = SaveSlot.Save2;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.debugScene : null);
	}

	public void DebugSlotThree()
	{
		saveSlot = SaveSlot.Save3;
		var sc = DelusionSceneControl.Instance;
		StartGameScene(saveSlot, sc != null ? sc.debugScene : null);
	}

	private void StartNewGame(SaveSlot slot)
	{
		var sc = DelusionSceneControl.Instance;
		StartGameScene(slot, sc != null ? sc.mainPlayScene : null);
	}

	private void StartDebugScene(SaveSlot slot)
	{
		var sc = DelusionSceneControl.Instance;
		StartGameScene(slot, sc != null ? sc.debugScene : null);
	}

	private void StartGameScene(SaveSlot slot, string sceneName)
	{
		if (!CheckDataIsCorrupt_Error(slot))
	{
			var dm = DelusionManager.Instance;
			if (dm != null) dm.StartGame(sceneName);
			return;
		}
		var note = DelusionNote.Instance;
		if (note != null) note.StartSimpleNote("EmblemCross", "CORRUPT_DATA_NOTE", false);
		UnityEngine.Debug.LogError("DATA IS CORRUPT");
	}

	public void ResetGameSave()
	{
		// ISIL ResetGameSave: только состояние в ПАМЯТИ (loadedState = new Dictionary). Раньше порт удалял
		// сохранение из PlayerPrefs — а GameReset вызывается при возврате в меню и в TitleScreenScene.Start,
		// т.е. прогресс стирался при каждом запуске. Удаление данных с диска — только EraseData(slot).
		loadedState = new Dictionary<string, object>();
		var tasksReset = DelusionTasks.Instance;
		if (tasksReset != null)
		{
			tasksReset.Restart();
		}
		Facts.ResetFacts();
		UnityEngine.Debug.LogWarning("Resetting game data.");
	}

	public void DebugTestSave()
	{
	}

	public void Save()
	{
		// Порт: слот сменился, а Load() ещё не вызывался — в памяти состояние ДРУГОГО слота. Не перезаписываем им выбранный слот.
		if (loadedSlot != saveSlot)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] Save skipped: in-memory state belongs to {loadedSlot}, selected slot is {saveSlot} (Load() not called yet)");
			return;
		}
		string json = UnityEngine.JsonUtility.ToJson(Facts.GetFactsSaveData());
		// Резервная копия предыдущего сейва: если новый окажется повреждённым, Load() откатится на неё.
		string previous = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveFacts"), null);
		if (!string.IsNullOrEmpty(previous))
		{
			UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveFactsBak"), previous);
		}
		UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveFacts"), json);
		// Batch42: инвентарь — отдельным ключом PortSaveInventory (DelusionInventory).
		var invSave = DelusionInventory.Instance;
		if (invSave != null)
		{
			invSave.SaveInventoryToPrefs();
		}
		// Batch45: задачи — отдельным ключом PortSaveTasks (DelusionTasks).
		var tasksSave = DelusionTasks.Instance;
		if (tasksSave != null)
		{
			tasksSave.SaveTasksToPrefs();
		}
		// Позиция — только безопасная (на земле, конечные координаты); иначе остаётся прошлая.
		PortPositionStore.TrySave(PlayerMove.instance, false);
		// Статы персонажа (statsAsJSON оригинала) — отдельным ключом PortSaveStats.
		SaveStatsToPrefs();
		// Batch93: общее ISaveable-состояние всех SaveableObject сцены — в PlayerPrefs.
		CaptureSaveablesToPrefs();
		UnityEngine.PlayerPrefs.Save();
		UnityEngine.Debug.Log("[DelusionSave] Save (port) facts+position");
	}

	public void Load()
	{
		// Порт: слот сменился с момента последнего Load/Save — в памяти состояние другого слота.
		// Сбрасываем, иначе пустой слот стартует с чужими фактами/инвентарём/задачами, а сохранение перезапишет свой слот чужими данными.
		if (loadedSlot != saveSlot)
		{
			UnityEngine.Debug.Log($"[DelusionSave] slot changed {loadedSlot} -> {saveSlot}: reset in-memory state");
			loadedSlot = saveSlot;
			ResetInMemoryState();
		}
		// Основной сейв, затем резервная копия. Раньше повреждённый JSON молча оставался навсегда,
		// а пустой/некорректный объект мог тихо обнулить факты.
		string[] keys = new string[2] { PortSaveSlots.Key("PortSaveFacts"), PortSaveSlots.Key("PortSaveFactsBak") };
		bool loaded = false;
		for (int i = 0; i < keys.Length && !loaded; i++)
		{
			string json = UnityEngine.PlayerPrefs.GetString(keys[i], null);
			if (string.IsNullOrEmpty(json))
			{
				continue;
			}
			try
			{
				var data = UnityEngine.JsonUtility.FromJson<FactSaveData>(json);
				if (data == null)
				{
					continue;
				}
				Facts.LoadFacts(data);
				loaded = true;
				if (i > 0)
				{
					UnityEngine.Debug.LogWarning("[DelusionSave] primary save unreadable, restored from backup");
					UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveFacts"), json);
					UnityEngine.PlayerPrefs.Save();
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[DelusionSave] Load of {keys[i]} failed: {ex.Message}");
			}
		}
		if (!loaded)
		{
			UnityEngine.Debug.Log("[DelusionSave] Load (port): no usable save data");
			return;
		}
		loadedState = new Dictionary<string, object>();
		// Batch42: восстановить инвентарь (если синглтон уже создан; иначе подхватит его Init).
		var invLoad = DelusionInventory.Instance;
		if (invLoad != null)
		{
			invLoad.LoadInventoryFromPrefs();
		}
		// Batch45: восстановить задачи (если синглтон уже создан; иначе подхватит его Init).
		var tasksLoad = DelusionTasks.Instance;
		if (tasksLoad != null)
		{
			tasksLoad.LoadTasksFromPrefs();
		}
		// Статы персонажа (если в слоте есть PortSaveStats).
		LoadStatsFromPrefs();
		// Batch93: восстановить общее ISaveable-состояние SaveableObject сцены.
		RestoreSaveablesFromPrefs();
		// по ISIL RestoreState: после инвентаря и статов пересчитать экипировку, факты предметов и бонусы предыстории
		if (invLoad != null) invLoad.RefreshAllItemsFromDatabase();
		var equipLoad = DelusionEquipment.Instance;
		if (equipLoad != null) equipLoad.ReEquipAllItems();
		RefreshItemFacts();
		var statsLoad = DelusionStats.Instance;
		if (statsLoad != null && statsLoad.characterStats != null)
		{
			statsLoad.RefreshStoryModifiers();
			statsLoad.RefreshStats();
		}
		try
		{
			OnLoad?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] OnLoad failed: {ex.Message}");
		}
		UnityEngine.Debug.Log("[DelusionSave] Load (port) facts applied");
	}

	private void SaveFile(object state)
	{
	}

	private Dictionary<string, object> LoadFile()
	{
		return null;
	}

	// Порт: сейв считается повреждённым, только если запись есть, но НИ основной JSON, НИ резервная копия не читаются.
	// (Если читается хотя бы резерв — Load() откатится на него.)
	public bool CheckDataIsCorrupt_Error(SaveSlot slot)
	{
		string[] baseKeys = new string[2] { "PortSaveFacts", "PortSaveFactsBak" };
		bool anyPresent = false;
		foreach (string baseKey in baseKeys)
		{
			string key = PortSaveSlots.Key(baseKey, slot);
			if (!UnityEngine.PlayerPrefs.HasKey(key))
			{
				continue;
			}
			anyPresent = true;
			if (IsReadableFactsJson(UnityEngine.PlayerPrefs.GetString(key, null)))
			{
				return false;
			}
		}
		return anyPresent;
	}

	private static bool IsReadableFactsJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return false;
		}
		try
		{
			return UnityEngine.JsonUtility.FromJson<FactSaveData>(json) != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	// Порт: полный сброс состояния в памяти (факты, задачи, инвентарь, снимок saveables) под новый/другой слот.
	private void ResetInMemoryState()
	{
		loadedState = new Dictionary<string, object>();
		var tasksReset = DelusionTasks.Instance;
		if (tasksReset != null)
		{
			tasksReset.Restart();
		}
		var invReset = DelusionInventory.Instance;
		if (invReset != null)
		{
			invReset.ResetInventoryForNewSlot();
		}
		// Статы предыдущего слота не должны перетекать в пустой/другой слот.
		var statsReset = DelusionStats.Instance;
		if (statsReset != null && statsReset.characterStats != null)
		{
			statsReset.characterStats.ResetStats();
			// ResetStats гасит charHardMode, а сложность выбирается ДО Load() — возвращаем выбор игрока.
			var dmMode = DelusionManager.Instance;
			if (dmMode != null) statsReset.characterStats.charHardMode = dmMode.hardMode;
		}
		Facts.ResetFacts();
	}

	private void CaptureState(Dictionary<string, object> state)
	{
		// Batch93: снимок всех зарегистрированных SaveableObject (in-memory формат; на диск — CaptureSaveablesToPrefs).
		if (state == null)
		{
			return;
		}
		var captured = new Dictionary<string, object>();
		var lookup = SaveableObject.GlobalLookup;
		if (lookup != null)
		{
			foreach (var pair in lookup)
			{
				if (pair.Value == null)
				{
					continue;
				}
				try
				{
					object value = pair.Value.CaptureState();
					if (value != null)
					{
						captured[pair.Key] = value;
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogWarning($"[DelusionSave] capture '{pair.Key}' failed: {ex.Message}");
				}
			}
		}
		state["port_saveables"] = captured;
	}

	public Dictionary<string, object> GetLoadedState()
	{
		return loadedState;
	}

	private void RestoreState(Dictionary<string, object> state, bool restoreSaveables = true)
	{
		// Batch93: применение снимка CaptureState к SaveableObject сцены.
		if (!restoreSaveables || state == null)
		{
			return;
		}
		if (!state.TryGetValue("port_saveables", out object raw) || !(raw is Dictionary<string, object> captured))
		{
			return;
		}
		foreach (var pair in captured)
		{
			var target = SaveableObject.FindById(pair.Key);
			if (target != null)
			{
				target.RestoreState(pair.Value);
			}
		}
	}

	[Serializable]
	private class PortItemListWrapper
	{
		public List<ItemInstance> items;
	}

	private void CaptureSaveablesToPrefs()
	{
		var lookup = SaveableObject.GlobalLookup;
		if (lookup == null || lookup.Count == 0)
		{
			return;
		}
		var ids = new List<string>();
		foreach (var pair in lookup)
		{
			if (pair.Value == null || string.IsNullOrEmpty(pair.Key))
			{
				continue;
			}
			object state = null;
			try
			{
				state = pair.Value.CaptureState();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[DelusionSave] capture '{pair.Key}' failed: {ex.Message}");
				continue;
			}
			if (state == null)
			{
				continue;
			}
			string payload = null;
			string typeName = null;
			try
			{
				if (state is string textState)
				{
					typeName = typeof(string).AssemblyQualifiedName;
					payload = textState;
				}
				else if (state is bool boolState)
				{
					typeName = typeof(bool).AssemblyQualifiedName;
					payload = boolState.ToString();
				}
				else if (state is int intState)
				{
					typeName = typeof(int).AssemblyQualifiedName;
					payload = intState.ToString(System.Globalization.CultureInfo.InvariantCulture);
				}
				else if (state is float floatState)
				{
					typeName = typeof(float).AssemblyQualifiedName;
					payload = floatState.ToString(System.Globalization.CultureInfo.InvariantCulture);
				}
				else if (state is List<ItemInstance> itemList)
				{
					var wrapper = new PortItemListWrapper();
					wrapper.items = itemList;
					typeName = typeof(PortItemListWrapper).AssemblyQualifiedName;
					payload = UnityEngine.JsonUtility.ToJson(wrapper);
				}
				else
				{
					typeName = state.GetType().AssemblyQualifiedName;
					payload = UnityEngine.JsonUtility.ToJson(state);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[DelusionSave] serialize '{pair.Key}' failed: {ex.Message}");
				continue;
			}
			if (payload == null)
			{
				continue;
			}
			UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveable_" + pair.Key), typeName + "\n" + payload);
			ids.Add(pair.Key);
		}
		UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveableIds"), string.Join(";", ids));
		UnityEngine.Debug.Log($"[DelusionSave] captured {ids.Count} saveable states to prefs");
	}

	private void RestoreSaveablesFromPrefs()
	{
		string idsCsv = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveableIds"), "");
		if (string.IsNullOrEmpty(idsCsv))
		{
			return;
		}
		if (loadedState == null)
		{
			loadedState = new Dictionary<string, object>();
		}
		int restored = 0;
		foreach (string id in idsCsv.Split(';'))
		{
			if (string.IsNullOrEmpty(id))
			{
				continue;
			}
			string raw = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveable_" + id), null);
			if (string.IsNullOrEmpty(raw))
			{
				continue;
			}
			int newline = raw.IndexOf('\n');
			if (newline < 0)
			{
				continue;
			}
			string typeName = raw.Substring(0, newline);
			string payload = raw.Substring(newline + 1);
			Type type = Type.GetType(typeName);
			if (type == null)
			{
				UnityEngine.Debug.LogWarning($"[DelusionSave] restore '{id}': unknown type '{typeName}'");
				continue;
			}
			object state = null;
			try
			{
				if (type == typeof(string))
				{
					state = payload;
				}
				else if (type == typeof(bool))
				{
					state = bool.Parse(payload);
				}
				else if (type == typeof(int))
				{
					state = int.Parse(payload, System.Globalization.CultureInfo.InvariantCulture);
				}
				else if (type == typeof(float))
				{
					state = float.Parse(payload, System.Globalization.CultureInfo.InvariantCulture);
				}
				else if (type == typeof(PortItemListWrapper))
				{
					var wrapper = UnityEngine.JsonUtility.FromJson<PortItemListWrapper>(payload);
					state = wrapper != null ? wrapper.items : null;
				}
				else
				{
					state = UnityEngine.JsonUtility.FromJson(payload, type);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[DelusionSave] restore '{id}' failed: {ex.Message}");
				continue;
			}
			if (state == null)
			{
				continue;
			}
			loadedState[id] = state;
			var target = SaveableObject.FindById(id);
			if (target != null)
			{
				target.RestoreState(state);
				restored++;
			}
		}
		UnityEngine.Debug.Log($"[DelusionSave] restored {restored} saveable states from prefs");
	}

	private void RefreshItemFacts()
	{
	if (Facts == null) return;
	var inv = DelusionInventory.Instance;
	if (inv == null) return;
	var passport = inv.GetItemFromInvAnyRarity("passport");
	if (passport != null) Facts.SetFact("passport", passport.amount);
	var list = inv.InvListPublicForWeapons();
	if (list == null) return;
	foreach (var itemInst in list)
	{
		if (itemInst == null || itemInst.item == null) continue;
		if (itemInst.item.isStackable) continue;
		string id = itemInst.item.itemID;
		int factAmt;
		bool has = Facts.GetFact(id, out factAmt);
		if (has && factAmt == itemInst.amount) continue;
		UnityEngine.Debug.LogWarning(string.Format("item fact {0} is incorrect, setting to {1}", id, itemInst.amount));
		Facts.SetFact(id, itemInst.amount);
	}
	}

	private void ImmediateRestoreAirship(Dictionary<string, object> state, Dictionary<string, object> restoreState)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedRestoreSaveable_003Ed__44))]
	private IEnumerator DelayedRestoreSaveable(Dictionary<string, object> state, Dictionary<string, object> restoreState)
	{
	var saveables = UnityEngine.Object.FindObjectsOfType<SaveableObject>(true);
	foreach (var saveable in saveables)
	{
		string id = saveable.GetUniqueIdentifier();
		if (state.ContainsKey(id)) saveable.RestoreState(restoreState[id]);
	}
	yield break;
	}

	private PlayerData SaveActions(PlayerData data)
	{
		return null;
	}

	private void LoadActions(PlayerData data)
	{
	}

	private string GetSaveName()
	{
		return null;
	}

	private string GetPathFromSaveFile(SaveSlot slot)
	{
		return null;
	}

	public void DeleteAllDemoSaves()
	{
		// Оригинал удаляет файлы Slot1..3.hell; порт хранит сейвы в PlayerPrefs-ключах PortSave* (по слотам).
		DeleteSlotKeys(SaveSlot.Save1);
		DeleteSlotKeys(SaveSlot.Save2);
		DeleteSlotKeys(SaveSlot.Save3);
		UnityEngine.PlayerPrefs.Save();
	}

	// Порт: удаляет ВСЕ ключи одного слота (факты+резерв, инвентарь, задачи, saveables, позиция).
	// Раньше «стереть данные» не трогало инвентарь/задачи/saveables — после стирания «новая игра» подхватывала старый инвентарь.
	private void DeleteSlotKeys(SaveSlot slot)
	{
		UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveFacts", slot));
		UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveFactsBak", slot));
		UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveTasks", slot));
		UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveInventory", slot));
		UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveStats", slot));
		string idsKey = PortSaveSlots.Key("PortSaveableIds", slot);
		string idsCsv = UnityEngine.PlayerPrefs.GetString(idsKey, "");
		if (!string.IsNullOrEmpty(idsCsv))
		{
			foreach (var id in idsCsv.Split(';'))
			{
				if (!string.IsNullOrEmpty(id)) UnityEngine.PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortSaveable_" + id, slot));
			}
		}
		UnityEngine.PlayerPrefs.DeleteKey(idsKey);
		PortPositionStore.Clear(slot);
	}

	public bool CheckFile(SaveSlot slot)
	{
		return UnityEngine.PlayerPrefs.HasKey(PortSaveSlots.Key("PortSaveFacts", slot));
	}

	private bool FileExists(string path)
	{
		return false;
	}

	// ISIL CheckComplete: читает statsAsJSON слота в CharacterStats и возвращает (totalDelusions, charHardMode).
	// Порт хранит JSON статов в PlayerPrefs ("PortSaveStats" по слотам). Нет записи — (0, false).
	public (int, bool) CheckComplete(SaveSlot slot)
	{
		try
		{
			string json = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveStats", slot), null);
			if (string.IsNullOrEmpty(json))
			{
				return (0, false);
			}
			var summary = UnityEngine.JsonUtility.FromJson<PortStatsSummary>(json);
			return summary == null ? (0, false) : (summary.totalDelusions, summary.charHardMode);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] CheckComplete({slot}) failed: {ex.Message}");
			return (0, false);
		}
	}

	// Порт: JSON статов персонажа (оригинал кладёт его в состояние под ключом "statsAsJSON").
	// Раньше порт не сохранял CharacterStats вообще: здоровье, монеты, атрибуты, делюзии и сложность терялись при перезапуске.
	private void SaveStatsToPrefs()
	{
		try
		{
			var ds = DelusionStats.Instance;
			if (ds == null || ds.characterStats == null)
			{
				return;
			}
			UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveStats"), UnityEngine.JsonUtility.ToJson(ds.characterStats));
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] SaveStats failed: {ex.Message}");
		}
	}

	private void LoadStatsFromPrefs()
	{
		try
		{
			string json = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveStats"), null);
			var ds = DelusionStats.Instance;
			if (string.IsNullOrEmpty(json) || ds == null || ds.characterStats == null)
			{
				return;
			}
			UnityEngine.JsonUtility.FromJsonOverwrite(json, ds.characterStats);
			var dmLoaded = DelusionManager.Instance;
			if (dmLoaded != null) dmLoaded.hardMode = ds.characterStats.charHardMode;
			ds.RefreshStats();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] LoadStats failed: {ex.Message}");
		}
	}

	public void EraseData(SaveSlot eraseSlot)
	{
		DeleteSlotKeys(eraseSlot);
		UnityEngine.PlayerPrefs.Save();
		// Если стёрли слот, чьё состояние сейчас в памяти, сбрасываем его, иначе следующий Save() воскресит стёртые данные.
		if (eraseSlot == loadedSlot)
		{
			ResetInMemoryState();
		}
	}

	private void GatherComponentIdentifiers()
	{
	}
}

// Порт: минимальный срез CharacterStats для списка слотов (JsonUtility игнорирует остальные поля).
[Serializable]
public class PortStatsSummary
{
	public int totalDelusions;

	public bool charHardMode;
}
