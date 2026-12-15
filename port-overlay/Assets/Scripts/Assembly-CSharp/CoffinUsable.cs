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
		currentState = state;
		if (coffinAnim != null && coffinAnim.runtimeAnimatorController != null)
		{
			string triggerName = null;
			switch (state)
			{
				case CoffinState.InSky: triggerName = "InSky"; break;
				case CoffinState.FallenFromSky: triggerName = "Fall"; break;
				case CoffinState.Open: triggerName = "Open"; break;
				default: break;
			}
			if (triggerName != null)
			{
				foreach (var p in coffinAnim.parameters)
				{
					if (p.name == triggerName && p.type == AnimatorControllerParameterType.Trigger)
					{
						coffinAnim.SetTrigger(triggerName);
						break;
					}
				}
			}
		}
		if (scorchMark != null)
		{
			scorchMark.SetActive(state == CoffinState.FallenFromSky || state == CoffinState.Closed || state == CoffinState.Open);
		}
		if (sparkleFX != null)
		{
			sparkleFX.SetActive(state == CoffinState.Open);
		}
	}

	public override void PlayerUse()
	{
		if (currentState == CoffinState.InSky)
		{
			FallingFromSky();
			return;
		}
		if (currentState == CoffinState.Closed || currentState == CoffinState.FallenFromSky)
		{
			currentState = CoffinState.Opening;
			if (coffinAnim != null && coffinAnim.runtimeAnimatorController != null)
			{
				foreach (var p in coffinAnim.parameters)
				{
					if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
					{
						coffinAnim.SetTrigger("Open");
						break;
					}
				}
			}
			if (coffinAudio != null && openAudio != null)
			{
				coffinAudio.PlayOneShot(openAudio);
			}
			Invoke(nameof(OpenCoffinNow), 0.4f);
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
		CalculateCoffin(CoffinState.InSky);
	}

	private void FallingFromSky()
	{
		CalculateCoffin(CoffinState.FallenFromSky);
		if (coffinAudio != null && crashAudio != null)
		{
			coffinAudio.PlayOneShot(crashAudio);
		}
		Invoke(nameof(LandCoffin), 0.8f);
	}

	private void LandCoffin()
	{
		CalculateCoffin(CoffinState.Closed);
	}

	[IteratorStateMachine(typeof(_003CDelayedFall_003Ed__17))]
	private IEnumerator DelayedFall()
	{
		return null;
	}

	private IEnumerator DelayedOpen()
	{
		return null;
	}

	private IEnumerator InstantOpen()
	{
		return null;
	}

	private void CoffinIsClosed()
	{
		CalculateCoffin(CoffinState.Closed);
	}

	object ISaveable.CaptureState()
	{
		return saveData;
	}

	void ISaveable.RestoreState(object state)
	{
		if (state is SaveData restored)
		{
			saveData = restored;
			CalculateCoffin(restored.IsActive() ? CoffinState.Open : coffinStart);
		}
	}
}
