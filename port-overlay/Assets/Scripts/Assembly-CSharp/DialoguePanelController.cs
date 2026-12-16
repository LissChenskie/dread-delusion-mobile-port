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
		dialogueController.OnDialogueStarted += DialogueController_OnDialogueStarted;
		dialogueController.OnDialogueChanged += DialogueController_OnDialogueChanged;
		dialogueController.OnDialogueTextUpdate += DialogueController_OnDialogueTextUpdate;
		dialogueController.OnDialogueFinished += DialogueController_OnDialogueFinished;
		dialogueController.OnDialogueSkip += DialogueController_OnDialogueSkip;
		if (DialogueChoice1_Btn != null) DialogueChoice1_Btn.onClick.AddListener(OnChoice1Click);
		if (DialogueChoice2_Btn != null) DialogueChoice2_Btn.onClick.AddListener(OnChoice2Click);
		if (DialogueChoice3_Btn != null) DialogueChoice3_Btn.onClick.AddListener(OnChoice3Click);
		if (SpeechBack_Btn != null) SpeechBack_Btn.onClick.AddListener(OnDlgBackClick);
		if (SpeechExit_Btn != null) SpeechExit_Btn.onClick.AddListener(OnDlgExitClick);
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

	private void UpdateChoicePanels()
	{
		UpdateChoicePanels_NormalLogic();
	}

	private void UpdateChoicePanels_NormalLogic()
	{
		ToggleCinematicPanels(true);
	}

	private void ToggleCinematicPanels(bool isNormalSpeech)
	{
		if (DialogueChoicesPanel != null)
		{
			DialogueChoicesPanel.SetActive(isNormalSpeech && dialogueController != null && dialogueController.CurrentChoicesNum > 0);
		}
	}

	private void UpdateChoicePanels_CinemaLogic()
	{
		ToggleCinematicPanels(false);
	}

	private void DialogueController_OnDialogueChanged()
	{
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
		UpdateChoices_NormalLogic();
	}

	private void UpdateChoices_NormalLogic()
	{
		if (dialogueController == null)
		{
			return;
		}
		var choices = dialogueController.GetCurrentChoicesText();
		SetChoice(DialogueChoice1_Txt, DialogueChoice1_Btn, choices, 0);
		SetChoice(DialogueChoice2_Txt, DialogueChoice2_Btn, choices, 1);
		SetChoice(DialogueChoice3_Txt, DialogueChoice3_Btn, choices, 2);
		UpdateChoicePanels_NormalLogic();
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
		SetChoice(DialogueChoice1_Txt_Cinema, DialogueChoice1_Btn_Cinema, choices, 0);
		SetChoice(DialogueChoice2_Txt_Cinema, DialogueChoice2_Btn_Cinema, choices, 1);
		SetChoice(DialogueChoice3_Txt_Cinema, DialogueChoice3_Btn_Cinema, choices, 2);
	}

	private void DialogueController_OnDialogueTextUpdate()
	{
		UpdateText(DialogueText);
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
		Choose(0);
	}

	private void OnChoice2Click()
	{
		Choose(1);
	}

	private void OnChoice3Click()
	{
		Choose(2);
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
		m_startingChoiceIndex++;
	}

	private void OnMoveUp()
	{
		m_startingChoiceIndex--;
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
		Debug.Log("[DialoguePanel] trade requested (shop port pending)");
	}
}
