using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class PassiveController : MonoBehaviour
{
	public enum PassiveType
	{
		IgnoresPlayer = 0,
		FollowsPlayer = 1
	}

	[CompilerGenerated]
	private sealed class _003CGoToNextPoint_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PassiveController _003C_003E4__this;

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
		public _003CGoToNextPoint_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CSlowMovement_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PassiveController _003C_003E4__this;

		public float time;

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
		public _003CSlowMovement_003Ed__48(int _003C_003E1__state)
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

	[Header("Assign Spawner")]
	public EnemySpawner mySpawner;

	[Header("Dread Delusion")]
	public PassiveType passiveType;

	public GameObject npcDialogueObj;

	[Header("Patrol")]
	public Transform[] patrolPoints;

	private int destPoint;

	[Header("Viewsphere Data")]
	public float combatRadius;

	public float fieldOfViewAngle;

	public float alertRadius;

	private GameObject player;

	private Transform target;

	private Vector3 enemyStartPos;

	private Quaternion enemyStartRotation;

	private NavMeshAgent agent;

	public int viewLayerMask;

	private bool followingPlayer;

	public bool playerInSight;

	private float enemyWalkSpeed;

	private float enemyRunSpeed;

	public float walkMultiplier;

	private Animator animator;

	private bool movementSlowed;

	private bool movementStopped;

	public bool patrolPaused;

	public float patrolPauseTime;

	private AudioSource enemyAudio;

	public AudioClip audioWalk;

	public AudioClip audioAlert;

	public bool attackSoundInstant;

	public AudioClip audioAttack;

	public AudioClip audioDie;

	private float arseKickTimer;

	// Порт (batch77): пассивный NPC/существо — патруль по точкам, следование, звуки.
	private float m_patrolPauseTimer;
	private bool m_alertPlayed;

	private bool AgentReady()
	{
		return agent != null && agent.enabled && agent.isOnNavMesh;
	}

	private void PlayClip(AudioClip clip)
	{
		if (enemyAudio == null && clip != null)
		{
			enemyAudio = GetComponent<AudioSource>();
		}
		if (enemyAudio != null && clip != null)
		{
			enemyAudio.clip = clip;
			enemyAudio.Play();
		}
	}

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		animator = GetComponentInChildren<Animator>(true);
		enemyAudio = GetComponent<AudioSource>();
		enemyStartPos = transform.position;
		enemyStartRotation = transform.rotation;
		if (PlayerMove.instance != null)
		{
			player = PlayerMove.instance.gameObject;
		}
		if (agent != null)
		{
			float walk = walkMultiplier > 0f ? walkMultiplier : 1f;
			agent.speed = (enemyWalkSpeed > 0f ? enemyWalkSpeed : 1.2f) * walk;
		}
		movementStopped = false;
	}

	public void SetFollow(bool isFollowing)
	{
		followingPlayer = isFollowing;
	}

	public bool ReturnHostile()
	{
	return followingPlayer;
	}

	public void TriggerAnimation()
	{
		if (animator != null && animator.runtimeAnimatorController != null)
		{
			foreach (var p in animator.parameters)
			{
				if (p.name == "Move" && p.type == AnimatorControllerParameterType.Trigger)
				{
					animator.SetTrigger("Move");
					break;
				}
			}
		}
	}

	private void Update()
	{
		if (player == null && PlayerMove.instance != null)
		{
			player = PlayerMove.instance.gameObject;
		}
		arseKickTimer -= Time.unscaledDeltaTime;
		if (movementStopped || !AgentReady())
		{
			SpeedAnimation();
			return;
		}
		bool shouldFollow = followingPlayer || passiveType == PassiveType.FollowsPlayer;
		if (shouldFollow && player != null)
		{
			target = player.transform;
			float dist = Vector3.Distance(transform.position, player.transform.position);
			if (dist > 2.5f)
			{
				agent.SetDestination(player.transform.position);
			}
			else
			{
				agent.ResetPath();
				FaceTarget();
			}
			SpeedAnimation();
			return;
		}
		// Патруль по точкам с паузами.
		if (patrolPoints != null && patrolPoints.Length > 0)
		{
			var dest = patrolPoints[Mathf.Clamp(destPoint, 0, patrolPoints.Length - 1)];
			if (dest != null)
			{
				if (Vector3.Distance(transform.position, dest.position) < 1f)
				{
					if (!patrolPaused)
					{
						patrolPaused = true;
						m_patrolPauseTimer = patrolPauseTime > 0f ? patrolPauseTime : 2f;
						agent.ResetPath();
					}
				}
				else
				{
					agent.SetDestination(dest.position);
				}
			}
		}
		if (patrolPaused)
		{
			m_patrolPauseTimer -= Time.unscaledDeltaTime;
			if (m_patrolPauseTimer <= 0f)
			{
				patrolPaused = false;
				destPoint = (destPoint + 1) % patrolPoints.Length;
			}
		}
		SpeedAnimation();
	}

	private void SpeedAnimation()
	{
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return;
		}
		float speed = AgentReady() ? agent.velocity.magnitude : 0f;
		foreach (var p in animator.parameters)
		{
			if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
			{
				animator.SetFloat("Speed", speed, 0.15f, Time.unscaledDeltaTime);
				break;
			}
		}
	}

	[IteratorStateMachine(typeof(_003CGoToNextPoint_003Ed__38))]
	private IEnumerator GoToNextPoint()
	{
	patrolPaused = true;
	yield return new UnityEngine.WaitForSeconds(patrolPauseTime);
	patrolPaused = false;
	if (followingPlayer) yield break;
	if (patrolPoints == null || patrolPoints.Length == 0) yield break;
	agent.destination = patrolPoints[destPoint].position;
	destPoint = (destPoint + 1) % patrolPoints.Length;
	}

	public void Respawn()
	{
		gameObject.SetActive(true);
		transform.position = enemyStartPos;
		transform.rotation = enemyStartRotation;
		movementStopped = false;
		m_alertPlayed = false;
		if (agent != null)
		{
			agent.enabled = true;
			agent.ResetPath();
		}
	}

	public void OnDeath()
	{
		EnemyAudioDie();
		if (agent != null)
		{
			agent.ResetPath();
			agent.enabled = false;
		}
		gameObject.SetActive(false);
	}

	public void EnemyAudioAlert()
	{
		PlayClip(audioAlert);
	}

	public void EnemyAudioAttack()
	{
		if (attackSoundInstant)
		{
			PlayClip(audioAttack);
		}
	}

	public void EnemyAudioDie()
	{
		PlayClip(audioDie);
	}

	private void OnTriggerStay(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		playerInSight = true;
		player = pm != null ? pm.gameObject : other.gameObject;
		if (!m_alertPlayed)
		{
			m_alertPlayed = true;
			EnemyAudioAlert();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (isPlayer || other.CompareTag("Player"))
		{
			playerInSight = false;
			m_alertPlayed = false;
		}
	}

	private void FaceTarget()
	{
		Transform lookTarget = target != null ? target : (player != null ? player.transform : null);
		if (lookTarget == null)
		{
			return;
		}
		Vector3 dir = lookTarget.position - transform.position;
		dir.y = 0f;
		if (dir.sqrMagnitude < 0.0001f)
		{
			return;
		}
		Quaternion wanted = Quaternion.LookRotation(dir.normalized);
		transform.rotation = Quaternion.Slerp(transform.rotation, wanted, Time.unscaledDeltaTime * 4f);
	}

	private void FaceDefault()
	{
		transform.rotation = Quaternion.Slerp(transform.rotation, enemyStartRotation, Time.unscaledDeltaTime * 2f);
	}

	[IteratorStateMachine(typeof(_003CSlowMovement_003Ed__48))]
	public IEnumerator SlowMovement(float time)
	{
	movementSlowed = true;
	yield return new UnityEngine.WaitForSeconds(time);
	movementSlowed = false;
	}

	public void StopMoving()
	{
		movementStopped = true;
		if (AgentReady())
		{
			agent.ResetPath();
		}
	}

	public void StartMoving()
	{
		movementStopped = false;
	}
}
