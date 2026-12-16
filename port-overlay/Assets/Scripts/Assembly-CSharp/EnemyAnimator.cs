using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDamageTimer_003Ed__92 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyAnimator _003C_003E4__this;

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
		public _003CDamageTimer_003Ed__92(int _003C_003E1__state)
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
	private sealed class _003CIdleAnimationTimer_003Ed__95 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyAnimator _003C_003E4__this;

		public float lookTimer;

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
		public _003CIdleAnimationTimer_003Ed__95(int _003C_003E1__state)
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

	public const int TAUNT_ARMOR_DEFAULT = 20;

	public const int POTION_ARMOR_DEFAULT = 40;

	public const int CAST_ARMOR_DEFAULT = 60;

	public const int ATTACK_ARMOR_DEFAULT = 130;

	public const int POWER_ARMOR_DEFAULT = 170;

	public const int STANDING_ARMOR_DEFAULT = 0;

	public const int STANDING_ARMOR_BIG_DEFAULT = 50;

	private const float locomotionAnimationSmoothTime = 0.1f;

	private EnemyController controller;

	private NavMeshAgent agent;

	public Animator animator;

	public GameObject modelOfAnimator;

	[Header("Combat Stance")]
	public bool enemyHasCombatStance;

	public bool weaponIsOut;

	public bool hasAlternateIdleLookAnim;

	[Header("Levelled Weapons. [0] = lvl1, [1] = lvl2 etc")]
	public GameObject[] meleeWpnsOut;

	public GameObject[] meleeWpnsOutExtra;

	public GameObject[] meleeWpnsHolstered;

	public GameObject[] rangedWpn;

	public GameObject[] spellBook;

	[Header("Spells. [0] = Green, [1] = Blue, [2] = Red")]
	public GameObject[] spellCastFX;

	[Header("Buffs. [0] = Heal, [1] = Buff")]
	public GameObject[] spellBuffFX;

	public ParticleSystem constantBuffFX;

	[Header("Other levelled accessories")]
	public GameObject[] level1_items;

	public GameObject[] level2_items;

	public GameObject[] level3_items;

	[Header("Gameobjects Active When Attacking")]
	public GameObject[] onWhenAttacking;

	public GameObject[] offWhenAttacking;

	[Header("Blocking")]
	public ParticleSystem blockEffect;

	[Header("Other Info")]
	public float onDamageFadeTimer;

	protected EnemyCombat combat;

	protected EnemyStats stats;

	private float combatLayerWeight;

	private float passiveLayerWeight;

	private float holsterLayerWeight;

	[HideInInspector]
	public bool isHolstering;

	private float holsterStopTimer;

	private bool hasBeenInitialized;

	private HeldObjectPivots pivots;

	private Transform potion;

	internal int helplessnessCounter;

	public int hyperArmor;

	private const bool DAMAGE_FLASH_ENABLED = true;

	[Header("Damage Flash")]
	public Color damageFlashColor;

	public float damageFlashDecayTime;

	public float damageFlashIntensity;

	private Renderer[] enemyRenderers;

	private Color[] baseTexColors;

	private float damageFlashStrength;

	// Порт (batch51): минимальный аниматор врага. Имена animator-параметров проверяем
	// по списку параметров клипа (AI-враги без нужного параметра не спамят варнингами).
	private readonly System.Collections.Generic.HashSet<string> m_animParams = new System.Collections.Generic.HashSet<string>();

	private bool AnimHas(string param)
	{
		if (animator == null || string.IsNullOrEmpty(param))
		{
			return false;
		}
		if (m_animParams.Count == 0)
		{
			foreach (var p in animator.parameters)
			{
				m_animParams.Add(p.name);
			}
		}
		return m_animParams.Contains(param);
	}

	private void AnimTrigger(string param)
	{
		if (AnimHas(param))
		{
			animator.SetTrigger(param);
		}
	}

	private void AnimBool(string param, bool value)
	{
		if (AnimHas(param))
		{
			animator.SetBool(param, value);
		}
	}

	private void Awake()
	{
		controller = GetComponent<EnemyController>();
		agent = GetComponent<NavMeshAgent>();
		stats = GetComponent<EnemyStats>();
		combat = GetComponent<EnemyCombat>();
		pivots = GetComponent<HeldObjectPivots>();
		if (animator == null)
		{
			animator = GetComponentInChildren<Animator>(true);
		}
	}

	public void Wakeup()
	{
		// Оригинал (batch120): animator.SetTrigger("wakeup").
		if (animator != null)
		{
			animator.SetTrigger("wakeup");
		}
	}

	public void Initialize()
	{
		// Оригинал (batch120): если не init — GetComponent<EnemyController/NavMeshAgent>; animator из modelOfAnimator или GetComponentInChildren;
		// pivots с аниматора; combat/stats GetComponent; altLook bool если hasAlternateIdleLookAnim; SetupEquipment; helplessnessCounter=0; hasBeenInitialized=true.
		if (hasBeenInitialized)
		{
			return;
		}
		controller = GetComponent<EnemyController>();
		agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
		if (modelOfAnimator != null)
		{
			animator = modelOfAnimator.GetComponent<Animator>();
		}
		else
		{
			animator = GetComponentInChildren<Animator>();
		}
		if (animator != null)
		{
			pivots = animator.GetComponent<HeldObjectPivots>();
		}
		combat = GetComponent<EnemyCombat>();
		stats = GetComponent<EnemyStats>();
		if (hasAlternateIdleLookAnim && animator != null)
		{
			animator.SetBool("altLook", true);
		}
		SetupEquipment();
		helplessnessCounter = 0;
		hasBeenInitialized = true;
	}

	protected virtual void Update()
	{
		if (!hasBeenInitialized)
		{
			Initialize();
		}
		CalculateCombatStance();
		CalculateHolsterStance();
		if (animator != null && agent != null && AnimHas("Speed"))
		{
			float speed = agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;
			animator.SetFloat("Speed", speed, locomotionAnimationSmoothTime, Time.unscaledDeltaTime);
		}
		UpdateDamageFlash();
		if (isHolstering)
		{
			holsterStopTimer -= Time.unscaledDeltaTime;
			if (holsterStopTimer <= 0f)
			{
				CombatHolsterComplete();
			}
		}
	}

	private void SetupEquipment()
	{
		// Оригинал (batch120): melee==Melee_NeedsUnholster -> WeaponAway-ветка, иначе WeaponOut-ветка; ranged/spellBook по rangedAttacks;
		// level1/2/3_items по EffectiveLevel спавнера (0->L1, 1->L2, 2->L3); ToggleAttackObjects(false).
		if (controller != null && controller.meleeAttacks == EnemyController.MeleeAttacks.Melee_NeedsUnholster)
		{
			controller.AIDebugMessage("Enemy Weapon AWAY");
			if (animator != null)
			{
				animator.SetBool("weaponOut", false);
			}
			weaponIsOut = false;
			ToggleEquipLevel(meleeWpnsOut, false);
			ToggleEquipLevel(meleeWpnsHolstered, true);
			ToggleMeleeExtraGfx(false);
		}
		else
		{
			if (controller != null)
			{
				controller.AIDebugMessage("Enemy Weapon OUT");
			}
			if (animator != null)
			{
				animator.logWarnings = false;
				animator.SetBool("weaponOut", true);
				weaponIsOut = true;
				animator.logWarnings = true;
			}
			if (controller == null || controller.meleeAttacks != EnemyController.MeleeAttacks.Melee_None)
			{
				ToggleEquipLevel(meleeWpnsOut, true);
				ToggleEquipLevel(meleeWpnsHolstered, false);
			}
			ToggleMeleeExtraGfx(true);
		}
		bool rangedOn = controller != null && controller.rangedAttacks == EnemyController.RangedAttacks.Ranged_Bow;
		bool spellOn = controller != null && controller.rangedAttacks == EnemyController.RangedAttacks.Ranged_Spell;
		ToggleEquipLevel(rangedWpn, rangedOn);
		ToggleEquipLevel(spellBook, spellOn);
		var level = controller != null && controller.mySpawner != null ? (int)controller.mySpawner.EffectiveLevel() : 0;
		ToggleArray(level1_items, level == 0);
		ToggleArray(level2_items, level == 1);
		ToggleArray(level3_items, level == 2);
		ToggleAttackObjects(false);
	}

	private void ToggleAccessories()
	{
		ToggleEquipLevel(level1_items, true);
		ToggleEquipLevel(level2_items, false);
		ToggleEquipLevel(level3_items, false);
	}

	public void ToggleAttackObjects(bool isActive)
	{
		ToggleArray(onWhenAttacking, isActive);
		ToggleArray(offWhenAttacking, !isActive);
	}

	private void ToggleArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null)
			{
				go.SetActive(isActive);
			}
		}
	}

	private void ToggleEquipLevel(GameObject[] arrayToToggle, bool isActive)
	{
		// Оригинал (batch120): null/empty -> return; выключить индексы 0,1,2; включить isActive на индексе по EffectiveLevel (1->1, 2->2, иначе 0).
		if (arrayToToggle == null || arrayToToggle.Length < 1)
		{
			return;
		}
		if (arrayToToggle.Length > 0 && arrayToToggle[0] != null)
		{
			arrayToToggle[0].SetActive(false);
		}
		if (arrayToToggle.Length > 1 && arrayToToggle[1] != null)
		{
			arrayToToggle[1].SetActive(false);
		}
		if (arrayToToggle.Length > 2 && arrayToToggle[2] != null)
		{
			arrayToToggle[2].SetActive(false);
		}
		int level = controller != null && controller.mySpawner != null ? (int)controller.mySpawner.EffectiveLevel() : 0;
		int idx = level == 1 ? 1 : (level == 2 ? 2 : 0);
		if (arrayToToggle.Length > idx && arrayToToggle[idx] != null)
		{
			arrayToToggle[idx].SetActive(isActive);
		}
	}

	public void ActivateSpellEffect(EnemyCombat.SpellType spell, GameObject[] array)
	{
		int idx = Mathf.Clamp((int)spell, 0, 2);
		ToggleSpellEffect(array, idx);
	}

	internal void ToggleSpellEffect(GameObject[] array, int arrayNum)
	{
		// Оригинал (batch120): i==arrayNum -> SetActive(true) + SpellEffect.StartEffect если есть; остальные SetActive(false).
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			var go = array[i];
			if (go == null)
			{
				continue;
			}
			if (i == arrayNum)
			{
				go.SetActive(true);
				var fx = go.GetComponent<SpellEffect>();
				if (fx != null)
				{
					fx.StartEffect();
				}
			}
			else
			{
				go.SetActive(false);
			}
		}
	}

	public void DeactivateAllArray(GameObject[] array)
	{
		ToggleArray(array, false);
	}

	public void ActivateBuffFX(bool isActive)
	{
		if (constantBuffFX != null)
		{
			if (isActive)
			{
				constantBuffFX.Play();
			}
			else
			{
				constantBuffFX.Stop();
			}
		}
	}

	private void CalculateCombatStance()
	{
		float target = enemyHasCombatStance && weaponIsOut ? 1f : 0f;
		combatLayerWeight = Mathf.MoveTowards(combatLayerWeight, target, Time.unscaledDeltaTime * 3f);
		if (animator != null && animator.layerCount > 1)
		{
			animator.SetLayerWeight(1, combatLayerWeight);
		}
		AnimBool("CombatStance", target > 0.5f);
	}

	private void CalculateHolsterStance()
	{
		float target = !weaponIsOut ? 1f : 0f;
		holsterLayerWeight = Mathf.MoveTowards(holsterLayerWeight, target, Time.unscaledDeltaTime * 3f);
		passiveLayerWeight = 1f - combatLayerWeight;
	}

	internal void CombatHolster()
	{
		// Оригинал (batch120): пустой метод.
	}

	internal void CombatHolsterComplete()
	{
		// Оригинал (batch120): пустой метод.
	}

	internal void WeaponAway()
	{
		// Оригинал (batch120): AIDebugMessage AWAY; SetBool weaponOut false; weaponIsOut=false; equip toggles; ToggleMeleeExtraGfx(false).
		if (controller != null)
		{
			controller.AIDebugMessage("Enemy Weapon AWAY");
		}
		if (animator != null)
		{
			animator.SetBool("weaponOut", false);
		}
		weaponIsOut = false;
		ToggleEquipLevel(meleeWpnsOut, false);
		ToggleEquipLevel(meleeWpnsHolstered, true);
		ToggleMeleeExtraGfx(false);
	}

	internal void WeaponOut()
	{
		// Оригинал (batch120): AIDebugMessage OUT; logWarnings off/on вокруг SetBool weaponOut=true; weaponIsOut=true;
		// melee!=None: equip toggles; ToggleMeleeExtraGfx(true).
		if (controller != null)
		{
			controller.AIDebugMessage("Enemy Weapon OUT");
		}
		if (animator != null)
		{
			animator.logWarnings = false;
			animator.SetBool("weaponOut", true);
			weaponIsOut = true;
			animator.logWarnings = true;
		}
		if (controller == null || controller.meleeAttacks != EnemyController.MeleeAttacks.Melee_None)
		{
			ToggleEquipLevel(meleeWpnsOut, true);
			ToggleEquipLevel(meleeWpnsHolstered, false);
		}
		ToggleMeleeExtraGfx(true);
	}

	private void ToggleMeleeExtraGfx(bool isActive)
	{
		ToggleArray(meleeWpnsOutExtra, isActive);
	}

	internal void HolsterComplete()
	{
		isHolstering = false;
		WeaponAway();
	}

	public void AttackWeaponOutCheck()
	{
		// Оригинал (batch120): если melee==NeedsUnholster && weaponIsOut && animator.GetBool("weaponOut") — return; иначе SetBool("weaponOut", true).
		if (controller != null && controller.meleeAttacks == EnemyController.MeleeAttacks.Melee_NeedsUnholster && weaponIsOut && animator != null && animator.GetBool("weaponOut"))
		{
			return;
		}
		if (animator != null)
		{
			animator.SetBool("weaponOut", true);
		}
	}

	internal void ActivateHolsterAnim()
	{
		// Оригинал (batch120): если уже holstering — return; SetHelpless(true); AIDebugMessage; trigger "activateHolster"; isHolstering=true.
		if (isHolstering)
		{
			return;
		}
		SetHelpless(true);
		if (controller != null)
		{
			controller.AIDebugMessage("Activating Holster Anim.");
		}
		AnimTrigger("activateHolster");
		isHolstering = true;
	}

	public void ResetAnimations()
	{
		// Оригинал (batch120): animator null -> LogError "[ENEMY NULL]: {name} is ResettingAnimations() but animator is null";
		// иначе Play("Locomotion"), SetBool enemyIsHostile/idleLook false, spellCastFX/spellBuffFX off, isHolstering=false, SetupEquipment.
		if (animator == null)
		{
			UnityEngine.Debug.LogError("[ENEMY NULL]: " + gameObject.name + " is ResettingAnimations() but animator is null");
			return;
		}
		animator.Play("Locomotion", 0, 0f);
		animator.SetBool("enemyIsHostile", false);
		animator.SetBool("idleLook", false);
		ToggleArray(spellCastFX, false);
		ToggleArray(spellBuffFX, false);
		isHolstering = false;
		SetupEquipment();
	}

	public void OnReadySpell(EnemyCombat.SpellType spellType)
	{
		// Оригинал (batch120): если не умирает — trigger "spellStart"; combat.currentSpellType=spellType; isAimingRanged=true;
		// ToggleSpellEffect(spellCastFX, idx): Missile->2, Heal->0, Buff->1.
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger("spellStart");
		if (combat != null)
		{
			combat.currentSpellType = spellType;
			combat.isAimingRanged = true;
		}
		int idx = spellType == EnemyCombat.SpellType.Missile ? 2 : (spellType == EnemyCombat.SpellType.Heal ? 0 : 1);
		ToggleSpellEffect(spellCastFX, idx);
	}

	public void ActivateBuffEffect(EnemyCombat.SpellType spellType)
	{
		int idx = spellType == EnemyCombat.SpellType.Heal ? 0 : 1;
		if (spellBuffFX != null && spellBuffFX.Length > idx)
		{
			ToggleSpellEffect(spellBuffFX, idx);
		}
		ActivateBuffFX(true);
	}

	public void OnReadyBow()
	{
		// Оригинал (batch120): если не умирает — trigger "rangedStart"; combat.isAimingRanged=true.
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger("rangedStart");
		if (combat != null)
		{
			combat.isAimingRanged = true;
		}
	}

	public void OnCancelRanged()
	{
		hyperArmor = STANDING_ARMOR_DEFAULT;
		AnimTrigger("CancelRanged");
		DeactivateAllArray(spellCastFX);
		DeactivateAllArray(spellBuffFX);
	}

	public void OnFireSpell()
	{
		AnimTrigger("FireSpell");
	}

	public void OnFireBow()
	{
		AnimTrigger("FireBow");
	}

	private bool AnimTargetAlive()
	{
		// Оригинал (batch120): controller.myStats != null && !enemyIsDying (все On*-методы так построены).
		return controller != null && controller.myStats != null && !controller.myStats.enemyIsDying;
	}

	public void OnAttack()
	{
		// Оригинал (batch120): если не умирает — combat.isBlocking ? trigger "blockingAttack" : trigger "attack".
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger(combat != null && combat.isBlocking ? "blockingAttack" : "attack");
	}

	public void OnDrinkPotion()
	{
		hyperArmor = POTION_ARMOR_DEFAULT;
		AnimTrigger("DrinkPotion");
	}

	public void OnAttackTwo()
	{
		// Оригинал (batch120): если не умирает — trigger "attack2".
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger("attack2");
	}

	public void OnAttackStrong()
	{
		// Оригинал (batch120): если не умирает — trigger "attackStrong".
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger("attackStrong");
	}

	public void OnAttackTaunt()
	{
		// Оригинал (batch120): если не умирает — trigger "taunt".
		if (!AnimTargetAlive() || animator == null)
		{
			return;
		}
		animator.SetTrigger("taunt");
	}

	public void OnDamage()
	{
	if (controller.myStats.enemyIsDying) return;
	animator.SetTrigger("takeDamage");
	animator.SetLayerWeight(1, 1f);
	if (controller.IsBlocking()) blockEffect.Play();
	StartCoroutine(DamageTimer());
	damageFlashStrength = 1f;
	}

	internal void ActivateParry()
	{
		AnimTrigger("Parry");
		if (blockEffect != null)
		{
			blockEffect.Play();
		}
	}

	internal void Stagger()
	{
		AnimTrigger("Stagger");
	}

	public void SetBlocking(bool value)
	{
		AnimBool("Blocking", value);
		if (blockEffect != null)
		{
			if (value)
			{
				blockEffect.Play();
			}
			else
			{
				blockEffect.Stop();
			}
		}
	}

	public void GuardBreak()
	{
		SetBlocking(false);
		AnimTrigger("GuardBreak");
	}

	public bool IsHelpless()
	{
		return helplessnessCounter > 0;
	}

	public void SetHelpless(bool v)
	{
		// Оригинал (batch120): Debug.Log("{name} becomes {v} helpless"); counter = max(0, counter + (v?1:-1)).
		if (controller != null)
		{
			UnityEngine.Debug.Log(string.Format("{0} becomes {1} helpless", controller.gameObject.name, v));
		}
		helplessnessCounter = Mathf.Max(0, helplessnessCounter + (v ? 1 : -1));
	}

	public void OnDeath()
	{
		AnimTrigger("Death");
		ToggleAttackObjects(false);
		hyperArmor = 0;
		if (agent != null)
		{
			agent.ResetPath();
		}
	}

	[IteratorStateMachine(typeof(_003CDamageTimer_003Ed__92))]
	private IEnumerator DamageTimer()
	{
	yield return new UnityEngine.WaitForSeconds(onDamageFadeTimer);
	if (controller != null && controller.myStats != null && !controller.myStats.enemyIsDying)
	{
		animator.SetLayerWeight(1, 0f);
	}
	}

	private void UpdateDamageFlash()
	{
		if (!DAMAGE_FLASH_ENABLED || enemyRenderers == null || baseTexColors == null)
		{
			return;
		}
		if (damageFlashStrength <= 0f)
		{
			return;
		}
		float decay = damageFlashDecayTime > 0f ? damageFlashDecayTime : 0.25f;
		damageFlashStrength = Mathf.Max(0f, damageFlashStrength - Time.unscaledDeltaTime / decay);
		var block = new MaterialPropertyBlock();
		for (int i = 0; i < enemyRenderers.Length && i < baseTexColors.Length; i++)
		{
			var rend = enemyRenderers[i];
			if (rend == null)
			{
				continue;
			}
			rend.GetPropertyBlock(block);
			Color flash = damageFlashColor == default(Color) ? Color.white : damageFlashColor;
			block.SetColor("_Color", Color.Lerp(baseTexColors[i], flash, Mathf.Clamp01(damageFlashStrength)));
			rend.SetPropertyBlock(block);
		}
		if (damageFlashStrength <= 0f)
		{
			foreach (var rend in enemyRenderers)
			{
				if (rend != null)
				{
					rend.SetPropertyBlock(null);
				}
			}
		}
	}

	public void OnIdleEnter(float lookTimer)
	{
	StopAllCoroutines();
	if (lookTimer > 0f) StartCoroutine(IdleAnimationTimer(lookTimer));
	animator.SetLayerWeight(1, 0f);
	}

	[IteratorStateMachine(typeof(_003CIdleAnimationTimer_003Ed__95))]
	private IEnumerator IdleAnimationTimer(float lookTimer)
	{
	animator.SetBool("idleLook", false);
	yield return new UnityEngine.WaitForSeconds(lookTimer);
	animator.SetBool("idleLook", true);
	}
}
