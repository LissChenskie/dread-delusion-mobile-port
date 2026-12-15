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
		QuestObjectRef = GetComponent<QuestObject>();
	}

	private void OnDestroy()
	{
	}

	// Порт (batch28): минимальный старт/стоп разговора без исполнения DialogueTree
	// (граф диалогов и реплики — отдельный этап; сейчас: заморозка игрока + forced look + GUI speech панель).
	public void PlayerUse()
	{
		if (isSpeaking)
		{
			FinishTalking();
			return;
		}
		StartTalking();
	}

	public bool StartTalking()
	{
		// Batch41: звук открытия речи (если DelusionAudio в сцене).
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.speechOpen);
		}
		isSpeaking = true;
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallTalked();
		}
		UnityEngine.Debug.Log($"[NPCBase] StartTalking '{NPCTag}' dialogue='{dialogueTitle}' quest={questStage}");
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.SetFreezeAllMovement(true);
		}
		var look = pm != null ? pm.playerLook : null;
		if (look != null)
		{
			look.EnterForcedLook(lookTarget != null ? lookTarget : transform);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivateDialogueSpeech();
		}
		// Batch32: запускаем исполнитель графа диалогов, если дерево назначено.
		if (dialogueTree != null)
		{
			var ctrl = FindObjectOfType<DelusionDialogueController>();
			if (ctrl != null)
			{
				ctrl.SetTree(dialogueTree, NPCTag);
				ctrl.StartDialogueTree();
			}
			else
			{
				UnityEngine.Debug.LogWarning("[NPCBase] dialogueTree set but no DelusionDialogueController in scene");
			}
		}
		return true;
	}

	public void CalculateCharName()
	{
	}

	public void FinishTalking()
	{
		// Batch41: звук закрытия речи.
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.speechExit);
		}
		isSpeaking = false;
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
		UnityEngine.Debug.Log($"[NPCBase] FinishTalking '{NPCTag}'");
	}

	private void Update()
	{
	}

	private void StartTalkingLogic()
	{
	}

	private void FinishTalkingLogic()
	{
	}

	private void TurnToFaceTarget(Transform target)
	{
	}

	private void ReturnToDefaultPos()
	{
	}

	[IteratorStateMachine(typeof(_003CIsReturning_003Ed__48))]
	private IEnumerator IsReturning()
	{
		return null;
	}

	// Порт (batch44): действия диалоговых узлов (CallOnSpeaker). Форматы Param из ассетов:
	// Task "academyGod,20" (336!), GiveItem "aphraNote", TakeItem "writAirship,99", ChangePlayerCoin "20"/"-200".
	public void ParamTest(string parameterTest)
	{
		UnityEngine.Debug.Log($"[NPCBase] ParamTest '{parameterTest}' on '{NPCTag}'");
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
		if (inv == null || string.IsNullOrEmpty(itemID))
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] GiveItem '{itemID}' (port): no DelusionInventory");
			return;
		}
		var inst = inv.CreateItem(itemID, (ItemRarity)quality, amount > 0 ? amount : 1);
		if (inst == null)
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] GiveItem '{itemID}' (port): CreateItem failed (item not in database?)");
			return;
		}
		inv.StoreItem(inst, ItemPopupMode.PopupIfNew, 0, true);
		UnityEngine.Debug.Log($"[NPCBase] GiveItem '{itemID}' x{amount} q={quality}");
	}

	public void TakeItem(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return;
		}
		var parts = s.Split(',');
		string itemID = parts.Length > 0 ? parts[0].Trim().Trim(new[] { '"', '\'' }) : "";
		int amount = 1;
		if (parts.Length > 1)
		{
			int.TryParse(parts[1].Trim(), out amount);
		}
		var inv = DelusionInventory.Instance;
		if (inv == null || string.IsNullOrEmpty(itemID))
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] TakeItem '{s}' (port): no DelusionInventory");
			return;
		}
		inv.RemoveItemByID(itemID, ItemRarity.Poor, false, amount > 0 ? amount : 1, false);
		UnityEngine.Debug.Log($"[NPCBase] TakeItem '{itemID}' x{amount}");
	}

	public void Task(string stringToParse)
	{
		TaskParseString(stringToParse, false);
	}

	public void TaskPopup(string stringToParse)
	{
		TaskParseString(stringToParse, true);
	}

	private void TaskParseString(string stringToParse, bool hasPopup)
	{
		if (string.IsNullOrEmpty(stringToParse))
		{
			return;
		}
		var parts = stringToParse.Split(',');
		string key = parts.Length > 0 ? parts[0].Trim() : "";
		int stage = 0;
		if (parts.Length > 1)
		{
			int.TryParse(parts[1].Trim(), out stage);
		}
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(key))
		{
			save.Facts.SetFact(key, stage);
			save.TriggerFactEvent();
		}
		// Batch45: полный движок задач (факты стадии/награды/предметы/фракции из таблицы).
		var tasks = DelusionTasks.Instance;
		if (tasks != null && !string.IsNullOrEmpty(key))
		{
			tasks.TaskStageTrigger(key, stage, hasPopup);
		}
		UnityEngine.Debug.Log($"[NPCBase] Task '{key}' -> stage {stage} popup={hasPopup} (popup UI pending)");
	}

	public void TriggerTaskPopup()
	{
		TriggerTaskLogic(questStagePopup, true);
	}

	public void TriggerTask()
	{
		TriggerTaskLogic(questStage, false);
	}

	public void TriggerTaskAlt()
	{
		TriggerTaskLogic(questStageAlt, false);
	}

	public void TriggerTask3()
	{
		TriggerTaskLogic(questStage3, false);
	}

	private void TriggerTaskLogic(int stage, bool popup)
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(questTitleString))
		{
			save.Facts.SetFact(questTitleString, stage);
			save.TriggerFactEvent();
		}
		UnityEngine.Debug.Log($"[NPCBase] TriggerTaskLogic '{questTitleString}' stage={stage} popup={popup} on '{NPCTag}'");
	}

	public void CheckFaction()
	{
	}

	public void TriggerFactionChange()
	{
	}

	public void FollowPlayer()
	{
	}

	public void StopFollowPlayer()
	{
	}

	public void AggroEnemy()
	{
		// Batch44: агро через порт EnemyController (batch33), если компонент на этом же объекте.
		var ec = enemyController != null ? enemyController : GetComponent<EnemyController>();
		if (ec != null)
		{
			ec.Provoke();
		}
		UnityEngine.Debug.Log($"[NPCBase] AggroEnemy on '{NPCTag}' ec={(ec != null ? "yes" : "none")}");
	}

	public void KnowName()
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(nameRevealedOnFact))
		{
			save.Facts.SetFact(nameRevealedOnFact, true);
			save.TriggerFactEvent();
		}
		UnityEngine.Debug.Log($"[NPCBase] KnowName '{NPCTag}' fact='{nameRevealedOnFact}'");
	}

	public void SimpleActivation()
	{
		gameObject.SetActive(true);
	}

	public void SimpleDeactivation()
	{
		gameObject.SetActive(false);
	}

	public void RemoveItem(string itemID)
	{
		var inv = DelusionInventory.Instance;
		if (inv != null && !string.IsNullOrEmpty(itemID))
		{
			inv.RemoveItemByID(itemID.Trim().Trim(new[] { '"', '\'' }), ItemRarity.Poor, false, 1, false);
		}
		UnityEngine.Debug.Log($"[NPCBase] RemoveItem '{itemID}'");
	}

	public void ActivateShop()
	{
		// Batch86: магазин через ShopSpeaker на этом NPC (или родителе), иначе прямой StartShop из CharPanels.
		var speaker = GetComponent<ShopSpeaker>();
		if (speaker == null)
		{
			speaker = GetComponentInParent<ShopSpeaker>();
		}
		if (speaker != null)
		{
			speaker.Activate();
			return;
		}
		var panels = DelusionCharPanels.Instance;
		if (panels != null)
		{
			panels.ActivateShop(shopSpeaker != null ? shopSpeaker.shopInventory : new System.Collections.Generic.List<ItemInstance>(), shopSpeaker != null ? shopSpeaker.sellCategories : null);
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] ActivateShop on '{NPCTag}': no ShopSpeaker/CharPanels in scene");
		}
	}

	public bool CheckTransaction()
	{
		return false;
	}

	public bool ActivateTransaction()
	{
		return false;
	}

	private bool CheckTransactionScript()
	{
		return false;
	}

	public bool ActivateTransaction(string numberToBuy)
	{
		return false;
	}

	public bool TransactionMaxItem()
	{
		return false;
	}

	public void ShowCoin()
	{
	}

	public void HideCoin()
	{
	}

	public void CharmSuccess()
	{
	}

	public void CharmFail()
	{
	}

	public void ChangeCharWorldState()
	{
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.ChangeWorldState(newWorldState);
		}
		UnityEngine.Debug.Log($"[NPCBase] ChangeCharWorldState -> {newWorldState} on '{NPCTag}'");
	}

	public void ActivateCrafting()
	{
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivateCraftingCanvas();
		}
		UnityEngine.Debug.Log($"[NPCBase] ActivateCrafting on '{NPCTag}' (crafting UI port pending)");
	}

	public void ActivateAlchemy()
	{
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivateAlchemyCanvas();
		}
		UnityEngine.Debug.Log($"[NPCBase] ActivateAlchemy on '{NPCTag}' (alchemy UI port pending)");
	}

	public void TriggerPose(string poseString)
	{
		// Позы диалогов (CharDialoguePoses/animator param) — отладочно в лог до порта поз.
		UnityEngine.Debug.Log($"[NPCBase] TriggerPose '{poseString}' on '{NPCTag}' (pose port pending)");
	}

	public void CancelPose(string poseString)
	{
		UnityEngine.Debug.Log($"[NPCBase] CancelPose '{poseString}' on '{NPCTag}' (pose port pending)");
	}

	public void CheckPlayerKills()
	{
		UnityEngine.Debug.Log($"[NPCBase] CheckPlayerKills on '{NPCTag}' (kill counter port pending)");
	}

	public void CheckPlayerDeaths()
	{
		UnityEngine.Debug.Log($"[NPCBase] CheckPlayerDeaths on '{NPCTag}' (death counter port pending)");
	}

	public void ChangePlayerCoin(string amtString)
	{
		// Batch44: монеты — int-факт "coin" (персистится существующим DelusionSave).
		int delta = StringToInt(amtString);
		var save = DelusionSave.Instance;
		if (save != null)
		{
			int coin;
			save.Facts.GetFact("coin", out coin);
			coin += delta;
			if (coin < 0)
			{
				coin = 0;
			}
			save.Facts.SetFact("coin", coin);
			save.TriggerFactEvent();
			UnityEngine.Debug.Log($"[NPCBase] ChangePlayerCoin {delta:+#;-#;0} -> coin={coin}");
		}
	}

	public void CheckPlayerCoin(string amtString)
	{
		// Batch44: результат проверки — bool-факт "EnoughCoin" (ключ ветвлений в ассетах, x22).
		int need = StringToInt(amtString);
		var save = DelusionSave.Instance;
		if (save != null)
		{
			int coin;
			save.Facts.GetFact("coin", out coin);
			bool enough = coin >= need;
			save.Facts.SetFact("EnoughCoin", enough);
			save.TriggerFactEvent();
			UnityEngine.Debug.Log($"[NPCBase] CheckPlayerCoin need={need} coin={coin} -> EnoughCoin={enough}");
		}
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
		SetPortalFact(portalString);
		UnityEngine.Debug.Log($"[NPCBase] AcademyPortal '{portalString}' (portal travel port pending)");
	}

	public void StartCutscene(string cutsceneID)
	{
		// Batch69: мировая катсцена по id.
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null)
		{
			cinematics.StartWorldCutscene(cutsceneID);
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] StartCutscene '{cutsceneID}': no DelusionCinematics in scene");
		}
	}

	public void StartCinematic(string dialogueID)
	{
		// Batch69: диалоговая катсцена (x104 в ассетах).
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null)
		{
			cinematics.StartDialogueCinematic(dialogueID);
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] StartCinematic '{dialogueID}': no DelusionCinematics in scene");
		}
	}

	public void ContinueCinematic(string dialogueID)
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null)
		{
			cinematics.ContinueDialogueCinematic(dialogueID);
		}
	}

	public void EndCinematic()
	{
		var cinematics = DelusionCinematics.Instance;
		if (cinematics != null)
		{
			cinematics.TrySkipCinematic();
		}
	}

	public void Achievement(string achievement)
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(achievement))
		{
			save.Facts.SetFact("ACHIEVEMENT_" + achievement, true);
			save.TriggerFactEvent();
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.TriggerAchievement(achievement);
		}
		UnityEngine.Debug.Log($"[NPCBase] Achievement '{achievement}' (Steam no-op on Android)");
	}

	public void CheckPortal()
	{
		UnityEngine.Debug.Log($"[NPCBase] CheckPortal on '{NPCTag}' (portal port pending)");
	}

	public void CheckChartsLandmarks()
	{
		// Картографические проверки — в лог; Landmark-система отдельным батчем.
		UnityEngine.Debug.Log($"[NPCBase] CheckChartsLandmarks on '{NPCTag}' (pending)");
	}

	public void CheckCharts()
	{
		UnityEngine.Debug.Log($"[NPCBase] CheckCharts on '{NPCTag}' (pending)");
	}

	private void SetPortalFact(string portalEnum)
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(portalEnum))
		{
			save.Facts.SetFact(portalEnum, true);
			save.TriggerFactEvent();
		}
	}

	public void FlashRed()
	{
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.FlashRedScreen();
		}
	}

	public void FlashWhite()
	{
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.FlashWhiteScreen();
		}
	}

	public void ChangeSnow(string snowLevel)
	{
		UnityEngine.Debug.Log($"[NPCBase] ChangeSnow '{snowLevel}' (weather port pending)");
	}

	[IteratorStateMachine(typeof(_003CDelayedShop_003Ed__103))]
	private IEnumerator DelayedShop()
	{
		return null;
	}

	public void InfoPrintOne(string intAsString)
	{
		if (infoPrinter1 != null)
		{
			infoPrinter1.PrintPageOnlyOnce(StringToInt(intAsString));
		}
	}

	public void InfoPrintTwo(string intAsString)
	{
		if (infoPrinter2 != null)
		{
			infoPrinter2.PrintPageOnlyOnce(StringToInt(intAsString));
		}
	}

	public void InfoPrintBoth(string infoNums)
	{
		// Формат из ассетов: "9,6" — страница принтера 1 и принтера 2.
		if (string.IsNullOrEmpty(infoNums))
		{
			return;
		}
		var parts = infoNums.Split(',');
		if (parts.Length > 0 && infoPrinter1 != null)
		{
			infoPrinter1.PrintPageOnlyOnce(StringToInt(parts[0]));
		}
		if (parts.Length > 1 && infoPrinter2 != null)
		{
			infoPrinter2.PrintPageOnlyOnce(StringToInt(parts[1]));
		}
	}

	public void LookAtOther()
	{
		UnityEngine.Debug.Log($"[NPCBase] LookAtOther on '{NPCTag}' (pending)");
	}

	public void LookAtSpeaker()
	{
		UnityEngine.Debug.Log($"[NPCBase] LookAtSpeaker on '{NPCTag}' (pending)");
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
		if (teleportPlayerToMe == null)
		{
			UnityEngine.Debug.LogWarning($"[NPCBase] Teleport on '{NPCTag}': teleportPlayerToMe not assigned");
			return;
		}
		PortPositionStore.Teleport(PlayerMove.instance, teleportPlayerToMe.position);
		UnityEngine.Debug.Log($"[NPCBase] Teleport player -> '{teleportPlayerToMe.name}' at {teleportPlayerToMe.position}");
	}

	public void TestMethod()
	{
	}
}
