using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(QuestObject))]
public class NPCBase : MonoBehaviour
{
	public enum SpeechTypeTest
	{
		speech = 0,
		choice = 1
	}

	[CompilerGenerated]
	private sealed class _003CDelayedShop_003Ed__103 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NPCBase _003C_003E4__this;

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
		public _003CDelayedShop_003Ed__103(int _003C_003E1__state)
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
	private sealed class _003CIsReturning_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NPCBase _003C_003E4__this;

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
		public _003CIsReturning_003Ed__48(int _003C_003E1__state)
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

	[Header("Key Variables")]
	public string NPCTag;

	public string dialogueTitle;

	public DialogueTree dialogueTree;

	private QuestObject QuestObjectRef;

	[Header("NPC Name. None if null.")]
	public string NPC_NameTag;

	public string nameRevealedOnFact;

	[Header("NPC Faction. Overwtitten by Enemycontroller.")]
	public Factions speakerFaction;

	[Header("LookAt Targets")]
	public Transform lookTarget;

	public Transform secondaryLookTarget;

	private GameObject parentObject;

	private bool isSpeaking;

	private bool isReturning;

	[Header("Main Variables")]
	public Animator characterAnim;

	private GameObject player;

	public bool looksAtPlayer;

	public bool characterDoesntMove;

	private float defaultRotation;

	public float fovZoomMultiplier;

	[Header("TriggerTask [or call Task(id, stage)]")]
	public string questTitleString;

	public int questStage;

	public int questStageAlt;

	public int questStage3;

	public int questStagePopup;

	[Header("Dialogue Poses")]
	public CharDialoguePoses charDialoguePoses;

	[Header("Simple Activation Script")]
	public TriggerWithScript triggerWithScript;

	[Header("Shop Script")]
	public ShopSpeaker shopSpeaker;

	[Header("Non=shop transaction")]
	public CharTransaction transaction;

	[Header("Charm Success Script")]
	public CharCharm charm;

	[Header("Controller Script")]
	public EnemyController enemyController;

	[Header("Char World State")]
	public CharWorldState newWorldState;

	[Header("Academy Portal")]
	public TransitAcademyPortal academyPortalScript;

	[Header("Send Message")]
	public GameObject sendMessageToMe;

	[Header("Teleportation Point")]
	public Transform teleportPlayerToMe;

	[Header("InfoPrinters")]
	public InfoPrinter infoPrinter1;

	public InfoPrinter infoPrinter2;

	[Header("Enemy Faction Changer")]
	public EnemyFactionChanger enemyFactionChanger;

	private void Start()
	{
		if (QuestObjectRef == null)
	{
			QuestObjectRef = GetComponent<QuestObject>();
			if (QuestObjectRef == null) QuestObjectRef = gameObject.GetComponentInParent<QuestObject>();
		}
		if (transform.parent != null) parentObject = transform.parent.gameObject;
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.OnGUIExit += ReturnToDefaultPos;
	}

	private void OnDestroy()
	{
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.OnGUIExit -= ReturnToDefaultPos;
	}

	// Порт (batch28): минимальный старт/стоп разговора без исполнения DialogueTree
	// (граф диалогов и реплики — отдельный этап; сейчас: заморозка игрока + forced look + GUI speech панель).
	public void PlayerUse()
	{
		StartTalking();
	}

	public bool StartTalking()
	{
		var dm = DelusionManager.Instance;
		if (dm == null || dm.CurrentGameState != DelusionManager.GameState.RUNNING)
	{
			UnityEngine.Debug.LogError("[DIALOGUE] - Trying to trigger dialogue when game is not RUNNING. Gamestate == " + (dm != null ? dm.CurrentGameState.ToString() : "null"));
			return false;
		}
		if (enemyController != null && enemyController.myStats != null && enemyController.myStats.enemyIsDying) return false;
		if (dialogueTree == null)
	{
			UnityEngine.Debug.LogWarning("This NPC has no dialogue title.");
		}
		else
	{
			var dialogueNew = DelusionDialogueNEW.Instance;
			if (dialogueNew != null) dialogueNew.ActivateDialogueTree(dialogueTree, NPCTag);
		}
		CalculateCharName();
		StartTalkingLogic();
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.speechOpen);
		if (enemyController != null) enemyController.StartedTalking();
		dm.PlayerForcedLook(lookTarget);
		if (fovZoomMultiplier > 0.5f) dm.PlayerCameraZoom(fovZoomMultiplier, false, true);
		return true;
	}

	public void CalculateCharName()
	{
		string nameTag = "";
		bool nameKnown = false;
		if (!string.IsNullOrEmpty(NPC_NameTag))
	{
			nameTag = NPC_NameTag;
			nameKnown = true;
		}
		else if (!string.IsNullOrEmpty(NPCTag))
	{
			nameTag = NPCTag;
			nameKnown = true;
		}
		bool factVal = false;
		if (!string.IsNullOrEmpty(nameRevealedOnFact))
	{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null) save.Facts.GetFact(nameRevealedOnFact, out factVal);
		}
		UnityEngine.Debug.Log("NPC NAME!! : nameTag = " + nameTag + " and nameIsKnown = " + factVal.ToString());
		var dialogueNew = DelusionDialogueNEW.Instance;
		if (dialogueNew != null) dialogueNew.ActivateCharacterName(nameKnown, nameTag, factVal);
	}

	public void FinishTalking()
	{
		if (QuestObjectRef != null)
	{
			QuestObjectRef.CallTalked();
		}
		FinishTalkingLogic();
		var dm = DelusionManager.Instance;
		if (dm != null) dm.CancelPlayerForcedLook();
	}

	private void Update()
	{
		if (looksAtPlayer)
	{
			if (isSpeaking && player != null) TurnToFaceTarget(player.transform);
		}
		else if (isReturning && !characterDoesntMove)
	{
			var targetRot = Quaternion.Euler(0f, defaultRotation, 0f);
			parentObject.transform.rotation = Quaternion.Lerp(parentObject.transform.rotation, targetRot, Time.fixedDeltaTime);
		}
	}

	private void StartTalkingLogic()
	{
		isSpeaking = true;
		if (characterAnim != null) characterAnim.SetBool("isSpeaking", true);
		if (player == null)
	{
			var dm = DelusionManager.Instance;
			player = dm != null ? dm.GetPlayer(false) : null;
		}
		StopAllCoroutines();
		isReturning = false;
		StopAllCoroutines();
	}

	private void FinishTalkingLogic()
	{
		if (!isSpeaking) return;
		if (enemyController != null) enemyController.FinishedTalking();
		if (characterAnim != null) characterAnim.SetBool("isSpeaking", false);
		StopAllCoroutines();
		if (gameObject.activeInHierarchy) StartCoroutine(IsReturning());
		var dm = DelusionManager.Instance;
		if (dm != null && fovZoomMultiplier > 1f) dm.ReturnFOVToDefault();
		isSpeaking = false;
	}

	private void TurnToFaceTarget(Transform target)
	{
		if (target == null || parentObject == null) return;
		Vector3 dir = target.position - parentObject.transform.position;
		dir.y = 0f;
		Quaternion look = Quaternion.LookRotation(dir);
		float yawDeg = look.eulerAngles.y;
		Quaternion targetRot = Quaternion.Euler(0f, yawDeg, 0f);
		parentObject.transform.rotation = Quaternion.Lerp(parentObject.transform.rotation, targetRot, Time.fixedDeltaTime);
	}

	private void ReturnToDefaultPos()
	{
		if (parentObject == null) return;
		var targetRot = Quaternion.Euler(0f, defaultRotation, 0f);
		parentObject.transform.rotation = Quaternion.Lerp(parentObject.transform.rotation, targetRot, Time.fixedDeltaTime);
	}

	private IEnumerator IsReturning()
	{
		isReturning = true;
		yield return new WaitForSecondsRealtime(4f);
		isReturning = false;
	}

	// Порт (batch44): действия диалоговых узлов (CallOnSpeaker). Форматы Param из ассетов:
	// Task "academyGod,20" (336!), GiveItem "aphraNote", TakeItem "writAirship,99", ChangePlayerCoin "20"/"-200".
	public void ParamTest(string parameterTest)
	{
		UnityEngine.Debug.Log("TESTING PARAMETERS: " + parameterTest);
	}

	public void GiveItem(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return;
		}
		var parts = s.Split(',');
		string itemID = parts.Length > 0 ? parts[0].Trim().Trim(new[] { '"', '\'' }) : "";
		int amount = 1;
		int quality = (int)ItemRarity.Common;
		if (parts.Length > 1)
		{
			int.TryParse(parts[1].Trim(), out amount);
		}
		if (parts.Length > 2)
		{
			int.TryParse(parts[2].Trim(), out quality);
		}
		GiveItem(itemID, amount, quality);
	}

	public void GiveItem(string itemID, int amount, int quality)
	{
		var inv = DelusionInventory.Instance;
		var inst = inv.CreateItem(itemID, (ItemRarity)quality, amount);
		inv.StoreItem(inst, (ItemPopupMode)0, amount, false);
	}

	public void TakeItem(string s)
	{
		var inv = DelusionInventory.Instance;
		if (!s.Contains(","))
	{
			inv.RemoveItemByID(s, ItemRarity.Poor, false, 0, false);
			return;
		}
		var parts = s.Split(',');
		if (parts.Length <= 1)
	{
			inv.RemoveItemByID(parts[0], ItemRarity.Poor, false, 0, false);
		}
		else if (parts.Length == 2)
	{
			int amt = int.Parse(parts[1]);
			inv.RemoveItemByID(parts[0], ItemRarity.Poor, false, amt, false);
		}
		else
	{
			int amount = int.Parse(parts[1]);
			int rarity = int.Parse(parts[2]);
			inv.RemoveItemByID(parts[0], (ItemRarity)rarity, true, amount, false);
		}
	}

	public void Task(string stringToParse)
	{
		TaskParseString(stringToParse, false);
	}

	public void TaskPopup(string stringToParse)
	{
		var ctrl = FindObjectOfType<DelusionDialogueController>();
		if (ctrl != null) ctrl.EndDialogue();
		TaskParseString(stringToParse, true);
	}

	private void TaskParseString(string stringToParse, bool hasPopup)
	{
		var parts = stringToParse.Split(',');
		if (parts.Length < 2) return;
		string key = parts[0].Trim();
		int.TryParse(parts[1].Trim(), out int stage);
		var tasks = DelusionTasks.Instance;
		if (tasks != null) tasks.TaskStageTrigger(key, stage, hasPopup);
	}

	public void TriggerTaskPopup()
	{
		var ctrl = FindObjectOfType<DelusionDialogueController>();
		if (ctrl != null) ctrl.EndDialogue();
		TriggerTaskLogic(questStagePopup, true);
		UnityEngine.Debug.LogWarning("TriggerTaskAlt() WILL BE DISCONTINUED.");
	}

	public void TriggerTask()
	{
		TriggerTaskLogic(questStage, false);
		UnityEngine.Debug.LogWarning("TriggerTask() WILL BE DISCONTINUED.");
	}

	public void TriggerTaskAlt()
	{
		TriggerTaskLogic(questStageAlt, false);
		UnityEngine.Debug.LogWarning("TriggerTaskAlt() WILL BE DISCONTINUED.");
	}

	public void TriggerTask3()
	{
		TriggerTaskLogic(questStage3, false);
		UnityEngine.Debug.LogWarning("TriggerTaskAlt() WILL BE DISCONTINUED.");
	}

	private void TriggerTaskLogic(int stage, bool popup)
	{
		UnityEngine.Debug.Log("[DIALOGUE] TriggerTask Called with int: " + stage);
		if (!string.IsNullOrEmpty(questTitleString))
	{
			var tasks = DelusionTasks.Instance;
			if (tasks != null) tasks.TaskStageTrigger(questTitleString, stage, popup);
		}
		else
	{
			UnityEngine.Debug.LogError("Trying to trigger NPC quest but it has no string: " + NPCTag);
		}
	}

	public void CheckFaction()
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null) return;
		if (enemyController == null)
	{
			save.Facts.SetFact("SpeakerFactionInt", 0);
			save.Facts.SetFact("SpeakerIsFriendly", false);
			save.Facts.SetFact("SpeakerIsHostile", false);
			return;
		}
		speakerFaction = enemyController.myFaction;
		var ds = DelusionStats.Instance;
		int rep = ds != null ? ds.CheckFactionRepAsInt(speakerFaction) : 0;
		var regions = DelusionRegions.Instance;
		bool friendly = regions != null && regions.CheckPlayerIsFriend(speakerFaction);
		bool enemy = regions != null && regions.CheckPlayerIsEnemy(speakerFaction);
		save.Facts.SetFact("SpeakerFactionInt", rep);
		save.Facts.SetFact("SpeakerIsFriendly", friendly);
		save.Facts.SetFact("SpeakerIsHostile", enemy);
		save.Facts.SetFact("SpeakerIsFollowingPlayer", enemyController.followType == EnemyController.FollowType.PlayerOnly);
	}

	public void TriggerFactionChange()
	{
		if (enemyFactionChanger != null) enemyFactionChanger.ConvertEnemies();
	}

	public void FollowPlayer()
	{
		if (enemyController != null) enemyController.FollowPlayer();
		else UnityEngine.Debug.LogError("Could not find EnemyController.");
	}

	public void StopFollowPlayer()
	{
		if (enemyController != null) enemyController.FollowPlayerStop();
		else UnityEngine.Debug.LogError("Could not find EnemyController.");
	}

	public void AggroEnemy()
	{
		if (enemyController != null) enemyController.AggroFromDialogue();
		else UnityEngine.Debug.LogError("Could not find EnemyController.");
	}

	public void KnowName()
	{
		if (!string.IsNullOrEmpty(nameRevealedOnFact))
	{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null) save.Facts.SetFact(nameRevealedOnFact, true);
		}
		CalculateCharName();
	}

	public void SimpleActivation()
	{
		if (triggerWithScript == null) triggerWithScript = GetComponentInParent<TriggerWithScript>();
		if (triggerWithScript == null)
	{
			UnityEngine.Debug.LogWarning("NPC does not have a triggerWithScript script.");
			return;
		}
		if (triggerWithScript.saveData != null && triggerWithScript.saveData.IsActive())
		{
			UnityEngine.Debug.Log("NPCBase: triggerWithScript is already active.");
			return;
		}
		triggerWithScript.Activate(false, false);
	}

	public void SimpleDeactivation()
	{
		if (triggerWithScript == null) triggerWithScript = GetComponentInParent<TriggerWithScript>();
		if (triggerWithScript == null)
	{
			UnityEngine.Debug.LogWarning("NPC does not have a triggerWithScript script.");
			return;
		}
		triggerWithScript.Deactivate();
	}

	public void RemoveItem(string itemID)
	{
		var inv = DelusionInventory.Instance;
		var item = inv != null ? inv.GetItemFromInvAnyRarity(itemID) : null;
		if (item == null)
	{
			UnityEngine.Debug.Log("PLAYER DOES NOT HAVE ITEM.");
			return;
		}
		UnityEngine.Debug.Log("removing item: " + item.ReturnItemName());
		inv.RemoveItem(item, 1, true);
	}

	public void ActivateShop()
	{
		if (shopSpeaker == null) shopSpeaker = gameObject.GetComponentInParent<ShopSpeaker>();
		var dialogueNew = DelusionDialogueNEW.Instance;
		if (dialogueNew != null && dialogueNew.DialogueController != null) dialogueNew.DialogueController.EndDialogue();
		if (shopSpeaker != null)
	{
			shopSpeaker.Activate();
		}
		else
	{
			UnityEngine.Debug.LogWarning("NPC does not have a shopSpeaker script.");
		}
	}

	public bool CheckTransaction()
	{
		if (transaction == null) transaction = gameObject.GetComponentInParent<CharTransaction>();
		if (transaction == null)
	{
			UnityEngine.Debug.LogError("[DIALOGUE ERROR]: '" + NPCTag + "' --- Check Transaction failed because NPCBase has no CharTransaction component attached.");
			return false;
		}
		return transaction.CheckTransactionReqsMet();
	}

	public bool ActivateTransaction()
	{
	int.TryParse("1", out int amount);
	if (!CheckTransactionScript()) return false;
	return transaction.Transaction(amount, false);
	}

	private bool CheckTransactionScript()
	{
		if (transaction == null) transaction = gameObject.GetComponentInParent<CharTransaction>();
		return transaction != null;
	}

	public bool ActivateTransaction(string numberToBuy)
	{
		int.TryParse(numberToBuy, out int amount);
		if (!CheckTransactionScript()) return false;
		return transaction.Transaction(amount, false);
	}

	public bool TransactionMaxItem()
	{
		if (!CheckTransactionScript()) return false;
		return transaction.Transaction(1, true);
	}

	public void ShowCoin()
	{
		var panels = DelusionCharPanels.Instance;
		if (panels != null) panels.ActivateCoinDisplay(true);
	}

	public void HideCoin()
	{
		var panels = DelusionCharPanels.Instance;
		if (panels != null) panels.ActivateCoinDisplay(false);
	}

	public void CharmSuccess()
	{
		if (charm != null)
	{
			charm.Success();
			return;
		}
		UnityEngine.Debug.Log("[DIALOGUE ERROR]: '" + NPCTag + "' --- missing NPC charm script. ");
		var note = DelusionNote.Instance;
		if (note != null) note.StartSimpleNote("IconCharm", "NOTE_CHARM_SUCCESS", true);
	}

	public void CharmFail()
	{
		if (charm == null)
	{
			UnityEngine.Debug.Log("[DIALOGUE ERROR]: '" + NPCTag + "' --- missing NPC charm script. ");
		}
		else
	{
			UnityEngine.Debug.Log("Charm Fail!");
		}
		if (!string.IsNullOrEmpty(dialogueTitle))
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("IconCharm", "NOTE_CHARM_FAIL", false);
		}
	}

	public void ChangeCharWorldState()
	{
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeCharWorldState(newWorldState);
	}

	public void ActivateCrafting()
	{
		var dialogueNew = DelusionDialogueNEW.Instance;
		if (dialogueNew != null && dialogueNew.DialogueController != null) dialogueNew.DialogueController.EndDialogue();
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.ActivateCraftingCanvas();
	}

	public void ActivateAlchemy()
	{
		var dialogueNew = DelusionDialogueNEW.Instance;
		if (dialogueNew != null && dialogueNew.DialogueController != null) dialogueNew.DialogueController.EndDialogue();
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.ActivateAlchemyCanvas();
	}

	public void TriggerPose(string poseString)
	{
		int.TryParse(poseString, out int pose);
		if (charDialoguePoses != null) charDialoguePoses.AdvanceToPose(pose, true);
	}

	public void CancelPose(string poseString)
	{
		int.TryParse(poseString, out int pose);
		if (charDialoguePoses != null) charDialoguePoses.AdvanceToPose(pose, false);
	}

	public void CheckPlayerKills()
	{
		var books = DelusionBooks.Instance;
		if (books != null) books.SetKillFacts();
	}

	public void CheckPlayerDeaths()
	{
		var books = DelusionBooks.Instance;
		if (books != null) books.SetDeathFacts();
	}

	public void ChangePlayerCoin(string amtString)
	{
		int.TryParse(amtString, out int amount);
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeCoin(amount, true, true);
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void CheckPlayerCoin(string amtString)
	{
		int.TryParse(amtString, out int amount);
		var ds = DelusionStats.Instance;
		bool enough = ds != null && ds.CheckEnoughCoin(amount);
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("EnoughCoin", enough);
	}

	private int StringToInt(string amtString)
	{
		if (string.IsNullOrWhiteSpace(amtString))
		{
			return 0;
		}
		string cleaned = amtString.Trim().Trim(new[] { '"', '\'' });
		int value;
		return int.TryParse(cleaned, out value) ? value : 0;
	}

	public void AcademyPortal(string portalString)
	{
		var portalType = (AcademyPortalType)System.Enum.Parse(typeof(AcademyPortalType), portalString);
		var dialogueNew = DelusionDialogueNEW.Instance;
		if (dialogueNew != null && dialogueNew.DialogueController != null) dialogueNew.DialogueController.EndDialogue();
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.AcademyPortalTeleport(portalType);
	}

	public void StartCutscene(string cutsceneID)
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null) cinematics.StartWorldCutsceneFromDialogue(cutsceneID);
	}

	public void StartCinematic(string dialogueID)
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null) cinematics.StartDialogueCinematic(dialogueID);
	}

	public void ContinueCinematic(string dialogueID)
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null) cinematics.ContinueDialogueCinematic(dialogueID);
	}

	public void EndCinematic()
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null) cinematics.EndDialogueCinematic();
	}

	public void Achievement(string achievement)
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.TriggerAchievement(achievement);
	}

	public void CheckPortal()
	{
		SetPortalFact("AcademyPortal");
		SetPortalFact("EndlessPortal");
		SetPortalFact("ClockworkPortal");
		SetPortalFact("HallowPortal");
		SetPortalFact("StartAreaPortal");
		SetPortalFact("ShroomIslePortal");
	}

	public void CheckChartsLandmarks()
	{
		var inv = DelusionInventory.Instance;
		bool has = inv != null && (inv.GetItemFromInvAnyRarity("mapChart") != null || inv.GetItemFromInvAnyRarity("mapLandmark") != null);
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("GotChartOrLandmark", has);
	}

	public void CheckCharts()
	{
		UnityEngine.Debug.Log($"[NPCBase] CheckCharts on '{NPCTag}' (pending)");
	}

	private void SetPortalFact(string portalEnum)
	{
		string factActive = portalEnum + "_IsActive";
		string factCheck = "PortalCheck_" + portalEnum;
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null) return;
		bool val = false;
		save.Facts.GetFact(factActive, out val);
		UnityEngine.Debug.Log(factCheck + " getting fact: " + val.ToString());
		if (academyPortalScript != null && academyPortalScript.academyPortalType.ToString() == portalEnum)
	{
			save.Facts.SetFact(factCheck, val);
		}
	}

	public void FlashRed()
	{
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.FlashRedScreen();
	}

	public void FlashWhite()
	{
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.FlashWhiteScreen();
	}

	public void ChangeSnow(string snowLevel)
	{
		if (snowLevel == null) return;
		int.TryParse(snowLevel.Trim(), out int level);
		var dn = DelusionDayNight.Instance;
		if (dn != null) dn.ChangeCWKSnowLevel(level);
	}

	private IEnumerator DelayedShop()
	{
		yield return null;
		if (shopSpeaker != null) shopSpeaker.Activate();
	}

	public void InfoPrintOne(string intAsString)
	{
		if (intAsString == null) return;
		if (int.TryParse(intAsString.Trim(), out int page) && infoPrinter1 != null) infoPrinter1.QueuePage(page);
	}

	public void InfoPrintTwo(string intAsString)
	{
		if (intAsString == null) return;
		if (int.TryParse(intAsString.Trim(), out int page) && infoPrinter2 != null) infoPrinter2.QueuePage(page);
	}

	public void InfoPrintBoth(string infoNums)
	{
		var parts = infoNums.Split(',');
		if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int page1) && infoPrinter1 != null) infoPrinter1.QueuePage(page1);
		if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int page2) && infoPrinter2 != null) infoPrinter2.QueuePage(page2);
	}

	public void LookAtOther()
	{
		if (secondaryLookTarget == null) return;
		var dm = DelusionManager.Instance;
		if (dm != null) dm.PlayerForcedLook(secondaryLookTarget);
	}

	public void LookAtSpeaker()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.PlayerForcedLook(lookTarget);
	}

	public void SendMsg(string msg)
	{
		if (sendMessageToMe == null || string.IsNullOrEmpty(msg))
		{
			return;
		}
		string cleaned = msg.Trim().Trim(new[] { '"', '\'' });
		sendMessageToMe.SendMessage(cleaned, SendMessageOptions.DontRequireReceiver);
		UnityEngine.Debug.Log($"[NPCBase] SendMsg '{cleaned}' -> '{sendMessageToMe.name}'");
	}

	public void Teleport()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.PlayerTransitTeleport(teleportPlayerToMe, false, false);
	}

	public void TestMethod()
	{
		UnityEngine.Debug.LogWarning("TEST METHOD CALLED");
	}
}
