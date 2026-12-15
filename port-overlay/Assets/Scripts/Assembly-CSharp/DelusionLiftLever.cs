using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionLiftLever : UsableBase
{
	public enum LiftLeverType
	{
		leverCarriage = 0,
		leverTop = 1,
		leverBot = 2,
		proximity = 3,
		proximityBounceBack = 4
	}

	[CompilerGenerated]
	private sealed class _003CDelayedBounceBack_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionLiftLever _003C_003E4__this;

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
		public _003CDelayedBounceBack_003Ed__6(int _003C_003E1__state)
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

	public DelusionLift delusionLift;

	public LiftLeverType liftLeverType;

	public override void PlayerUse()
	{
		if (delusionLift == null)
				{
					UnityEngine.Debug.LogWarning($"[DelusionLiftLever] '{name}': no lift assigned");
					return;
				}
				switch (liftLeverType)
				{
					case LiftLeverType.leverTop:
						delusionLift.TryRecallTop();
						break;
					case LiftLeverType.leverBot:
						delusionLift.TryRecallBot();
						break;
					case LiftLeverType.proximity:
					case LiftLeverType.proximityBounceBack:
						UnityEngine.Debug.Log($"[DelusionLiftLever] '{name}': proximity lever type {liftLeverType} (trigger-driven)");
						break;
					default:
						delusionLift.TryActivateCarriage(true);
						break;
				}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (!isPlayer && !other.CompareTag("Player"))
				{
					return;
				}
				if (liftLeverType == LiftLeverType.proximity || liftLeverType == LiftLeverType.proximityBounceBack)
				{
					LiftBounceBack(true);
				}
	}

	public void OnTriggerExit(Collider other)
	{
	if (other.CompareTag("RegionTrigger") || other.CompareTag("Player"))
	{
		if (liftLeverType == LiftLeverType.proximityBounceBack)
		{
			StopCoroutine(DelayedBounceBack());
			StartCoroutine(DelayedBounceBack());
		}
	}
	}

	[IteratorStateMachine(typeof(_003CDelayedBounceBack_003Ed__6))]
	private IEnumerator DelayedBounceBack()
	{
	yield return new UnityEngine.WaitForSeconds(2f);
	delusionLift.PlayerBounceBackTrigger(false);
	}

	private void LiftBounceBack(bool hasEntered)
	{
		if (delusionLift == null)
				{
					return;
				}
				if (liftLeverType == LiftLeverType.proximityBounceBack)
				{
					delusionLift.PlayerBounceBackTrigger(hasEntered);
				}
				else if (liftLeverType == LiftLeverType.proximity && hasEntered)
				{
					delusionLift.TryRecallTop();
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
