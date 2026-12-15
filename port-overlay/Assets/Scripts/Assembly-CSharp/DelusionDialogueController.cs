using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using XNode;

// Порт (batch32): минимальный исполнитель графа диалогов (линейный обход + выбор 0).
public class DelusionDialogueController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CExtendedTreeTextProgression_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionDialogueController _003C_003E4__this;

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
		public _003CExtendedTreeTextProgression_003Ed__50(int _003C_003E1__state)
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
	private sealed class _003COnLateTransition_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float Time;

		public DelusionDialogueController _003C_003E4__this;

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
		public _003COnLateTransition_003Ed__55(int _003C_003E1__state)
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
	private sealed class _003CStartTreeTextProgression_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionDialogueController _003C_003E4__this;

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
		public _003CStartTreeTextProgression_003Ed__63(int _003C_003E1__state)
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

	private PlayerLook m_playerLookAt;

	internal AudioSource audioSource;

	[CompilerGenerated]
	private DialogueAction m_OnDialogueChanged;

	[CompilerGenerated]
	private DialogueAction m_OnDialogueTextUpdate;

	[CompilerGenerated]
	private DialogueAction m_OnDialogueStarted;

	[CompilerGenerated]
	private DialogueAction m_OnDialogueFinished;

	[CompilerGenerated]
	private DialogueAction m_OnDialogueSkip;

	private string m_curNodeText;

	private List<string> m_curNodeChoicesText;

	private string m_curNodeProgressingText;

	private int m_curTxtCharProgression;

	private int m_curTxtMaxCharCnt;

	private bool m_textProgressionDone;

	private NPCBase Speaker;

	private bool m_bPreventSkip;

	private AudioClip[] currentNodeAudioClips;

	private bool currentNodeAudioAutoSkips;

	private bool audioAutoSkipPending;

	private DialogueTree tree;

	private DialogueGraphNode currentNode;

	private DialogueGraphNode previousNode;

	private HashSet<DialogueNodeTextData> hiddenAfterSelect;

	private bool m_hasExtendedText;

	private bool m_extendedTextChanged;

	private int m_extendedTextID;

	public int CurrentChoicesNum => m_curNodeChoicesText != null ? m_curNodeChoicesText.Count : 0;

	public bool DialogueActive => currentNode != null;

	public event DialogueAction OnDialogueChanged
	{
		add { m_OnDialogueChanged += value; }
		remove { m_OnDialogueChanged -= value; }
	}

	public event DialogueAction OnDialogueTextUpdate
	{
		add { m_OnDialogueTextUpdate += value; }
		remove { m_OnDialogueTextUpdate -= value; }
	}

	public event DialogueAction OnDialogueStarted
	{
		add { m_OnDialogueStarted += value; }
		remove { m_OnDialogueStarted -= value; }
	}

	public event DialogueAction OnDialogueFinished
	{
		add { m_OnDialogueFinished += value; }
		remove { m_OnDialogueFinished -= value; }
	}

	public event DialogueAction OnDialogueSkip
	{
		add { m_OnDialogueSkip += value; }
		remove { m_OnDialogueSkip -= value; }
	}

	public string GetCurrentNodeText()
	{
		return m_curNodeText;
	}

	public int GetCurrentTextCharacterCnt()
	{
		return 0;
	}

	public List<string> GetCurrentChoicesText()
	{
		return m_curNodeChoicesText;
	}

	public bool IsBranchingNode()
	{
		return currentNode != null && currentNode.EnableNodeBranching;
	}

	public string GetNPCName()
	{
		if (Speaker != null && !string.IsNullOrEmpty(Speaker.NPC_NameTag))
		{
			return Speaker.NPC_NameTag;
		}
		return currentNode != null ? currentNode.SpeakerTag : null;
	}

	public void Start()
	{
	}

	private void Update()
	{
	}

	public void SetTree(DialogueTree tree, string speakerTagOverride = null)
	{
		this.tree = tree;
		if (!string.IsNullOrEmpty(speakerTagOverride))
		{
			var found = GetNewSpeakerByTag(speakerTagOverride);
			if (found != null)
			{
				Speaker = found;
			}
		}
		UnityEngine.Debug.Log($"[DialogueController] SetTree tree={(tree != null ? tree.name : "null")} speaker={(Speaker != null ? Speaker.NPCTag : "none")}");
	}

	private NPCBase GetNewSpeakerByTag(string speakerTag)
	{
		foreach (var npc in FindObjectsOfType<NPCBase>(true))
		{
			if (npc != null && npc.NPCTag == speakerTag)
			{
				return npc;
			}
		}
		return null;
	}

	public void ClearData()
	{
		currentNode = null;
		previousNode = null;
		m_curNodeText = null;
		m_curNodeChoicesText = null;
		m_textProgressionDone = false;
	}

	public void StartDialogueTree()
	{
		if (tree == null)
		{
			UnityEngine.Debug.LogWarning("[DialogueController] StartDialogueTree with null tree");
			return;
		}
		try { m_OnDialogueStarted?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueStarted failed: {ex.Message}"); }
		var root = tree.GetRootNode();
		if (root == null)
		{
			UnityEngine.Debug.LogWarning("[DialogueController] no root node found in tree");
			EndDialogue();
			return;
		}
		ActivateTreeNode(root);
	}

	private DialogueGraphNode FollowOutput(int choiceIndex)
	{
		if (currentNode == null)
		{
			return null;
		}
		foreach (var port in currentNode.Outputs)
		{
			if (port == null)
			{
				continue;
			}
			int idx = 0;
			foreach (var conn in port.GetConnections())
			{
				if (conn != null && conn.node is DialogueGraphNode)
				{
					if (idx == choiceIndex)
					{
						return (DialogueGraphNode)conn.node;
					}
					idx++;
				}
			}
		}
		return null;
	}

	private void UpdatePanelText()
	{
		var gui = DelusionGUI.instance;
		if (gui == null || gui.gamePanelCanvas == null)
		{
			return;
		}
		var texts = gui.gamePanelCanvas.GetComponentsInChildren<TMPro.TMP_Text>(true);
		if (texts.Length == 0)
		{
			return;
		}
		string speakerName = GetNPCName();
		if (texts.Length >= 2 && !string.IsNullOrEmpty(speakerName))
		{
			texts[0].text = speakerName;
			texts[1].text = m_curNodeText ?? "";
		}
		else
		{
			texts[0].text = m_curNodeText ?? "";
		}
	}

	private void PlayDialogueAudioClip()
	{
	}

	public void ActivateTreeNode(DialogueGraphNode node)
	{
		if (node == null)
		{
			EndDialogue();
			return;
		}
		previousNode = currentNode;
		currentNode = node;
		ProcessCurrentTreeTextData();
		// SpeakerTag узла может переключать говорящего (OverrideSpeaker).
		if (node.OverrideSpeaker && !string.IsNullOrEmpty(node.SpeakerTag))
		{
			var found = GetNewSpeakerByTag(node.SpeakerTag);
			if (found != null)
			{
				Speaker = found;
			}
		}
		UpdatePanelText();
		string line = m_curNodeText != null && m_curNodeText.Length > 90 ? m_curNodeText.Substring(0, 90) + "..." : m_curNodeText;
		UnityEngine.Debug.Log($"[DialogueController] node '{node.Title}' speaker='{GetNPCName()}' text='{line}' choices={CurrentChoicesNum}");
		try { m_OnDialogueChanged?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueChanged failed: {ex.Message}"); }
		try { m_OnDialogueTextUpdate?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueTextUpdate failed: {ex.Message}"); }
	}

	[IteratorStateMachine(typeof(_003CExtendedTreeTextProgression_003Ed__50))]
	private IEnumerator ExtendedTreeTextProgression()
	{
		return null;
	}

	private void ProcessCurrentTreeTextData()
	{
		m_curNodeText = GetDialogueText(currentNode != null ? currentNode.Text : null);
		m_curNodeChoicesText = new List<string>();
		if (currentNode != null && currentNode.Choices != null)
		{
			foreach (var choice in currentNode.Choices)
			{
				if (choice != null && choice.IsHidden)
				{
					continue;
				}
				m_curNodeChoicesText.Add(GetDialogueText(choice));
			}
		}
		m_textProgressionDone = true;
	}

	public AudioClip GetCurrentNodeAudio()
	{
		return null;
	}

	public void TransitionToTreeChoice(int iChoice)
	{
		var next = FollowOutput(iChoice);
		if (next == null)
		{
			EndDialogue();
			return;
		}
		ActivateTreeNode(next);
	}

	public void TransitionOnInput()
	{
		if (currentNode == null)
		{
			return;
		}
		if (IsBranchingNode())
		{
			TransitionToTreeChoice(0);
		}
		else
		{
			SkipToNextTreeNode();
		}
	}

	[IteratorStateMachine(typeof(_003COnLateTransition_003Ed__55))]
	private IEnumerator OnLateTransition(float Time)
	{
		return null;
	}

	public void EndDialogue()
	{
		try { m_OnDialogueFinished?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueFinished failed: {ex.Message}"); }
		var speaker = Speaker;
		ClearData();
		if (speaker != null)
		{
			speaker.FinishTalking();
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCharPanelCanvas(DelusionGUI.GamePanelState.inactive);
		}
		UnityEngine.Debug.Log("[DialogueController] EndDialogue");
	}

	private EDialogueActionType DoNodeAction(DialogueNodeActionData iActionData)
	{
		return EDialogueActionType.None;
	}

	private string GetDialogueText(DialogueNodeTextData iTextData)
	{
		if (iTextData == null)
		{
			return "";
		}
		// Расширенный текст (ExtendedDefault) — первая строка; факт-условия пока не учитываем.
		if (iTextData.ExtendedDefault != null && iTextData.ExtendedDefault.Count > 0 && !string.IsNullOrEmpty(iTextData.ExtendedDefault[0]))
		{
			return iTextData.ExtendedDefault[0];
		}
		return iTextData.Default ?? "";
	}

	private void SkipManually()
	{
	}

	public bool SkipTreeTextProgression()
	{
		return false;
	}

	private void SetTreeTextProgressionDone()
	{
	}

	private void SkipToNextTreeNode()
	{
		var next = FollowOutput(0);
		if (next == null)
		{
			EndDialogue();
			return;
		}
		ActivateTreeNode(next);
	}

	[IteratorStateMachine(typeof(_003CStartTreeTextProgression_003Ed__63))]
	private IEnumerator StartTreeTextProgression()
	{
		return null;
	}

	public void GoBackInDialogue()
	{
		if (previousNode != null)
		{
			ActivateTreeNode(previousNode);
		}
	}

	public void DoPreventSkip()
	{
	}

	public void SetCurTextMaxCharCnt(int maxCharCnt)
	{
	}
}
