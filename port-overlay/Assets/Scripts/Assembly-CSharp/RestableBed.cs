using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RestableBed : UsableBase, ISaveable
{
	public enum BedRestType
	{
		freeToUse = 0,
		resetsAfterRest = 1,
		resetsAfterDay = 2,
		unsafeBed = 3,
		ownedBed = 4,
		playerHouse = 5
	}

	[CompilerGenerated]
	private sealed class _003CDelayedRestEvent_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RestableBed _003C_003E4__this;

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
		public _003CDelayedRestEvent_003Ed__16(int _003C_003E1__state)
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

	public BedRestType bedRestType;

	public DoorsDelusion barredDoor;

	public GameObject enemyToSpawn;

	private GameObject oldEnemy;

	public Transform enemySpawnPos;

	public GameObject enemyParentObject;

	private bool waitingForRest;

	private bool buffVierme;

	private bool badSleep;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch50): кровать отдыха — сон до рассвета, опасности unsafeBed, ISaveable через SaveData.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.DayPassed -= NewDayTrig;
			dn.DayPassed += NewDayTrig;
			dn.OnRest -= OnRestTrig;
			dn.OnRest += OnRestTrig;
		}
	}

	private void OnDestroy()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.DayPassed -= NewDayTrig;
			dn.OnRest -= OnRestTrig;
		}
	}

	public void EnableResting()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.playerCannotRest = false;
		}
		gameObject.SetActive(true);
	}

	public void DisableResting()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.playerCannotRest = true;
		}
	}

	private void NewDayTrig()
	{
		// Кровати resetsAfterDay снова доступны на следующий день.
		if (bedRestType == BedRestType.resetsAfterDay)
		{
			gameObject.SetActive(true);
		}
	}

	private void OnRestTrig()
	{
		UnityEngine.Debug.Log($"[RestableBed] OnRestTrig type={bedRestType} on '{name}'");
	}

	[IteratorStateMachine(typeof(_003CDelayedRestEvent_003Ed__16))]
	private IEnumerator DelayedRestEvent()
	{
		return null;
	}

	public override void PlayerUse()
	{
		RestInBed();
	}

	public override void ActivateObject()
	{
		RestInBed();
	}

	private void RestInBed()
	{
		if (waitingForRest)
		{
			return;
		}
		var dn = DelusionDayNight.Instance;
		if (dn == null)
		{
			UnityEngine.Debug.LogWarning("[RestableBed] PlayerUse (port): no DelusionDayNight in scene");
			return;
		}
		if (dn.playerCannotRest)
		{
			UnityEngine.Debug.Log($"[RestableBed] cannot rest here (type={bedRestType})");
			return;
		}
		waitingForRest = true;
		RollForDanger();
		CalculateVierme();
		bool passed = dn.RootPassTime(true, badSleep);
		if (passed)
		{
			if (badSleep)
			{
				ViermeDreamBad();
			}
			else
			{
				RestedBuff();
			}
			if (bedRestType == BedRestType.resetsAfterRest)
			{
				gameObject.SetActive(false);
			}
			var save = DelusionSave.Instance;
			if (save != null)
			{
				save.Save();
			}
		}
		waitingForRest = false;
	}

	private void RestedBuff()
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RestoreAllStats();
		}
		if (buffVierme)
		{
			ViermeDreamBuff();
		}
		UnityEngine.Debug.Log($"[RestableBed] rested buff applied type={bedRestType} on '{name}'");
	}

	private void RollForDanger()
	{
		badSleep = false;
		if (bedRestType != BedRestType.unsafeBed)
		{
			return;
		}
		badSleep = UnityEngine.Random.value < 0.4f;
		if (!badSleep)
		{
			return;
		}
		if (UnityEngine.Random.value < 0.5f)
		{
			PlayerMugged();
		}
		else
		{
			EnemySpawn();
		}
	}

	private void PlayerMugged()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null && ds.characterStats.coin > 0)
		{
			int loss = Mathf.Max(1, ds.characterStats.coin / 5);
			ds.ChangeCoin(-loss, false, false);
			UnityEngine.Debug.Log($"[RestableBed] player mugged in sleep! lost {loss} coin");
		}
	}

	private void EnemySpawn()
	{
		if (oldEnemy != null)
		{
			Destroy(oldEnemy);
			oldEnemy = null;
		}
		if (enemyToSpawn != null && enemySpawnPos != null)
		{
			oldEnemy = Instantiate(enemyToSpawn, enemySpawnPos.position, enemySpawnPos.rotation, enemyParentObject != null ? enemyParentObject.transform : null);
			UnityEngine.Debug.Log($"[RestableBed] enemy spawned at bed '{name}'");
		}
		else
		{
			UnityEngine.Debug.LogWarning("[RestableBed] EnemySpawn: enemyToSpawn/enemySpawnPos not assigned");
		}
	}

	private void CalculateVierme()
	{
		// Вьерме (паразитный сон-баф) — по факту касания; пока нейтрально.
		buffVierme = false;
	}

	private void ViermeDreamBad()
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("viermeDreamBad", true);
			save.TriggerFactEvent();
		}
		UnityEngine.Debug.Log("[RestableBed] bad sleep dream (Vierme pending)");
	}

	private void ViermeDreamBuff()
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RestoreHalfStats();
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("viermeDreamBuff", true);
			save.TriggerFactEvent();
		}
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive())
	{
		saveData.ToggleActivate(true);
		if (barredDoor != null)
		{
			barredDoor.doorStats.isLocked = DoorsDelusionStats.IsLocked.Unbarred;
			barredDoor.CalculateLock();
		}
	}
	else DisableResting();
	}
}
