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
		spawnerActive = true;
		QuestObjectRef = GetComponent<QuestObject>();
	}

	private bool m_deathSubscribed;

	private void SubscribePlayerDeath(bool on)
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions == null || on == m_deathSubscribed || (on && !respawnsOnPlayerDeath)) return;
		if (on) actions.OnPlayerDeath += PlayerDied;
		else actions.OnPlayerDeath -= PlayerDied;
		m_deathSubscribed = on;
	}

	private void Start()
	{
		var dm = DelusionManager.Instance;
		bool hard = dm != null && dm.CheckHardMode();
		// ISIL: враги только для Hard Mode на обычной сложности выключаются.
		if (difficultyMode == DifficultyMode.HardMode && dm != null && !hard)
		{
			if (respawn != null) respawn.ToggleActivate(false);
			if (enemyObject != null) enemyObject.SetActive(false);
			return;
		}
		if (hard) maxDaysUntilRespawn = Mathf.Min(maxDaysUntilRespawn, 1);
		if (respawn == null) respawn = new RespawnTimer();
		if (enemyLoot != null && enemyLoot.rareDropScalesWithLevel)
		{
			// ISIL: шанс редкого дропа по уровню врага. Множитель Hard Mode из дампа не читается.
			enemyLoot.rareDropChance = myLevel == EnemyController.CombatantLevel.Level_3 ? 0.5f
				: myLevel == EnemyController.CombatantLevel.Level_2 ? 0.25f : 0f;
		}
		hasBeenInitialized = true;
		SubscribeDayNight();
		SubscribePlayerDeath(true);
		if (enemyObject != null && m_spawnedInstance == null && enemyObject.activeInHierarchy)
		{
			m_spawnedInstance = enemyObject;
			ResetController();
		}
	}

	private void OnEnable()
	{
		SubscribeDayNight();
		if (hasBeenInitialized) SubscribePlayerDeath(true);
	}

	private void OnDisable()
	{
		UnsubscribeDayNight();
		SubscribePlayerDeath(false);
	}

	public void ActivateSpawner(bool isActive)
	{
		spawnerActive = isActive;
		if (!isActive)
		{
			// ISIL: просто прячет врага, не помечая его убитым.
			if (m_spawnedInstance != null) m_spawnedInstance.SetActive(false);
			else if (enemyObject != null) enemyObject.SetActive(false);
			return;
		}
		if (respawn == null) respawn = new RespawnTimer();
		if (respawn.IsActive())
		{
			RespawnEnemy(true);
		}
		else if (!canRespawn)
		{
			DisableEnemy();
		}
		else if (respawn.CheckIfDaysPassed(maxDaysUntilRespawn))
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
		// ISIL: живого не трогаем; убитый возрождается по сроку, невозрождающийся остаётся выключенным (и после загрузки).
		if (!spawnerActive || respawn == null || respawn.IsActive())
		{
			return;
		}
		if (!canRespawn)
		{
			respawn.ToggleActivate(false);
			DisableEnemy();
		}
		else if (respawn.CheckIfDaysPassed(maxDaysUntilRespawn))
		{
			RespawnEnemy(false);
		}
		else
		{
			DisableEnemy();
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
	UnityEngine.Debug.Log("[EnemyKilled]: By player?: " + killedByPlayer.ToString());
	if (enemyLoot != null && !enemyLoot.dropsNothing)
	{
		UnityEngine.Debug.Log("time 2 spawn");
		bool hard = DelusionManager.Instance.CheckHardMode();
		GameObject[] commonArray = hard ? enemyLoot.lootDropItems_Common_Hard : enemyLoot.lootDropItems_Common;
		GameObject[] rareArray = hard ? enemyLoot.lootDropItems_Rare_Hard : enemyLoot.lootDropItems_Rare;
		if (enemyLoot.rareDropChance > 0f && rareArray != null && enemyLoot.rareDropChance > UnityEngine.Random.Range(0f, 1f))
		{
			enemyLoot.SpawnFromArray(rareArray);
		}
		else
		{
			enemyLoot.SpawnFromArray(commonArray);
		}
	}
	respawn.ToggleActivate(false);
	DisableEnemy();
	if (canRespawn) respawn.OverrideDaysUntilSpawn(maxDaysUntilRespawn);
	if (QuestObjectRef != null) QuestObjectRef.CallKilled();
	if (simpleTaskTrig != null) simpleTaskTrig.ActivateTask();
	if (killedByPlayer) StoreKillData();
	if (savesKillData && !string.IsNullOrEmpty(optionalEnemyID))
	{
		DelusionSave.Instance.Facts.SetFact(optionalEnemyID + "Killed", true);
	}
	if (!string.IsNullOrEmpty(setNormalFact))
	{
		DelusionSave.Instance.Facts.SetFact(setNormalFact, setFactBool);
	}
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
		if (respawn != null) respawn.ToggleActivate(false);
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
	if (!savesKillData) return;
	if (DelusionSave.Instance == null) return;
	string enemyType = enemyController.myCombatantType.ToString();
	string faction = enemyController.myFaction.ToString();
	int total;
	DelusionSave.Instance.Facts.GetFact("totalPlayerKills", out total);
	int byType;
	DelusionSave.Instance.Facts.GetFact(enemyType + "Killed", out byType);
	int byFaction;
	DelusionSave.Instance.Facts.GetFact(faction + "Killed", out byFaction);
	total++;
	byType++;
	byFaction++;
	DelusionSave.Instance.Facts.SetFact("totalPlayerKills", total);
	DelusionSave.Instance.Facts.SetFact(enemyType + "Killed", byType);
	DelusionSave.Instance.Facts.SetFact(faction + "Killed", byFaction);
	}

	public void StoreKillEnemyID()
	{
	if (!savesKillData) return;
	if (string.IsNullOrEmpty(optionalEnemyID)) return;
	DelusionSave.Instance.Facts.SetFact(optionalEnemyID + "Killed", true);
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
