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

	// ISIL Start: контроллера нет ни в одной сцене, его создаёт этот метод; затем настройка панели и отложенное скрытие GUI.
	public void Start()
	{
		if (audioSource == null) audioSource = GetComponent<AudioSource>();
		if (DialogueController == null)
		{
			DialogueController = gameObject.AddComponent<DelusionDialogueController>();
			DialogueController.audioSource = audioSource;
		}
		if (DialogueControllerPanel == null) DialogueControllerPanel = FindObjectOfType<DialoguePanelController>(true);
		if (DialogueControllerPanel != null)
		{
			DialogueControllerPanel.SetupPanel();
			DialogueControllerPanel.gameObject.SetActive(true);
			StartCoroutine(DelayedDeactivateGUI());
		}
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
		// ISIL: сначала открыть окно речи, иначе реплика идёт в скрытой панели.
		if (DelusionGUI.Instance != null) DelusionGUI.Instance.ActivateDialogueSpeech();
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
}
