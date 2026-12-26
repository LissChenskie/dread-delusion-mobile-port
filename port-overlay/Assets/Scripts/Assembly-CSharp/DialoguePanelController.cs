using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Порт (batch38): подписки на события DelusionDialogueController + обновление TMP-текстов и кнопок выбора.
public class DialoguePanelController : MonoBehaviour
{
	[Header("Main Panels")]
	public GameObject MainPanel;

	public GameObject SpeechActionsPanel;

	public GameObject ChoiceArrowsPanel;

	public GameObject CharacterNamePanel;

	[Header("Buttons")]
	public Button DialogueChoice1_Btn;

	public Button DialogueChoice2_Btn;

	public Button DialogueChoice3_Btn;

	public Button SpeechBack_Btn;

	public Button SpeechExit_Btn;

	public Button SpeechTrade_Btn;

	public Button DialogueChoiceUp_Btn;

	public Button DialogueChoiceDn_Btn;

	[Header("Texts")]
	public TextMeshProUGUI DialogueText;

	public TextMeshProUGUI DialogueChoice1_Txt;

	public TextMeshProUGUI DialogueChoice2_Txt;

	public TextMeshProUGUI DialogueChoice3_Txt;

	public TextMeshProUGUI CharacterName_Txt;

	[Header("Dialogue Cinematics")]
	public TextMeshProUGUI DialogueCinematicText;

	public GameObject DialogueChoicesPanel;

	public Button DialogueChoice1_Btn_Cinema;

	public Button DialogueChoice2_Btn_Cinema;

	public Button DialogueChoice3_Btn_Cinema;

	public TextMeshProUGUI DialogueChoice1_Txt_Cinema;

	public TextMeshProUGUI DialogueChoice2_Txt_Cinema;

	public TextMeshProUGUI DialogueChoice3_Txt_Cinema;

	private int m_startingChoiceIndex;

	private DelusionDialogueController dialogueController;

	private void Start()
	{
		SetupPanel();
	}

	public void SetupPanel()
	{
		dialogueController = FindObjectOfType<DelusionDialogueController>();
		if (dialogueController == null)
		{
			Debug.LogWarning("[DialoguePanel] no DelusionDialogueController in scene");
			return;
		}
		dialogueController.OnDialogueStarted -= DialogueController_OnDialogueStarted;
		dialogueController.OnDialogueStarted += DialogueController_OnDialogueStarted;
		dialogueController.OnDialogueChanged -= DialogueController_OnDialogueChanged;
		dialogueController.OnDialogueChanged += DialogueController_OnDialogueChanged;
		dialogueController.OnDialogueTextUpdate -= DialogueController_OnDialogueTextUpdate;
		dialogueController.OnDialogueTextUpdate += DialogueController_OnDialogueTextUpdate;
		dialogueController.OnDialogueFinished -= DialogueController_OnDialogueFinished;
		dialogueController.OnDialogueFinished += DialogueController_OnDialogueFinished;
		dialogueController.OnDialogueSkip -= DialogueController_OnDialogueSkip;
		dialogueController.OnDialogueSkip += DialogueController_OnDialogueSkip;
		if (DialogueChoice1_Btn != null)
		{
			DialogueChoice1_Btn.onClick.RemoveListener(OnChoice1Click);
			DialogueChoice1_Btn.onClick.AddListener(OnChoice1Click);
		}
		if (DialogueChoice2_Btn != null)
		{
			DialogueChoice2_Btn.onClick.RemoveListener(OnChoice2Click);
			DialogueChoice2_Btn.onClick.AddListener(OnChoice2Click);
		}
		if (DialogueChoice3_Btn != null)
		{
			DialogueChoice3_Btn.onClick.RemoveListener(OnChoice3Click);
			DialogueChoice3_Btn.onClick.AddListener(OnChoice3Click);
		}
		if (SpeechBack_Btn != null)
		{
			SpeechBack_Btn.onClick.RemoveListener(OnDlgBackClick);
			SpeechBack_Btn.onClick.AddListener(OnDlgBackClick);
		}
		if (SpeechExit_Btn != null)
		{
			SpeechExit_Btn.onClick.RemoveListener(OnDlgExitClick);
			SpeechExit_Btn.onClick.AddListener(OnDlgExitClick);
		}
		if (DialogueChoice1_Btn_Cinema != null)
		{
			DialogueChoice1_Btn_Cinema.onClick.RemoveListener(OnChoice1Click);
			DialogueChoice1_Btn_Cinema.onClick.AddListener(OnChoice1Click);
		}
		if (DialogueChoice2_Btn_Cinema != null)
		{
			DialogueChoice2_Btn_Cinema.onClick.RemoveListener(OnChoice2Click);
			DialogueChoice2_Btn_Cinema.onClick.AddListener(OnChoice2Click);
		}
		if (DialogueChoice3_Btn_Cinema != null)
		{
			DialogueChoice3_Btn_Cinema.onClick.RemoveListener(OnChoice3Click);
			DialogueChoice3_Btn_Cinema.onClick.AddListener(OnChoice3Click);
		}
		if (DialogueChoiceUp_Btn != null)
		{
			DialogueChoiceUp_Btn.onClick.RemoveListener(OnChoiceUpClick);
			DialogueChoiceUp_Btn.onClick.AddListener(OnChoiceUpClick);
		}
		if (DialogueChoiceDn_Btn != null)
		{
			DialogueChoiceDn_Btn.onClick.RemoveListener(OnChoiceDnClick);
			DialogueChoiceDn_Btn.onClick.AddListener(OnChoiceDnClick);
		}
		Debug.Log("[DialoguePanel] SetupPanel subscribed");
	}

	private void OnDestroy()
	{
		if (dialogueController != null)
		{
			dialogueController.OnDialogueStarted -= DialogueController_OnDialogueStarted;
			dialogueController.OnDialogueChanged -= DialogueController_OnDialogueChanged;
			dialogueController.OnDialogueTextUpdate -= DialogueController_OnDialogueTextUpdate;
			dialogueController.OnDialogueFinished -= DialogueController_OnDialogueFinished;
			dialogueController.OnDialogueSkip -= DialogueController_OnDialogueSkip;
		}
	}

	private void DialogueController_OnDialogueStarted()
	{
		if (MainPanel != null)
		{
			MainPanel.SetActive(true);
		}
		UpdateChoicePanels();
	}

	private static bool IsCinematic()
	{
		var gui = DelusionGUI.instance;
		return gui != null && gui.menuState == DelusionGUI.MenuState.cinematic;
	}

	private void UpdateChoicePanels()
	{
		if (IsCinematic()) UpdateChoicePanels_CinemaLogic();
		else UpdateChoicePanels_NormalLogic();
	}

	// ISIL UpdateChoicePanels_NormalLogic: речь или выбор, стрелки при >3 ответах
	private void UpdateChoicePanels_NormalLogic()
	{
		var gui = DelusionGUI.instance;
		var panels = DelusionCharPanels.Instance;
		if (gui == null || panels == null || dialogueController == null) return;
		var state = gui.gamePanelState;
		// действие узла могло открыть магазин и т.п. — не перебиваем
		if (state != DelusionGUI.GamePanelState.inactive && state != DelusionGUI.GamePanelState.activeSpeech
			&& state != DelusionGUI.GamePanelState.activeChoice) return;
		int count = dialogueController.CurrentChoicesNum;
		if (count > 0)
		{
			gui.ActivateDialogueChoice();
			panels.HideDialogueSpeech();
			panels.ActivateDialogueChoice();
		}
		else
		{
			gui.ActivateDialogueSpeech();
			panels.HideDialogueChoice();
			panels.ActivateDialogueSpeech();
		}
		if (count > 3) panels.ActivateDialogueChoiceArrows();
		else panels.HideDialogueChoiceArrows();
	}

	private void UpdateChoicePanels_CinemaLogic()
	{
		ToggleCinematicPanels(false);
	}

	private void ToggleCinematicPanels(bool isNormalSpeech)
	{
		if (DialogueChoicesPanel != null)
		{
			DialogueChoicesPanel.SetActive(!isNormalSpeech && dialogueController != null && dialogueController.CurrentChoicesNum > 0);
		}
	}

	private void DialogueController_OnDialogueChanged()
	{
		m_startingChoiceIndex = 0;
		UpdateChoicePanels();
		UpdateChoices();
	}

	private void DialogueController_OnDialogueSkip()
	{
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.speechSkip);
	}

	private void SetupText(TextMeshProUGUI textToUpdate)
	{
		if (textToUpdate != null)
		{
			textToUpdate.text = "";
		}
	}

	public void EnableNPCName(string parsedName, bool isVisible)
	{
		if (CharacterNamePanel != null)
		{
			CharacterNamePanel.SetActive(isVisible);
		}
		if (CharacterName_Txt != null)
		{
			CharacterName_Txt.text = parsedName ?? "";
		}
	}

	private void UpdateChoices()
	{
		if (IsCinematic()) UpdateChoices_CinemaLogic();
		else UpdateChoices_NormalLogic();
	}

	private void UpdateChoices_NormalLogic()
	{
		if (dialogueController == null) return;
		var choices = dialogueController.GetCurrentChoicesText();
		int first = m_startingChoiceIndex;
		SetChoice(DialogueChoice1_Txt, DialogueChoice1_Btn, choices, first);
		SetChoice(DialogueChoice2_Txt, DialogueChoice2_Btn, choices, first + 1);
		SetChoice(DialogueChoice3_Txt, DialogueChoice3_Btn, choices, first + 2);
		int count = choices != null ? choices.Count : 0;
		if (DialogueChoiceUp_Btn != null) DialogueChoiceUp_Btn.interactable = first > 0;
		if (DialogueChoiceDn_Btn != null) DialogueChoiceDn_Btn.interactable = first < count - 3;
	}

	private static void SetChoice(TextMeshProUGUI txt, Button btn, System.Collections.Generic.List<string> choices, int idx)
	{
		bool has = choices != null && idx < choices.Count;
		if (txt != null)
		{
			txt.text = has ? choices[idx] : "";
			txt.gameObject.SetActive(has);
		}
		if (btn != null)
		{
			btn.gameObject.SetActive(has);
		}
	}

	private void UpdateChoices_CinemaLogic()
	{
		if (dialogueController == null)
		{
			return;
		}
		var choices = dialogueController.GetCurrentChoicesText();
		SetChoice(DialogueChoice1_Txt_Cinema, DialogueChoice1_Btn_Cinema, choices, m_startingChoiceIndex);
		SetChoice(DialogueChoice2_Txt_Cinema, DialogueChoice2_Btn_Cinema, choices, m_startingChoiceIndex + 1);
		SetChoice(DialogueChoice3_Txt_Cinema, DialogueChoice3_Btn_Cinema, choices, m_startingChoiceIndex + 2);
	}

	private void DialogueController_OnDialogueTextUpdate()
	{
		UpdateText(IsCinematic() ? DialogueCinematicText : DialogueText);
		string npcName = dialogueController != null ? dialogueController.GetNPCName() : null;
		EnableNPCName(npcName, !string.IsNullOrEmpty(npcName));
		UpdateChoices();
	}

	private void UpdateText(TextMeshProUGUI textToUpdate)
	{
		if (textToUpdate != null && dialogueController != null)
		{
			textToUpdate.text = dialogueController.GetCurrentNodeText() ?? "";
		}
	}

	private void DialogueController_OnDialogueFinished()
	{
		if (MainPanel != null)
		{
			MainPanel.SetActive(false);
		}
	}

	internal void SetDialogueVisible(bool bVisible)
	{
		if (MainPanel != null)
		{
			MainPanel.SetActive(bVisible);
		}
	}

	private void OnChoice1Click()
	{
		Choose(m_startingChoiceIndex);
	}

	private void OnChoice2Click()
	{
		Choose(m_startingChoiceIndex + 1);
	}

	private void OnChoice3Click()
	{
		Choose(m_startingChoiceIndex + 2);
	}

	private void Choose(int i)
	{
		if (dialogueController != null && i < dialogueController.CurrentChoicesNum)
		{
			dialogueController.TransitionToTreeChoice(i);
		}
	}

	private void OnChoiceUpClick()
	{
		OnMoveUp();
	}

	private void OnChoiceDnClick()
	{
		OnMoveDown();
	}

	private int OnPanelSelection()
	{
		return m_startingChoiceIndex;
	}

	private Button ButtonFromIndex(int i)
	{
		switch (i)
		{
			case 0: return DialogueChoice1_Btn;
			case 1: return DialogueChoice2_Btn;
			case 2: return DialogueChoice3_Btn;
			default: return null;
		}
	}

	private void OnMoveDown()
	{
		if (dialogueController != null && m_startingChoiceIndex < dialogueController.CurrentChoicesNum - 3) Scroll(1);
	}

	private void OnMoveUp()
	{
		if (m_startingChoiceIndex > 0) Scroll(-1);
	}

	private void Scroll(int dir)
	{
		m_startingChoiceIndex += dir;
		UpdateChoices();
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.menuSelect);
	}

	private void OnDlgBackClick()
	{
		if (dialogueController != null)
		{
			dialogueController.GoBackInDialogue();
		}
	}

	private void OnDlgExitClick()
	{
		if (dialogueController != null)
		{
			dialogueController.EndDialogue();
		}
	}

	private void OnDlgTradeClick()
	{
	}
}
