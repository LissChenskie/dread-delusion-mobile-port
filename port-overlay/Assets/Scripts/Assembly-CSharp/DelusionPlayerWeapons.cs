using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionPlayerWeapons : MonoSingleton<DelusionPlayerWeapons>
{
	public enum WeaponState
	{
		Holstered = 0,
		Idle = 1,
		Inactive = 2,
		Switching = 3,
		Holstering = 4,
		ReturningToIdle = 5,
		Charging = 6,
		Blocking = 7,
		AttackInput = 8,
		Attacking = 9,
		Dying = 10,
		Transforming = 11,
		BowCharging = 12,
		StrongReturningToIdle = 13
	}

	public enum AttackType
	{
		None = 0,
		AttackOne = 1,
		AttackTwo = 2,
		Vertical = 3,
		Thrust = 4,
		Clockwork = 5,
		BowFire = 6
	}

	private enum IdleAttackClick
	{
		None = 0,
		NormalAttack = 1,
		PowerAttack = 2
	}

	[CompilerGenerated]
	private sealed class _003CAttackClickDelay_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerWeapons _003C_003E4__this;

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
		public _003CAttackClickDelay_003Ed__43(int _003C_003E1__state)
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
	private sealed class _003CDelayedBlockActivate_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerWeapons _003C_003E4__this;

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
		public _003CDelayedBlockActivate_003Ed__81(int _003C_003E1__state)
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

	private PlayerAnimations playerAnims;

	private GameObject player;

	[SerializeField]
	private WeaponState _currentWeaponState;

	private IdleAttackClick idleAttackClick;

	public float attackClickDelay;

	private bool attackIsDelayed;

	private bool overrideAttackDelayForUnfiredBow;

	public AttackType currentAttack;

	public AttackType nextAttack;

	public bool cwkWpnIsTransformed;

	public bool bowReadyToFire;

	private bool isBlocking;

	private float parryActive;

	public float parryTimer;

	public ItemInstance currentWeapon;

	public WeaponType currentWeaponType;

	public ItemRarity currentWeaponRarity;

	private int smallStaminaAttack;

	private int largeStaminaAttack;

	private bool attackHeldLastFrame;

	public GameObject HUD_Crosshair;

	// Порт (batch55): состояние оружия, холстер, урон/блок/лук. Анимации ведёт PlayerAnimations (стаб);
	// визуал ригов переключаем напрямую по именам ItemCamera (как PortBootstrap batch23).
	public WeaponState currentWeaponState => _currentWeaponState;

	private float m_blockDrainTimer;
	private static readonly string[] RigNames = { "wpn_ShortSwords", "fbx_wpn_Daggers", "fbx_wpn_GSwords", "fbx_wpn_Bows" };

	private Transform FindWeaponRig()
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return null;
		}
		var itemCam = cam.transform.Find("ItemCamera");
		return itemCam != null ? itemCam : cam.transform;
	}

	private void ApplyWeaponRigVisibility(bool holstered)
	{
		var root = FindWeaponRig();
		if (root == null)
		{
			return;
		}
		for (int i = 0; i < RigNames.Length; i++)
		{
			var t = root.Find(RigNames[i]);
			if (t == null)
			{
				continue;
			}
			bool active = !holstered && (int)currentWeaponType == i;
			t.gameObject.SetActive(active);
		}
	}

	private void SyncWeaponFromEquipped()
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		var list = inv.InvListPublicForWeapons();
		if (list == null)
		{
			return;
		}
		foreach (var it in list)
		{
			if (it != null && it.isEquipped && it.item != null && it.item.itemCategory == ItemCategory.EQUIPMENT)
			{
				currentWeapon = it;
				currentWeaponRarity = it.rarity;
				currentWeaponType = DetectWeaponType(it);
				return;
			}
		}
	}

	private static WeaponType DetectWeaponType(ItemInstance item)
	{
		if (item == null || item.item == null)
		{
			return WeaponType.Sword;
		}
		string id = (item.itemInstanceID ?? item.item.itemID ?? "").ToLowerInvariant();
		if (id.Contains("bow"))
		{
			return WeaponType.Bow;
		}
		if (id.Contains("dagger"))
		{
			return WeaponType.Dagger;
		}
		if (id.Contains("gsword") || id.Contains("great") || id.Contains("claymore"))
		{
			return WeaponType.Greatsword;
		}
		switch (item.item.subItemCategory)
		{
			case SubItemCategory.Weapon:
				return WeaponType.Sword;
			default:
				return WeaponType.Sword;
		}
	}

	public override void Init()
	{
		playerAnims = FindObjectOfType<PlayerAnimations>();
		player = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
		SyncWeaponFromEquipped();
		if (smallStaminaAttack <= 0) smallStaminaAttack = 10;
		if (largeStaminaAttack <= 0) largeStaminaAttack = 25;
		if (parryTimer <= 0f) parryTimer = 0.35f;
		_currentWeaponState = CheckWeaponIsEquipped() ? WeaponState.Idle : WeaponState.Holstered;
		ApplyWeaponRigVisibility(_currentWeaponState == WeaponState.Holstered);
		UnityEngine.Debug.Log($"[DelusionPlayerWeapons] Init (port): equipped={CheckWeaponIsEquipped()} type={currentWeaponType} rarity={currentWeaponRarity} state={_currentWeaponState}");
	}

	public override void OnDestroy()
	{
	}

	private void Update()
	{
		if (parryActive > 0f)
		{
			parryActive -= Time.unscaledDeltaTime;
		}
		if (isBlocking)
		{
			BlockConstant();
		}
	}

	public void RestartStates(string sceneName)
	{
		ResetPlayerActionsToIdle();
		SyncWeaponFromEquipped();
		ApplyWeaponRigVisibility(_currentWeaponState == WeaponState.Holstered);
		// Batch65: аниматор/визуал по текущему оружию.
		if (playerAnims == null)
		{
			playerAnims = FindObjectOfType<PlayerAnimations>();
		}
		if (playerAnims != null && currentWeapon != null)
		{
			playerAnims.CalculateActiveWeapon(currentWeapon);
		}
	}

	internal void IdleAnim()
	{
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("Idle");
		}
	}

	private void AttackClickedDuringReturnToIdle()
	{
		AttackRoot();
	}

	private void ResetPlayerActionsToIdle()
	{
		isBlocking = false;
		bowReadyToFire = false;
		attackIsDelayed = false;
		SetWeaponActionState(CheckWeaponIsEquipped() ? WeaponState.Idle : WeaponState.Holstered, true);
	}

	private void SetWeaponActionState(WeaponState newState, bool playerStaysIdle)
	{
		_currentWeaponState = newState;
		if (playerStaysIdle)
		{
			IdleAnim();
		}
	}

	public void ToggleCrosshairUI(bool isActive)
	{
		if (HUD_Crosshair != null)
		{
			HUD_Crosshair.SetActive(isActive);
		}
	}

	private bool CheckWeaponAnimationIsIdle()
	{
		return _currentWeaponState == WeaponState.Idle;
	}

	private bool CheckWeaponIsEquipped()
	{
		return currentWeapon != null && currentWeapon.item != null;
	}

	public bool CheckShroomweaveWeapon()
	{
		return currentWeaponRarity == ItemRarity.Shroomweave;
	}

	internal void UnholsteredWeaponSwitch()
	{
		if (CheckWeaponIsEquipped() && _currentWeaponState != WeaponState.Holstered)
		{
			UnholsterWeapon();
		}
	}

	internal void HolsterWeapon()
	{
		SetWeaponActionState(WeaponState.Holstering, false);
		ApplyWeaponRigVisibility(true);
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("Holster");
		}
		SetWeaponActionState(WeaponState.Holstered, false);
	}

	public void InstantHolster()
	{
		HolsterWeapon();
	}

	internal void HolsterAnim()
	{
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("Holster");
		}
	}

	internal void UnholsterWeapon()
	{
		SyncWeaponFromEquipped();
		if (!CheckWeaponIsEquipped())
		{
			SetWeaponActionState(WeaponState.Holstered, false);
			return;
		}
		SetWeaponActionState(WeaponState.ReturningToIdle, false);
		ApplyWeaponRigVisibility(false);
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("Unholster");
		}
		SetWeaponActionState(WeaponState.Idle, true);
	}

	[IteratorStateMachine(typeof(_003CAttackClickDelay_003Ed__43))]
	private IEnumerator AttackClickDelay()
	{
		return null;
	}

	public bool AmmoWeaponEquipped()
	{
		return NormalBowEquipped() || ClockworkGunEquipped();
	}

	private bool NormalBowEquipped()
	{
		if (!CheckWeaponIsEquipped() || currentWeaponType != WeaponType.Bow)
		{
			return false;
		}
		string id = (currentWeapon.itemInstanceID ?? "").ToLowerInvariant();
		return !id.Contains("cwk") && !id.Contains("clockwork");
	}

	private bool ClockworkGunEquipped()
	{
		if (!CheckWeaponIsEquipped())
		{
			return false;
		}
		string id = (currentWeapon.itemInstanceID ?? "").ToLowerInvariant();
		return id.Contains("cwk") || id.Contains("clockwork") || id.Contains("gun");
	}

	public bool CheckDaggerEquipped()
	{
		return currentWeaponType == WeaponType.Dagger;
	}

	internal void AttackHeld()
	{
		attackHeldLastFrame = true;
		if (NormalBowEquipped())
		{
			StartBowAttack();
		}
	}

	internal void AttackReleased()
	{
		bool wasHeld = attackHeldLastFrame;
		attackHeldLastFrame = false;
		if (wasHeld && bowReadyToFire)
		{
			BowRelease();
		}
	}

	internal void AttackRoot()
	{
		if (!CheckWeaponIsEquipped())
		{
			UnityEngine.Debug.Log("[DelusionPlayerWeapons] AttackRoot: no weapon equipped (punch via PortBootstrap)");
			return;
		}
		if (ClockworkGunEquipped())
		{
			ClockworkAttack();
			return;
		}
		CalculateNextAttack(false);
		if (currentAttack == AttackType.AttackTwo)
		{
			StartAttackTwo();
		}
		else
		{
			StartAttackOne();
		}
	}

	internal void PowerAttackRoot()
	{
		if (!CheckWeaponIsEquipped())
		{
			return;
		}
		if (ClockworkGunEquipped())
		{
			ClockworkPowerAttack();
			return;
		}
		CalculatePowerAttack();
		StartThrust();
	}

	private void AttackFromTransition()
	{
		StartAttackOne();
	}

	private void PowerFromTransition()
	{
		StartThrust();
	}

	private void CalculateNextAttack(bool wasPower = false)
	{
		if (wasPower)
		{
			currentAttack = AttackType.AttackOne;
			return;
		}
		currentAttack = currentAttack == AttackType.AttackOne ? AttackType.AttackTwo : AttackType.AttackOne;
		UnityEngine.Debug.Log($"[DelusionPlayerWeapons] next attack -> {currentAttack}");
	}

	private bool CheckAmmo()
	{
		var inv = DelusionInventory.Instance;
		return inv != null && inv.CheckItemInInventory("ammo", ItemRarity.Poor, false);
	}

	private void StartBowAttack()
	{
		if (!CheckAmmo())
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerWeapons] StartBowAttack: no ammo");
			CancelBowAttack();
			return;
		}
		bowReadyToFire = true;
		SetWeaponActionState(WeaponState.BowCharging, false);
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("BowCharge");
		}
	}

	public void BowRelease()
	{
		if (!bowReadyToFire)
		{
			return;
		}
		bowReadyToFire = false;
		FireBowAttack();
	}

	private int CalculateDamage(bool usesStamina, bool isPower)
	{
		int baseDamage = currentWeapon != null ? currentWeapon.ReturnStatValue() : 0;
		var ds = DelusionStats.Instance;
		int total = ds != null ? ds.CalculateFullWeaponDamage(baseDamage) : baseDamage + 10;
		if (usesStamina && ds != null)
		{
			total = ds.CalculateStamReducedWpnDamage(total);
		}
		if (isPower)
		{
			total = Mathf.RoundToInt(total * 1.5f);
		}
		if (ds != null)
		{
			total = ds.SyphonRingDamageMod(total);
		}
		return Mathf.Max(1, total);
	}

	public int GetCurrentWeaponStatModifiers()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.CalculateFullWeaponDamage(0) : 0;
	}

	private void StartAttackOne()
	{
		currentAttack = AttackType.AttackOne;
		EnableWeapon(false, smallStaminaAttack);
		MeleeRaycastDamage(false);
		AttackEndStuffLocal();
	}

	private void ComboAttackOne()
	{
		StartAttackOne();
	}

	private void StartAttackTwo()
	{
		currentAttack = AttackType.AttackTwo;
		EnableWeapon(false, smallStaminaAttack);
		MeleeRaycastDamage(false);
		AttackEndStuffLocal();
	}

	private void StartVertical()
	{
		currentAttack = AttackType.Vertical;
		EnableWeapon(false, largeStaminaAttack);
		MeleeRaycastDamage(false);
		AttackEndStuffLocal();
	}

	private void StartThrust()
	{
		currentAttack = AttackType.Thrust;
		EnableWeapon(true, largeStaminaAttack);
		MeleeRaycastDamage(true);
		AttackEndStuffLocal();
	}

	private void AttackEndStuffLocal()
	{
		SetWeaponActionState(WeaponState.ReturningToIdle, true);
	}

	private void MeleeRaycastDamage(bool isPower)
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return;
		}
		if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, 2.8f))
		{
			var stats = hit.collider.GetComponentInParent<EnemyStats>();
			if (stats != null)
			{
				int dmg = CalculateDamage(true, isPower);
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
				// Batch67: отравленное оружие (DelusionBuffs PoisonedWeapons).
				var save = DelusionSave.Instance;
				bool poisonedWeapons = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact("poisonedWeapons", out poisonedWeapons);
				}
				if (poisonedWeapons)
				{
					stats.ApplyPoison(5);
				}
				UnityEngine.Debug.Log($"[DelusionPlayerWeapons] melee hit dmg={dmg} power={isPower}");
				if (stats.currentHealth <= 0)
				{
					var qo = hit.collider.GetComponentInParent<QuestObject>();
					if (qo != null) qo.CallKilled();
				}
			}
		}
	}

	private void EnableWeapon(bool isPower, int staminaCost)
	{
		SetWeaponActionState(WeaponState.Attacking, false);
		if (ClockworkGunEquipped())
		{
			EnableClockworkWeapon(isPower);
			return;
		}
		var ds = DelusionStats.Instance;
		bool staminaOk = true;
		if (ds != null && staminaCost > 0)
		{
			staminaOk = ds.ChangeStamina(-staminaCost, true);
			if (!staminaOk)
			{
				UnityEngine.Debug.LogWarning($"[DelusionPlayerWeapons] not enough stamina for attack cost={staminaCost} (reduced damage)");
			}
		}
		if (playerAnims != null)
		{
			playerAnims.EnableWeaponEffects(CalculateDamage(true, isPower), isPower, !staminaOk);
		}
		else
		{
			UnityEngine.Debug.Log($"[DelusionPlayerWeapons] EnableWeapon power={isPower} cost={staminaCost} staminaOk={staminaOk}");
		}
	}

	private void EnableClockworkWeapon(bool isPower)
	{
		cwkWpnIsTransformed = true;
		ShootClockworkGun();
	}

	private void ShootClockworkGun()
	{
		if (!CheckAmmo())
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerWeapons] ShootClockworkGun: no ammo");
			return;
		}
		DepleteAmmo();
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return;
		}
		int dmg = CalculateDamage(false, false);
		if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, 40f))
		{
			var stats = hit.collider.GetComponentInParent<EnemyStats>();
			if (stats != null)
			{
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
				UnityEngine.Debug.Log($"[DelusionPlayerWeapons] clockwork gun hit dmg={dmg}");
			}
		}
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.cwkGunFire);
		}
	}

	private void QueueAttackOne()
	{
		nextAttack = AttackType.AttackOne;
	}

	private void QueueAttackTwo()
	{
		nextAttack = AttackType.AttackTwo;
	}

	private void CalculatePowerAttack()
	{
		nextAttack = AttackType.Thrust;
	}

	private void QueuePowerAttack()
	{
		nextAttack = AttackType.Thrust;
	}

	private void DepleteAmmo()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.RemoveItemByID("ammo", ItemRarity.Poor, false, 1, false);
		}
	}

	private void FireBowAttack()
	{
		if (!CheckAmmo())
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerWeapons] FireBowAttack: no ammo");
			return;
		}
		DepleteAmmo();
		SetWeaponActionState(WeaponState.Attacking, false);
		// Стрельный пул игрока (ArrowPool) — отдельный этап; сейчас хитскан по центру (документированное упрощение).
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return;
		}
		int dmg = CalculateDamage(false, false);
		if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, 40f))
		{
			var stats = hit.collider.GetComponentInParent<EnemyStats>();
			if (stats != null)
			{
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
				UnityEngine.Debug.Log($"[DelusionPlayerWeapons] bow hit dmg={dmg} (hitscan simplification)");
			}
		}
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.bowFire);
		}
		AttackEndStuffLocal();
	}

	private void CancelBowAttack()
	{
		bowReadyToFire = false;
		SetWeaponActionState(WeaponState.ReturningToIdle, true);
	}

	internal void BlockRoot()
	{
		if (!CheckWeaponIsEquipped())
		{
			return;
		}
		if (ClockworkGunEquipped())
		{
			BlockWithClockworkWeapon();
			return;
		}
		BlockStart();
	}

	private void BlockStart()
	{
		isBlocking = true;
		parryActive = parryTimer > 0f ? parryTimer : 0.35f;
		SetWeaponActionState(WeaponState.Blocking, false);
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("Block");
		}
	}

	public void BlockConstant()
	{
		m_blockDrainTimer += Time.unscaledDeltaTime;
		if (m_blockDrainTimer >= 1f)
		{
			m_blockDrainTimer = 0f;
			BlockUpdateEverySecond();
		}
	}

	private bool CheckBlockAnimPlaying()
	{
		return isBlocking;
	}

	public bool TryBlockEnemy(bool isParry)
	{
		if (!isBlocking)
		{
			return false;
		}
		// Успешный блок в окне парирования = парирование (урон 0 через ReduceBlockDamage).
		return true;
	}

	public void BlockCancel()
	{
		isBlocking = false;
		parryActive = 0f;
		SetWeaponActionState(WeaponState.ReturningToIdle, true);
	}

	[IteratorStateMachine(typeof(_003CDelayedBlockActivate_003Ed__81))]
	private IEnumerator DelayedBlockActivate()
	{
		return null;
	}

	public bool CheckCanParry()
	{
		return isBlocking && parryActive > 0f;
	}

	public bool CheckIsBlocking()
	{
		return isBlocking;
	}

	public int ReduceBlockDamage(float enemyDamage)
	{
		if (!isBlocking)
		{
			return Mathf.RoundToInt(enemyDamage);
		}
		if (parryActive > 0f)
		{
			UnityEngine.Debug.Log("[DelusionPlayerWeapons] PARRY! damage negated");
			return 0;
		}
		var ds = DelusionStats.Instance;
		int cost = Mathf.Max(1, Mathf.RoundToInt(enemyDamage * 0.5f));
		bool staminaOk = ds == null || ds.ChangeStamina(-cost, true);
		float reduced = staminaOk ? enemyDamage * 0.25f : enemyDamage * 0.6f;
		UnityEngine.Debug.Log($"[DelusionPlayerWeapons] blocked: {enemyDamage:F0} -> {reduced:F0} staminaOk={staminaOk}");
		return Mathf.Max(1, Mathf.RoundToInt(reduced));
	}

	public bool CheckEnemyInView(GameObject enemy)
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null || enemy == null)
		{
			return false;
		}
		Vector3 toEnemy = enemy.transform.position - cam.transform.position;
		float dist = toEnemy.magnitude;
		if (dist > 8f)
		{
			return false;
		}
		if (dist > 0.01f && Vector3.Angle(cam.transform.forward, toEnemy.normalized) > 70f)
		{
			return false;
		}
		RaycastHit hit;
		return !Physics.Raycast(cam.transform.position, toEnemy.normalized, out hit, dist, ~0, QueryTriggerInteraction.Ignore)
			|| hit.collider.gameObject == enemy || hit.collider.transform.IsChildOf(enemy.transform);
	}

	private void BlockUpdateEverySecond()
	{
		// Пассивный дрейф стамины в блоке — основная цена платится в ReduceBlockDamage.
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null && ds.characterStats.currentStamina <= 0f)
		{
			BlockCancel();
			UnityEngine.Debug.Log("[DelusionPlayerWeapons] block broken: no stamina");
		}
	}

	private void ConstantBlockUpdate()
	{
		BlockConstant();
	}

	private void BlockWithClockworkWeapon()
	{
		// Клокворк-оружие блокирует щитом-трансформом (упрощённо — тот же блок).
		ClockworkTransform();
		BlockStart();
	}

	private void ClockworkTransform()
	{
		SetWeaponActionState(WeaponState.Transforming, false);
		cwkWpnIsTransformed = true;
		if (playerAnims != null)
		{
			playerAnims.SetWeaponAnimation("ClockworkTransform");
		}
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.cwkTransform);
	}

	private void ClockworkTransformBack()
	{
		cwkWpnIsTransformed = false;
		SetWeaponActionState(WeaponState.ReturningToIdle, true);
	}

	private void ClockworkAttack()
	{
		if (!cwkWpnIsTransformed)
		{
			ClockworkTransform();
		}
		currentAttack = AttackType.Clockwork;
		EnableClockworkWeapon(false);
		AttackEndStuffLocal();
		ClockworkTransformBack();
	}

	private void ClockworkPowerAttack()
	{
		if (!cwkWpnIsTransformed)
		{
			ClockworkTransform();
		}
		currentAttack = AttackType.Clockwork;
		EnableClockworkWeapon(true);
		AttackEndStuffLocal();
		ClockworkTransformBack();
	}

	internal void BowReady()
	{
		bowReadyToFire = true;
	}

	internal void BlockStateEnter()
	{
		BlockStart();
	}

	internal void BlockStateExit()
	{
		if (isBlocking)
		{
			BlockCancel();
		}
	}

	internal void AttackAnimStart()
	{
	}

	internal void PowerAnimStart()
	{
	}

	internal void ClockworkAttackAnimStart()
	{
	}

	internal void ClockworkPowerAnimStart()
	{
	}

	internal void AttackClockworkEnd()
	{
	}

	internal void AttackClockworkPowerEnd()
	{
	}

	internal void AttackEnd()
	{
	}

	internal void PowerEnd()
	{
	}

	internal void WeaponAnimationComplete()
	{
	}

	internal void RefreshQuickWeapons()
	{
	}

	internal void UpdateCurrentWeapon(ItemInstance wpnItemInst)
	{
	}
}
