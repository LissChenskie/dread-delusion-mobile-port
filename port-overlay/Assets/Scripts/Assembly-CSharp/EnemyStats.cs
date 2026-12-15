using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDeathTimer_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyStats _003C_003E4__this;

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
		public _003CDeathTimer_003Ed__80(int _003C_003E1__state)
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
	private sealed class _003CFadeMaterialAlpha_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyStats _003C_003E4__this;

		public float aValue;

		public float aTime;

		private SkinnedMeshRenderer[] _003Cchildren_003E5__2;

		private float _003Ct_003E5__3;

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
		public _003CFadeMaterialAlpha_003Ed__81(int _003C_003E1__state)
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

	[Header("Health. Most stats: Lvl2 112%, lvl3 120%")]
	public int maxHealth;

	private int defaultMaxHealth;

	[Header("Damage")]
	public int enemyDamage;

	private int defaultDamage;

	[Header("Defense")]
	public int enemyDefense;

	private int defaultDefense;

	[Header("Stamina")]
	public int maxStamina;

	public float currentStamina;

	public float stamRegenPerSec;

	public float attackStaminaCost;

	public float staminaDamageOnBlock;

	public float damageReductionOnBlock;

	public float stamRegenBlockMultiplier;

	public float blockingAngle;

	[Header("Poison (0.3 = 30% chance of poison")]
	public float chanceOfPoisonDecimal;

	public int poisonDuration;

	[Header("Charm")]
	public int charmPowerRequired;

	[Header("Debuffs")]
	public int isPoisoned;

	public int isSlowed;

	public int isBurned;

	public int isBuffed;

	public int isCharmed;

	[HideInInspector]
	public bool relativeArmourHigh;

	[HideInInspector]
	public int poisonPerSec;

	[HideInInspector]
	public int burnPerSec;

	[HideInInspector]
	public float speedMultiplier;

	private bool buffJustChanged;

	[Header("Potions")]
	public int maxPotions;

	public int currentPotions;

	[Header("Other")]
	public float healMultiplier;

	public float hyperArmorMultiplier;

	public float baseHyperArmor;

	public GameObject particleBlood;

	private int statInt;

	private const float deathDur = 0.25f;

	public bool enemyIsDying;

	private bool wasKilledByPlayer;

	private EnemyController controller;

	private EnemyAnimator animator;

	private string noteText;

	private Sprite noteSprite;

	// Порт (batch30): явный бэкинг вместо авто-свойства дампа.
	private int m_currentHealth;

	public int currentHealth
	{
		get { return m_currentHealth; }
		private set { m_currentHealth = value; }
	}

	private void Awake()
	{
		controller = GetComponent<EnemyController>();
		animator = GetComponent<EnemyAnimator>();
		if (maxHealth > 0)
		{
			m_currentHealth = maxHealth;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void ResetStatsOnSpawn()
	{
		m_currentHealth = maxHealth;
		enemyIsDying = false;
		wasKilledByPlayer = false;
	}

	private void CalculateLevelledStats()
	{
	}

	public float LevelMultiplier(float num, float mult2, float mult3)
	{
		return 0f;
	}

	public int LevelMultiplier(int num, float mult2, float mult3)
	{
		return 0;
	}

	private void CalculateStaminaRegen()
	{
	}

	private void CalculatePoisonPerSec(int timer)
	{
	}

	private void CalculateBurnPerSec()
	{
	}

	private void CaluclateBuffs()
	{
	}

	private void BuffCombatantStats(bool isActive)
	{
	}

	public float ReturnHalfStamina()
	{
		return 0f;
	}

	public float ReturnMostOfStamina()
	{
		return 0f;
	}

	public bool CheckEnoughStamina(float staminaCost)
	{
		return false;
	}

	public bool TryReduceStamina(float staminaCost)
	{
		return false;
	}

	private void ReduceStamina(float amount)
	{
	}

	public void IncreaseStamina(float amount)
	{
	}

	public bool CanTakeDamage()
	{
		return m_currentHealth > 0 && !enemyIsDying;
	}

	public void ApplyPoison(int timer)
	{
	}

	public void ApplyCharm(int power)
	{
	}

	private void GetCharmed(int timer, bool lucky)
	{
	}

	public void RecoverCharmed()
	{
	}

	public void ApplySlow(float multiplier)
	{
	}

	public void ApplyBurn(int timer)
	{
	}

	public void ApplyBuff(int timer)
	{
	}

	public void ApplyHeal(int amount)
	{
	}

	public void EnemyTakesBuffDamage(int damage)
	{
	}

	private void CheckHighArmour(int damage, int modifiedDamage)
	{
	}

	private bool CheckAttackBlocked(bool isPlayer, EnemyController aggressor)
	{
		return false;
	}

	public bool EnemyTakesDamage(int damage, float piercing, bool displayUI, bool isPlayer, EnemyController agressorController, int staggerLevel = 0)
	{
		if (!CanTakeDamage() || damage <= 0)
		{
			return false;
		}
		m_currentHealth -= damage;
		UnityEngine.Debug.Log($"[EnemyStats] '{name}' took {damage} (piercing={piercing}) hp={m_currentHealth}/{maxHealth} byPlayer={isPlayer}");
		if (m_currentHealth <= 0)
		{
			Die(isPlayer);
		}
		return true;
	}

	public virtual void Die(bool killedByPlayer)
	{
		// Batch72: звук смерти до отключения объекта в StartDeath.
		var enemyAudio = GetComponent<EnemyAudio>();
		if (enemyAudio != null)
		{
			enemyAudio.EnemyAudioDie();
		}
		enemyIsDying = true;
		wasKilledByPlayer = killedByPlayer;
		// Batch68: счётчик убийств игрока (DelusionBooks.SetKillFacts читает тот же факт).
		if (killedByPlayer)
		{
			var killSave = DelusionSave.Instance;
			if (killSave != null && killSave.Facts != null)
			{
				int kills;
				killSave.Facts.GetFact("playerKills", out kills);
				killSave.Facts.SetFact("playerKills", kills + 1);
			}
		}
		UnityEngine.Debug.Log($"[EnemyStats] '{name}' DIED killedByPlayer={killedByPlayer}");
		// Batch63: уведомить спавнер (лут/факты/респавн по дням).
		var spawner = GetComponentInParent<EnemySpawner>();
		if (spawner != null)
		{
			spawner.EnemyKilled(killedByPlayer);
		}
		StartDeath();
	}

	public void StartDeath()
	{
		// Минимально: выключаем коллайдеры и объект (анимация смерти — отдельный этап).
		foreach (var col in GetComponentsInChildren<Collider>(true))
		{
			col.enabled = false;
		}
		gameObject.SetActive(false);
	}

	[IteratorStateMachine(typeof(_003CDeathTimer_003Ed__80))]
	private IEnumerator DeathTimer()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFadeMaterialAlpha_003Ed__81))]
	private IEnumerator FadeMaterialAlpha(float aValue, float aTime)
	{
		return null;
	}
}
