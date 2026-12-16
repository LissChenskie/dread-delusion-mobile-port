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
	saveData.ToggleActivate(true);
	if (barredDoor != null)
	{
		barredDoor.doorStats.isLocked = DoorsDelusionStats.IsLocked.Unbarred;
		barredDoor.CalculateLock();
	}
	}

	public void DisableResting()
	{
	saveData.ToggleActivate(false);
	if (barredDoor != null)
	{
		barredDoor.doorStats.isLocked = DoorsDelusionStats.IsLocked.Barred;
		barredDoor.CalculateLock();
	}
	}

	private void NewDayTrig()
	{
	if (bedRestType == BedRestType.resetsAfterDay) DisableResting();
	}

	private void OnRestTrig()
	{
	UnityEngine.Debug.Log("[RESTABLE BED]");
	StartCoroutine(DelayedRestEvent());
	waitingForRest = false;
	}

	[IteratorStateMachine(typeof(_003CDelayedRestEvent_003Ed__16))]
	private IEnumerator DelayedRestEvent()
	{
	yield return 1;
	switch (bedRestType)
	{
		case BedRestType.freeToUse:
			DelusionBuffs.Instance.buffData.ApplyRested(600f, false);
			break;
		case BedRestType.resetsAfterRest:
			DisableResting();
			break;
		case BedRestType.unsafeBed:
			RollForDanger();
			break;
		case BedRestType.playerHouse:
			if (!buffVierme && badSleep) ViermeDreamBad();
			break;
	}
	}

	public override void PlayerUse()
	{
	if (bedRestType == BedRestType.ownedBed)
	{
		DelusionNote.Instance.StartSimpleNote("EmblemCross", "NOTE_OWNED_BED", false);
		return;
	}
	if (saveData.IsActive() || bedRestType == BedRestType.freeToUse || bedRestType == BedRestType.unsafeBed || bedRestType == BedRestType.playerHouse)
	{
		ActivateObject();
		return;
	}
	DelusionNote.Instance.StartSimpleNote("EmblemCross", "NOTE_CANT_REST", false);
	}

	public override void ActivateObject()
	{
	if (DelusionPlayerActions.Instance.CheckIfPlayerInCombat())
	{
		DelusionNote.Instance.StartSimpleNote("UseBed", "NOTE_IN_COMBAT", false);
		return;
	}
	base.ActivateObject();
	if (bedRestType == BedRestType.playerHouse)
	{
		var task = DelusionTasks.Instance.GetPlayerTask("playerManor");
		buffVierme = false;
		if (task != null && task.activeStage != null && task.activeStage.stageID == 110)
		{
			buffVierme = true;
		}
		else if (task == null || task.activeStage == null || task.activeStage.stageID != 130)
		{
			badSleep = true;
		}
	}
	DelusionDayNight.Instance.RootPassTime(true, badSleep);
	waitingForRest = true;
	}


	private void RestedBuff()
	{
	DelusionBuffs.Instance.buffData.ApplyRested(600f, false);
	}

	private void RollForDanger()
	{
	if (DelusionInventory.Instance.CheckItemInInventory("bedBoost", ItemRarity.Poor, false)) return;
	int roll = UnityEngine.Random.Range(1, 100);
	UnityEngine.Debug.Log("[UNSAFE REST] roll amt:" + roll.ToString());
	if (roll < 20) EnemySpawn();
	else if (roll < 60) PlayerMugged();
	}

	private void PlayerMugged()
	{
	UnityEngine.Debug.Log("[UNSAFE REST]: Mugged");
	int r1 = UnityEngine.Random.Range(1, 10);
	int r2 = UnityEngine.Random.Range(1, 10);
	int amount = r2 > 8 ? r1 * 2 : r1;
	UnityEngine.Debug.Log("Mugging player for coin: " + (-amount).ToString());
	var stats = DelusionStats.Instance;
	if (stats.characterStats.coin <= 0)
	{
		UnityEngine.Debug.Log("Mugging failed; Player has no coins.");
		return;
	}
	int loss = Mathf.Min(amount, stats.characterStats.coin);
	stats.ChangeCoin(-loss, true, true);
	var title = DelusionTextFiles.Instance.GetText("MSG_REST_MUGGED_T");
	var body = DelusionTextFiles.Instance.GetText("MSG_REST_MUGGED");
	DelusionBooks.Instance.StartQuestNote(title, body, false, null);
	}

	private void EnemySpawn()
	{
	UnityEngine.Debug.Log("[UNSAFE REST]: EnemySpawn");
	if (enemyToSpawn == null)
	{
		PlayerMugged();
		return;
	}
	if (oldEnemy != null) Destroy(oldEnemy);
	oldEnemy = Instantiate(enemyToSpawn, enemySpawnPos.position, enemySpawnPos.rotation, enemyParentObject.transform);
	var title = DelusionTextFiles.Instance.GetText("MSG_REST_ENEMY_T");
	var body = DelusionTextFiles.Instance.GetText("MSG_REST_ENEMY");
	DelusionBooks.Instance.StartQuestNote(title, body, false, null);
	}

	private void CalculateVierme()
	{
	var task = DelusionTasks.Instance.GetPlayerTask("playerManor");
	buffVierme = false;
	if (task != null && task.activeStage != null && task.activeStage.stageID == 110)
	{
		buffVierme = true;
		DelusionDayNight.Instance.RootPassTime(true, true);
		return;
	}
	if (task != null && task.activeStage != null && task.activeStage.stageID == 130)
	{
		DelusionDayNight.Instance.RootPassTime(true, false);
		return;
	}
	badSleep = true;
	DelusionDayNight.Instance.RootPassTime(true, true);
	}

	private void ViermeDreamBad()
	{
	var task = DelusionTasks.Instance.GetPlayerTask("playerManor");
	bool dreamsHad;
	DelusionSave.Instance.Facts.GetFact("ManorDreamsHad", out dreamsHad);
	if (!dreamsHad)
	{
		DelusionBooks.Instance.StartSimpleQuestNote("DREAM_VAMP1_TITLE", "DREAM_VAMP1", false, null);
		if (task != null && task.activeStage != null)
		{
			DelusionTasks.Instance.TaskStageTrigger("playerManor", task.activeStage.stageID == 50 ? 60 : 40, false);
		}
	}
	else
	{
		DelusionBooks.Instance.StartSimpleQuestNote("DREAM_VAMP2_TITLE", "DREAM_VAMP2", false, null);
	}
	}

	private void ViermeDreamBuff()
	{
	DelusionBuffs.Instance.buffData.ApplyLuck(600f, false);
	DelusionBooks.Instance.StartSimpleQuestNote("DREAM_VAMP3_TITLE", "DREAM_VAMP3", false, null);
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
