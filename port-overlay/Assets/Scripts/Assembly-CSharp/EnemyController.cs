using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyCombat))]
[RequireComponent(typeof(EnemyAnimator))]
public class EnemyController : Agent
{
	public enum FollowType
	{
		NeverFollows = 0,
		PlayerOnly = 1,
		FollowsFriends = 2
	}

	public enum HostileType
	{
		Aggressive = 0,
		Passive = 1,
		CannotFight = 2
	}

	public enum CombatModes
	{
		InCombat = 0,
		FollowingFriend = 1,
		Patrolling = 2
	}

	public enum MeleeAttacks
	{
		Melee_Fists = 0,
		Melee_NeedsUnholster = 1,
		Melee_None = 2
	}

	public enum RangedAttacks
	{
		Ranged_None = 0,
		Ranged_Bow = 1,
		Ranged_Spell = 2
	}

	public enum CombatantLevel
	{
		Level_1 = 0,
		Level_2 = 1,
		Level_3 = 2
	}

	[CompilerGenerated]
	private sealed class _003CAIUpdate_003Ed__147 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyController _003C_003E4__this;

		private float _003CremainingTime_003E5__2;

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
		public _003CAIUpdate_003Ed__147(int _003C_003E1__state)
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
	private sealed class _003CFollowPlayerWhenIdle_003Ed__100 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyController _003C_003E4__this;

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
		public _003CFollowPlayerWhenIdle_003Ed__100(int _003C_003E1__state)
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
	private sealed class _003CSlowUpdate_003Ed__104 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyController _003C_003E4__this;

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
		public _003CSlowUpdate_003Ed__104(int _003C_003E1__state)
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
	private sealed class _003CStopFollowingWhenIdle_003Ed__99 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyController _003C_003E4__this;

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
		public _003CStopFollowingWhenIdle_003Ed__99(int _003C_003E1__state)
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
	private sealed class _003CTraverseDoor_003Ed__103 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyController _003C_003E4__this;

		private Vector3 _003CoffMeshLinkStart_003E5__2;

		private Vector3 _003CoffMeshLinkEnd_003E5__3;

		private Vector3 _003CstartPosition_003E5__4;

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
		public _003CTraverseDoor_003Ed__103(int _003C_003E1__state)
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

	[Header("AI")]
	public AINodeGraph graph;

	public AINodeGraph followerGraph;

	private AINodeGraph graphInstance;

	private AINodeGraph nonFollowerGraph;

	public float updateTime;

	public float enemyUpdateTime;

	public float agentForgetTime;

	public float blockTurningSpeed;

	public float rangedAttackTurningSpeed;

	public float bonusAggression;

	public bool canOpenDoors;

	private Dictionary<Agent, KnownAgentData> knownAgents;

	private NavMeshPath currentPath;

	private bool needsPathAssignment;

	[Header("Dialogue")]
	public bool canSpeakToPlayer;

	public GameObject npcDialogueObj;

	[Header("Factions and Alliances.")]
	public CombatantTypes myCombatantType;

	public Factions myFaction;

	public Factions[] friendlyFactions;

	public bool alwaysFriendlyToPlayer;

	[Header("Enemy factions get +1 rep if killed.")]
	public Factions[] enemyFactions;

	public bool deathGivesReputation;

	public FollowType followType;

	private FollowType defaultFollowType;

	public bool excludeFromHardMode;

	[Header("Aggro on sight, or when attacked?")]
	public HostileType hostileType;

	internal HostileType defaultHostileType;

	public bool hasBeenProvoked;

	public Action onKill;

	public Action<EnemyController, bool> onDeath;

	public MeleeAttacks meleeAttacks;

	public RangedAttacks rangedAttacks;

	public CombatTypes combatTypes;

	[Header("Combat Variables")]
	public CombatModes combatMode;

	[HideInInspector]
	public bool isSpeakingToPlayer;

	public bool enemyIsStealthy;

	public bool isRunning;

	[Header("Patrol")]
	public Transform[] patrolPoints;

	private int destPoint;

	public PatrolData patrolData;

	[HideInInspector]
	[Header("Attack Data")]
	public GameObject player;

	public GameObject targetEnemyObj;

	public GameObject targetFriendObj;

	private Vector3 enemyStartPos;

	[Header("Assignments")]
	private NavMeshAgent agent;

	[HideInInspector]
	public EnemyCombat combat;

	[HideInInspector]
	public EnemyStats myStats;

	[HideInInspector]
	public EnemyAnimator myAnim;

	public EnemyDetector myDetector;

	public EnemyAudio myAudio;

	public EnemySpawner mySpawner;

	public CapsuleCollider myCollider;

	private float enemyWalkSpeed;

	private float enemyRunSpeed;

	private float enemyRunSpeedDefault;

	private bool movementSlowed;

	private bool movementStopped;

	private bool walking;

	private bool attackedByPlayer;

	private float notMovingTimer;

	private Transform followTarget;

	private float? baseSpeed;

	private Vector3 faceTargetDirection;

	private bool isFacingTarget;

	private bool hasBeenInitialized;

	private Coroutine ongoingAIUpdate;

	private Coroutine ongoingSlowUpdate;

	private bool wasPerformingAction;

	private bool traversingDoor;

	private readonly List<Agent> agentsToDelete = new List<Agent>();

	private readonly List<Agent> agentsToProcess = new List<Agent>();
	// Порт (batch118): гарды от дублей idle-корутин (в оригинале Stop() стартует без проверки, но у нас это уходило в бесконечный Restart-цикл на спавне).
	private Coroutine m_stopFollowingIdle;
	private Coroutine m_followPlayerIdle;

	// Порт (batch33): минимальный ИИ — агрессия по дистанции, движение NavMeshAgent'ом, патруль.
	private float lastHitTime = -10f;
	private bool loggedAggro;
	// Порт (batch51): флаг следования за игроком (FollowPlayer из диалогов).
	private bool m_followingPlayer;

	public void Awake()
	{
		// Оригинал (batch109): defaultFollowType=followType; defaultHostileType=hostileType; if !hasBeenInitialized EnemyAssignments().
		defaultFollowType = followType;
		defaultHostileType = hostileType;
		if (!hasBeenInitialized)
		{
			EnemyAssignments();
		}
	}

	private void Start()
	{
		if (player == null && PlayerMove.instance != null)
		{
			player = PlayerMove.instance.gameObject;
		}
	}

	private void OnEnable()
	{
		// Оригинал (batch109): assignments если не init; combat.Initialize + сброс rangedState/isPerforming; ToggleAttackObjects(false); ResetAnimations; SlowUpdate/AIUpdate корутины если null.
		if (!hasBeenInitialized)
		{
			EnemyAssignments();
		}
		if (combat != null)
		{
			if (!combat.hasBeenInitialized)
			{
				combat.Initialize();
			}
			combat.rangedState = EnemyCombat.RangedFireState.NotFiring;
			combat._isPerformingAction = false;
			if (combat.animScript != null)
			{
				combat.animScript.ToggleAttackObjects(false);
			}
		}
		if (myAnim != null)
		{
			myAnim.ResetAnimations();
		}
		if (ongoingSlowUpdate == null)
		{
			ongoingSlowUpdate = StartCoroutine(SlowUpdate());
		}
		if (ongoingAIUpdate == null)
		{
			ongoingAIUpdate = StartCoroutine(AIUpdate());
		}
	}

	private void OnDisable()
	{
	wasPerformingAction = false;
	CancelInvoke();
	StopAllCoroutines();
	ongoingSlowUpdate = null;
	ongoingAIUpdate = null;
	}

	private void SetGraphAuto()
	{
		// Оригинал (batch109): CannotFight -> return; Passive -> default_passive; иначе по ranged/patrol:
		// default[_ranged][_patrol]. Fallback на lowercase-путь (папка в проекте delusion_ai).
		if (hostileType == HostileType.CannotFight)
		{
			return;
		}
		string path;
		if (hostileType == HostileType.Passive)
		{
			path = "default_passive";
		}
		else if (rangedAttacks != RangedAttacks.Ranged_None)
		{
			path = patrolPoints != null && patrolPoints.Length > 0 ? "default_ranged_patrol" : "default_ranged";
		}
		else
		{
			path = patrolPoints != null && patrolPoints.Length > 0 ? "default_patrol" : "default";
		}
		var loaded = Resources.Load<AINodeGraph>("Delusion_AI/" + path);
		if (loaded == null)
		{
			loaded = Resources.Load<AINodeGraph>("delusion_ai/" + path);
		}
		SetGraph(loaded);
	}

	private void SetFollowerGraphAuto()
	{
		// Оригинал (batch109): CannotFight -> return; иначе followerGraph = Load("Delusion_AI/default_follower_human").
		if (hostileType == HostileType.CannotFight)
		{
			return;
		}
		var loaded = Resources.Load<AINodeGraph>("Delusion_AI/default_follower_human");
		if (loaded == null)
		{
			loaded = Resources.Load<AINodeGraph>("delusion_ai/default_follower_human");
		}
		followerGraph = loaded;
	}

	private void EnemyAssignments()
	{
		// Оригинал (batch109): player из DelusionManager -> enemyStartPos -> компоненты -> Door-area маска ->
		// animator.Initialize -> CombatMode(Patrolling) -> new NavMeshPath -> SetGraph(SetGraphAuto при null graph) ->
		// followerGraph load -> старт AIUpdate если active -> baseSpeed/walk/run скорости -> LogError отсутствующих -> patrolData.viewLayerMask -> SetDialogueObject -> hasBeenInitialized=true.
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			player = dm.GetPlayer(false);
		}
		enemyStartPos = transform.position;
		if (mySpawner == null)
		{
			mySpawner = GetComponentInChildren<EnemySpawner>();
		}
		agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
		if (agent != null)
		{
			int mask = agent.areaMask;
			int doorBit = 1 << (NavMesh.GetAreaFromName("Door") & 31);
			if (canOpenDoors)
			{
				mask |= doorBit;
			}
			else
			{
				mask &= ~doorBit;
			}
			agent.areaMask = mask;
		}
		combat = GetComponent<EnemyCombat>();
		myStats = GetComponent<EnemyStats>();
		myAnim = GetComponent<EnemyAnimator>();
		if (myAnim != null)
		{
			myAnim.Initialize();
		}
		if (myDetector == null)
		{
			myDetector = GetComponentInChildren<EnemyDetector>();
		}
		CombatMode(CombatModes.Patrolling);
		currentPath = new UnityEngine.AI.NavMeshPath();
		if (knownAgents == null)
		{
			knownAgents = new Dictionary<Agent, KnownAgentData>();
		}
		if (graph == null)
		{
			SetGraphAuto();
		}
		else
		{
			SetGraph(graph);
		}
		if (followerGraph == null)
		{
			SetFollowerGraphAuto();
		}
		if (isActiveAndEnabled)
		{
			ongoingAIUpdate = StartCoroutine(AIUpdate());
		}
		if (myCollider == null)
		{
			myCollider = GetComponent<CapsuleCollider>();
		}
		isFacingTarget = false;
		if (baseSpeed == null && agent != null)
		{
			baseSpeed = agent.speed;
		}
		if (baseSpeed != null)
		{
			enemyRunSpeed = baseSpeed.Value;
			enemyRunSpeedDefault = baseSpeed.Value;
			enemyWalkSpeed = patrolData != null && patrolData.walkMultiplier != 0f ? baseSpeed.Value / patrolData.walkMultiplier : baseSpeed.Value;
		}
		movementStopped = false;
		attackedByPlayer = false;
		if (mySpawner == null)
		{
			UnityEngine.Debug.LogError(gameObject.name + "Is missing an EnemySpawner.", this);
		}
		if (myDetector == null)
		{
			UnityEngine.Debug.LogError(gameObject.name + "Is missing an EnemyDetector.", this);
		}
		if (myAudio == null)
		{
			UnityEngine.Debug.LogError(gameObject.name + "Is missing an EnemyAudio.", this);
		}
		if (patrolData != null)
		{
			patrolData.viewLayerMask = LayerMask.GetMask(new string[] { "IgnoreRaycast" });
		}
		hasBeenProvoked = false;
		SetDialogueObject();
		hasBeenInitialized = true;
	}

	public void AIDebugMessage(string message)
	{
		// Оригинал (batch109): лог только если имя объекта содержит "ebug".
		if (gameObject.name.Contains("ebug"))
		{
			UnityEngine.Debug.Log("[AI DEBUG]" + gameObject.name + ": " + message);
		}
	}

	public void Provoke()
	{
		// Оригинал (batch109): hasBeenProvoked=true; SetDialogueObject().
		hasBeenProvoked = true;
		SetDialogueObject();
	}

	public HostileType IsHostileToPlayer()
	{
		// Оригинал (batch109): friendlyFactions задан -> CannotFight; IsCharmed -> Passive; attackedByPlayer -> Aggressive;
		// иначе по DelusionRegions (disguise/enemy/friend/default) и hasBeenProvoked; без regions -> hostileType.
		if (friendlyFactions != null)
		{
			return HostileType.CannotFight;
		}
		if (IsCharmed())
		{
			return HostileType.Passive;
		}
		if (attackedByPlayer)
		{
			return HostileType.Aggressive;
		}
		var regions = DelusionRegions.Instance;
		if (regions == null)
		{
			return hostileType;
		}
		if (regions.PlayerIsDisguisedAsFaction(myFaction))
		{
			return HostileType.Passive;
		}
		if (regions.CheckPlayerIsEnemy(myFaction))
		{
			return HostileType.Aggressive;
		}
		if (regions.CheckPlayerIsFriend(myFaction))
		{
			return HostileType.Passive;
		}
		bool hostile = hostileType == HostileType.Aggressive ? regions.isHostileToPlayerByDefault(myFaction) : hasBeenProvoked;
		return hostile ? HostileType.Aggressive : HostileType.Passive;
	}

	private bool FactionAllianceCheck(string factionString, string buffString)
	{
		return false;
	}

	// Порт (batch51): разговор останавливает движение/бой, выход — обратно.
	internal void StartedTalking()
	{
		if (agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.ResetPath();
		}
		UnityEngine.Debug.Log($"[EnemyAI] '{name}' started talking");
	}

	public override void Restart()
	{
		// Оригинал (batch109): если combatMode не Patrolling — выставить Patrolling + holster-чек + восстановление hostileType + SetDialogueObject;
		// затем StopCoroutine AIUpdate, лог " stopped AI Update", SetGraph(graph), старт корутины AIUpdate.
		if (combatMode != CombatModes.Patrolling)
		{
			combatMode = CombatModes.Patrolling;
			if (meleeAttacks == MeleeAttacks.Melee_NeedsUnholster)
			{
				AIDebugMessage("Holstering called.");
				if (rangedAttacks == RangedAttacks.Ranged_None && myAnim != null && !myAnim.weaponIsOut)
				{
					myAnim.ActivateHolsterAnim();
				}
			}
			if (combatMode != CombatModes.InCombat)
			{
				if (defaultHostileType != HostileType.CannotFight)
				{
					hostileType = defaultHostileType;
				}
				isFacingTarget = false;
			}
			SetDialogueObject();
		}
		if (ongoingAIUpdate != null)
		{
			StopCoroutine(ongoingAIUpdate);
		}
		UnityEngine.Debug.Log(gameObject.name + " stopped AI Update");
		SetGraph(graph);
		ongoingAIUpdate = StartCoroutine(AIUpdate());
	}

	internal void FinishedTalking()
	{
	isSpeakingToPlayer = false;
	movementStopped = false;
	ongoingAIUpdate = StartCoroutine(AIUpdate());
	UnityEngine.Debug.Log("Stopped Talking");
	}

	public void AggroFromDialogue()
	{
		Provoke();
	}

	public void ChangeHostileType(HostileType newHostileType)
	{
		// Оригинал (batch109): если defaultHostileType не CannotFight — hostileType = newHostileType.
		if (defaultHostileType != HostileType.CannotFight)
		{
			hostileType = newHostileType;
		}
	}

	public void CombatMode(CombatModes newMode)
	{
		// Оригинал (batch109): смена режима; holster по melee/ranged/weaponIsOut; вне боя — hostileType=default, isFacingTarget=false; SetDialogueObject.
		if (combatMode == newMode)
		{
			return;
		}
		combatMode = newMode;
		if (meleeAttacks == MeleeAttacks.Melee_NeedsUnholster)
		{
			AIDebugMessage("Holstering called.");
			if (rangedAttacks == RangedAttacks.Ranged_None)
			{
				if (myAnim != null && !myAnim.weaponIsOut && newMode == CombatModes.InCombat)
				{
					myAnim.ActivateHolsterAnim();
				}
			}
			else if (newMode != CombatModes.InCombat && myAnim != null && myAnim.weaponIsOut)
			{
				myAnim.ActivateHolsterAnim();
			}
		}
		if (combatMode != CombatModes.InCombat)
		{
			if (defaultHostileType != HostileType.CannotFight)
			{
				hostileType = defaultHostileType;
			}
			isFacingTarget = false;
		}
		SetDialogueObject();
	}

	private void CalculateHolsterByWeaponType(CombatModes newMode)
	{
		if (myAnim == null)
		{
			myAnim = GetComponent<EnemyAnimator>();
		}
		if (myAnim == null)
		{
			return;
		}
		if (newMode == CombatModes.InCombat)
		{
			myAnim.WeaponOut();
		}
		else
		{
			myAnim.CombatHolster();
		}
	}

	private void SetDialogueObject()
	{
		// Оригинал (batch109): активен если canSpeak и не InCombat и не provoked; тег RayTrigTalk если не hostile к игроку, иначе Untagged.
		if (npcDialogueObj == null)
		{
			return;
		}
		bool active = canSpeakToPlayer && combatMode != CombatModes.InCombat && !hasBeenProvoked;
		npcDialogueObj.SetActive(active);
		npcDialogueObj.tag = IsHostileToPlayer() != 0 ? "RayTrigTalk" : "Untagged";
	}

	private void SetDialogueByFaction()
	{
		// Оригинал (batch109): тег по IsHostileToPlayer.
		if (npcDialogueObj == null)
		{
			return;
		}
		npcDialogueObj.tag = IsHostileToPlayer() != 0 ? "RayTrigTalk" : "Untagged";
	}

	public CombatModes ReturnInCombat()
	{
		return combatMode;
	}

	private void GraphUpdate()
	{
		// Оригинал (batch109): wasPerformingAction-синк + onBecomesIdle; isStopped от movementStopped/dying; двери по OffMeshLink;
		// FaceTargetLogic/EnemySpeedCalculation по isFacingTarget.
		if (combat != null && wasPerformingAction != combat._isPerformingAction)
		{
			wasPerformingAction = combat._isPerformingAction;
			if (!wasPerformingAction && myAnim != null && myAnim.helplessnessCounter <= 0 && onBecomesIdle != null)
			{
				onBecomesIdle.Invoke();
			}
		}
		if (agent != null && agent.isOnNavMesh)
		{
			agent.isStopped = movementStopped || (myStats != null && myStats.enemyIsDying);
			if (!agent.isOnOffMeshLink)
			{
				agent.autoTraverseOffMeshLink = false;
			}
			else if (canOpenDoors && !traversingDoor)
			{
				StartCoroutine(TraverseDoor());
			}
		}
		if (myStats != null && myStats.enemyIsDying)
		{
			return;
		}
		if (isFacingTarget)
		{
			FaceTargetLogic();
			EnemySpeedCalculation();
		}
		else
		{
			if (!traversingDoor && agent != null)
			{
				agent.updateRotation = true;
			}
			EnemySpeedCalculation();
		}
	}

	private void Update()
	{
		// Порт (batch109): при активном графе — оригинальная логика, иначе встроенная batch33/51/76.
		if (graphInstance != null)
		{
			GraphUpdate();
			return;
		}
		if (myStats != null && myStats.enemyIsDying)
		{
			return;
		}
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		if (player == null)
		{
			player = pm.gameObject;
		}
		float dist = Vector3.Distance(transform.position, pm.transform.position);
		bool hostile = hostileType == HostileType.Aggressive || hasBeenProvoked;
		// Batch56: Fade-спелл — враги не агрятся по дистанции, только если спровоцированы.
		bool faded = false;
		var fadeSave = DelusionSave.Instance;
		if (fadeSave != null && fadeSave.Facts != null)
		{
			fadeSave.Facts.GetFact("playerFaded", out faded);
		}
		// Batch76: восприятие через EnemyDetector (зрение/слух), дистанция — фолбэк без детектора.
		bool detected = myDetector != null && myDetector.PlayerDetected();
		bool aggro = hostile && (hasBeenProvoked || detected || (!faded && dist < 14f + bonusAggression));
		// Batch59: combat-слой музыки при агрессии любого врага.
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.SetCombat(aggro);
		}
		if (agent == null || !agent.enabled || !agent.isOnNavMesh)
		{
			return;
		}
		if (aggro)
		{
			if (!loggedAggro)
			{
				loggedAggro = true;
				UnityEngine.Debug.Log($"[EnemyAI] '{name}' aggro dist={dist:F1} provoked={hasBeenProvoked}");
				// Batch72: звук агрессии.
				var enemyAudio = GetComponent<EnemyAudio>();
				if (enemyAudio != null)
				{
					enemyAudio.EnemyAudioAlert();
				}
			}
			if (dist > 1.9f)
			{
				agent.SetDestination(pm.transform.position);
			}
			else
			{
				agent.ResetPath();
				if (Time.time - lastHitTime > 1.2f)
				{
					lastHitTime = Time.time;
					// Batch51: бой через EnemyCombat (анимация+хитбокс оружия), фолбэк — прямой урон batch33.
					var combat = this.combat != null ? this.combat : GetComponent<EnemyCombat>();
					if (combat != null)
					{
						combat.Attack();
					}
					else
					{
						UnityEngine.Debug.Log($"[EnemyAI] '{name}' melee hit on player (legacy)");
						PortBootstrap.DamagePlayer(8f);
						if (pm.controller != null)
						{
							Vector3 away = pm.transform.position - transform.position;
							away.y = 0f;
							if (away.sqrMagnitude > 0.001f)
							{
								pm.controller.Move(away.normalized * 0.6f);
							}
						}
					}
				}
			}
			return;
		}
		// Batch51: следование за игроком (FollowPlayer).
		if (m_followingPlayer && player != null)
		{
			if (Vector3.Distance(transform.position, player.transform.position) > 2.2f)
			{
				agent.SetDestination(player.transform.position);
			}
			else
			{
				agent.ResetPath();
			}
			return;
		}
		// Патруль по точкам, если заданы.
		if (patrolPoints != null && patrolPoints.Length > 0)
		{
			var dest = patrolPoints[Mathf.Clamp(destPoint, 0, patrolPoints.Length - 1)];
			if (dest != null)
			{
				if (Vector3.Distance(transform.position, dest.position) < 1.5f)
				{
					destPoint = (destPoint + 1) % patrolPoints.Length;
					dest = patrolPoints[destPoint];
				}
				agent.SetDestination(dest.position);
			}
		}
	}

	public void FollowPlayer()
	{
		// Оригинал (batch109): StartCoroutine(FollowPlayerWhenIdle()). Порт (batch118): гард от дублей + порт-фолбэк флаг.
		m_followingPlayer = true;
		if (m_followPlayerIdle == null)
		{
			m_followPlayerIdle = StartCoroutine(FollowPlayerWhenIdle());
		}
	}

	public void FollowPlayerStop()
	{
		// Оригинал (batch109): StopFollowingWhenIdle восстанавливает граф; флаг — порт-фолбэк.
		m_followingPlayer = false;
		StartCoroutine(StopFollowingWhenIdle());
	}

	private IEnumerator StopFollowingWhenIdle()
	{
		// Оригинал (batch109): WaitUntil ArrivedOrStopped -> followType=default; SetGraph(nonFollowerGraph) если есть; Restart().
		// Порт (batch118): сброс гарда после Restart (повторный Stop() внутри Initialize игнорируется, пока корутина жива).
		yield return new WaitUntil(() => ArrivedOrStopped());
		if (graph != null)
		{
			followType = defaultFollowType;
			if (nonFollowerGraph != null)
			{
				SetGraph(nonFollowerGraph);
			}
		}
		Restart();
		m_stopFollowingIdle = null;
	}

	private IEnumerator FollowPlayerWhenIdle()
	{
		// Оригинал (batch109): WaitUntil ArrivedOrStopped -> nonFollowerGraph=graph, followType=PlayerOnly, SetGraph(followerGraph); Restart(). Порт (batch118): сброс гарда.
		yield return new WaitUntil(() => ArrivedOrStopped());
		if (followerGraph != null)
		{
			nonFollowerGraph = graph;
			followType = FollowType.PlayerOnly;
			SetGraph(followerGraph);
		}
		Restart();
		m_followPlayerIdle = null;
	}

	public float CurrentSpeed()
	{
		// Оригинал (batch110): traversingDoor ? agent.speed : agent.desiredVelocity.magnitude.
		if (agent == null)
		{
			return 0f;
		}
		return traversingDoor ? agent.speed : agent.desiredVelocity.magnitude;
	}

	public override bool IsBlockedByDoor()
	{
		// Оригинал (batch109): nextOffMeshLinkData.valid || currentOffMeshLinkData.valid.
		if (agent == null)
		{
			return false;
		}
		if (agent.nextOffMeshLinkData.valid)
		{
			return true;
		}
		return agent.currentOffMeshLinkData.valid;
	}

	private IEnumerator TraverseDoor()
	{
		// Оригинал (batch109): ручная проводка по OffMeshLink: к startPos (Порог 0.1) -> открыть дверь -> к endPos (0.02) -> CompleteOffMeshLink.
		if (agent == null || !agent.isOnNavMesh)
		{
			yield break;
		}
		agent.updateRotation = false;
		var linkData = agent.currentOffMeshLinkData;
		Vector3 startPos = linkData.startPos + Vector3.up * agent.baseOffset;
		Vector3 endPos = linkData.endPos + Vector3.up * agent.baseOffset;
		traversingDoor = true;
		Vector3 currentPos = agent.nextPosition;
		agent.updatePosition = false;
		while (Vector3.Distance(transform.position, startPos) > 0.1f)
		{
			Vector3 dir = (startPos - currentPos).normalized;
			transform.position = Vector3.MoveTowards(transform.position, startPos, agent.speed * Time.deltaTime);
			transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
			yield return null;
		}
		var link = agent.currentOffMeshLinkData.offMeshLink;
		if (link != null)
		{
			var doorsUltimate = link.GetComponentInChildren<DoorsUltimate>();
			if (doorsUltimate != null && doorsUltimate.CanBeOpenedByEnemy())
			{
				if ((int)doorsUltimate.GetSt8() == 1)
				{
					doorsUltimate.UnlockDoor(true, false);
				}
				else
				{
					doorsUltimate.OpenDoor(transform, false);
				}
			}
			else
			{
				var doorsDelusion = link.GetComponentInChildren<DoorsDelusion>();
				if (doorsDelusion != null && doorsDelusion.IsClosed())
				{
					doorsDelusion.OpenDoor(transform);
				}
			}
		}
		currentPos = agent.nextPosition;
		while (Vector3.Distance(transform.position, endPos) > 0.02f)
		{
			Vector3 dir = (endPos - currentPos).normalized;
			transform.position = Vector3.MoveTowards(transform.position, endPos, agent.speed * Time.deltaTime);
			transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
			yield return null;
		}
		traversingDoor = false;
		agent.updateRotation = true;
		agent.nextPosition = transform.position;
		agent.updatePosition = true;
		agent.CompleteOffMeshLink();
	}

	private IEnumerator SlowUpdate()
	{
		// Оригинал (batch109): цикл TrackFollowTarget + WaitForSeconds(enemyUpdateTime).
		while (true)
		{
			TrackFollowTarget();
			yield return new WaitForSeconds(enemyUpdateTime);
		}
	}

	private void DoSlowUpdate()
	{
		// Оригинал (batch109): TrackFollowTarget().
		TrackFollowTarget();
	}

	private void TrackFollowTarget()
	{
		// Оригинал (batch109): если followTarget есть и движение не остановлено — SamplePosition(5f), CalculatePath, needsPathAssignment=true (всегда в конце).
		if (followTarget != null && !movementStopped)
		{
			UnityEngine.AI.NavMeshHit hit;
			if (UnityEngine.AI.NavMesh.SamplePosition(followTarget.position, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
			{
				movementStopped = false;
				if (agent != null && agent.isOnNavMesh)
				{
					if (currentPath == null)
					{
						currentPath = new UnityEngine.AI.NavMeshPath();
					}
					agent.CalculatePath(hit.position, currentPath);
				}
			}
		}
		needsPathAssignment = true;
	}

	private void SetDestination(Vector3 pos)
	{
		// Оригинал (batch110): isOnNavMesh -> CalculatePath(pos, currentPath); needsPathAssignment = true.
		if (agent != null && agent.isOnNavMesh)
		{
			if (currentPath == null)
			{
				currentPath = new UnityEngine.AI.NavMeshPath();
			}
			agent.CalculatePath(pos, currentPath);
		}
		needsPathAssignment = true;
	}

	private void HandleCalculatedPath()
	{
		// Оригинал (batch109): onNavMesh && !pathPending && needsPathAssignment && pathStatus<=1 -> SetPath, isStopped=false, needsPathAssignment=false.
		if (agent != null && agent.isOnNavMesh && !agent.pathPending && needsPathAssignment && agent.pathStatus <= UnityEngine.AI.NavMeshPathStatus.PathPartial)
		{
			if (currentPath != null)
			{
				agent.SetPath(currentPath);
			}
			agent.isStopped = false;
			needsPathAssignment = false;
		}
	}

	public void Spell_ApplyBuff()
	{
		// Batch51: бафф на себя (таймер 10с — EnemyStats.ApplyBuff ведёт отсчёт).
		if (myStats != null)
		{
			myStats.ApplyBuff(10);
		}
	}

	public void Spell_ApplyHeal(int amount)
	{
		if (myStats != null)
		{
			myStats.ApplyHeal(amount);
		}
	}

	internal void AttackParried()
	{
		if (myAnim != null)
		{
			myAnim.ActivateParry();
		}
	}

	public bool IsNearToTarget(GameObject targetToCheck)
	{
		// Оригинал (batch109): sphereCollider.radius * 0.25 > CalculateDistance(target).
		if (myDetector == null || myDetector.sphereCollider == null || targetToCheck == null)
		{
			return false;
		}
		return myDetector.sphereCollider.radius * 0.25f > CalculateDistance(targetToCheck);
	}

	public float CalculateDistance(GameObject targetToCheck)
	{
		// Оригинал (batch109): Vector3.Distance между позициями (inlined magnitude).
		if (targetToCheck == null)
		{
			return 0f;
		}
		return Vector3.Distance(transform.position, targetToCheck.transform.position);
	}

	public float CalculateNearDistance()
	{
		// Оригинал (batch110): sphereCollider.radius * 0.25.
		if (myDetector == null || myDetector.sphereCollider == null)
		{
			return 0f;
		}
		return myDetector.sphereCollider.radius * 0.25f;
	}

	public float CalculateFarDistance()
	{
		// Оригинал (batch110): sphereCollider.radius * 0.5.
		if (myDetector == null || myDetector.sphereCollider == null)
		{
			return 0f;
		}
		return myDetector.sphereCollider.radius * 0.5f;
	}

	private void FaceTarget(Transform targetPos)
	{
		// Оригинал (batch109): faceTargetDirection = (target.position - pos).normalized; isFacingTarget = true.
		if (targetPos == null)
		{
			return;
		}
		faceTargetDirection = (targetPos.position - transform.position).normalized;
		isFacingTarget = true;
	}

	private void FaceTarget(Vector3 targetPos)
	{
		// Оригинал (batch109): faceTargetDirection = (targetPos - pos).normalized; isFacingTarget = true.
		faceTargetDirection = (targetPos - transform.position).normalized;
		isFacingTarget = true;
	}

	private void FaceTargetLogic()
	{
		// Оригинал (batch109): updateRotation по isFacingTarget/isRunning/isPerformingAction; направление от targetEnemyObj;
		// Slerp к LookRotation(dir XZ) со скоростью block/ranged/default 8.
		bool performing = combat != null && combat._isPerformingAction;
		if (agent != null)
		{
			agent.updateRotation = !(isFacingTarget && !isRunning) && !performing;
		}
		if (!isFacingTarget)
		{
			return;
		}
		bool blocking = combat != null && combat.isBlocking;
		bool aiming = combat != null && combat.isAimingRanged;
		if (blocking || !isRunning || aiming)
		{
			if (targetEnemyObj != null)
			{
				faceTargetDirection = (targetEnemyObj.transform.position - transform.position).normalized;
			}
		}
		bool shouldRotate = (!isRunning && !performing) || aiming || (myAnim != null && myAnim.isHolstering);
		if (!shouldRotate)
		{
			return;
		}
		Vector3 dir = new Vector3(faceTargetDirection.x, 0f, faceTargetDirection.z);
		if (dir.sqrMagnitude < 0.0001f)
		{
			return;
		}
		float speed;
		if (blocking)
		{
			speed = blockTurningSpeed;
		}
		else if (aiming)
		{
			speed = rangedAttackTurningSpeed;
		}
		else
		{
			speed = 8f;
		}
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * speed);
	}

	public bool CombatantIsRunning()
	{
		// Оригинал (batch110): та же логика, что isRunning в EnemySpeedCalculation, без побочных эффектов.
		if (movementSlowed || walking)
		{
			return false;
		}
		if (combatMode == CombatModes.FollowingFriend)
		{
			return followTarget != null && !IsNearToTarget(followTarget.gameObject);
		}
		if (combatMode == CombatModes.InCombat)
		{
			if (followTarget != null && IsNearToTarget(followTarget.gameObject))
			{
				return false;
			}
			return combat != null && !combat.isBlocking;
		}
		return false;
	}

	private void EnemySpeedCalculation()
	{
		// Оригинал (batch109): режимами combatMode/followTarget выбирается walk/run скорость; SetBool enemyIsHostile;
		// isSlowed-множитель; клемп velocity для FollowingFriend; хвост — walk sounds.
		bool walkPath;
		if (movementSlowed || walking)
		{
			walkPath = true;
		}
		else if (combatMode == CombatModes.FollowingFriend)
		{
			if (followTarget == null)
			{
				walkPath = true;
			}
			else
			{
				isRunning = !IsNearToTarget(followTarget.gameObject);
				walkPath = !isRunning;
			}
		}
		else if (combatMode == CombatModes.InCombat)
		{
			if (followTarget != null && IsNearToTarget(followTarget.gameObject))
			{
				walkPath = true;
			}
			else
			{
				isRunning = combat == null || !combat.isBlocking;
				walkPath = !isRunning;
			}
		}
		else
		{
			walkPath = true;
		}
		if (walkPath)
		{
			isRunning = false;
			if (agent != null)
			{
				agent.speed = enemyWalkSpeed;
			}
			if (myAnim != null && myAnim.animator != null)
			{
				myAnim.animator.SetBool("enemyIsHostile", false);
			}
		}
		else
		{
			bool skipSpeed = false;
			if (combatMode == CombatModes.FollowingFriend)
			{
				var playerGo = DelusionManager.Instance != null ? DelusionManager.Instance.GetPlayer(false) : null;
				if (playerGo != null && followTarget == playerGo.transform)
				{
					if (agent != null && agent.remainingDistance > 8f)
					{
						var pm = playerGo.GetComponent<PlayerMove>();
						if (pm != null && agent != null)
						{
							agent.speed = Mathf.Min(pm.speed * 1.25f, enemyRunSpeed);
						}
					}
					else
					{
						skipSpeed = true;
					}
				}
				else
				{
					skipSpeed = true;
				}
			}
			if (!skipSpeed && agent != null)
			{
				agent.speed = enemyRunSpeed;
			}
			if (myAnim != null && myAnim.animator != null)
			{
				myAnim.animator.SetBool("enemyIsHostile", true);
			}
		}
		if (agent != null && myStats != null && myStats.isSlowed > 0)
		{
			agent.speed *= myStats.speedMultiplier;
		}
		if (combatMode == CombatModes.FollowingFriend && agent != null && agent.velocity.magnitude > agent.speed && agent.velocity.sqrMagnitude > 0f)
		{
			agent.velocity = agent.velocity.normalized * agent.speed;
		}
		EnemyWalkSounds();
	}

	private void EnemyWalkSounds()
	{
		// Оригинал (batch109): speed > 0.1 -> ToggleConstantAudioLogic(true), иначе false; при constantEnemyAudio==null и constantAudio==1.
		if (agent == null || myAudio == null || myAudio.constantEnemyAudio != null || (int)myAudio.constantAudio != 1)
		{
			return;
		}
		myAudio.ToggleConstantAudioLogic(agent.speed > 0.1f);
	}

	public void Respawn()
	{
		// Оригинал (batch110): EnemyAssignments(); agent.Warp(enemyStartPos); CombatMode(Patrolling).
		EnemyAssignments();
		if (agent != null)
		{
			agent.Warp(enemyStartPos);
		}
		CombatMode(CombatModes.Patrolling);
	}

	public void OnDeath(bool killedByPlayer)
	{
		// Оригинал (batch110): mySpawner?.EnemyKilled(killedByPlayer).
		if (mySpawner != null)
		{
			mySpawner.EnemyKilled(killedByPlayer);
		}
	}

	public override void SetGraph(AINodeGraph graph)
	{
		// Оригинал (batch109): Exit старого инстанса -> graph=arg -> graphInstance=Instantiate(graph) -> agent=this -> Initialize().
		// Порт (batch117): AssetRipper разрезал ноды графа на внешние ассеты, поэтому одного Instantiate(graph) недостаточно —
		// ноды останутся общими и их graph будет указывать на исходный ассет (agent=null). Глубоко клонируем ноды и переподключаем порты.
		if (graphInstance != null)
		{
			graphInstance.Exit();
		}
		this.graph = graph;
		if (graph == null)
		{
			return;
		}
		graphInstance = Instantiate(graph);
		if (graphInstance == null)
		{
			return;
		}
		if (graphInstance.nodes != null && graphInstance.nodes.Count > 0)
		{
			var clones = new Dictionary<XNode.Node, XNode.Node>();
			foreach (var node in graphInstance.nodes)
			{
				if (node != null && !clones.ContainsKey(node))
				{
					clones[node] = Instantiate(node);
				}
			}
			foreach (var kv in clones)
			{
				var cloneNode = kv.Value;
				cloneNode.graph = graphInstance;
				foreach (var port in cloneNode.Ports)
				{
					// Порт (batch118): переподключаем только с output-стороны — Disconnect/Connect правят обе стороны, обработка input дала бы дубли и "Port already connected".
					if (!port.IsOutput)
					{
						continue;
					}
					var oldConns = port.GetConnections();
					if (oldConns == null)
					{
						continue;
					}
					foreach (var oldPort in oldConns)
					{
						var oldNode = oldPort != null ? oldPort.node : null;
						XNode.Node newNode;
						if (oldNode == null || !clones.TryGetValue(oldNode, out newNode))
						{
							continue;
						}
						var newPort = oldPort.IsOutput ? newNode.GetOutputPort(oldPort.fieldName) : newNode.GetInputPort(oldPort.fieldName);
						if (newPort == null)
						{
							continue;
						}
						port.Disconnect(oldPort);
						port.Connect(newPort);
					}
				}
			}
			var newNodes = new List<XNode.Node>();
			foreach (var node in graphInstance.nodes)
			{
				XNode.Node cloned;
				if (node != null && clones.TryGetValue(node, out cloned))
				{
					newNodes.Add(cloned);
				}
			}
			graphInstance.nodes = newNodes;
		}
		graphInstance.agent = this;
		graphInstance.Initialize();
	}

	public override AINodeGraph GetGraphInstance()
	{
		// Оригинал (batch109): return graphInstance.
		return graphInstance;
	}

	public override AIState GetCurrentState()
	{
		// Оригинал (batch109): return graphInstance.currentState.
		return graphInstance != null ? graphInstance.currentState : null;
	}

	public override Transform[] GetPatrolRoute()
	{
		// Оригинал (batch109): return patrolPoints.
		return patrolPoints;
	}

	public override Dictionary<Agent, KnownAgentData> GetKnownAgents()
	{
		// Оригинал (batch109): return knownAgents.
		return knownAgents;
	}

	public override float BonusAggression()
	{
		// Оригинал (batch109): return bonusAggression.
		return bonusAggression;
	}

	public override void NotifyAgent(Agent other, int indirectionLevel = 0, float aggression = 0f)
	{
		// Оригинал (batch109): null/!IsActive -> return; PlayerAgent+aggression>0 -> attackedByPlayer;
		// knownAgents: remainingTime=agentForgetTime, indirection=min, aggression+=aggression.
		if (other == null)
		{
			return;
		}
		if (!other.IsActive())
		{
			return;
		}
		if (other is PlayerAgent && aggression > 0f)
		{
			attackedByPlayer = true;
		}
		if (knownAgents == null)
		{
			knownAgents = new Dictionary<Agent, KnownAgentData>();
		}
		KnownAgentData data;
		int level = int.MaxValue;
		float agg = 0f;
		if (knownAgents.TryGetValue(other, out data))
		{
			level = data.indirectionLevel;
			agg = data.aggression;
		}
		if (indirectionLevel < level)
		{
			level = indirectionLevel;
		}
		knownAgents[other] = new KnownAgentData { remainingTime = agentForgetTime, indirectionLevel = level, aggression = agg + aggression };
	}

	public override bool CheckLineOfSight(GameObject target)
	{
		// Оригинал (batch109): return myDetector.LineOfSightCheck(target).
		return myDetector != null && myDetector.LineOfSightCheck(target);
	}

	public override bool IsFriendly(Agent other)
	{
		// Оригинал (batch109): EnemyController того же типа -> IsHostileToPlayer!=Aggressive; иначе !CheckControllerIsEnemy;
		// игрок: hostile!=0 -> !hasBeenProvoked; иначе false.
		var ec = other as EnemyController;
		if (ec != null)
		{
			if (ec.myCombatantType == myCombatantType)
			{
				return IsHostileToPlayer() != HostileType.Aggressive;
			}
			return myDetector != null && !myDetector.CheckControllerIsEnemy(ec);
		}
		if (other is PlayerAgent && IsHostileToPlayer() != 0)
		{
			return !hasBeenProvoked;
		}
		return false;
	}

	public override int FindAgents(float radius, ref GameObject[] agents)
	{
		// Оригинал (batch109): объединяет enemyCombatantsDetected + friendlyCombatants детектора и возвращает число.
		if (myDetector == null)
		{
			return 0;
		}
		var found = new List<GameObject>();
		if (myDetector.enemyCombatantsDetected != null)
		{
			found.AddRange(myDetector.enemyCombatantsDetected);
		}
		if (myDetector.friendlyCombatants != null)
		{
			found.AddRange(myDetector.friendlyCombatants);
		}
		agents = found.ToArray();
		return found.Count;
	}

	public override void NotifyMessage(Message.Type type, TransitionData data)
	{
		// Оригинал (batch109): graphInstance.ReceiveMessage(type, data).
		if (graphInstance != null)
		{
			graphInstance.ReceiveMessage(type, data);
		}
	}

	public void PlayerEnteredMeleeRange()
	{
		// Оригинал (batch109): Debug.Log("go"); graphInstance.Resume().
		UnityEngine.Debug.Log("go");
		if (graphInstance != null)
		{
			graphInstance.Resume();
		}
	}

	public override void Go(Vector3 point, float stoppingDistance = 0f)
	{
		// Оригинал (batch109): helplessnessCounter==0 -> SamplePosition(5f) -> stoppingDistance, movementStopped=false, CalculatePath(hit.position);
		// needsPathAssignment=true всегда в конце.
		if (myAnim == null || myAnim.helplessnessCounter <= 0)
		{
			UnityEngine.AI.NavMeshHit hit;
			if (UnityEngine.AI.NavMesh.SamplePosition(point, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
			{
				if (agent != null)
				{
					agent.stoppingDistance = stoppingDistance;
					movementStopped = false;
					if (agent.isOnNavMesh)
					{
						if (currentPath == null)
						{
							currentPath = new UnityEngine.AI.NavMeshPath();
						}
						agent.CalculatePath(hit.position, currentPath);
					}
				}
			}
		}
		needsPathAssignment = true;
	}

	public override void Warp(Vector3 point)
	{
		// Оригинал (batch109): SamplePosition(5f) -> agent.Warp(hit.position); TrackFollowTarget().
		UnityEngine.AI.NavMeshHit hit;
		if (UnityEngine.AI.NavMesh.SamplePosition(point, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
		{
			if (agent != null)
			{
				agent.Warp(hit.position);
			}
			TrackFollowTarget();
		}
	}

	public void PlayerUse()
	{
		// Оригинал (batch110): GetComponentInChildren<NPCBase>()?.PlayerUse().
		var npc = GetComponentInChildren<NPCBase>();
		if (npc != null)
		{
			npc.PlayerUse();
		}
	}

	public override void Follow(Transform target, float stoppingDistance = 0f, bool setAsEnemy = false)
	{
		// Оригинал (batch109): helplessnessCounter==0 -> setAsEnemy: targetEnemyObj; InCombat: FaceTarget; movementStopped=false;
		// при смене цели — stoppingDistance и followTarget.
		if (myAnim != null && myAnim.helplessnessCounter > 0)
		{
			return;
		}
		if (setAsEnemy && target != null)
		{
			targetEnemyObj = target.gameObject;
		}
		if (combatMode == CombatModes.InCombat)
		{
			FaceTarget(target);
		}
		movementStopped = false;
		if (followTarget != target)
		{
			if (agent != null)
			{
				agent.stoppingDistance = stoppingDistance;
			}
			followTarget = target;
		}
	}

	public override void StopFollowing()
	{
		// Оригинал (batch109): followTarget=null; movementStopped=true.
		followTarget = null;
		movementStopped = true;
	}

	public override void Look(Vector3 point)
	{
		// Оригинал (batch109): faceTargetDirection = (point - pos).normalized; isFacingTarget = true.
		FaceTarget(point);
	}

	public override void Stop()
	{
		// Оригинал (batch109): StartCoroutine(StopFollowingWhenIdle()). Порт (batch118): гард от параллельных дублей.
		if (m_stopFollowingIdle == null)
		{
			m_stopFollowingIdle = StartCoroutine(StopFollowingWhenIdle());
		}
	}

	public override bool ArrivedOrStopped()
	{
		// Оригинал (batch109): !onNavMesh/!enabled -> false; stopping>remaining -> true; равенство в пределах epsilon -> true; иначе agent.isStopped.
		if (agent == null || !agent.isOnNavMesh || !agent.isActiveAndEnabled)
		{
			return false;
		}
		float remaining = agent.remainingDistance;
		float stopping = agent.stoppingDistance;
		if (stopping > remaining)
		{
			return true;
		}
		float tolerance = Mathf.Max(Mathf.Max(remaining, stopping) * 0.000001f, Mathf.Epsilon * 8f);
		if (Mathf.Abs(stopping - remaining) < tolerance)
		{
			return true;
		}
		return agent.isStopped;
	}

	public override void SetAnimatorTrigger(string name)
	{
		// Оригинал (batch109): myAnim.animator.SetTrigger(name).
		if (myAnim != null && myAnim.animator != null)
		{
			myAnim.animator.SetTrigger(name);
		}
	}

	private IEnumerator AIUpdate()
	{
		// Оригинал (batch109): Initialize графа; WaitForSeconds(Random(0, updateTime)); далее каждый кадр таймер:
		// timer<=0 или NeedsToResume -> graph.AIUpdate(updateTime), decay knownAgents, HandleCalculatedPath; yield return null.
		if (graphInstance != null)
		{
			graphInstance.Initialize();
		}
		float timer = 0f;
		yield return new WaitForSeconds(UnityEngine.Random.Range(0f, updateTime));
		while (true)
		{
			timer -= Time.deltaTime;
			if (timer <= 0f || (graphInstance != null && graphInstance.NeedsToResume()))
			{
				if (graphInstance != null)
				{
					graphInstance.AIUpdate(updateTime);
				}
				timer = updateTime;
				agentsToDelete.Clear();
				if (knownAgents != null && knownAgents.Count > 0)
				{
					agentsToDelete.AddRange(knownAgents.Keys);
					foreach (var other in agentsToDelete)
					{
						if (other == null)
						{
							agentsToProcess.Add(other);
							continue;
						}
						KnownAgentData data;
						if (!knownAgents.TryGetValue(other, out data))
						{
							continue;
						}
						if (other.IsActive())
						{
							data.remainingTime -= updateTime;
						}
						if (data.indirectionLevel > 0)
						{
							data.indirectionLevel = (int)(data.indirectionLevel * (1f - Mathf.Min(updateTime * 0.5f, 1f)));
						}
						if (data.remainingTime >= 0f && other.gameObject.activeInHierarchy)
						{
							knownAgents[other] = data;
						}
						else
						{
							agentsToProcess.Add(other);
						}
					}
					foreach (var dead in agentsToProcess)
					{
						if (dead != null)
						{
							knownAgents.Remove(dead);
						}
					}
					agentsToProcess.Clear();
				}
				HandleCalculatedPath();
			}
			yield return null;
		}
	}

	public override void ReadyMeleeAttack()
	{
		// Оригинал (batch109): CombatMode(InCombat) inline.
		CombatMode(CombatModes.InCombat);
	}

	public override void MeleeAttack(GameObject target, MeleeAttackType attackType)
	{
		// Оригинал (batch109): CombatMode(InCombat) inline; holster-чек; FaceTarget; targetEnemyObj;
		// switch: AttackOne/AttackTwo/AttackStrong/Taunt на комбат; AttackOneTwo — stamina + hasComboAttack + OnAttack/OnAttackTwo + SharedAttackStuff + звук.
		CombatMode(CombatModes.InCombat);
		if (meleeAttacks == MeleeAttacks.Melee_NeedsUnholster && myAnim != null && !myAnim.weaponIsOut)
		{
			myAnim.ActivateHolsterAnim();
		}
		if (target == null)
		{
			return;
		}
		FaceTarget(target.transform);
		targetEnemyObj = target;
		if (combat == null)
		{
			return;
		}
		switch (attackType)
		{
			case MeleeAttackType.AttackOne:
				combat.AttackOne();
				break;
			case MeleeAttackType.AttackTwo:
				combat.AttackTwo();
				break;
			case MeleeAttackType.StrongAttack:
				combat.AttackStrong();
				break;
			case MeleeAttackType.Taunt:
				combat.Taunt();
				break;
			case MeleeAttackType.AttackOneTwo:
				if (combat.myStats == null || !combat.myStats.TryReduceStamina(combat.myStats.attackStaminaCost))
				{
					return;
				}
				combat.hasComboAttack = true;
				if (combat.animScript != null)
				{
					combat.animScript.OnAttack();
					combat.animScript.OnAttackTwo();
				}
				combat.SharedAttackStuff(false, false, true);
				if (myAudio != null)
				{
					myAudio.EnemyAudioAttack();
				}
				break;
		}
	}

	public override void RangedAttack(GameObject target)
	{
		// Оригинал (batch109): holster при melee==1&&weaponIsOut; FaceTarget; targetEnemyObj; dying/performing/stamina гарды;
		// лог "Enemy is starting ranged attack"; rangedAttacks: Bow->ReadyBow, Spell->ReadySpellMissile.
		if (meleeAttacks == MeleeAttacks.Melee_NeedsUnholster && myAnim != null && myAnim.weaponIsOut)
		{
			myAnim.ActivateHolsterAnim();
		}
		if (target == null)
		{
			return;
		}
		FaceTarget(target.transform);
		targetEnemyObj = target;
		if (combat == null || combat.myStats == null)
		{
			return;
		}
		if (combat.myStats.enemyIsDying || combat._isPerformingAction)
		{
			return;
		}
		if (!combat.myStats.CheckEnoughStamina(combat.myStats.attackStaminaCost))
		{
			return;
		}
		UnityEngine.Debug.Log("Enemy is starting ranged attack");
		if (rangedAttacks == RangedAttacks.Ranged_Bow)
		{
			combat.ReadyBow();
		}
		else if (rangedAttacks == RangedAttacks.Ranged_Spell)
		{
			combat.ReadySpellMissile();
		}
	}

	private void UseSpellCommon(GameObject target, bool isBuff)
	{
		// Оригинал (batch109): FaceTarget + targetFriendObj; TryReduceStamina(attackStaminaCost) иначе выход;
		// hyperArmor=60; если не умирает: trigger spellStart, currentSpellType Buff/Heal, isAimingRanged, ToggleSpellEffect;
		// isPerformingAction=true; StopAllCoroutines на комбате; ToggleAttackObjects(true); justTaunted=false; burn-урон; rangedState=Readying.
		if (target == null)
		{
			return;
		}
		FaceTarget(target.transform);
		targetFriendObj = target;
		if (combat == null || combat.myStats == null)
		{
			return;
		}
		if (!combat.myStats.TryReduceStamina(combat.myStats.attackStaminaCost))
		{
			return;
		}
		var anim = combat.animScript;
		if (anim == null)
		{
			return;
		}
		anim.hyperArmor = 60;
		if (myStats == null || !myStats.enemyIsDying)
		{
			if (anim.animator != null)
			{
				anim.animator.SetTrigger("spellStart");
			}
			combat.currentSpellType = isBuff ? EnemyCombat.SpellType.Buff : EnemyCombat.SpellType.Heal;
			combat.isAimingRanged = true;
			anim.ToggleSpellEffect(anim.spellCastFX, isBuff ? 1 : 0);
		}
		combat.isPerformingAction = true;
		AIDebugMessage("isPerformingAction = true");
		combat.StopAllCoroutines();
		anim.ToggleAttackObjects(true);
		combat.justTaunted = false;
		if (combat.myStats.isBurned > 0)
		{
			combat.myStats.EnemyTakesBuffDamage(combat.myStats.burnPerSec);
		}
		combat.rangedState = EnemyCombat.RangedFireState.Readying;
	}

	public override void UseBuff(GameObject target)
	{
		// Оригинал (batch109): UseSpellCommon(buff).
		UseSpellCommon(target, true);
	}

	public override void UseHeal(GameObject target)
	{
		// Оригинал (batch109): UseSpellCommon(heal).
		UseSpellCommon(target, false);
	}

	public override bool IsIdle()
	{
		// Оригинал (batch109): !combat._isPerformingAction && myAnim.helplessnessCounter<=0.
		if (combat != null && combat._isPerformingAction)
		{
			return false;
		}
		return myAnim != null && myAnim.helplessnessCounter <= 0;
	}

	public override bool IsActive()
	{
		// Оригинал (batch109): isActiveAndEnabled && !myStats.enemyIsDying.
		return isActiveAndEnabled && myStats != null && !myStats.enemyIsDying;
	}

	public override float Radius()
	{
		// Оригинал (batch109): return agent.radius.
		return agent != null ? agent.radius : 0f;
	}

	public override float GetHPFraction()
	{
		// Оригинал (batch109): currentHealth / maxHealth.
		if (myStats == null || myStats.maxHealth == 0)
		{
			return 0f;
		}
		return (float)myStats.currentHealth / myStats.maxHealth;
	}

	public override float GetStaminaFraction()
	{
		// Оригинал (batch109): currentStamina / maxStamina.
		if (myStats == null || myStats.maxStamina == 0)
		{
			return 0f;
		}
		return myStats.currentStamina / myStats.maxStamina;
	}

	public override void DrinkPotion()
	{
		// Оригинал (batch109): currentPotions>0; hyperArmor=40; trigger "drink" если не умирает; performing; StopAllCoroutines комбата; ToggleAttackObjects(true); justTaunted=false; burn-урон.
		if (combat == null || combat.myStats == null || combat.myStats.currentPotions <= 0)
		{
			return;
		}
		var anim = combat.animScript;
		if (anim == null)
		{
			return;
		}
		anim.hyperArmor = 40;
		if ((myStats == null || !myStats.enemyIsDying) && anim.animator != null)
		{
			anim.animator.SetTrigger("drink");
		}
		combat.isPerformingAction = true;
		AIDebugMessage("isPerformingAction = true");
		combat.StopAllCoroutines();
		anim.ToggleAttackObjects(true);
		combat.justTaunted = false;
		if (combat.myStats.isBurned > 0)
		{
			combat.myStats.EnemyTakesBuffDamage(combat.myStats.burnPerSec);
		}
	}

	public override bool CanDrinkPotion()
	{
		// Оригинал (batch109): myStats.currentPotions > 0.
		return myStats != null && myStats.currentPotions > 0;
	}

	public override void SetBlocking(bool blocking, GameObject target)
	{
		// Оригинал (batch109): при blocking — holster-чек, targetEnemyObj, FaceTarget; combat.isBlocking; animator.SetBool("blocking").
		if (blocking)
		{
			if (meleeAttacks == MeleeAttacks.Melee_NeedsUnholster && myAnim != null && !myAnim.weaponIsOut)
			{
				myAnim.ActivateHolsterAnim();
			}
			targetEnemyObj = target;
			if (target != null)
			{
				FaceTarget(target.transform);
			}
		}
		if (combat != null)
		{
			combat.isBlocking = blocking;
		}
		if (myAnim != null && myAnim.animator != null)
		{
			myAnim.animator.SetBool("blocking", blocking);
		}
	}

	public override bool IsBlocking()
	{
		// Оригинал (batch109): return combat.isBlocking.
		return combat != null && combat.isBlocking;
	}

	public override void SetWalking(bool value)
	{
		// Оригинал (batch109): walking = value.
		walking = value;
	}

	public override bool IsBuffed()
	{
		// Оригинал (batch109): myStats.isBuffed > 0.
		return myStats != null && myStats.isBuffed > 0;
	}

	public override void Wakeup()
	{
		// Оригинал (batch109): animScript (доcтаётся GetComponent если null); animator.SetTrigger("wakeup"); isPerformingAction=true.
		if (combat == null)
		{
			return;
		}
		var anim = combat.animScript;
		if (anim == null)
		{
			anim = combat.GetComponent<EnemyAnimator>();
			combat.animScript = anim;
		}
		if (anim != null && anim.animator != null)
		{
			anim.animator.SetTrigger("wakeup");
		}
		combat.isPerformingAction = true;
	}

	public override bool IsCharmed()
	{
		// Оригинал (batch109): myStats.isCharmed > 0.
		return myStats != null && myStats.isCharmed > 0;
	}
}
