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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
		// Оригинал (batch121): если !initialized — Initialize(); rangedState=0; isPerformingAction=false; animScript.ToggleAttackObjects(false).
		if (!hasBeenInitialized)
		{
			Initialize();
		}
		rangedState = RangedFireState.NotFiring;
		_isPerformingAction = false;
		if (animScript != null)
		{
			animScript.ToggleAttackObjects(false);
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
		// Оригинал (batch115): если не умирает — trigger "rangedStart", combat.isAimingRanged=true; rangedState=Readying;
		// performing-блок (AIDebug, StopAllCoroutines, ToggleAttackObjects, justTaunted=false, burn); bowStart-клип.
		if (animScript == null)
		{
			return;
		}
		if (myStats == null || !myStats.enemyIsDying)
		{
			if (animScript.animator != null)
			{
				animScript.animator.SetTrigger("rangedStart");
			}
			isAimingRanged = true;
		}
		rangedState = RangedFireState.Readying;
		isPerformingAction = true;
		if (controller != null)
		{
			controller.AIDebugMessage("isPerformingAction = true");
		}
		StopAllCoroutines();
		animScript.ToggleAttackObjects(true);
		justTaunted = false;
		if (myStats != null && myStats.isBurned > 0)
		{
			myStats.EnemyTakesBuffDamage(myStats.burnPerSec);
		}
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioBowStart);
		}
	}

	internal void ReadySpellMissile()
	{
		// Оригинал (batch115): если не умирает — trigger "spellStart", currentSpellType=Missile, isAimingRanged=true, ToggleSpellEffect(spellCastFX, 2);
		// performing-блок; spellStart-клип; rangedState=Readying в конце.
		if (animScript == null)
		{
			return;
		}
		if (myStats == null || !myStats.enemyIsDying)
		{
			if (animScript.animator != null)
			{
				animScript.animator.SetTrigger("spellStart");
			}
			currentSpellType = SpellType.Missile;
			isAimingRanged = true;
			animScript.ToggleSpellEffect(animScript.spellCastFX, 2);
		}
		isPerformingAction = true;
		if (controller != null)
		{
			controller.AIDebugMessage("isPerformingAction = true");
		}
		StopAllCoroutines();
		animScript.ToggleAttackObjects(true);
		justTaunted = false;
		if (myStats != null && myStats.isBurned > 0)
		{
			myStats.EnemyTakesBuffDamage(myStats.burnPerSec);
		}
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioSpellStart);
		}
		rangedState = RangedFireState.Readying;
	}

	private void CancelRanged()
	{
		// Оригинал (batch121): если не умирает — trigger "cancelRanged"; combat.isAimingRanged=false. (rangedState/isPerformingAction не трогает.)
		if (animScript == null)
		{
			return;
		}
		if ((myStats == null || !myStats.enemyIsDying) && animScript.animator != null)
		{
			animScript.animator.SetTrigger("cancelRanged");
		}
		isAimingRanged = false;
	}

	public void BowIsReady()
	{
		// Оригинал (batch121): StopAllCoroutines; StartCoroutine(BowReleaseDelay(Random.Range(0.1, 1.9))).
		float delay = UnityEngine.Random.Range(0.1f, 1.9f);
		StopAllCoroutines();
		StartCoroutine(BowReleaseDelay(delay));
	}

	private IEnumerator BowReleaseDelay(float delay)
	{
		// Оригинал (batch121): yield WaitForSeconds(delay); ReleaseBow().
		yield return new WaitForSeconds(delay);
		ReleaseBow();
	}

	public void ReleaseBow()
	{
		// Оригинал (batch121): dying -> return; TryReduceStamina(cost) (результат игнорируется);
		// если не умирает — trigger "rangedFire" + Play("RangedFire") + isAimingRanged=false; rangedState=Fired;
		// bowFire-клип; pool.ShootArrow(targetEnemyObj, rarity по EffectiveLevel (1->1, 2->2, иначе 0), enemyDamage).
		if (myStats != null && myStats.enemyIsDying)
		{
			return;
		}
		if (myStats != null)
		{
			myStats.TryReduceStamina(myStats.attackStaminaCost);
		}
		if ((myStats == null || !myStats.enemyIsDying) && animScript != null && animScript.animator != null)
		{
			animScript.animator.SetTrigger("rangedFire");
			animScript.animator.Play("RangedFire");
			isAimingRanged = false;
		}
		rangedState = RangedFireState.Fired;
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioBowFire);
		}
		if (rangedPool != null && controller != null)
		{
			int level = controller.mySpawner != null ? (int)controller.mySpawner.EffectiveLevel() : 0;
			ItemRarity rarity = level == 1 ? ItemRarity.Common : (level == 2 ? ItemRarity.Fine : ItemRarity.Poor);
			rangedPool.ShootArrow(controller.targetEnemyObj, rarity, myStats != null ? myStats.enemyDamage : 0);
		}
	}

	public void GrabPotion()
	{
		// Оригинал (batch121): если potion и pivots заданы — potion в leftHand пивота с offset/rotation.
		if (potion == null || pivots == null)
		{
			return;
		}
		potion.SetParent(pivots.leftHand, false);
		potion.localPosition = pivots.leftHandOffset;
		potion.localRotation = Quaternion.Euler(pivots.leftHandRotation);
	}

	public void PutAwayPotion()
	{
		// Оригинал (batch121): potion в belt пивота с offset/rotation; AttackEndStuff().
		if (potion != null && pivots != null)
		{
			potion.SetParent(pivots.belt, false);
			potion.localPosition = pivots.beltOffset;
			potion.localRotation = Quaternion.Euler(pivots.beltRotation);
		}
		AttackEndStuff();
	}

	public void SpellIsReady()
	{
		// Оригинал (batch121): StopAllCoroutines; StartCoroutine(SpellReleaseDelay(Random.Range(0.1, 1.9))).
		float delay = UnityEngine.Random.Range(0.1f, 1.9f);
		StopAllCoroutines();
		StartCoroutine(SpellReleaseDelay(delay));
	}

	private IEnumerator SpellReleaseDelay(float delay)
	{
		// Оригинал (batch121): yield WaitForSeconds(delay); тело SpellRelease() (inline в оригинале).
		yield return new WaitForSeconds(delay);
		SpellRelease();
	}

	private void SpellRelease()
	{
		// Оригинал (batch121): dying -> return; bowFire-клип; TryReduceStamina(cost) (игнорируется);
		// если не умирает — trigger "rangedFire" + Play("SpellFire1") + isAimingRanged=false.
		if (myStats != null && myStats.enemyIsDying)
		{
			return;
		}
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioBowFire);
		}
		if (myStats != null)
		{
			myStats.TryReduceStamina(myStats.attackStaminaCost);
		}
		if ((myStats == null || !myStats.enemyIsDying) && animScript != null && animScript.animator != null)
		{
			animScript.animator.SetTrigger("rangedFire");
			animScript.animator.Play("SpellFire1");
			isAimingRanged = false;
		}
	}

	public void TriggerSpellCast()
	{
		// Оригинал (batch121): switch currentSpellType -> CastMissile/CastHeal/CastBuff; rangedState=Fired после каждого.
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
		rangedState = RangedFireState.Fired;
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
		// Оригинал (batch121): pool.target=controller.targetEnemyObj; missile active+StartRespawn; позиция/ротация из defaultPosition; ShootMissile(2*dmg, dmg, 0, 0, 0, target).
		if (myStats == null || controller == null || rangedPool == null || rangedPool.missile == null)
		{
			return;
		}
		int dmg = myStats.enemyDamage;
		rangedPool.target = controller.targetEnemyObj;
		var missile = rangedPool.missile;
		missile.gameObject.SetActive(true);
		missile.StartRespawn();
		if (rangedPool.defaultPosition != null)
		{
			missile.transform.position = rangedPool.defaultPosition.position;
			missile.transform.rotation = rangedPool.defaultPosition.rotation;
		}
		missile.ShootMissile(dmg * 2, dmg, 0, 0, 0, rangedPool.target);
	}

	private void CastBuff()
	{
		// Оригинал (batch121): цель=controller.targetFriendObj; EnemyController-цель: ApplyBuff(15) + ToggleSpellEffect(spellBuffFX,1);
		// игрок: BuffsDatabase.AddGenericSkillBuff((SkillType)5, 10, 40, true).
		if (controller == null || controller.targetFriendObj == null)
		{
			return;
		}
		var targetEc = controller.targetFriendObj.GetComponent<EnemyController>();
		if (targetEc != null)
		{
			if (targetEc.myStats != null)
			{
				targetEc.myStats.ApplyBuff(15);
			}
			if (targetEc.myAnim != null)
			{
				targetEc.myAnim.ToggleSpellEffect(targetEc.myAnim.spellBuffFX, 1);
			}
			return;
		}
		if (controller.targetFriendObj.GetComponent<PlayerMove>() != null)
		{
			var buffs = DelusionBuffs.Instance;
			if (buffs != null && buffs.buffData != null)
			{
				buffs.buffData.AddGenericSkillBuff(SkillType.Damage, 10, 40f, true);
			}
		}
	}

	private void CastHeal()
	{
		// Оригинал (batch121): heal=(int)(enemyDamage*3*healMultiplier); цель=controller.targetFriendObj;
		// EnemyController-цель: ApplyHeal + ToggleSpellEffect(spellBuffFX,0) на её аниматоре;
		// игрок: BuffsDatabase.ApplyRegenHeal(5*(level+2), 15) + SpellEffectActivator.ActivateSpiral(15).
		if (myStats == null || controller == null || controller.targetFriendObj == null)
		{
			return;
		}
		int heal = (int)(myStats.enemyDamage * 3.0f * myStats.healMultiplier);
		var targetEc = controller.targetFriendObj.GetComponent<EnemyController>();
		if (targetEc != null)
		{
			if (targetEc.myStats != null)
			{
				targetEc.myStats.ApplyHeal(heal);
			}
			if (targetEc.myAnim != null)
			{
				targetEc.myAnim.ToggleSpellEffect(targetEc.myAnim.spellBuffFX, 0);
			}
			return;
		}
		if (controller.targetFriendObj.GetComponent<PlayerMove>() != null)
		{
			int level = controller.mySpawner != null ? (int)controller.mySpawner.EffectiveLevel() : 0;
			var buffs = DelusionBuffs.Instance;
			if (buffs != null && buffs.buffData != null)
			{
				buffs.buffData.ApplyRegenHeal(5 * (level + 2), 15f);
			}
			var activator = DelusionPlayerSpell.Instance != null ? DelusionPlayerSpell.Instance.spellEffects : null;
			if (activator != null)
			{
				activator.ActivateSpiral(15f);
			}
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
		// Оригинал (batch115): isPerformingAction=true; AIDebugMessage; StopAllCoroutines; ToggleAttackObjects(true);
		// melee: weaponOut bool аниматора если meleeAttacks==Melee_NeedsUnholster и weaponIsOut; justTaunted=isTaunt; burn-урон.
		isPerformingAction = true;
		if (controller != null)
		{
			controller.AIDebugMessage("isPerformingAction = true");
		}
		StopAllCoroutines();
		if (animScript != null)
		{
			animScript.ToggleAttackObjects(true);
		}
		if (isMelee && controller != null && controller.meleeAttacks == EnemyController.MeleeAttacks.Melee_NeedsUnholster && controller.myAnim != null && controller.myAnim.weaponIsOut)
		{
			var anim = controller.myAnim.animator;
			if (anim != null && !anim.GetBool("weaponOut"))
			{
				anim.SetBool("weaponOut", true);
			}
		}
		justTaunted = isTaunt;
		if (myStats != null && myStats.isBurned > 0)
		{
			myStats.EnemyTakesBuffDamage(myStats.burnPerSec);
		}
	}

	public void DrinkHealthPotion()
	{
		// Оригинал (batch121): potions>0; anim.hyperArmor=40; если не умирает trigger "drink"; performing; AIDebug; StopAllCoroutines; ToggleAttackObjects(true); justTaunted=false; burn-урон.
		if (myStats == null || myStats.currentPotions <= 0)
		{
			return;
		}
		if (animScript == null)
		{
			return;
		}
		animScript.hyperArmor = 40;
		if ((myStats == null || !myStats.enemyIsDying) && animScript.animator != null)
		{
			animScript.animator.SetTrigger("drink");
		}
		isPerformingAction = true;
		if (controller != null)
		{
			controller.AIDebugMessage("isPerformingAction = true");
		}
		StopAllCoroutines();
		animScript.ToggleAttackObjects(true);
		justTaunted = false;
		if (myStats.isBurned > 0)
		{
			myStats.EnemyTakesBuffDamage(myStats.burnPerSec);
		}
	}

	public void ApplyPotion()
	{
		// Оригинал (batch121): drink-клип PlayOneShot; currentPotions--; ApplyHeal(100).
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioDrink);
		}
		if (myStats == null)
		{
			return;
		}
		myStats.currentPotions--;
		myStats.ApplyHeal(100);
	}

	private void PlayRandomClip(AudioClip[] clips)
	{
		// Порт (batch115): PlayOneShot случайного клипа через EnemyAudio (оригинал выбирает Random.Range по массиву).
		var audio = controller != null ? controller.myAudio : null;
		if (audio == null || audio.enemyAudio == null || clips == null || clips.Length == 0)
		{
			return;
		}
		audio.enemyAudio.PlayOneShot(clips[UnityEngine.Random.Range(0, clips.Length)]);
	}

	public void AttackOne()
	{
		// Оригинал (batch115): TryReduceStamina(attackStaminaCost) иначе выход; hasComboAttack=false; OnAttack; SharedAttackStuff(false,false,true); EnemyAudioAttack.
		if (myStats == null || !myStats.TryReduceStamina(myStats.attackStaminaCost))
		{
			return;
		}
		hasComboAttack = false;
		if (animScript != null)
		{
			animScript.OnAttack();
		}
		SharedAttackStuff(false, false, true);
		if (controller != null && controller.myAudio != null)
		{
			controller.myAudio.EnemyAudioAttack();
		}
	}

	public void AttackTwo()
	{
		// Оригинал (batch115): TryReduceStamina иначе выход; OnAttackTwo; SharedAttackStuff(false,false,true); EnemyAudioAttack.
		if (myStats == null || !myStats.TryReduceStamina(myStats.attackStaminaCost))
		{
			return;
		}
		if (animScript != null)
		{
			animScript.OnAttackTwo();
		}
		SharedAttackStuff(false, false, true);
		if (controller != null && controller.myAudio != null)
		{
			controller.myAudio.EnemyAudioAttack();
		}
	}

	public void AttackOneTwo()
	{
		// Оригинал (batch121): TryReduceStamina(cost) иначе выход; hasComboAttack=true; OnAttack; OnAttackTwo; SharedAttackStuff(false,false,true); EnemyAudioAttack.
		if (myStats == null || !myStats.TryReduceStamina(myStats.attackStaminaCost))
		{
			return;
		}
		hasComboAttack = true;
		if (animScript != null)
		{
			animScript.OnAttack();
			animScript.OnAttackTwo();
		}
		SharedAttackStuff(false, false, true);
		if (controller != null && controller.myAudio != null)
		{
			controller.myAudio.EnemyAudioAttack();
		}
	}

	public void AttackStrong()
	{
		// Оригинал (batch115): hasStrongAttack гард; TryReduceStamina(cost*1.5); SharedAttackStuff(false,false,true);
		// strong-клип по meleeWeaponMaterial (Metal/Flesh) PlayOneShot; trigger "attackStrong" если не умирает.
		if (!hasStrongAttack)
		{
			return;
		}
		if (myStats == null || !myStats.TryReduceStamina(myStats.attackStaminaCost * 1.5f))
		{
			return;
		}
		SharedAttackStuff(false, false, true);
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			bool flesh = audio.meleeWeaponMaterial != EnemyAudio.AudioAttackType.Metal;
			var clips = flesh ? audio.audioStrongAttack_Flesh : audio.audioStrongAttack_Blade;
			if (clips == null || clips.Length == 0)
			{
				clips = flesh ? audio.audioStrongAttack_Blade : audio.audioStrongAttack_Flesh;
			}
			PlayRandomClip(clips);
		}
		if ((myStats == null || !myStats.enemyIsDying) && animScript != null && animScript.animator != null)
		{
			animScript.animator.SetTrigger("attackStrong");
		}
	}

	public void Wakeup()
	{
		// Оригинал (batch121): animScript (GetComponent если null); animator.SetTrigger("wakeup"); isPerformingAction=true.
		if (animScript == null)
		{
			animScript = GetComponent<EnemyAnimator>();
		}
		if (animScript != null && animScript.animator != null)
		{
			animScript.animator.SetTrigger("wakeup");
		}
		isPerformingAction = true;
	}

	public void WakeupEnded()
	{
		// Оригинал (batch121): AttackEndStuff().
		AttackEndStuff();
	}

	public void Taunt()
	{
		// Оригинал (batch115): лог "Enemy is taunting"; SharedAttackStuff(true,false,false) inline; taunt-клип PlayOneShot; trigger "taunt" если не умирает; IncreaseStamina(50).
		UnityEngine.Debug.Log("Enemy is taunting");
		SharedAttackStuff(true, false, false);
		var audio = controller != null ? controller.myAudio : null;
		if (audio != null)
		{
			PlayRandomClip(audio.audioTaunt);
		}
		if ((myStats == null || !myStats.enemyIsDying) && animScript != null && animScript.animator != null)
		{
			animScript.animator.SetTrigger("taunt");
		}
		if (myStats != null)
		{
			myStats.IncreaseStamina(50f);
		}
	}

	public void AttackOneStarted()
	{
		// Оригинал (batch121): animScript.hyperArmor=130; TriggerWeaponDamage().
		if (animScript != null)
		{
			animScript.hyperArmor = 130;
		}
		TriggerWeaponDamage();
	}

	public void AttackTwoStarted()
	{
		// Оригинал (batch121): hyperArmor=130; без alt-клипа — TriggerWeaponDamage; иначе LogError если клип null + статы на wpnScriptAttack2 + ClearHitList + клип active.
		if (animScript != null)
		{
			animScript.hyperArmor = 130;
		}
		if (!hasDiffClipForAtk2)
		{
			TriggerWeaponDamage();
			return;
		}
		if (weaponAttack2Clip == null)
		{
			UnityEngine.Debug.LogError("enemy has no alt attack CLIP.");
		}
		if (myStats != null && wpnScriptAttack2 != null)
		{
			wpnScriptAttack2.damage = myStats.enemyDamage;
			wpnScriptAttack2.chanceOfPoisonDecimal = myStats.chanceOfPoisonDecimal;
			wpnScriptAttack2.poisonTimer = myStats.poisonDuration;
			wpnScriptAttack2.ClearHitList();
		}
		if (weaponAttack2Clip != null)
		{
			weaponAttack2Clip.SetActive(true);
		}
	}

	public void AttackStrongStarted()
	{
		// Оригинал (batch121): animScript.hyperArmor=130; TriggerWeaponDamage().
		if (animScript != null)
		{
			animScript.hyperArmor = 130;
		}
		TriggerWeaponDamage();
	}

	internal void TauntStarted()
	{
		// Оригинал (batch121): animScript.hyperArmor=20.
		if (animScript != null)
		{
			animScript.hyperArmor = 20;
		}
	}

	private void AttackEndStuff()
	{
		// Оригинал (batch121): animScript.hyperArmor=0; isPerformingAction=false; AIDebugMessage; hasComboAttack=false; rangedState=NotFiring; ToggleAttackObjects(false).
		if (animScript != null)
		{
			animScript.hyperArmor = 0;
		}
		isPerformingAction = false;
		if (controller != null)
		{
			controller.AIDebugMessage("isPerformingAction = false");
		}
		hasComboAttack = false;
		rangedState = RangedFireState.NotFiring;
		if (animScript != null)
		{
			animScript.ToggleAttackObjects(false);
		}
	}

	internal void TauntEnded()
	{
		// Оригинал (batch121): AttackEndStuff().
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
		// Оригинал (batch121): AttackEndStuff(); spellCastFX все выключить.
		AttackEndStuff();
		if (animScript != null && animScript.spellCastFX != null)
		{
			foreach (var go in animScript.spellCastFX)
			{
				if (go != null)
				{
					go.SetActive(false);
				}
			}
		}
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
