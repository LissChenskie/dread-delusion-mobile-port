using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(QuestObject))]
public class EnemySpawner : MonoBehaviour, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CDelayedRespawn_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemySpawner _003C_003E4__this;

		public Action onRespawn;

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
		public _003CDelayedRespawn_003Ed__34(int _003C_003E1__state)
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

	private QuestObject QuestObjectRef;

	public GameObject enemyObject;

	private EnemyController enemyController;

	[Header("Enemy Level")]
	public EnemyController.CombatantLevel myLevel;

	[Header("Difficulty Mode")]
	public DifficultyMode difficultyMode;

	[Header("If days set to 0, will always respawn on rest.")]
	public RespawnTimer respawn;

	public int maxDaysUntilRespawn;

	public bool canRespawn;

	[Tooltip("RespawnOnPlayerDeath will only work if the player dies in the same Region as the enemy. ")]
	public bool respawnsOnPlayerDeath;

	[Header("optional unique ID, will create fact - string + Killed")]
	public string optionalEnemyID;

	public bool savesKillData;

	[Header("Facts")]
	public string setNormalFact;

	public bool setFactBool;

	[Header("optional task ID")]
	public SimpleTaskTrigger simpleTaskTrig;

	[Header("Item Drops")]
	public EnemyLootDrop enemyLoot;

	[Header("Summon Effect")]
	public SpellEffect summonEffect;

	private bool spawnerActive;

	private bool hasBeenInitialized;

	// Порт (batch63): спавнер врагов — респавн по дням/отдыху/смерти игрока, факты убийств, таск-триггер, лут.
	private GameObject m_spawnedInstance;

	// Порт (batch131): доступ для DelusionPlayerSpell (SpellSummon/Dispel в оригинале читают поле @40 спавнера).
	internal GameObject SpawnedInstanceForSpell => m_spawnedInstance;

	private bool m_subscribed;
	private bool m_killed;

	private void SubscribeDayNight()
	{
		var dn = DelusionDayNight.Instance;
		if (dn == null)
		{
			dn = FindObjectOfType<DelusionDayNight>();
		}
		if (dn != null && !m_subscribed)
		{
			dn.DayPassed += DayPassed;
			dn.OnRest += PlayerRest;
			m_subscribed = true;
		}
	}

	private void UnsubscribeDayNight()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.DayPassed -= DayPassed;
			dn.OnRest -= PlayerRest;
			m_subscribed = false;
		}
	}

	private void Awake()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	private void Start()
	{
		SubscribeDayNight();
		if (enemyObject != null && m_spawnedInstance == null && enemyObject.activeInHierarchy)
		{
			m_spawnedInstance = enemyObject;
			ResetController();
		}
	}

	private void OnEnable()
	{
		SubscribeDayNight();
	}

	private void OnDisable()
	{
		UnsubscribeDayNight();
	}

	public void ActivateSpawner(bool isActive)
	{
		spawnerActive = isActive;
		if (isActive)
		{
			RespawnEnemy(false);
		}
		else
		{
			DisableEnemy();
		}
	}

	private void PlayerRest()
	{
		CheckRespawn();
	}

	private void DayPassed()
	{
		if (respawn != null)
		{
			respawn.ReduceDaysUntilSpawn();
		}
		CheckRespawn();
	}

	public EnemyController.CombatantLevel EffectiveLevel()
	{
		var dm = DelusionManager.Instance;
		bool managerHard = dm != null && dm.CheckHardMode();
		var level = myLevel;
		if (difficultyMode == DifficultyMode.HardMode && managerHard && level < EnemyController.CombatantLevel.Level_3)
		{
			level = (EnemyController.CombatantLevel)((int)level + 1);
		}
		else if (difficultyMode == DifficultyMode.HardMode && !managerHard && level > EnemyController.CombatantLevel.Level_1)
		{
			level = (EnemyController.CombatantLevel)((int)level - 1);
		}
		return level;
	}

	public void CheckRespawn()
	{
		if (!canRespawn)
		{
			return;
		}
		if (respawn == null || respawn.daysUntilRespawn <= 0 || maxDaysUntilRespawn <= 0)
		{
			RespawnEnemy(false);
		}
	}

	public void PlayerDied()
	{
		if (respawnsOnPlayerDeath)
		{
			RespawnEnemy(true);
		}
	}

	public void EnemyKilled(bool killedByPlayer)
	{
		m_killed = true;
		StoreKillData();
		StoreKillEnemyID();
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(setNormalFact))
		{
			save.Facts.SetFact(setNormalFact, setFactBool);
			save.TriggerFactEvent();
		}
		if (simpleTaskTrig != null)
		{
			simpleTaskTrig.ActivateTask();
		}
		if (killedByPlayer)
		{
			SetupLoot();
		}
		DisableEnemy();
	}

	private void SetupLoot()
	{
		if (enemyLoot != null)
		{
			enemyLoot.SpawnItem();
		}
	}

	public void DisableEnemy()
	{
		if (m_spawnedInstance != null)
		{
			m_spawnedInstance.SetActive(false);
		}
		else if (enemyObject != null && enemyObject.activeInHierarchy)
		{
			enemyObject.SetActive(false);
		}
	}

	public void StoreKillData()
	{
		if (!savesKillData)
		{
			return;
		}
		if (respawn != null)
		{
			respawn.ToggleActivate(true);
			respawn.OverrideDaysUntilSpawn(maxDaysUntilRespawn);
		}
	}

	public void StoreKillEnemyID()
	{
		if (string.IsNullOrEmpty(optionalEnemyID))
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(optionalEnemyID + "Killed", true);
			save.TriggerFactEvent();
		}
	}

	public void RespawnEnemy(bool overrideCanRespawn, Action onRespawn = null)
	{
	if (!canRespawn && !overrideCanRespawn) return;
	if (difficultyMode == DifficultyMode.HardMode)
	{
		var dm = DelusionManager.Instance;
		if (dm == null || !dm.CheckHardMode()) return;
	}
	if (summonEffect != null)
	{
		summonEffect.effectGfx.SetActive(true);
		summonEffect.effectAnim.SetTrigger("activate");
		if (!string.IsNullOrEmpty(summonEffect.animationString)) summonEffect.effectAnim.Play(summonEffect.animationString);
		if (!string.IsNullOrEmpty(summonEffect.animationToggleBool)) summonEffect.effectAnim.SetBool(summonEffect.animationToggleBool, true);
		if (summonEffect.explosionSFX != null) summonEffect.explosionSFX.Play();
	}
	if (m_spawnedInstance == null)
	{
		// Порт: enemyObject может быть сценовым объектом или префабом — берём сценовый как есть, префаб инстанцируем.
		if (enemyObject != null && enemyObject.scene.IsValid()) m_spawnedInstance = enemyObject;
		else m_spawnedInstance = Instantiate(enemyObject, transform.position, transform.rotation, transform.parent);
	}
	m_spawnedInstance.SetActive(true);
	if (respawn != null) respawn.ToggleActivate(true);
	StartCoroutine(DelayedRespawn(onRespawn));
	}

	[IteratorStateMachine(typeof(_003CDelayedRespawn_003Ed__34))]
	private IEnumerator DelayedRespawn(Action onRespawn = null)
	{
	yield return null;
	if (enemyController == null && m_spawnedInstance != null)
	{
		enemyController = m_spawnedInstance.GetComponentInChildren<EnemyController>(true);
		if (enemyController == null) enemyController = m_spawnedInstance.GetComponent<EnemyController>();
	}
	if (enemyController == null) yield break;
	if (enemyController.mySpawner == null) enemyController.mySpawner = this;
	enemyController.Respawn();
	if (enemyController.myAnim != null) enemyController.myAnim.ResetAnimations();
	if (enemyController.combat != null) enemyController.combat.ResetCombat();
	if (enemyController.myStats != null) enemyController.myStats.ResetStatsOnSpawn();
	if (enemyController.myDetector != null) enemyController.myDetector.ResetDetectionLists();
	enemyController.Restart();
	if (onRespawn != null) onRespawn.Invoke();
	}

	private void ResetController()
	{
		if (m_spawnedInstance == null)
		{
			return;
		}
		enemyController = m_spawnedInstance.GetComponentInChildren<EnemyController>(true);
		if (enemyController == null)
		{
			enemyController = m_spawnedInstance.GetComponent<EnemyController>();
		}
		if (enemyController != null)
		{
			enemyController.Restart();
			var stats = enemyController.GetComponent<EnemyStats>();
			if (stats != null)
			{
				stats.ResetStatsOnSpawn();
			}
		}
		m_spawnedInstance.transform.position = transform.position;
		m_spawnedInstance.transform.rotation = transform.rotation;
	}

	object ISaveable.CaptureState()
	{
	if (respawn != null && respawn.CheckDefaultChanged()) return respawn;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is RespawnTimer restored) respawn = restored;
	CheckRespawn();
	}
}
