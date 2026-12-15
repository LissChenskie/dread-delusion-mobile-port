using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class VelaUnderlandsScene : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedAfterCutscene_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VelaUnderlandsScene _003C_003E4__this;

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
		public _003CDelayedAfterCutscene_003Ed__11(int _003C_003E1__state)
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

	public NPCBase conversationToTrigger;

	public GameObject disableBeforeForcedRespawn;

	private bool hasBeenTriggered;

	public bool onlyTriggerOnce;

	private bool waitingForAngelCutscene;

	private bool waitingForVelaCutscene;

	private void OnEnable()
	{
		
	}

	private void OnDisable()
	{
		CancelInvoke();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					Activate();
				}
	}

	private void Activate()
	{
		if (onlyTriggerOnce && hasBeenTriggered)
				{
					return;
				}
				hasBeenTriggered = true;
				if (disableBeforeForcedRespawn != null)
				{
					disableBeforeForcedRespawn.SetActive(false);
				}
				waitingForAngelCutscene = true;
				waitingForVelaCutscene = true;
				if (conversationToTrigger != null)
				{
					conversationToTrigger.StartTalking();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[VelaUnderlandsScene] '{name}': no conversation assigned");
					AfterCutscene();
				}
				Invoke(nameof(AfterCutscene), 2f);
	}

	private void AfterCutscene()
	{
		waitingForAngelCutscene = false;
				waitingForVelaCutscene = false;
				if (disableBeforeForcedRespawn != null)
				{
					disableBeforeForcedRespawn.SetActive(true);
				}
				UnityEngine.Debug.Log($"[VelaUnderlandsScene] '{name}': after cutscene complete");
	}

	[IteratorStateMachine(typeof(_003CDelayedAfterCutscene_003Ed__11))]
	private IEnumerator DelayedAfterCutscene()
	{
		return null;
	}
}
