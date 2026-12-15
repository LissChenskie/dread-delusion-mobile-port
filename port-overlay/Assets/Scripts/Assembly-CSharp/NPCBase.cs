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

	public void ParamTest(string parameterTest)
	{
	}

	public void GiveItem(string s)
	{
	}

	public void GiveItem(string itemID, int amount, int quality)
	{
	}

	public void TakeItem(string s)
	{
	}

	public void Task(string stringToParse)
	{
	}

	public void TaskPopup(string stringToParse)
	{
	}

	private void TaskParseString(string stringToParse, bool hasPopup)
	{
	}

	public void TriggerTaskPopup()
	{
	}

	public void TriggerTask()
	{
	}

	public void TriggerTaskAlt()
	{
	}

	public void TriggerTask3()
	{
	}

	private void TriggerTaskLogic(int stage, bool popup)
	{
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
	}

	public void KnowName()
	{
	}

	public void SimpleActivation()
	{
	}

	public void SimpleDeactivation()
	{
	}

	public void RemoveItem(string itemID)
	{
	}

	public void ActivateShop()
	{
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
	}

	public void ActivateCrafting()
	{
	}

	public void ActivateAlchemy()
	{
	}

	public void TriggerPose(string poseString)
	{
	}

	public void CancelPose(string poseString)
	{
	}

	public void CheckPlayerKills()
	{
	}

	public void CheckPlayerDeaths()
	{
	}

	public void ChangePlayerCoin(string amtString)
	{
	}

	public void CheckPlayerCoin(string amtString)
	{
	}

	private int StringToInt(string amtString)
	{
		return 0;
	}

	public void AcademyPortal(string portalString)
	{
	}

	public void StartCutscene(string cutsceneID)
	{
	}

	public void StartCinematic(string dialogueID)
	{
	}

	public void ContinueCinematic(string dialogueID)
	{
	}

	public void EndCinematic()
	{
	}

	public void Achievement(string achievement)
	{
	}

	public void CheckPortal()
	{
	}

	public void CheckChartsLandmarks()
	{
	}

	public void CheckCharts()
	{
	}

	private void SetPortalFact(string portalEnum)
	{
	}

	public void FlashRed()
	{
	}

	public void FlashWhite()
	{
	}

	public void ChangeSnow(string snowLevel)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedShop_003Ed__103))]
	private IEnumerator DelayedShop()
	{
		return null;
	}

	public void InfoPrintOne(string intAsString)
	{
	}

	public void InfoPrintTwo(string intAsString)
	{
	}

	public void InfoPrintBoth(string infoNums)
	{
	}

	public void LookAtOther()
	{
	}

	public void LookAtSpeaker()
	{
	}

	public void SendMsg(string msg)
	{
	}

	public void Teleport()
	{
	}

	public void TestMethod()
	{
	}
}
