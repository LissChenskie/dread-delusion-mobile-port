using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CIsReturning_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DialogueTrigger _003C_003E4__this;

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
		public _003CIsReturning_003Ed__16(int _003C_003E1__state)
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

	public TextAsset dialogueAsset;

	public Transform lookTarget;

	private GameObject parentObject;

	private bool isSpeaking;

	private bool isReturning;

	public Animator characterAnim;

	private GameObject player;

	public bool looksAtPlayer;

	public bool characterDoesntMove;

	private float defaultRotation;

	// Порт (batch86): диалог-триггер — запуск дерева DialogueTree по имени текстового ассета.
	public void PlayerUse()
	{
		StartCharacterDialogue();
	}

	private void Start()
	{
		parentObject = transform.parent != null ? transform.parent.gameObject : gameObject;
		if (PlayerMove.instance != null)
		{
			player = PlayerMove.instance.gameObject;
		}
		defaultRotation = transform.eulerAngles.y;
	}

	private void OnDestroy()
	{
		if (isSpeaking)
		{
			EndCharacterDialogue();
		}
	}

	private void Update()
	{
		if (!isSpeaking)
		{
			return;
		}
		if (looksAtPlayer && !characterDoesntMove && player != null)
		{
			TurnToFaceTarget(player.transform);
		}
		var controller = FindObjectOfType<DelusionDialogueController>();
		if (controller != null && !controller.DialogueActive && !isReturning)
		{
			EndCharacterDialogue();
		}
	}

	private void TurnToFaceTarget(Transform target)
	{
		if (target == null || characterDoesntMove)
		{
			return;
		}
		Vector3 dir = target.position - transform.position;
		dir.y = 0f;
		if (dir.sqrMagnitude < 0.0001f)
		{
			return;
		}
		Quaternion wanted = Quaternion.LookRotation(dir.normalized);
		transform.rotation = Quaternion.Slerp(transform.rotation, wanted, Time.unscaledDeltaTime * 4f);
	}

	private void ReturnToDefaultPos()
	{
		Quaternion wanted = Quaternion.Euler(0f, defaultRotation, 0f);
		transform.rotation = Quaternion.Slerp(transform.rotation, wanted, Time.unscaledDeltaTime * 2f);
		if (Quaternion.Angle(transform.rotation, wanted) < 1f)
		{
			transform.rotation = wanted;
			isReturning = false;
		}
	}

	private IEnumerator IsReturning()
	{
	isReturning = true;
	yield return new UnityEngine.WaitForSecondsRealtime(4f);
	isReturning = false;
	}

	private void StartCharacterDialogue()
	{
		if (isSpeaking)
		{
			return;
		}
		DialogueTree tree = null;
		if (dialogueAsset != null)
		{
			tree = Resources.Load<DialogueTree>(dialogueAsset.name);
			if (tree == null)
			{
				// Фолбэк: первое дерево в сцене (триггерные NPC часто несут своё дерево напрямую).
				var trees = FindObjectsOfType<DialogueTree>();
				if (trees != null && trees.Length > 0)
				{
					tree = trees[0];
				}
			}
		}
		if (tree == null)
		{
			UnityEngine.Debug.LogWarning($"[DialogueTrigger] '{name}': no DialogueTree found (asset={(dialogueAsset != null ? dialogueAsset.name : "null")})");
			return;
		}
		isSpeaking = true;
		isReturning = false;
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.SetFreezeAllMovement(true);
			player = pm.gameObject;
		}
		if (lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
		else if (pm != null && pm.playerLook != null)
		{
			pm.playerLook.EnterForcedLook(transform);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivateDialogueSpeech();
		}
		var controller = FindObjectOfType<DelusionDialogueController>();
		if (controller != null)
		{
			var npc = GetComponentInParent<NPCBase>();
			controller.SetTree(tree, npc != null ? npc.NPCTag : null);
			controller.StartDialogueTree();
		}
		else
		{
			UnityEngine.Debug.LogWarning("[DialogueTrigger] no DelusionDialogueController in scene");
			EndCharacterDialogue();
		}
	}

	private void EndCharacterDialogue()
	{
		if (!isSpeaking)
		{
			return;
		}
		isSpeaking = false;
		isReturning = true;
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.SetFreezeAllMovement(false);
			if (pm.playerLook != null)
			{
				pm.playerLook.ExitForcedLook();
			}
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCharPanelCanvas(DelusionGUI.GamePanelState.inactive);
		}
		ReturnToDefaultPos();
	}
}
