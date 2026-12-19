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
		if (UnityEngine.PlayerPrefs.HasKey("PortSaveFacts"))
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

	public void SaveSlotOne()
	{
		saveSlot = SaveSlot.Save1;
	}

	public void SaveSlotTwo()
	{
		saveSlot = SaveSlot.Save2;
	}

	public void SaveSlotThree()
	{
		saveSlot = SaveSlot.Save3;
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
		string json = UnityEngine.JsonUtility.ToJson(Facts.GetFactsSaveData());
		// Резервная копия предыдущего сейва: если новый окажется повреждённым, Load() откатится на неё.
		string previous = UnityEngine.PlayerPrefs.GetString("PortSaveFacts", null);
		if (!string.IsNullOrEmpty(previous))
		{
			UnityEngine.PlayerPrefs.SetString("PortSaveFactsBak", previous);
		}
		UnityEngine.PlayerPrefs.SetString("PortSaveFacts", json);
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
		// Batch93: общее ISaveable-состояние всех SaveableObject сцены — в PlayerPrefs.
		CaptureSaveablesToPrefs();
		UnityEngine.PlayerPrefs.Save();
		UnityEngine.Debug.Log("[DelusionSave] Save (port) facts+position");
	}

	public void Load()
	{
		// Основной сейв, затем резервная копия. Раньше повреждённый JSON молча оставался навсегда,
		// а пустой/некорректный объект мог тихо обнулить факты.
		string[] keys = new string[2] { "PortSaveFacts", "PortSaveFactsBak" };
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
					UnityEngine.PlayerPrefs.SetString("PortSaveFacts", json);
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
		// Batch93: восстановить общее ISaveable-состояние SaveableObject сцены.
		RestoreSaveablesFromPrefs();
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

	public bool CheckDataIsCorrupt_Error(SaveSlot slot)
	{
		return false;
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
			UnityEngine.PlayerPrefs.SetString("PortSaveable_" + pair.Key, typeName + "\n" + payload);
			ids.Add(pair.Key);
		}
		UnityEngine.PlayerPrefs.SetString("PortSaveableIds", string.Join(";", ids));
		UnityEngine.Debug.Log($"[DelusionSave] captured {ids.Count} saveable states to prefs");
	}

	private void RestoreSaveablesFromPrefs()
	{
		string idsCsv = UnityEngine.PlayerPrefs.GetString("PortSaveableIds", "");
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
			string raw = UnityEngine.PlayerPrefs.GetString("PortSaveable_" + id, null);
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
	// Оригинал удаляет файлы Slot1..3.hell; порт хранит сейвы в PlayerPrefs-ключах PortSave*.
	UnityEngine.PlayerPrefs.DeleteKey("PortSaveFacts");
	UnityEngine.PlayerPrefs.DeleteKey("PortSaveFactsBak");
	UnityEngine.PlayerPrefs.DeleteKey("PortSaveTasks");
	UnityEngine.PlayerPrefs.DeleteKey("PortSaveInventory");
	string idsCsv = UnityEngine.PlayerPrefs.GetString("PortSaveableIds", "");
	if (!string.IsNullOrEmpty(idsCsv))
	{
		foreach (var id in idsCsv.Split(';'))
		{
			if (!string.IsNullOrEmpty(id)) UnityEngine.PlayerPrefs.DeleteKey("PortSaveable_" + id);
		}
	}
	UnityEngine.PlayerPrefs.DeleteKey("PortSaveableIds");
	UnityEngine.PlayerPrefs.Save();
	}

	public bool CheckFile(SaveSlot slot)
	{
		return UnityEngine.PlayerPrefs.HasKey("PortSaveFacts");
	}

	private bool FileExists(string path)
	{
		return false;
	}

	public (int, bool) CheckComplete(SaveSlot slot)
	{
		return default;
	}

	public void EraseData(SaveSlot eraseSlot)
	{
		UnityEngine.PlayerPrefs.DeleteKey("PortSaveFacts");
		UnityEngine.PlayerPrefs.DeleteKey("PortSaveFactsBak");
		PortPositionStore.Clear();
		UnityEngine.PlayerPrefs.Save();
	}

	private void GatherComponentIdentifiers()
	{
	}
}
