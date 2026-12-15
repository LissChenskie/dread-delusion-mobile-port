using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorsDelusion : UsableBase, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CDelayedOpen_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsDelusion _003C_003E4__this;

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
		public _003CDelayedOpen_003Ed__31(int _003C_003E1__state)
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
	private sealed class _003CDisableAnimAfterDelay_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsDelusion _003C_003E4__this;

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
		public _003CDisableAnimAfterDelay_003Ed__47(int _003C_003E1__state)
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

	[Header("Door Variables")]
	private bool isAnimating;

	private bool isOpen;

	public DoorsDelusionStats doorStats;

	public GameObject silverLocks;

	public GameObject goldLocks;

	public GameObject bar;

	public GameObject itemLock;

	public AudioSource doorAudio;

	[Header("Looktarget determines the FORWARD pos")]
	public Transform lookTarget;

	[Header("Stays Open?")]
	public bool staysOpen;

	[Header("Animation")]
	public Animator doorAnim;

	[SerializeField]
	private AnimatorIdleStateListener animIdleStateListener;

	private bool animEventsSubscribed;

	private bool animDisablePending;

	private void Awake()
	{
		if (doorAnim == null)
		{
			doorAnim = GetComponentInChildren<Animator>(true);
		}
		if (doorAnim != null)
		{
			var names = new System.Text.StringBuilder();
			foreach (var p in doorAnim.parameters)
			{
				names.Append(p.name).Append(':').Append(p.type).Append(' ');
			}
			UnityEngine.Debug.Log($"[Doors] '{name}' animator params: {names}");
		}
	}

	public override void OnStart()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDestroy()
	{
	}

	public override void PlayerUse()
	{
		// Порт (batch36): минимальное открытие/закрытие без замков/роллов.
		if (isAnimating)
		{
			return;
		}
		if (!isOpen)
		{
			OpenDoor(PlayerMove.instance != null ? PlayerMove.instance.transform : null);
		}
		else if (!staysOpen)
		{
			StartClose();
		}
	}

	private void SetDoorColliders(bool enabled)
	{
		foreach (var col in GetComponentsInChildren<Collider>(true))
		{
			if (col != null && !col.isTrigger)
			{
				col.enabled = enabled;
			}
		}
	}

	private void FireAnim(string[] candidates, bool boolValue)
	{
		if (doorAnim == null)
		{
			return;
		}
		doorAnim.enabled = true;
		foreach (var cand in candidates)
		{
			foreach (var p in doorAnim.parameters)
			{
				if (string.Equals(p.name, cand, System.StringComparison.OrdinalIgnoreCase))
				{
					if (p.type == UnityEngine.AnimatorControllerParameterType.Trigger)
					{
						doorAnim.SetTrigger(p.name);
						return;
					}
					if (p.type == UnityEngine.AnimatorControllerParameterType.Bool)
					{
						doorAnim.SetBool(p.name, boolValue);
						return;
					}
				}
			}
		}
		UnityEngine.Debug.LogWarning($"[Doors] '{name}' no animator param from [{string.Join(",", candidates)}]");
	}

	private bool CheckIsAnimating()
	{
		return isAnimating;
	}

	private bool CheckAnimString(string stringToCheck)
	{
		return false;
	}

	public override void ActivateObject()
	{
		if (!isOpen)
		{
			OpenDoor(PlayerMove.instance != null ? PlayerMove.instance.transform : null);
		}
	}

	public void UnlockDoor()
	{
	}

	public void CalculateLock()
	{
	}

	private void TryUseItem()
	{
	}

	private void StartUnlock()
	{
	}

	private void OnRollComplete(bool isSuccess)
	{
	}

	private void TryUnbarDoor()
	{
	}

	private void CantUnbar()
	{
	}

	private void StartUnbarDoor()
	{
	}

	internal void DoorUnbarred()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedOpen_003Ed__31))]
	private IEnumerator DelayedOpen()
	{
		return null;
	}

	public void OpenDoor(Transform user = null)
	{
		isOpen = true;
		UnityEngine.Debug.Log($"[Doors] '{name}' OPEN");
		if (silverLocks != null) silverLocks.SetActive(false);
		if (goldLocks != null) goldLocks.SetActive(false);
		if (bar != null) bar.SetActive(false);
		SetDoorColliders(false);
		FireAnim(new[] { "Open", "OpenDoor", "Opening", "IsOpen" }, true);
		var qo = GetComponent<QuestObject>();
		if (qo != null)
		{
			qo.CallUsed();
		}
	}

	private void ResetDoor()
	{
	}

	private bool IsInFront(Transform t)
	{
		return false;
	}

	private bool IsPlayerInFront()
	{
		return false;
	}

	private void StartOpenFront()
	{
	}

	private void StartOpenBack()
	{
	}

	private void StartClose()
	{
		isOpen = false;
		UnityEngine.Debug.Log($"[Doors] '{name}' CLOSE");
		SetDoorColliders(true);
		FireAnim(new[] { "Close", "Closed", "CloseDoor", "IsOpen" }, false);
	}

	public void DoorClosed()
	{
		isOpen = false;
		SetDoorColliders(true);
	}

	public bool IsClosed()
	{
		return !isOpen;
	}

	public void DoorOpenFront()
	{
	}

	public void DoorOpenBack()
	{
	}

	object ISaveable.CaptureState()
	{
		return null;
	}

	void ISaveable.RestoreState(object state)
	{
	}

	private void EnableAnimator()
	{
	}

	private void AnimIdleStateListener_IdleStateEntered(Animator arg1, AnimatorStateInfo arg2, int arg3)
	{
	}

	[IteratorStateMachine(typeof(_003CDisableAnimAfterDelay_003Ed__47))]
	private IEnumerator DisableAnimAfterDelay()
	{
		return null;
	}
}
