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
			throw new System.NotSupportedException();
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
	var cine = DelusionCinematics.Instance;
	if (cine != null) cine.OnCinematicComplete += AfterCutscene;
	}

	private void OnDisable()
	{
	var cine = DelusionCinematics.Instance;
	if (cine != null) cine.OnCinematicComplete -= AfterCutscene;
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
	if (conversationToTrigger == null) return;
	if (!conversationToTrigger.gameObject.activeInHierarchy) return;
	var note = DelusionNote.Instance;
	if (note != null) note.DebugAndConsole("[UNDERLANDS CUTSCENE] [1] - Vela Dialogue.");
	conversationToTrigger.PlayerUse();
	hasBeenTriggered = true;
	waitingForAngelCutscene = true;
	}

	private void AfterCutscene()
	{
	UnityEngine.Debug.Log("[VELA UNDERLANDS] - After Cutscene");
	if (waitingForAngelCutscene)
	{
		StartCoroutine(DelayedAfterCutscene());
		waitingForAngelCutscene = false;
		return;
	}
	if (!waitingForVelaCutscene) return;
	var note = DelusionNote.Instance;
	if (note != null) note.DebugAndConsole("[UNDERLANDS CUTSCENE] [3] - After Vela Kills Player.");
	var tasks = DelusionTasks.Instance;
	if (tasks != null)
	{
		tasks.TaskStageTrigger("mainQuest", 10, false);
		tasks.TaskStageTrigger("underlands", 120, false);
	}
	if (disableBeforeForcedRespawn != null) disableBeforeForcedRespawn.SetActive(false);
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.ForceRespawnAtDeathGod();
	waitingForVelaCutscene = false;
	}

	[IteratorStateMachine(typeof(_003CDelayedAfterCutscene_003Ed__11))]
	private IEnumerator DelayedAfterCutscene()
	{
	yield return null;
	var note = DelusionNote.Instance;
	if (note != null) note.DebugAndConsole("[UNDERLANDS CUTSCENE] [2] - After Angel Clip.");
	if (conversationToTrigger != null) conversationToTrigger.StartTalking();
	waitingForVelaCutscene = true;
	}
}
