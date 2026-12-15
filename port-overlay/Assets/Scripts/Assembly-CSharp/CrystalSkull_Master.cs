using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class CrystalSkull_Master : UsableBase, ISaveable
{
	public enum CrystalSkullState
	{
		inactive = 0,
		eyesOpen = 1,
		mindOpen = 2,
		complete = 3
	}

	[CompilerGenerated]
	private sealed class _003CTimer_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CrystalSkull_Master _003C_003E4__this;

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
		public _003CTimer_003Ed__19(int _003C_003E1__state)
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

	public DelusionLever lever;

	public CrystalSkull_Trig[] skullTriggers;

	public int timerMinutes;

	public Text signText;

	public bool updateSignRealTime;

	public bool timerActive;

	public bool challengeComplete;

	private float timerStart;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch82): челлендж crystal skull — коснись всех черепов до истечения таймера после рычага.
	public void SkullUpdate(bool triggerAll)
	{
		if (skullTriggers == null)
		{
			return;
		}
		if (triggerAll)
		{
			foreach (var trig in skullTriggers)
			{
				if (trig != null && trig.skullState == CrystalSkullState.eyesOpen)
				{
					trig.SkullUsed();
				}
			}
		}
		if (CheckSkulls())
		{
			ChallengeComplete(false);
		}
	}

	public bool CheckSkulls()
	{
		if (skullTriggers == null || skullTriggers.Length == 0)
		{
			return false;
		}
		foreach (var trig in skullTriggers)
		{
			if (trig == null || trig.skullState != CrystalSkullState.mindOpen)
			{
				return false;
			}
		}
		return true;
	}

	private void ResetSkulls()
	{
		if (skullTriggers != null)
		{
			foreach (var trig in skullTriggers)
			{
				if (trig != null) trig.ResetSkull();
			}
		}
	}

	private void ReadySkulls()
	{
		if (skullTriggers != null)
		{
			foreach (var trig in skullTriggers)
			{
				if (trig != null) trig.SkullReady();
			}
		}
	}

	private void CompleteSkulls()
	{
		if (skullTriggers != null)
		{
			foreach (var trig in skullTriggers)
			{
				if (trig != null) trig.SkullComplete();
			}
		}
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (saveData.IsActive())
		{
			challengeComplete = true;
			CompleteSkulls();
		}
		else
		{
			ResetSkulls();
		}
	}

	private void Update()
	{
		if (!timerActive)
		{
			return;
		}
		float duration = timerMinutes > 0 ? timerMinutes * 60f : 120f;
		float remaining = duration - (Time.time - timerStart);
		if (updateSignRealTime)
		{
			DisplayText(remaining);
		}
		if (remaining <= 0f)
		{
			FailTimer();
		}
	}

	public override void PlayerUse()
	{
		if (challengeComplete)
		{
			return;
		}
		if (lever != null)
		{
			lever.PullLever();
		}
		ResetSkulls();
		ReadySkulls();
		StartTimer();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void StartTimer()
	{
		timerActive = true;
		timerStart = Time.time;
		float duration = timerMinutes > 0 ? timerMinutes * 60f : 120f;
		DisplayText(duration);
		UnityEngine.Debug.Log($"[CrystalSkull_Master] timer started {duration:F0}s");
	}

	[IteratorStateMachine(typeof(_003CTimer_003Ed__19))]
	private IEnumerator Timer()
	{
	yield return new WaitForSeconds(timerMinutes * 60f);
	if (challengeComplete) yield break;
	timerActive = false;
	var note = DelusionNote.Instance;
	if (note != null) note.StartSimpleNote("skull", "CRYSTALSKULL_TIMERFAIL", true);
	if (skullTriggers != null)
	{
		foreach (var skull in skullTriggers)
		{
			if (skull != null) skull.ResetSkull();
		}
	}
	}

	private void FailTimer()
	{
		StopTimer(false);
		UnityEngine.Debug.LogWarning("[CrystalSkull_Master] timer failed — skulls reset");
	}

	private void ChallengeComplete(bool fromSave)
	{
		challengeComplete = true;
		StopTimer(true);
		CompleteSkulls();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.IncreaseGlimmers(1, false, true);
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("crystalSkullChallenge", true);
			save.TriggerFactEvent();
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		UnityEngine.Debug.Log("[CrystalSkull_Master] challenge complete!");
	}

	private void StopTimer(bool challengeComplete)
	{
		timerActive = false;
		if (!challengeComplete)
		{
			ResetSkulls();
		}
		if (signText != null)
		{
			signText.text = "";
		}
	}

	private void DisplayText(float time)
	{
		if (signText == null)
		{
			return;
		}
		int seconds = Mathf.Max(0, Mathf.CeilToInt(time));
		signText.text = $"{seconds / 60}:{seconds % 60:00}";
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) ChallengeComplete(true);
	}
}
