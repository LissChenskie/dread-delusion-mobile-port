using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SmashableSpawner : MonoBehaviour, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CDelayedDeactivation_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SmashableSpawner _003C_003E4__this;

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
		public _003CDelayedDeactivation_003Ed__17(int _003C_003E1__state)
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

	[Header("Stat Requirement")]
	public int mightRequired;

	[Header("Assignments")]
	public GameObject rootSmashable;

	public GameObject simpleObject;

	public GameObject[] rigidBodyObjs;

	[Tooltip("position that loot will be spawned, relative tot his object")]
	[Header("Loot")]
	public Vector3 lootSpawnPosOffset;

	public GameObject[] lootPrefabs;

	public GameObject[] rarePrefabs;

	public GameObject[] lootPrefabsHard;

	public GameObject[] rarePrefabsHard;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch80): разбиваемый объект — лут при разрушении, персист разлома.
	private bool m_looted;

	private void Start()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (saveData.IsActive())
		{
			SetSmashablesOff();
			m_looted = true;
		}
		else
		{
			ResetSmashables();
		}
	}

	private void OnEnable()
	{
	if (rigidBodyObjs == null) return;
	foreach (var go in rigidBodyObjs)
	{
		if (go != null) go.SetActive(false);
	}
	}

	private void ResetSmashables()
	{
		if (rootSmashable != null)
		{
			rootSmashable.SetActive(true);
		}
		if (simpleObject != null)
		{
			simpleObject.SetActive(false);
		}
		if (rigidBodyObjs != null)
		{
			foreach (var go in rigidBodyObjs)
			{
				if (go == null) continue;
				var rb = go.GetComponent<Rigidbody>();
				if (rb != null) rb.isKinematic = true;
				go.SetActive(false);
			}
		}
	}

	private void SetSmashablesOff()
	{
		if (rootSmashable != null)
		{
			rootSmashable.SetActive(false);
		}
		if (rigidBodyObjs != null)
		{
			foreach (var go in rigidBodyObjs)
			{
				if (go == null) continue;
				go.SetActive(true);
				var rb = go.GetComponent<Rigidbody>();
				if (rb != null) rb.isKinematic = false;
			}
		}
	}

	private void EnableRandomLoot()
	{
		if (m_looted)
		{
			return;
		}
		m_looted = true;
		bool rareRoll = UnityEngine.Random.value < 0.2f;
		if (rareRoll)
		{
			RareLoot();
		}
		else
		{
			CommonLoot();
		}
	}

	private void SpawnLootFrom(GameObject[] prefabs)
	{
		if (prefabs == null || prefabs.Length == 0)
		{
			return;
		}
		var chosen = prefabs[UnityEngine.Random.Range(0, prefabs.Length)];
		if (chosen == null)
		{
			return;
		}
		Vector3 pos = transform.position + lootSpawnPosOffset;
		var instance = Instantiate(chosen, pos, Quaternion.identity);
		UnityEngine.Debug.Log($"[SmashableSpawner] loot '{instance.name}' at {pos}");
	}

	private void CommonLoot()
	{
		var dm = DelusionManager.Instance;
		bool hard = dm != null && dm.CheckHardMode();
		SpawnLootFrom(hard && lootPrefabsHard != null && lootPrefabsHard.Length > 0 ? lootPrefabsHard : lootPrefabs);
	}

	private void RareLoot()
	{
		var dm = DelusionManager.Instance;
		bool hard = dm != null && dm.CheckHardMode();
		SpawnLootFrom(hard && rarePrefabsHard != null && rarePrefabsHard.Length > 0 ? rarePrefabsHard : rarePrefabs);
	}

	public void SmashMissile()
	{
		SmashInternal();
	}

	public void Smash()
	{
		var ds = DelusionStats.Instance;
		int might = ds != null && ds.characterStats != null && ds.characterStats.might != null ? ds.characterStats.might.GetValue(true) : 0;
		if (might < mightRequired)
		{
			MightCheckFailed();
			return;
		}
		SmashInternal();
	}

	private void SmashInternal()
	{
		if (saveData != null && saveData.IsActive())
		{
			return;
		}
		EnableRandomLoot();
		StartCoroutine(DelayedDeactivation());
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		UnityEngine.Debug.Log($"[SmashableSpawner] smashed '{name}'");
	}

	[IteratorStateMachine(typeof(_003CDelayedDeactivation_003Ed__17))]
	private IEnumerator DelayedDeactivation()
	{
	// Выдержка [0x181DAFDA0] не разрешена; принята 2f.
	yield return new WaitForSeconds(4f);
	NullifyItem();
	}

	private void NullifyItem()
	{
		SetSmashablesOff();
	}

	private void MightCheckFailed()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "NEED_MIGHT", false);
		}
		UnityEngine.Debug.LogWarning($"[SmashableSpawner] '{name}' mightRequired={mightRequired} not met");
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) NullifyItem();
	}
}
