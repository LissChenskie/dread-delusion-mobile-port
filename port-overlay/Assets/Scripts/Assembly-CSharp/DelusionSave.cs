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

	public void TriggerFactEvent()
	{
		try
		{
			OnFactChange?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] OnFactChange failed: {ex.Message}");
		}
	}

	public void ChangeSaveSlot(SaveSlot slot)
	{
	}

	public void DemoLevelOne()
	{
	}

	public void DemoLevelTwo()
	{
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
	}

	public void StartHardMode()
	{
	}

	public void QuickSaveSlotOne()
	{
	}

	public void QuickSaveSlotTwo()
	{
	}

	public void QuickSaveSlotThree()
	{
	}

	public void DebugSlotOne()
	{
	}

	public void DebugSlotTwo()
	{
	}

	public void DebugSlotThree()
	{
	}

	private void StartNewGame(SaveSlot slot)
	{
	}

	private void StartDebugScene(SaveSlot slot)
	{
	}

	private void StartGameScene(SaveSlot slot, string sceneName)
	{
	}

	public void ResetGameSave()
	{
		UnityEngine.PlayerPrefs.DeleteKey("PortSaveFacts");
		UnityEngine.PlayerPrefs.Save();
		Facts.ResetFacts();
		UnityEngine.Debug.Log("[DelusionSave] ResetGameSave (port)");
	}

	public void DebugTestSave()
	{
	}

	public void Save()
	{
		string json = UnityEngine.JsonUtility.ToJson(Facts.GetFactsSaveData());
		UnityEngine.PlayerPrefs.SetString("PortSaveFacts", json);
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			UnityEngine.PlayerPrefs.SetFloat("PortPlayerPosX", pm.transform.position.x);
			UnityEngine.PlayerPrefs.SetFloat("PortPlayerPosY", pm.transform.position.y);
			UnityEngine.PlayerPrefs.SetFloat("PortPlayerPosZ", pm.transform.position.z);
		}
		UnityEngine.PlayerPrefs.Save();
		UnityEngine.Debug.Log("[DelusionSave] Save (port) facts+position");
	}

	public void Load()
	{
		string json = UnityEngine.PlayerPrefs.GetString("PortSaveFacts", null);
		if (string.IsNullOrEmpty(json))
		{
			UnityEngine.Debug.Log("[DelusionSave] Load (port): no save data");
			return;
		}
		try
		{
			var data = UnityEngine.JsonUtility.FromJson<FactSaveData>(json);
			Facts.LoadFacts(data);
			loadedState = new Dictionary<string, object>();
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
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSave] Load failed: {ex.Message}");
		}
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
	}

	public Dictionary<string, object> GetLoadedState()
	{
		return loadedState;
	}

	private void RestoreState(Dictionary<string, object> state, bool restoreSaveables = true)
	{
	}

	private void RefreshItemFacts()
	{
	}

	private void ImmediateRestoreAirship(Dictionary<string, object> state, Dictionary<string, object> restoreState)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedRestoreSaveable_003Ed__44))]
	private IEnumerator DelayedRestoreSaveable(Dictionary<string, object> state, Dictionary<string, object> restoreState)
	{
		return null;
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
		UnityEngine.PlayerPrefs.Save();
	}

	private void GatherComponentIdentifiers()
	{
	}
}
