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
		AnimTrigger("Wakeup");
	}

	public void Initialize()
	{
		if (hasBeenInitialized)
		{
			return;
		}
		if (controller == null) controller = GetComponent<EnemyController>();
		if (agent == null) agent = GetComponent<NavMeshAgent>();
		if (stats == null) stats = GetComponent<EnemyStats>();
		if (combat == null) combat = GetComponent<EnemyCombat>();
		if (pivots == null) pivots = GetComponent<HeldObjectPivots>();
		if (animator == null) animator = GetComponentInChildren<Animator>(true);
		SetupEquipment();
		var renderRoot = modelOfAnimator != null ? modelOfAnimator : gameObject;
		enemyRenderers = renderRoot.GetComponentsInChildren<Renderer>(true);
		if (enemyRenderers != null && enemyRenderers.Length > 0)
		{
			baseTexColors = new Color[enemyRenderers.Length];
			for (int i = 0; i < enemyRenderers.Length; i++)
			{
				var mat = enemyRenderers[i] != null ? enemyRenderers[i].sharedMaterial : null;
				baseTexColors[i] = mat != null && mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
			}
		}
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
		ToggleEquipLevel(meleeWpnsOut, true);
		ToggleEquipLevel(meleeWpnsHolstered, false);
		ToggleAccessories();
		weaponIsOut = meleeWpnsOut != null && meleeWpnsOut.Length > 0;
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
		// Уровневое оружие: включаем только [0] (lvl1 в порту), остальные — выкл.
		if (arrayToToggle == null || arrayToToggle.Length == 0)
		{
			return;
		}
		for (int i = 0; i < arrayToToggle.Length; i++)
		{
			if (arrayToToggle[i] != null)
			{
				arrayToToggle[i].SetActive(isActive && i == 0);
			}
		}
	}

	public void ActivateSpellEffect(EnemyCombat.SpellType spell, GameObject[] array)
	{
		int idx = Mathf.Clamp((int)spell, 0, 2);
		ToggleSpellEffect(array, idx);
	}

	internal void ToggleSpellEffect(GameObject[] array, int arrayNum)
	{
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].SetActive(i == arrayNum);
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
		isHolstering = true;
		holsterStopTimer = 0.6f;
		AnimTrigger("Holster");
	}

	internal void CombatHolsterComplete()
	{
		isHolstering = false;
		HolsterComplete();
	}

	internal void WeaponAway()
	{
		weaponIsOut = false;
		ToggleEquipLevel(meleeWpnsOut, false);
		ToggleEquipLevel(meleeWpnsHolstered, true);
		AnimBool("WeaponOut", false);
	}

	internal void WeaponOut()
	{
		weaponIsOut = true;
		isHolstering = false;
		ToggleEquipLevel(meleeWpnsOut, true);
		ToggleEquipLevel(meleeWpnsHolstered, false);
		AnimBool("WeaponOut", true);
		AnimTrigger("WeaponOut");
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
		if (!weaponIsOut)
		{
			WeaponOut();
		}
	}

	internal void ActivateHolsterAnim()
	{
		AnimTrigger("Holster");
	}

	public void ResetAnimations()
	{
		hyperArmor = STANDING_ARMOR_DEFAULT;
		AnimBool("Blocking", false);
		AnimBool("WeaponOut", false);
		ToggleAttackObjects(false);
		DeactivateAllArray(spellCastFX);
		DeactivateAllArray(spellBuffFX);
		if (animator != null && AnimHas("Speed"))
		{
			animator.SetFloat("Speed", 0f);
		}
	}

	public void OnReadySpell(EnemyCombat.SpellType spellType)
	{
		hyperArmor = CAST_ARMOR_DEFAULT;
		AnimTrigger("ReadySpell");
		ActivateSpellEffect(spellType, spellCastFX);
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
		hyperArmor = CAST_ARMOR_DEFAULT;
		AnimTrigger("ReadyBow");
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

	public void OnAttack()
	{
		hyperArmor = ATTACK_ARMOR_DEFAULT;
		AnimTrigger("Attack");
	}

	public void OnDrinkPotion()
	{
		hyperArmor = POTION_ARMOR_DEFAULT;
		AnimTrigger("DrinkPotion");
	}

	public void OnAttackTwo()
	{
		hyperArmor = ATTACK_ARMOR_DEFAULT;
		AnimTrigger("Attack2");
	}

	public void OnAttackStrong()
	{
		hyperArmor = POWER_ARMOR_DEFAULT;
		AnimTrigger("AttackStrong");
	}

	public void OnAttackTaunt()
	{
		hyperArmor = TAUNT_ARMOR_DEFAULT;
		AnimTrigger("Taunt");
	}

	public void OnDamage()
	{
		AnimTrigger("Damage");
		if (DAMAGE_FLASH_ENABLED)
		{
			damageFlashStrength = damageFlashIntensity > 0f ? damageFlashIntensity : 1f;
		}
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
		helplessnessCounter = v ? Mathf.Max(1, helplessnessCounter + 1) : 0;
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
		return null;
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
		// IdleAnimationTimer — заглушка-итератор базы; смена idle-анимации по таймеру позже.
	}

	[IteratorStateMachine(typeof(_003CIdleAnimationTimer_003Ed__95))]
	private IEnumerator IdleAnimationTimer(float lookTimer)
	{
		return null;
	}
}
