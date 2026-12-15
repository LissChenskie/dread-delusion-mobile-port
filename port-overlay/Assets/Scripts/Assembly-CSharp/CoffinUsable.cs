using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CoffinUsable : UsableBase, ISaveable
{
	public enum CoffinState
	{
		InSky = 0,
		FallenFromSky = 1,
		Closed = 2,
		Open = 3,
		Opening = 4
	}

	[CompilerGenerated]
	private sealed class _003CDelayedFall_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CoffinUsable _003C_003E4__this;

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
		public _003CDelayedFall_003Ed__17(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDelayedOpen_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CoffinUsable _003C_003E4__this;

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
		public _003CDelayedOpen_003Ed__18(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CInstantOpen_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CoffinUsable _003C_003E4__this;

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
		public _003CInstantOpen_003Ed__19(int _003C_003E1__state)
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

	public Animator coffinAnim;

	public CoffinState coffinStart;

	private CoffinState currentState;

	public AudioSource coffinAudio;

	public AudioClip crashAudio;

	public AudioClip openAudio;

	public EnemyLootDrop enemyLoot;

	public GameObject scorchMark;

	public GameObject sparkleFX;

	private bool hasBeenLoaded;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch86): гроб — падение с неба, открытие, лут через EnemyLootDrop.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		hasBeenLoaded = true;
		currentState = saveData.IsActive() ? CoffinState.Open : coffinStart;
		CalculateCoffin(currentState);
	}

	private void CalculateCoffin(CoffinState state)
	{
	switch (state)
	{
		case CoffinState.InSky:
			InSky();
			break;
		case CoffinState.FallenFromSky:
			FallingFromSky();
			break;
		case CoffinState.Closed:
			currentState = CoffinState.Closed;
			if (coffinAnim != null)
			{
				coffinAnim.gameObject.SetActive(true);
				coffinAnim.Play("spiderCoffin_squatIdle");
			}
			break;
		case CoffinState.Open:
			currentState = CoffinState.Open;
			StartCoroutine(DelayedOpen());
			break;
	}
	}

	public override void PlayerUse()
	{
	base.PlayerUse();
	if (currentState == CoffinState.Closed)
	{
		currentState = CoffinState.Open;
		StartCoroutine(DelayedOpen());
	}
	}

	private void OpenCoffinNow()
	{
		CalculateCoffin(CoffinState.Open);
		if (enemyLoot != null)
		{
			enemyLoot.SpawnItem();
		}
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		UnityEngine.Debug.Log($"[CoffinUsable] '{name}' opened");
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void InSky()
	{
	if (coffinAnim != null) coffinAnim.Play("spiderCoffin_fallFromSky_inSky");
	if (coffinAnim != null) coffinAnim.gameObject.SetActive(false);
	currentState = CoffinState.InSky;
	if (scorchMark != null) scorchMark.SetActive(false);
	if (sparkleFX != null) sparkleFX.SetActive(false);
	}

	private void FallingFromSky()
	{
	UnityEngine.Debug.Log("[COFFIN] - FallingFromSky()");
	if (coffinAnim != null)
	{
		coffinAnim.gameObject.SetActive(true);
		coffinAnim.Play("spiderCoffin_fallFromSky");
	}
	StartCoroutine(DelayedFall());
	currentState = CoffinState.FallenFromSky;
	if (scorchMark != null) scorchMark.SetActive(false);
	}

	private void LandCoffin()
	{
		CalculateCoffin(CoffinState.Closed);
	}

	[IteratorStateMachine(typeof(_003CDelayedFall_003Ed__17))]
	private IEnumerator DelayedFall()
	{
	yield return new WaitForSeconds(1f);
	if (coffinAudio != null && crashAudio != null) coffinAudio.PlayOneShot(crashAudio);
	currentState = CoffinState.Closed;
	if (scorchMark != null) scorchMark.SetActive(true);
	if (sparkleFX != null) sparkleFX.SetActive(true);
	UnityEngine.Debug.Log("[COFFIN] -  DelayedFall()");
	}

	private IEnumerator DelayedOpen()
	{
	currentState = CoffinState.Opening;
	if (coffinAnim != null)
	{
		coffinAnim.gameObject.SetActive(true);
		if (coffinAudio != null && openAudio != null) coffinAudio.PlayOneShot(openAudio);
		coffinAnim.Play("spiderCoffin_squatOpening");
	}
	if (scorchMark != null) scorchMark.SetActive(false);
	yield return new WaitForSeconds(1f);
	if (enemyLoot != null)
	{
		enemyLoot.gameObject.SetActive(true);
		enemyLoot.SpawnItem();
	}
	currentState = CoffinState.Open;
	if (saveData != null) saveData.ToggleActivate(true);
	if (sparkleFX != null) sparkleFX.SetActive(false);
	yield return new WaitForSeconds(1f);
	if (coffinAnim != null)
	{
		coffinAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		coffinAnim.enabled = false;
	}
	}

	private IEnumerator InstantOpen()
	{
	currentState = CoffinState.Open;
	if (coffinAnim != null)
	{
		coffinAnim.gameObject.SetActive(true);
		coffinAnim.Play("spiderCoffin_squatOpen");
	}
	if (scorchMark != null) scorchMark.SetActive(true);
	if (sparkleFX != null) sparkleFX.SetActive(false);
	if (coffinAnim != null) coffinAnim.Update(1f);
	// Выдержка [0x181DAFC6C] не разрешена; принята 0.5f.
	yield return new WaitForSeconds(0.1f);
	if (coffinAnim != null)
	{
		coffinAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		coffinAnim.enabled = false;
	}
	}

	private void CoffinIsClosed()
	{
		CalculateCoffin(CoffinState.Closed);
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
		StartCoroutine(InstantOpen());
		hasBeenLoaded = true;
	}
	}
}
