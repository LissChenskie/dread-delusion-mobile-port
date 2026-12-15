using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
	public enum EnemyFleshType
	{
		flesh = 0,
		armour = 1,
		ethereal = 2,
		bone = 3
	}

	public enum RangedFireState
	{
		NotFiring = 0,
		Readying = 1,
		Fired = 2
	}

	public enum SpellType
	{
		Missile = 0,
		Heal = 1,
		Buff = 2
	}

	[CompilerGenerated]
	private sealed class _003CBowReleaseDelay_003Ed__46 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public EnemyCombat _003C_003E4__this;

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
		public _003CBowReleaseDelay_003Ed__46(int _003C_003E1__state)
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
	private sealed class _003CSpellReleaseDelay_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public EnemyCombat _003C_003E4__this;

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
		public _003CSpellReleaseDelay_003Ed__51(int _003C_003E1__state)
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

	public bool hasDiffClipForAtk2;

	public GameObject weaponClip;

	public GameObject weaponAttack2Clip;

	private EnemyWpnCollider wpnScript;

	private EnemyWpnCollider wpnScriptAttack2;

	public EnemyFleshType enemyFleshType;

	public CombatantRangedPool rangedPool;

	[Header("Attack Variables")]
	public bool stopsToAttack;

	internal bool hasComboAttack;

	[HideInInspector]
	public bool hasStrongAttack;

	public int viewLayerMask;

	[Header("Attack Range")]
	[Tooltip("The AI will perform a melee attack when the player is this close; the actual attack range is dictated by hitboxes, not by this.")]
	public float attackRange;

	[Tooltip("The AI will perform a melee attack when the player is within this angle; the actual attack sweep is dictated by hitboxes, not by this.")]
	public float attackSpread;

	[Tooltip("The AI will fire a projectile when the player is within this angle")]
	public float rangedSpread;

	[Header("Attack Data")]
	public bool _isPerformingAction;

	internal bool justTaunted;

	public bool isBlocking;

	public bool isAimingRanged;

	internal bool hasBeenInitialized;

	public RangedFireState rangedState;

	public SpellType currentSpellType;

	[Header("Potions")]
	public GameObject potionPrefab;

	internal EnemyStats myStats;

	internal EnemyController controller;

	internal EnemyAnimator animScript;

	private Transform potion;

	private HeldObjectPivots pivots;

	// Порт (batch51): враг в действии (атака/каст/питьё) — гейт для EnemyController.Update.
	// Bow/SpellReleaseDelay корутины базы — заглушки-итераторы; релиз в порту синхронный.
	private int m_comboStep;
	private float m_rangedCooldown;

	public bool isPerformingAction
	{
		get
		{
			return _isPerformingAction;
		}
		set
		{
			_isPerformingAction = value;
		}
	}

	private void Awake()
	{
		Initialize();
	}

	internal void Initialize()
	{
		if (hasBeenInitialized)
		{
			return;
		}
		myStats = GetComponent<EnemyStats>();
		controller = GetComponent<EnemyController>();
		animScript = GetComponent<EnemyAnimator>();
		pivots = GetComponent<HeldObjectPivots>();
		if (weaponClip != null)
		{
			wpnScript = weaponClip.GetComponent<EnemyWpnCollider>();
			weaponClip.SetActive(false);
		}
		if (hasDiffClipForAtk2 && weaponAttack2Clip != null)
		{
			wpnScriptAttack2 = weaponAttack2Clip.GetComponent<EnemyWpnCollider>();
			weaponAttack2Clip.SetActive(false);
		}
		if (attackRange <= 0f)
		{
			attackRange = 2f;
		}
		hasBeenInitialized = true;
	}

	public void ResetCombat()
	{
		isPerformingAction = false;
		isBlocking = false;
		isAimingRanged = false;
		rangedState = RangedFireState.NotFiring;
		currentSpellType = SpellType.Missile;
		if (animScript != null)
		{
			animScript.ResetAnimations();
		}
	}

	private void Update()
	{
		if (!hasBeenInitialized)
		{
			Initialize();
		}
		if (myStats != null && myStats.enemyIsDying)
		{
			return;
		}
		m_rangedCooldown -= Time.unscaledDeltaTime;
		if (isPerformingAction || !CheckCombatantIsIdle())
		{
			return;
		}
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		// Боевой режим контроллера: мили-враги бьют в радиусе, стрелки — дистанционно.
		float staminaCost = myStats != null ? myStats.attackStaminaCost : 0f;
		if (!CheckCombatantIsReady(staminaCost))
		{
			return;
		}
		if (CheckTargetInRange())
		{
			Attack();
		}
		else if (rangedPool != null && m_rangedCooldown <= 0f && CheckTargetInSights(pm.gameObject))
		{
			m_rangedCooldown = 2.5f;
			RangedAttack();
		}
	}

	private bool CheckCombatantIsIdle()
	{
		return !isPerformingAction;
	}

	private bool CheckCombatantIsReady(float staminaCost)
	{
		return myStats == null || myStats.CheckEnoughStamina(staminaCost);
	}

	public void ReadyHealSpell()
	{
		currentSpellType = SpellType.Heal;
		TriggerSpellCast();
	}

	public void ReadyBuffSpell()
	{
		currentSpellType = SpellType.Buff;
		TriggerSpellCast();
	}

	public void RangedAttack()
	{
		if (isPerformingAction)
		{
			return;
		}
		if (rangedPool != null && rangedPool.arrow != null)
		{
			ReadyBow();
		}
		else
		{
			ReadySpellMissile();
		}
	}

	internal void ReadyBow()
	{
		isPerformingAction = true;
		isAimingRanged = true;
		rangedState = RangedFireState.Readying;
		if (animScript != null)
		{
			animScript.AttackWeaponOutCheck();
			animScript.OnReadyBow();
		}
		ReleaseBow();
	}

	internal void ReadySpellMissile()
	{
		currentSpellType = SpellType.Missile;
		TriggerSpellCast();
	}

	private void CancelRanged()
	{
		rangedState = RangedFireState.NotFiring;
		isAimingRanged = false;
		isPerformingAction = false;
		if (animScript != null)
		{
			animScript.OnCancelRanged();
		}
	}

	public void BowIsReady()
	{
		if (rangedState == RangedFireState.Readying)
		{
			ReleaseBow();
		}
	}

	[IteratorStateMachine(typeof(_003CBowReleaseDelay_003Ed__46))]
	private IEnumerator BowReleaseDelay(float delay)
	{
		return null;
	}

	public void ReleaseBow()
	{
		if (rangedState != RangedFireState.Readying)
		{
			return;
		}
		rangedState = RangedFireState.Fired;
		isAimingRanged = false;
		if (animScript != null)
		{
			animScript.OnFireBow();
		}
		ShootArrow();
		BowAttackEnded();
	}

	public void GrabPotion()
	{
		if (potionPrefab == null)
		{
			return;
		}
		if (potion == null)
		{
			potion = Instantiate(potionPrefab).transform;
		}
		potion.gameObject.SetActive(true);
		if (pivots != null)
		{
			pivots.Attach(potion, HeldObjectPivots.Pivot.Belt);
		}
	}

	public void PutAwayPotion()
	{
		if (potion != null)
		{
			potion.gameObject.SetActive(false);
		}
	}

	public void SpellIsReady()
	{
		SpellRelease();
	}

	[IteratorStateMachine(typeof(_003CSpellReleaseDelay_003Ed__51))]
	private IEnumerator SpellReleaseDelay(float delay)
	{
		return null;
	}

	private void SpellRelease()
	{
		if (animScript != null)
		{
			animScript.OnFireSpell();
		}
		rangedState = RangedFireState.Fired;
		switch (currentSpellType)
		{
			case SpellType.Heal:
				CastHeal();
				break;
			case SpellType.Buff:
				CastBuff();
				break;
			default:
				CastMissile();
				break;
		}
		SpellAttackEnded();
	}

	public void TriggerSpellCast()
	{
		if (isPerformingAction)
		{
			return;
		}
		isPerformingAction = true;
		isAimingRanged = true;
		rangedState = RangedFireState.Readying;
		if (animScript != null)
		{
			animScript.AttackWeaponOutCheck();
			animScript.OnReadySpell(currentSpellType);
		}
		SpellRelease();
	}

	private void ShootArrow()
	{
		var target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
		if (rangedPool == null || target == null)
		{
			UnityEngine.Debug.LogWarning("[EnemyCombat] ShootArrow: no rangedPool/target (projectile pool port pending)");
			return;
		}
		int dmg = myStats != null ? myStats.enemyDamage : 8;
		rangedPool.ShootArrow(target, ItemRarity.Common, dmg);
	}

	private void CastMissile()
	{
		var target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
		if (rangedPool == null || target == null)
		{
			UnityEngine.Debug.LogWarning("[EnemyCombat] CastMissile: no rangedPool/target (projectile pool port pending)");
			return;
		}
		int dmg = myStats != null ? myStats.enemyDamage : 8;
		int poison = myStats != null ? myStats.poisonDuration : 0;
		rangedPool.ShootMissile(target, dmg, dmg / 2, 0, poison);
	}

	private void CastBuff()
	{
		if (controller != null)
		{
			controller.Spell_ApplyBuff();
		}
		if (animScript != null)
		{
			animScript.ActivateBuffEffect(SpellType.Buff);
		}
	}

	private void CastHeal()
	{
		if (controller != null && myStats != null)
		{
			controller.Spell_ApplyHeal(Mathf.Max(1, myStats.maxHealth / 4));
		}
		if (animScript != null)
		{
			animScript.ActivateBuffEffect(SpellType.Heal);
		}
	}

	public void Attack()
	{
		if (isPerformingAction)
		{
			return;
		}
		isPerformingAction = true;
		// Batch72: звук атаки врага.
		var enemyAudio = GetComponent<EnemyAudio>();
		if (enemyAudio != null)
		{
			enemyAudio.EnemyAudioAttack();
		}
		SharedAttackStuff(false, false, true);
		DecideAttack();
	}

	private void DecideAttack()
	{
		if (hasStrongAttack && UnityEngine.Random.value < 0.25f)
		{
			AttackStrong();
			return;
		}
		if (hasComboAttack)
		{
			DecideAttackCombo();
			return;
		}
		m_comboStep = (m_comboStep + 1) % 2;
		if (m_comboStep == 0)
		{
			AttackOne();
		}
		else
		{
			AttackTwo();
		}
	}

	private void DecideAttackCombo()
	{
		AttackOneTwo();
	}

	internal void SharedAttackStuff(bool isTaunt, bool forceStand, bool isMelee)
	{
		if (animScript != null)
		{
			animScript.AttackWeaponOutCheck();
			animScript.ToggleAttackObjects(true);
		}
		if (stopsToAttack)
		{
			var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
			if (agent != null && agent.enabled && agent.isOnNavMesh)
			{
				agent.ResetPath();
			}
		}
		if (myStats != null)
		{
			myStats.TryReduceStamina(myStats.attackStaminaCost);
		}
		UnityEngine.Debug.Log($"[EnemyCombat] '{name}' attack taunt={isTaunt} melee={isMelee}");
	}

	public void DrinkHealthPotion()
	{
		if (myStats == null || myStats.currentPotions <= 0)
		{
			return;
		}
		isPerformingAction = true;
		GrabPotion();
		if (animScript != null)
		{
			animScript.OnDrinkPotion();
		}
		ApplyPotion();
		PutAwayPotion();
		isPerformingAction = false;
	}

	public void ApplyPotion()
	{
		if (myStats == null)
		{
			return;
		}
		int heal = Mathf.RoundToInt(myStats.maxHealth * 0.35f * (myStats.healMultiplier > 0f ? myStats.healMultiplier : 1f));
		myStats.ApplyHeal(heal);
		myStats.currentPotions = Mathf.Max(0, myStats.currentPotions - 1);
		UnityEngine.Debug.Log($"[EnemyCombat] '{name}' drank potion +{heal} (left {myStats.currentPotions})");
	}

	public void AttackOne()
	{
		if (animScript != null)
		{
			animScript.OnAttack();
		}
		TriggerWeaponDamage();
		AttackOneEnded();
	}

	public void AttackTwo()
	{
		if (animScript != null)
		{
			animScript.OnAttackTwo();
		}
		TriggerWeaponDamageAltAttack();
		AttackTwoEnded();
	}

	public void AttackOneTwo()
	{
		AttackOne();
		AttackTwo();
	}

	public void AttackStrong()
	{
		if (animScript != null)
		{
			animScript.OnAttackStrong();
		}
		TriggerWeaponDamage();
		AttackStrongEnded();
	}

	public void Wakeup()
	{
		isPerformingAction = true;
		if (animScript != null)
		{
			animScript.Wakeup();
		}
	}

	public void WakeupEnded()
	{
		isPerformingAction = false;
	}

	public void Taunt()
	{
		if (isPerformingAction)
		{
			return;
		}
		isPerformingAction = true;
		justTaunted = true;
		SharedAttackStuff(true, false, false);
		if (animScript != null)
		{
			animScript.OnAttackTaunt();
		}
		TauntEnded();
	}

	public void AttackOneStarted()
	{
		TriggerWeaponDamage();
	}

	public void AttackTwoStarted()
	{
		TriggerWeaponDamageAltAttack();
	}

	public void AttackStrongStarted()
	{
		TriggerWeaponDamage();
	}

	internal void TauntStarted()
	{
		UnityEngine.Debug.Log($"[EnemyCombat] '{name}' taunt started");
	}

	private void AttackEndStuff()
	{
		isPerformingAction = false;
		if (animScript != null)
		{
			animScript.ToggleAttackObjects(false);
		}
	}

	internal void TauntEnded()
	{
		justTaunted = false;
		AttackEndStuff();
	}

	public void AttackOneEnded()
	{
		AttackEndStuff();
	}

	public void AttackTwoEnded()
	{
		AttackEndStuff();
	}

	public void AttackStrongEnded()
	{
		AttackEndStuff();
	}

	public void BowAttackEnded()
	{
		rangedState = RangedFireState.NotFiring;
		isAimingRanged = false;
		AttackEndStuff();
	}

	public void SpellAttackEnded()
	{
		rangedState = RangedFireState.NotFiring;
		isAimingRanged = false;
		AttackEndStuff();
	}

	private void TriggerWeaponDamage()
	{
		if (wpnScript != null)
		{
			wpnScript.ClearHitList();
		}
		if (weaponClip != null)
		{
			weaponClip.SetActive(true);
			var col = weaponClip.GetComponent<Collider>();
			if (col != null)
			{
				col.enabled = true;
			}
		}
	}

	private void TriggerWeaponDamageAltAttack()
	{
		if (wpnScriptAttack2 != null)
		{
			wpnScriptAttack2.ClearHitList();
		}
		if (weaponAttack2Clip != null)
		{
			weaponAttack2Clip.SetActive(true);
			var col = weaponAttack2Clip.GetComponent<Collider>();
			if (col != null)
			{
				col.enabled = true;
			}
		}
		else
		{
			TriggerWeaponDamage();
		}
	}

	public void ShieldRaiseStart()
	{
		isBlocking = true;
		if (animScript != null)
		{
			animScript.SetBlocking(true);
		}
	}

	public void ShieldRaiseEnd()
	{
		isBlocking = false;
		if (animScript != null)
		{
			animScript.SetBlocking(false);
		}
	}

	private bool CheckTargetInRange()
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return false;
		}
		float range = attackRange > 0f ? attackRange : 2f;
		Vector3 toPlayer = pm.transform.position - transform.position;
		if (toPlayer.magnitude > range)
		{
			return false;
		}
		float spread = attackSpread > 0f ? attackSpread : 180f;
		Vector3 flat = toPlayer;
		flat.y = 0f;
		Vector3 fwd = transform.forward;
		fwd.y = 0f;
		if (flat.sqrMagnitude < 0.0001f || fwd.sqrMagnitude < 0.0001f)
		{
			return true;
		}
		return Vector3.Angle(fwd.normalized, flat.normalized) <= spread;
	}

	private bool CheckTargetInSights(GameObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		Vector3 eye = transform.position + Vector3.up * 1.5f;
		Vector3 toTarget = obj.transform.position + Vector3.up * 1f - eye;
		float dist = toTarget.magnitude;
		if (dist < 0.01f)
		{
			return true;
		}
		float spread = rangedSpread > 0f ? rangedSpread : (attackSpread > 0f ? attackSpread : 60f);
		Vector3 fwd = transform.forward;
		if (Vector3.Angle(fwd, toTarget.normalized) > spread)
		{
			return false;
		}
		int mask = viewLayerMask != 0 ? viewLayerMask : ~0;
		RaycastHit hit;
		if (Physics.Raycast(eye, toTarget.normalized, out hit, dist, mask, QueryTriggerInteraction.Ignore))
		{
			return hit.collider != null && (hit.collider.gameObject == obj || hit.collider.transform.IsChildOf(obj.transform));
		}
		return true;
	}
}
