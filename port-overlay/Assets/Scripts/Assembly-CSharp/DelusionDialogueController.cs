using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Reflection;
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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

	// индексы видимых выборов в currentNode.Choices (часть может быть скрыта)
	private readonly List<int> m_visibleChoices = new List<int>();

	private List<string> m_pages = new List<string>();

	private int m_nodeFrame;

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
	return m_curTxtCharProgression;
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
	m_bPreventSkip = false;
	var dm = DelusionManager.Instance;
	var playerGo = dm != null ? dm.GetPlayer(true) : null;
	m_playerLookAt = playerGo != null ? playerGo.GetComponent<PlayerLook>() : null;
	m_hasExtendedText = false;
	m_extendedTextID = -1;
	}

	private void Update()
	{
	// тач-кнопка OK
	if (currentNode != null && Time.frameCount != m_nodeFrame && SimpleInput.GetButtonDown("Confirm")) TransitionOnInput();
	if (!audioAutoSkipPending) return;
	if (audioSource == null) return;
	if (audioSource.isPlaying) return;
	audioAutoSkipPending = false;
	// следующая страница или следующий узел
	if (!NextPage() && CurrentChoicesNum == 0) SkipToNextTreeNode();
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
	audioAutoSkipPending = false;
	audioSource.Stop();
	AudioClip clip = null;
	if (currentNodeAudioClips != null && currentNodeAudioClips.Length != 0)
	{
		if (m_extendedTextID == -1)
		{
			clip = currentNodeAudioClips[0];
		}
		else if (m_extendedTextID + 1 < currentNodeAudioClips.Length)
		{
			clip = currentNodeAudioClips[m_extendedTextID + 1];
		}
	}
	if (clip != null)
	{
		UnityEngine.Debug.Log(string.Format("time to play dialogue audio clip {0}", clip));
		if (currentNodeAudioAutoSkips)
		{
			audioAutoSkipPending = true;
		}
		audioSource.clip = clip;
		audioSource.Play();
	}
	}

	public void ActivateTreeNode(DialogueGraphNode node)
	{
		// Оригинал (batch108, декомпиляция): StopAllCoroutines -> previous/current -> кэш аудио узла -> speaker -> CalculateCharName -> DoNodeAction -> empty-text skip -> audio/process.
		StopAllCoroutines();
		previousNode = currentNode;
		m_textProgressionDone = true;
		currentNode = node;
		m_nodeFrame = Time.frameCount;
		m_extendedTextID = -1;
		if (currentNode != null)
		{
			var textData = currentNode.Text;
			if (textData != null)
			{
				currentNodeAudioClips = textData.audioClips;
				currentNodeAudioAutoSkips = textData.skipAfterAudio;
			}
			else
			{
				currentNodeAudioClips = null;
				currentNodeAudioAutoSkips = false;
			}
		}
		if (currentNode == null)
		{
			EndDialogue();
			return;
		}
		if (!string.IsNullOrEmpty(currentNode.SpeakerTag))
		{
			Speaker = GetNewSpeakerByTag(currentNode.SpeakerTag);
		}
		if (Speaker != null)
		{
			Speaker.CalculateCharName();
		}
		var actionResult = DoNodeAction(currentNode.OnNodeEnter);
		if (actionResult == EDialogueActionType.EndDialogue)
		{
			return;
		}
		if (currentNode == null)
		{
			return;
		}
		var td = currentNode.Text;
		if (td != null && BuildPages(td).Count == 0 && (currentNode.Choices == null || currentNode.Choices.Count == 0)
			&& currentNode.Type != EDialogueTransitionType.Branch)
		{
			m_textProgressionDone = false;
			SkipToNextTreeNode();
			return;
		}
		PlayDialogueAudioClip();
		ProcessCurrentTreeTextData();
	}

	[IteratorStateMachine(typeof(_003CExtendedTreeTextProgression_003Ed__50))]
	private IEnumerator ExtendedTreeTextProgression()
	{
	m_extendedTextID = -1;
	m_extendedTextChanged = true;
	while (true)
	{
		if (currentNode != null && currentNode.Text != null && currentNode.Text.ExtendedDefault != null && m_extendedTextID >= currentNode.Text.ExtendedDefault.Count) yield break;
		if (m_extendedTextChanged)
		{
			m_extendedTextChanged = false;
			var textFiles = DelusionTextFiles.Instance;
			string text = null;
			if (textFiles != null && currentNode != null && currentNode.Text != null)
			{
				text = textFiles.GetTextByTags(m_extendedTextID < 0 ? currentNode.Text.Default : currentNode.Text.ExtendedDefault[m_extendedTextID]);
			}
			m_curNodeProgressingText = text;
			m_curTxtMaxCharCnt = text != null ? text.Length : 0;
			m_curTxtCharProgression = 0;
			if (m_curNodeChoicesText != null) m_curNodeChoicesText.Clear();
			PlayDialogueAudioClip();
			if (m_OnDialogueChanged != null) m_OnDialogueChanged.Invoke();
			var dn = DelusionDialogueNEW.Instance;
			if (dn != null && dn.TextProgression) StartCoroutine(StartTreeTextProgression());
			else SkipTreeTextProgression();
		}
		yield return null;
	}
	}

	private void ProcessCurrentTreeTextData()
	{
		// Оригинал (batch108): текст узла + видимые выборы (HideCondition через ValidateFactCondition + дедуп hiddenAfterSelect), затем события и прогрессия.
		m_pages = BuildPages(currentNode != null ? currentNode.Text : null);
		int page = Mathf.Clamp(m_extendedTextID + 1, 0, Mathf.Max(0, m_pages.Count - 1));
		m_curNodeText = m_pages.Count > 0 ? m_pages[page] : "";
		m_curNodeChoicesText = new List<string>();
		m_visibleChoices.Clear();
		if (currentNode != null && currentNode.Choices != null)
		{
			// выборы показываются на последней странице
			for (int c = 0; page >= m_pages.Count - 1 && c < currentNode.Choices.Count; c++)
			{
				var choice = currentNode.Choices[c];
				if (choice == null)
				{
					continue;
				}
				var hide = choice.HideCondition;
				if (hide != null && !string.IsNullOrEmpty(hide.FactKey))
				{
					bool hidden = FactDB.ValidateFactCondition(hide.FactKey, hide.FactValue, hide.Condition, (int)hide.IfFactIsNull == 0);
					if (hidden)
					{
						continue;
					}
				}
				if (hiddenAfterSelect != null && hiddenAfterSelect.Contains(choice))
				{
					continue;
				}
				m_curNodeChoicesText.Add(GetDialogueText(choice));
				m_visibleChoices.Add(c);
			}
		}
		m_textProgressionDone = true;
		try { m_OnDialogueChanged?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueChanged failed: {ex.Message}"); }
		try { m_OnDialogueTextUpdate?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueTextUpdate failed: {ex.Message}"); }
		UpdatePanelText();
	}

	public AudioClip GetCurrentNodeAudio()
	{
	if (currentNodeAudioClips == null || currentNodeAudioClips.Length == 0) return null;
	if (m_extendedTextID != -1)
	{
		if (m_extendedTextID + 1 >= currentNodeAudioClips.Length) return null;
		return currentNodeAudioClips[m_extendedTextID + 1];
	}
	return currentNodeAudioClips[0];
	}

	public void TransitionToTreeChoice(int iChoice)
	{
		// Оригинал (batch108): ре-валидация hide-условия и hiddenAfterSelect, DoNodeAction(OnChoice), hideIfSelectedOnce -> в hiddenAfterSelect, branching -> SkipToNext, иначе переход по связи.
		if (currentNode == null)
		{
			return;
		}
		m_nodeFrame = Time.frameCount;
		if (iChoice >= 0 && iChoice < m_visibleChoices.Count) iChoice = m_visibleChoices[iChoice];
		if (currentNode.Choices != null && iChoice >= 0 && iChoice < currentNode.Choices.Count)
		{
			var choice = currentNode.Choices[iChoice];
			if (choice != null)
			{
				var hide = choice.HideCondition;
				if (hide != null && !string.IsNullOrEmpty(hide.FactKey)
					&& FactDB.ValidateFactCondition(hide.FactKey, hide.FactValue, hide.Condition, (int)hide.IfFactIsNull == 0))
				{
					return;
				}
				if (hiddenAfterSelect != null && hiddenAfterSelect.Contains(choice))
				{
					return;
				}
				if (currentNode.OnChoice != null && iChoice < currentNode.OnChoice.Count)
				{
					var choiceAction = currentNode.OnChoice[iChoice];
					if (choiceAction != null && choiceAction.Type != EDialogueActionType.None)
					{
						DoNodeAction(choiceAction);
						if (currentNode == null)
						{
							return;
						}
					}
				}
				if (hide != null && hide.hideIfSelectedOnce)
				{
					if (hiddenAfterSelect == null)
					{
						hiddenAfterSelect = new HashSet<DialogueNodeTextData>();
					}
					hiddenAfterSelect.Add(choice);
				}
			}
		}
		if (HasBranchingData(currentNode))
		{
			SkipToNextTreeNode();
			return;
		}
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
		if (currentNode == null) return;
		if (NextPage()) return;
		// нажатие не должно само выбирать первый ответ
		if (CurrentChoicesNum > 0 && !HasBranchingData(currentNode)) return;
		SkipToNextTreeNode();
	}

	private bool NextPage()
	{
		if (currentNode == null || m_extendedTextID + 2 >= m_pages.Count) return false;
		m_extendedTextID++;
		m_nodeFrame = Time.frameCount;
		if (audioSource != null) PlayDialogueAudioClip();
		ProcessCurrentTreeTextData();
		return true;
	}

	private List<string> BuildPages(DialogueNodeTextData data)
	{
		var pages = new List<string>();
		if (data == null) return pages;
		string first = data.Default;
		List<string> more = data.ExtendedDefault;
		if (data.FactBasedConditions != null)
		{
			foreach (var cond in data.FactBasedConditions)
			{
				if (cond == null || string.IsNullOrEmpty(cond.FactKey)) continue;
				if (!FactDB.ValidateFactCondition(cond.FactKey, cond.FactValue, cond.Condition, false)) continue;
				first = cond.Text;
				more = cond.ExtendedText;
				break;
			}
		}
		if (!string.IsNullOrEmpty(first)) pages.Add(ResolveDialogueTag(first));
		if (more != null)
		{
			foreach (var line in more)
			{
				if (string.IsNullOrEmpty(line)) continue;
				var text = ResolveDialogueTag(line);
				if (pages.Count == 0 || pages[pages.Count - 1] != text) pages.Add(text);
			}
		}
		return pages;
	}

	[IteratorStateMachine(typeof(_003COnLateTransition_003Ed__55))]
	private IEnumerator OnLateTransition(float Time)
	{
	yield return new WaitForSeconds(Time);
	if (currentNode != null) TransitionToTreeChoice(0);
	}

	public void EndDialogue()
	{
		// Оригинал (batch108): лог -> стоп аудио -> ClearData -> FinishTalking -> ExitForcedLook -> EndDialogueCinematic -> OnDialogueFinished.
		UnityEngine.Debug.Log("Dialogue ended");
		if (audioSource != null)
		{
			audioSource.Stop();
		}
		var speaker = Speaker;
		ClearData();
		if (speaker != null)
		{
			speaker.FinishTalking();
		}
		var pm = PlayerMove.instance;
		if (pm != null && pm.playerLook != null)
		{
			pm.playerLook.ExitForcedLook();
		}
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null)
		{
			cinematics.EndDialogueCinematic();
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			// ISIL: DeactivateGUI (OnGUIExit + снятие принудительного взгляда)
			gui.DeactivateGUI();
		}
		try { m_OnDialogueFinished?.Invoke(); } catch (Exception ex) { UnityEngine.Debug.LogWarning($"[DialogueController] OnDialogueFinished failed: {ex.Message}"); }
	}

	// Порт (batch44): исполнение действий узлов диалогов.
	// Форматы из ассетов: SetFact Name=факт Param=true/false/число; CallOnSpeaker Name=метод NPCBase
	// Param="аргумент" (Task "academyGod,20", GiveItem "aphraNote", ChangePlayerCoin "20"...).
	private EDialogueActionType DoNodeAction(DialogueNodeActionData iActionData)
	{
		// Оригинал (batch108): EndDialogue / SendMessage спикеру / SendMessage игроку по тегу Player / SetFact int-then-bool.
		if (iActionData == null)
		{
			return EDialogueActionType.None;
		}
		switch (iActionData.Type)
		{
			case EDialogueActionType.EndDialogue:
				EndDialogue();
				break;
			case EDialogueActionType.CallOnSpeaker:
				if (Speaker != null)
				{
					Speaker.gameObject.SendMessage(iActionData.Name, iActionData.Param, SendMessageOptions.DontRequireReceiver);
				}
				break;
			case EDialogueActionType.CallOnPlayer:
			{
				var playerObj = GameObject.FindGameObjectWithTag("Player");
				if (playerObj != null)
				{
					playerObj.SendMessage(iActionData.Name, iActionData.Param, SendMessageOptions.DontRequireReceiver);
				}
				break;
			}
			case EDialogueActionType.SetFact:
			{
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(iActionData.Name))
				{
					int n;
					bool b;
					if (int.TryParse(iActionData.Param, out n))
					{
						save.Facts.SetFact(iActionData.Name, n);
					}
					else if (bool.TryParse(iActionData.Param, out b))
					{
						save.Facts.SetFact(iActionData.Name, b);
					}
					save.TriggerFactEvent();
				}
				break;
			}
			case EDialogueActionType.RefreshHiddenChoices:
				ProcessCurrentTreeTextData();
				UpdatePanelText();
				break;
		}
		return iActionData.Type;
	}

	private static bool InvokeNamedAction(GameObject root, string methodName, string param)
	{
		if (root == null || string.IsNullOrEmpty(methodName))
		{
			return false;
		}
		foreach (var comp in root.GetComponentsInParent<MonoBehaviour>(true))
		{
			if (comp == null)
			{
				continue;
			}
			// Сначала перегрузка (string) — у GiveItem есть ещё (string,int,int).
			MethodInfo m = null;
			try
			{
				m = comp.GetType().GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, null, new[] { typeof(string) }, null);
			}
			catch (AmbiguousMatchException)
			{
				m = null;
			}
			if (m != null)
			{
				m.Invoke(comp, new object[] { param ?? "" });
				UnityEngine.Debug.Log($"[DialogueController] invoked {comp.GetType().Name}.{methodName}('{param}')");
				return true;
			}
			try
			{
				m = comp.GetType().GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, null, new Type[0], null);
			}
			catch (AmbiguousMatchException)
			{
				m = null;
			}
			if (m != null)
			{
				m.Invoke(comp, null);
				UnityEngine.Debug.Log($"[DialogueController] invoked {comp.GetType().Name}.{methodName}()");
				return true;
			}
		}
		return false;
	}

	private static bool HasBranchingData(DialogueGraphNode node)
	{
		return node != null && node.Branching != null && (node.Branching.CheckCharm || !string.IsNullOrEmpty(node.Branching.FactKey));
	}

	private DialogueGraphNode FollowPortByName(string portName)
	{
		if (currentNode == null)
		{
			return null;
		}
		foreach (var port in currentNode.Outputs)
		{
			if (port == null || port.fieldName != portName)
			{
				continue;
			}
			foreach (var conn in port.GetConnections())
			{
				if (conn != null && conn.node is DialogueGraphNode)
				{
					return (DialogueGraphNode)conn.node;
				}
			}
		}
		return null;
	}

	private DialogueGraphNode FollowBranch()
	{
		// Порты ветвления в ассетах именованы "Branch If True"/"Branch If False".
		bool result;
		if (currentNode.Branching.CheckCharm)
		{
			result = FactDB.ValidateCharmCondition(currentNode.Branching.CharmValue, currentNode.Branching.Condition);
		}
		else
		{
			result = FactDB.ValidateFactCondition(currentNode.Branching.FactKey, currentNode.Branching.FactValue, currentNode.Branching.Condition, false);
		}
		UnityEngine.Debug.Log($"[DialogueController] branch '{currentNode.Title}' charm={currentNode.Branching.CheckCharm} key='{currentNode.Branching.FactKey}' val='{currentNode.Branching.FactValue}' cond={currentNode.Branching.Condition} -> {result}");
		var next = FollowPortByName(result ? "Branch If True" : "Branch If False");
		if (next == null)
		{
			next = FollowPortByName("Output Node 0") ?? FollowOutput(0);
		}
		return next;
	}

	private string ResolveDialogueTag(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text ?? "";
		}
		var tf = DelusionTextFiles.Instance;
		return tf != null ? tf.GetTextByTags(text) : text;
	}

	private string GetDialogueText(DialogueNodeTextData iTextData)
	{
		var pages = BuildPages(iTextData);
		return pages.Count > 0 ? pages[0] : "";
	}

	private void SkipManually()
	{
	if (SkipTreeTextProgression() && m_OnDialogueSkip != null) m_OnDialogueSkip.Invoke();
	}

	public bool SkipTreeTextProgression()
	{
	var dm = DelusionManager.Instance;
	if (dm == null || dm.CurrentGameState != DelusionManager.GameState.SPEECH) return false;
	m_curNodeProgressingText = m_curNodeText;
	m_curTxtCharProgression = m_curTxtMaxCharCnt;
	if (m_OnDialogueTextUpdate != null) m_OnDialogueTextUpdate.Invoke();
	StopCoroutine(StartTreeTextProgression());
	SetTreeTextProgressionDone();
	return true;
	}

	private void SetTreeTextProgressionDone()
	{
	m_textProgressionDone = true;
	if (currentNode != null && (int)currentNode.Type == 1) StartCoroutine(OnLateTransition(currentNode.Time));
	}

	private void SkipToNextTreeNode()
	{
		// Batch44: факт-ветвление перед обычным линейным выходом.
		DialogueGraphNode next = null;
		if (HasBranchingData(currentNode))
		{
			next = FollowBranch();
		}
		else
		{
			next = FollowPortByName("Output Node 0") ?? FollowOutput(0);
		}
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
	m_curNodeProgressingText = m_curNodeText;
	m_textProgressionDone = false;
	if (m_curNodeText != null && m_curNodeText.Length == 0) m_textProgressionDone = true;
	while (!m_textProgressionDone)
	{
		m_curTxtCharProgression++;
		if (m_OnDialogueTextUpdate != null) m_OnDialogueTextUpdate.Invoke();
		var dn = DelusionDialogueNEW.Instance;
		float speed = dn != null ? dn.TextProgressionSpeed : 0.01f;
		yield return new WaitForSeconds(speed);
		if (m_curTxtCharProgression >= m_curTxtMaxCharCnt) m_textProgressionDone = true;
	}
	SkipTreeTextProgression();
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
	m_bPreventSkip = true;
	}

	public void SetCurTextMaxCharCnt(int maxCharCnt)
	{
	m_curTxtMaxCharCnt = maxCharCnt;
	}
}
