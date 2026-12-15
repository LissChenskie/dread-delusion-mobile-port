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

	private HostileType defaultHostileType;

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

	private readonly List<Agent> agentsToDelete;

	private readonly List<Agent> agentsToProcess;

	// Порт (batch33): минимальный ИИ — агрессия по дистанции, движение NavMeshAgent'ом, патруль.
	private float lastHitTime = -10f;
	private bool loggedAggro;
	// Порт (batch51): флаг следования за игроком (FollowPlayer из диалогов).
	private bool m_followingPlayer;

	public void Awake()
	{
		agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
		myStats = GetComponent<EnemyStats>();
		myAnim = GetComponent<EnemyAnimator>();
		myCollider = GetComponent<CapsuleCollider>();
		enemyStartPos = transform.position;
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
	}

	private void OnDisable()
	{
	}

	private void SetGraphAuto()
	{
	}

	private void SetFollowerGraphAuto()
	{
	}

	private void EnemyAssignments()
	{
	}

	public void AIDebugMessage(string message)
	{
	}

	public void Provoke()
	{
		hasBeenProvoked = true;
	}

	public HostileType IsHostileToPlayer()
	{
		return HostileType.Aggressive;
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
		hasBeenProvoked = false;
		loggedAggro = false;
		if (agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.ResetPath();
		}
	}

	internal void FinishedTalking()
	{
		UnityEngine.Debug.Log($"[EnemyAI] '{name}' finished talking");
	}

	public void AggroFromDialogue()
	{
		Provoke();
	}

	public void ChangeHostileType(HostileType newHostileType)
	{
		hostileType = newHostileType;
		UnityEngine.Debug.Log($"[EnemyAI] '{name}' hostileType -> {newHostileType}");
	}

	public void CombatMode(CombatModes newMode)
	{
		combatMode = newMode;
		CalculateHolsterByWeaponType(newMode);
		UnityEngine.Debug.Log($"[EnemyAI] '{name}' combatMode -> {newMode}");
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
	}

	private void SetDialogueByFaction()
	{
	}

	public CombatModes ReturnInCombat()
	{
		return combatMode;
	}

	private void Update()
	{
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
		m_followingPlayer = true;
		UnityEngine.Debug.Log($"[EnemyAI] '{name}' following player");
	}

	public void FollowPlayerStop()
	{
		m_followingPlayer = false;
		if (agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.ResetPath();
		}
	}

	[IteratorStateMachine(typeof(_003CStopFollowingWhenIdle_003Ed__99))]
	private IEnumerator StopFollowingWhenIdle()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFollowPlayerWhenIdle_003Ed__100))]
	private IEnumerator FollowPlayerWhenIdle()
	{
		return null;
	}

	public float CurrentSpeed()
	{
		return 0f;
	}

	public override bool IsBlockedByDoor()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CTraverseDoor_003Ed__103))]
	private IEnumerator TraverseDoor()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSlowUpdate_003Ed__104))]
	private IEnumerator SlowUpdate()
	{
		return null;
	}

	private void DoSlowUpdate()
	{
	}

	private void TrackFollowTarget()
	{
	}

	private void SetDestination(Vector3 pos)
	{
	}

	private void HandleCalculatedPath()
	{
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
		return false;
	}

	public float CalculateDistance(GameObject targetToCheck)
	{
		return 0f;
	}

	public float CalculateNearDistance()
	{
		return 0f;
	}

	public float CalculateFarDistance()
	{
		return 0f;
	}

	private void FaceTarget(Transform targetPos)
	{
	}

	private void FaceTarget(Vector3 targetPos)
	{
	}

	private void FaceTargetLogic()
	{
	}

	public bool CombatantIsRunning()
	{
		return false;
	}

	private void EnemySpeedCalculation()
	{
	}

	private void EnemyWalkSounds()
	{
	}

	public void Respawn()
	{
	}

	public void OnDeath(bool killedByPlayer)
	{
	}

	public override void SetGraph(AINodeGraph graph)
	{
	}

	public override AINodeGraph GetGraphInstance()
	{
		return null;
	}

	public override AIState GetCurrentState()
	{
		return null;
	}

	public override Transform[] GetPatrolRoute()
	{
		return null;
	}

	public override Dictionary<Agent, KnownAgentData> GetKnownAgents()
	{
		return null;
	}

	public override float BonusAggression()
	{
		return 0f;
	}

	public override void NotifyAgent(Agent other, int indirectionLevel = 0, float aggression = 0f)
	{
	}

	public override bool CheckLineOfSight(GameObject target)
	{
		return false;
	}

	public override bool IsFriendly(Agent other)
	{
		return false;
	}

	public override int FindAgents(float radius, ref GameObject[] agents)
	{
		return 0;
	}

	public override void NotifyMessage(Message.Type type, TransitionData data)
	{
	}

	public void PlayerEnteredMeleeRange()
	{
	}

	public override void Go(Vector3 point, float stoppingDistance = 0f)
	{
	}

	public override void Warp(Vector3 point)
	{
	}

	public void PlayerUse()
	{
	}

	public override void Follow(Transform target, float stoppingDistance = 0f, bool setAsEnemy = false)
	{
	}

	public override void StopFollowing()
	{
	}

	public override void Look(Vector3 point)
	{
	}

	public override void Stop()
	{
	}

	public override bool ArrivedOrStopped()
	{
		return false;
	}

	public override void SetAnimatorTrigger(string name)
	{
	}

	[IteratorStateMachine(typeof(_003CAIUpdate_003Ed__147))]
	private IEnumerator AIUpdate()
	{
		return null;
	}

	public override void ReadyMeleeAttack()
	{
	}

	public override void MeleeAttack(GameObject target, MeleeAttackType attackType)
	{
	}

	public override void RangedAttack(GameObject target)
	{
	}

	public override void UseBuff(GameObject target)
	{
	}

	public override void UseHeal(GameObject target)
	{
	}

	public override bool IsIdle()
	{
		return false;
	}

	public override bool IsActive()
	{
		return false;
	}

	public override float Radius()
	{
		return 0f;
	}

	public override float GetHPFraction()
	{
		return 0f;
	}

	public override float GetStaminaFraction()
	{
		return 0f;
	}

	public override void DrinkPotion()
	{
	}

	public override bool CanDrinkPotion()
	{
		return false;
	}

	public override void SetBlocking(bool blocking, GameObject target)
	{
	}

	public override bool IsBlocking()
	{
		return false;
	}

	public override void SetWalking(bool value)
	{
	}

	public override bool IsBuffed()
	{
		return false;
	}

	public override void Wakeup()
	{
	}

	public override bool IsCharmed()
	{
		return false;
	}
}
