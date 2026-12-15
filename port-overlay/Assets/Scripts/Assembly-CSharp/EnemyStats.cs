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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
		controller = GetComponent<EnemyController>();
		animator = GetComponent<EnemyAnimator>();
		CalculateLevelledStats();
	}

	private void Update()
	{
		// Оригинал: при timeScale==0 или полной стамине — пропуск; иначе реген (см. CalculateStaminaRegen).
		if (Time.timeScale == 0f) return;
		if (currentStamina >= maxStamina) return;
		CalculateStaminaRegen();
	}

	private void OnEnable()
	{
		StopAllCoroutines();
		StartCoroutine(FadeMaterialAlpha(1f, 1f));
		InvokeRepeating("CaluclateBuffs", 1f, 1f);
	}

	private void OnDisable()
	{
		CancelInvoke("CaluclateBuffs");
	}

	public void ResetStatsOnSpawn()
	{
		m_currentHealth = maxHealth;
		currentPotions = maxPotions;
		enemyIsDying = false;
		isPoisoned = 0;
		isBurned = 0;
		isCharmed = 0;
		currentStamina = maxStamina;
		buffJustChanged = false;
	}

	private void CalculateLevelledStats()
	{
		maxHealth = (int)LevelMultiplier((float)maxHealth, 1.12f, 1.2f);
		enemyDamage = (int)LevelMultiplier((float)enemyDamage, 1.12f, 1.2f);
		enemyDefense = (int)LevelMultiplier((float)enemyDefense, 1.12f, 1.2f);
		float regen = stamRegenPerSec;
		int lvl = (controller != null && controller.mySpawner != null) ? (int)controller.mySpawner.EffectiveLevel() : 0;
		if (lvl == 1) regen *= 1.2f;
		else if (lvl == 2) regen *= 1.4f;
		stamRegenPerSec = regen;
		maxStamina = (int)LevelMultiplier((float)maxStamina, 1.2f, 1.4f);
		charmPowerRequired = (int)LevelMultiplier((float)charmPowerRequired, 1.2f, 1.4f);
		var dm = DelusionManager.Instance;
		if (dm != null && dm.CheckHardMode() && controller != null && !controller.excludeFromHardMode)
	{
			maxHealth = (int)Math.Round(maxHealth * 1.5f);
			enemyDamage = (int)Math.Round(enemyDamage * 1.5f);
		}
		m_currentHealth = maxHealth;
		currentPotions = maxPotions;
		defaultDamage = enemyDamage;
		defaultDefense = enemyDefense;
		defaultMaxHealth = maxHealth;
		currentStamina = maxStamina;
	}

	public float LevelMultiplier(float num, float mult2, float mult3)
	{
		if (controller == null || controller.mySpawner == null) return num;
		int lvl = (int)controller.mySpawner.EffectiveLevel();
		if (lvl == 1) num *= mult2;
		else if (lvl == 2) num *= mult3;
		return num;
	}

	public int LevelMultiplier(int num, float mult2, float mult3)
	{
		float result = num;
		if (controller != null && controller.mySpawner != null)
	{
			int lvl = (int)controller.mySpawner.EffectiveLevel();
			if (lvl == 1) result = num * mult2;
			else if (lvl == 2) result = num * mult3;
		}
		return (int)Math.Round((double)result);
	}

	private void CalculateStaminaRegen()
	{
		if (currentStamina >= maxStamina) return;
		float regen = Time.deltaTime * stamRegenPerSec;
		if (controller != null && controller.combat != null && controller.combat.isBlocking) regen *= stamRegenBlockMultiplier;
		currentStamina = Mathf.Clamp(currentStamina + regen, 0f, maxStamina);
	}

	private void CalculatePoisonPerSec(int timer)
	{
		poisonPerSec = (int)Math.Round(maxHealth / 50f);
	}

	private void CalculateBurnPerSec()
	{
		burnPerSec = (int)Math.Round(maxHealth / 30f);
	}

	private void CaluclateBuffs()
	{
		var gui = DelusionGUI.Instance;
		if (isPoisoned > 0)
	{
			EnemyTakesBuffDamage(poisonPerSec);
			int tt = isPoisoned - 1;
			if (tt < 0) { isPoisoned = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); }
			else if (tt > 50) isPoisoned = 50;
			else { isPoisoned = tt; if (tt == 0) { isPoisoned = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); } }
		}
		if (isBurned > 0)
	{
			EnemyTakesBuffDamage(burnPerSec);
			int tt = isBurned - 1;
			if (tt < 0) { isBurned = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); }
			else if (tt > 50) isBurned = 50;
			else { isBurned = tt; if (tt == 0) { isBurned = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); } }
		}
		if (isSlowed > 0)
	{
			int tt = isSlowed - 1;
			if (tt < 0) { isSlowed = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); }
			else if (tt > 50) isSlowed = 50;
			else { isSlowed = tt; if (tt == 0) { isSlowed = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); } }
		}
		if (isCharmed > 0)
	{
			int tt = isCharmed - 1;
			if (tt < 0) { isCharmed = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); RecoverCharmed(); }
			else if (tt > 120) isCharmed = 120;
			else { isCharmed = tt; if (tt == 0) { isCharmed = 0; if (gui != null) gui.DisplayEnemyHealth_BuffRecover(this); RecoverCharmed(); } }
		}
		if (isBuffed > 0)
	{
			int tt = isBuffed - 1;
			if (tt < 0) tt = 0;
			else if (tt > 120) tt = 120;
			isBuffed = tt;
			if (!buffJustChanged)
	{
				enemyDefense = (int)(defaultDefense * 1.3f);
				enemyDamage = (int)(defaultDamage * 1.5f);
				if (animator != null) animator.ActivateBuffFX(true);
			}
			buffJustChanged = false;
		}
		else if (!buffJustChanged)
	{
			enemyDefense = defaultDefense;
			enemyDamage = defaultDamage;
			if (animator != null) animator.ActivateBuffFX(false);
			buffJustChanged = true;
		}
	}

	private void BuffCombatantStats(bool isActive)
	{
		if (buffJustChanged) return;
		if (isActive)
	{
			enemyDefense = (int)(defaultDefense * 1.3f);
			enemyDamage = (int)(defaultDamage * 1.5f);
		}
		else
	{
			enemyDefense = defaultDefense;
			enemyDamage = defaultDamage;
		}
		if (animator != null) animator.ActivateBuffFX(isActive);
		buffJustChanged = true;
	}

	public float ReturnHalfStamina()
	{
		return maxStamina * 0.5f;
	}

	public float ReturnMostOfStamina()
	{
		return maxStamina * 0.75f;
	}

	public bool CheckEnoughStamina(float staminaCost)
	{
		return currentStamina > staminaCost;
	}

	public bool TryReduceStamina(float staminaCost)
	{
		if (!(currentStamina > staminaCost)) return false;
		float result = currentStamina - staminaCost;
		if (0f > result) currentStamina = 0f;
		else if (result > maxStamina) currentStamina = maxStamina;
		else currentStamina = result;
		return true;
	}

	private void ReduceStamina(float amount)
	{
		currentStamina = Mathf.Clamp(currentStamina - amount, 0f, maxStamina);
	}

	public void IncreaseStamina(float amount)
	{
		currentStamina = Mathf.Clamp(currentStamina + amount, 0f, maxStamina);
	}

	public bool CanTakeDamage()
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return false;
		return !enemyIsDying;
	}

	public void ApplyPoison(int timer)
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return;
		if (enemyIsDying) return;
		if (isPoisoned > 0) return;
		UnityEngine.Debug.Log("ENEMY DEBUFF: POISON. Timer value:" + timer);
		poisonPerSec = (int)Math.Round(maxHealth / 50f);
		isPoisoned = timer;
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth(this);
	}

	public void ApplyCharm(int power)
	{
		var note = DelusionNote.Instance;
		if (note != null) note.SetCharmInt(charmPowerRequired - 1);
		if (power >= charmPowerRequired)
	{
			int timer = (int)Math.Round((power - charmPowerRequired) * 0.2f + 15f);
			GetCharmed(timer, false);
		}
		else if (power >= charmPowerRequired - 25)
	{
			float chance = Mathf.Clamp01((power - charmPowerRequired - 25) / 25f);
			float roll = UnityEngine.Random.value * 0.7f + 0.3f;
			if (chance > roll) GetCharmed(15, true);
			else if (note != null) note.StartEnticeNote(false, false);
		}
		else
	{
			if (note != null) note.StartEnticeNote(false, true);
		}
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth(this);
	}

	private void GetCharmed(int timer, bool lucky)
	{
		int effTimer = timer;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("hypnoticBrooch")) effTimer = timer * 2;
		if (buffs != null && buffs.CheckItemBuffs("enticeAmp") && isBuffed <= 0)
	{
			UnityEngine.Debug.Log("ENEMY BUFF");
			isBuffed = effTimer;
		}
		isCharmed = effTimer;
		var spell = DelusionPlayerSpell.Instance;
		if (spell != null) spell.CharmEnemy(controller);
		var note = DelusionNote.Instance;
		if (note != null) note.StartEnticeNote(true, true);
		var sm = GetComponent<SummonMonitor>();
		if (sm != null)
	{
			sm.summonName = "Enticed";
			sm.idPrefix = "entice";
			sm.isCharm = true;
			sm.charmMax = effTimer;
			sm.Initialize();
		}
	}

	public void RecoverCharmed()
	{
		var sm = GetComponent<SummonMonitor>();
		if (sm != null) Destroy(sm);
	}

	public void ApplySlow(float multiplier)
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return;
		if (enemyIsDying) return;
		if (isSlowed > 0) return;
		isSlowed = 6;
		speedMultiplier = Mathf.Clamp(multiplier, 0.3f, 0.6f);
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth(this);
	}

	public void ApplyBurn(int timer)
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return;
		if (enemyIsDying) return;
		if (isBurned > 0) return;
		burnPerSec = (int)Math.Round(maxHealth / 30f);
		isBurned = timer;
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth(this);
	}

	public void ApplyBuff(int timer)
	{
		if (isBuffed <= 0)
	{
			UnityEngine.Debug.Log("ENEMY BUFF");
			isBuffed = timer;
		}
	}

	public void ApplyHeal(int amount)
	{
		int newHp = m_currentHealth + amount;
		if (newHp < 1) newHp = 1;
		else if (newHp > maxHealth) newHp = maxHealth;
		m_currentHealth = newHp;
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth_BuffDamage(this);
		UnityEngine.Debug.Log(transform.name + " takes " + amount + " HEALING");
	}

	public void EnemyTakesBuffDamage(int damage)
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return;
		if (enemyIsDying) return;
		UnityEngine.Debug.Log("enemy takes buff damage");
		m_currentHealth -= damage;
		UnityEngine.Debug.Log(transform.name + " takes " + damage + " BUFF damage.");
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DisplayEnemyHealth_BuffDamage(this);
		if (m_currentHealth <= 0)
	{
			Die(false);
			if (controller != null && controller.onDeath != null) controller.onDeath.Invoke(controller, false);
		}
	}

	private void CheckHighArmour(int damage, int modifiedDamage)
	{
		relativeArmourHigh = damage != 0 && modifiedDamage / (float)damage < 0.6f;
	}

	private bool CheckAttackBlocked(bool isPlayer, EnemyController aggressor)
	{
		Transform targetTransform;
		if (isPlayer)
	{
			var dm = DelusionManager.Instance;
			if (dm == null) return false;
			var playerGo = dm.GetPlayer(true);
			if (playerGo == null) return false;
			targetTransform = playerGo.transform;
		}
		else
	{
			if (aggressor == null) return false;
			targetTransform = aggressor.transform;
		}
		Vector3 toTarget = targetTransform.position - transform.position;
		toTarget.y = 0f;
		float angle = Vector3.Angle(transform.forward, toTarget);
		return angle < blockingAngle;
	}

	public bool EnemyTakesDamage(int damage, float piercing, bool displayUI, bool isPlayer, EnemyController agressorController, int staggerLevel = 0)
	{
		if (controller != null && controller.hostileType == EnemyController.HostileType.CannotFight) return false;
		if (enemyIsDying) return false;
		if (isPlayer)
	{
			UnityEngine.Debug.Log("[PLAYER HIT] - Enemy has been hit by the player:" + (agressorController != null ? agressorController.name : name));
			if (damage > 0 && isCharmed > 0)
	{
				isCharmed -= 10;
				if (isCharmed <= 0) RecoverCharmed();
			}
			var ds = DelusionStats.Instance;
			if (ds != null) damage = ds.SyphonRingDamageMod(damage);
		}
		if (damage > 0 && particleBlood != null)
	{
			Instantiate(particleBlood, transform.position, Quaternion.identity);
		}
		float hyperArmorValue = animator != null ? animator.hyperArmor : 0f;
		float effectiveHyperArmor = (hyperArmorValue == 0f ? baseHyperArmor : hyperArmorValue) * hyperArmorMultiplier;
		UnityEngine.Debug.Log(string.Format("hyper armor: {0} vs {1}", effectiveHyperArmor, damage));
		bool blockHandled = false;
		if (controller != null && controller.combat != null && controller.combat.isBlocking)
	{
			if (CheckAttackBlocked(isPlayer, agressorController))
	{
				blockHandled = true;
				UnityEngine.Debug.Log("blocked");
				damage = (int)((1f - damageReductionOnBlock) * damage);
				float stamLoss = damage * 0.015f * staminaDamageOnBlock;
				float remaining = Mathf.Clamp(currentStamina - stamLoss, 0f, maxStamina);
				currentStamina = remaining;
				if (remaining <= 0f)
	{
					if (animator != null) animator.GuardBreak();
					controller.combat.isPerformingAction = false;
					controller.combat.isBlocking = false;
					controller.Stop();
				}
			}
		}
		if (!blockHandled && damage > effectiveHyperArmor && animator != null)
	{
			animator.Stagger();
		}
		if (controller != null && controller.combatMode != EnemyController.CombatModes.InCombat)
	{
			var weapons = DelusionPlayerWeapons.Instance;
			if (weapons != null && isPlayer == weapons.CheckDaggerEquipped()) damage = damage + damage;
		}
		m_currentHealth -= damage;
		if (isPlayer)
	{
			var note2 = DelusionNote.Instance;
			if (note2 != null) note2.ConsoleLine("[PLAYER ATTACK:] " + damage);
		}
		if (damage > 0)
	{
			if (isPlayer)
	{
				if (controller != null && controller.myDetector != null) controller.myDetector.ForceHostileToPlayer();
				var dm = DelusionManager.Instance;
				if (dm != null && controller != null)
	{
					var pgo = dm.GetPlayer(false);
					if (pgo != null)
	{
						var pa = pgo.GetComponent<PlayerAgent>();
						if (pa != null) controller.NotifyAgent(pa, 0, 1f);
					}
				}
			}
			else if (agressorController != null)
	{
				if (controller != null && controller.myDetector != null) controller.myDetector.ForceHostileToAggressor(agressorController);
				if (controller != null) controller.NotifyAgent(agressorController, 0, 1f);
			}
		}
		if (controller != null && controller.hostileType == EnemyController.HostileType.Passive)
	{
			if (controller.myAudio != null) controller.myAudio.EnemyAudioAlert();
			controller.CombatMode(EnemyController.CombatModes.InCombat);
			controller.ChangeHostileType(EnemyController.HostileType.Aggressive);
		}
		if (m_currentHealth > 0)
	{
			if (damage != 0 && animator != null) animator.OnDamage();
		}
		else
	{
			Die(isPlayer);
			if (controller != null && controller.onDeath != null) controller.onDeath.Invoke(agressorController, false);
			if (agressorController != null && agressorController.onKill != null) agressorController.onKill.Invoke();
		}
		if (displayUI)
	{
			var gui = DelusionGUI.Instance;
			if (gui != null) gui.DisplayEnemyHealth(this);
		}
		return true;
	}

	public virtual void Die(bool killedByPlayer)
	{
		if (enemyIsDying) return;
		if (animator != null) animator.OnDeath();
		if (controller != null && controller.myAudio != null) controller.myAudio.EnemyAudioDie();
		UnityEngine.Debug.Log(name + "died. Killed by player: " + killedByPlayer.ToString());
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine(name + "died. Killed by player: " + killedByPlayer.ToString());
		enemyIsDying = true;
		if (killedByPlayer)
	{
			wasKilledByPlayer = true;
			// Порт (batch68): счётчик убийств игрока; в декодированном Die отсутствует, сохранён для DelusionBooks.
			var killSave = DelusionSave.Instance;
			if (killSave != null && killSave.Facts != null)
	{
				int kills;
				killSave.Facts.GetFact("playerKills", out kills);
				killSave.Facts.SetFact("playerKills", kills + 1);
			}
			if (controller != null && controller.deathGivesReputation)
	{
				var regions = DelusionRegions.Instance;
				if (regions != null)
	{
					regions.ChangeFactionAllegiance(controller.myFaction, -1);
					if (controller.enemyFactions != null)
	{
						foreach (var f in controller.enemyFactions) regions.ChangeFactionAllegiance(f, 1);
					}
				}
			}
		}
		// Порт: в оригинале StartDeath стартует по анимационному событию смерти; здесь запускаем напрямую.
		StartDeath();
	}

	public void StartDeath()
	{
		StartCoroutine(FadeMaterialAlpha(0f, deathDur));
		StartCoroutine(DeathTimer());
	}

	private IEnumerator DeathTimer()
	{
		yield return new WaitForSeconds(0.08333334f);
		if (enemyIsDying && controller != null) controller.OnDeath(wasKilledByPlayer);
	}

	private IEnumerator FadeMaterialAlpha(float aValue, float aTime)
	{
		SkinnedMeshRenderer[] children = GetComponentsInChildren<SkinnedMeshRenderer>();
		float tt = 0f;
		while (true)
	{
			tt += Time.deltaTime / aTime;
			if (tt > 1f)
	{
				if (enemyIsDying && controller != null) controller.OnDeath(wasKilledByPlayer);
				yield break;
			}
			float ct = Mathf.Clamp01(tt);
			foreach (var rend in children)
	{
				if (rend == null) continue;
				Material mat = rend.material;
				if (mat == null) continue;
				Color col = mat.color;
				float newA = col.a + (aValue - col.a) * ct;
				mat.color = new Color(1f, 1f, 1f, newA);
			}
			yield return null;
		}
	}
}
