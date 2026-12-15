using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionDialogueNEW : MonoSingleton<DelusionDialogueNEW>
{
	[CompilerGenerated]
	private sealed class _003CDelayedDeactivateGUI_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDelayedDeactivateGUI_003Ed__7(int _003C_003E1__state)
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

	public float TextProgressionSpeed;

	public bool TextProgression;

	public AudioSource audioSource;

	internal DelusionDialogueController DialogueController;

	public DialoguePanelController DialogueControllerPanel;

	public GameObject PanelsCanvas;

	public void Start()
	{
		if (DialogueController == null)
				{
					DialogueController = FindObjectOfType<DelusionDialogueController>();
				}
				if (DialogueControllerPanel == null)
				{
					DialogueControllerPanel = GetComponentInChildren<DialoguePanelController>(true);
				}
				if (PanelsCanvas == null)
				{
					PanelsCanvas = gameObject;
				}
				audioSource = GetComponent<AudioSource>();
	}

	[IteratorStateMachine(typeof(_003CDelayedDeactivateGUI_003Ed__7))]
	private IEnumerator DelayedDeactivateGUI()
	{
	yield return null;
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.DeactivateGUI();
	}

	public void ActivateDialogueTree(DialogueTree tree, string SpeakerTagOverride)
	{
		if (DialogueController == null)
				{
					DialogueController = FindObjectOfType<DelusionDialogueController>();
				}
				if (PanelsCanvas != null)
				{
					PanelsCanvas.SetActive(true);
				}
				if (DialogueControllerPanel != null)
				{
					DialogueControllerPanel.SetupPanel();
				}
				if (DialogueController != null && tree != null)
				{
					DialogueController.SetTree(tree, SpeakerTagOverride);
					DialogueController.StartDialogueTree();
				}
				else
				{
					UnityEngine.Debug.LogWarning("[DelusionDialogueNEW] ActivateDialogueTree: no controller/tree");
				}
	}

	public void ActivateCharacterName(bool isVisible, string nameDataTag, bool nameIsKnown)
	{
		if (DialogueControllerPanel == null)
				{
					return;
				}
				if (DialogueControllerPanel.CharacterNamePanel != null)
				{
					DialogueControllerPanel.CharacterNamePanel.SetActive(isVisible);
				}
				if (isVisible && DialogueControllerPanel.CharacterName_Txt != null)
				{
					string display = nameDataTag ?? "";
					if (nameIsKnown && !string.IsNullOrEmpty(nameDataTag))
					{
						var tf = DelusionTextFiles.Instance;
						display = tf != null ? tf.GetText(nameDataTag) : nameDataTag;
					}
					DialogueControllerPanel.CharacterName_Txt.text = display;
				}
	}
	private void Update()
	{
		if (DialogueController == null || PanelsCanvas == null || !PanelsCanvas.activeInHierarchy)
		{
			return;
		}
		if (!DialogueController.DialogueActive)
		{
			Invoke(nameof(DeactivateGUINow), 0.5f);
		}
	}

	private void DeactivateGUINow()
	{
		if (PanelsCanvas != null && DialogueController != null && !DialogueController.DialogueActive)
		{
			PanelsCanvas.SetActive(false);
		}
	}
}
