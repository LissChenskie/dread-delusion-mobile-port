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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
				UpdateCurrentWeapon(it);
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
		// Порт: playerAnims в оригинале назначается инспектором.
		if (playerAnims == null) playerAnims = FindObjectOfType<PlayerAnimations>();
		var sceneControl = DelusionSceneControl.Instance;
		if (sceneControl != null && sceneControl.OnSceneSwitch != null)
	{
			sceneControl.OnSceneSwitch.AddListener(RestartStates);
		}
		else
	{
			UnityEngine.Debug.LogError("[ERROR] DelusionPlayerWeapons cannot find the SceneControl OnSceneSwitch Unity Event.");
		}
		InvokeRepeating("BlockUpdateEverySecond", 1f, 1f);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		CancelInvoke();
	}

	private void Update()
	{
		if (isBlocking && parryActive > 0f) parryActive -= Time.deltaTime;
	}

	public void RestartStates(string sceneName)
	{
		currentWeapon = null;
		_currentWeaponState = WeaponState.Holstered;
		currentAttack = AttackType.None;
		StopAllCoroutines();
		attackIsDelayed = false;
		cwkWpnIsTransformed = false;
		if (!sceneName.Contains("DelusionMenu"))
	{
			var dm = DelusionManager.Instance;
			player = dm != null ? dm.GetPlayer(false) : null;
			if (player != null)
	{
				playerAnims = player.GetComponentInParent<PlayerAnimations>();
				if (playerAnims != null) playerAnims.DisableAllWeapons();
			}
		}
	}

	internal void IdleAnim()
	{
		_currentWeaponState = WeaponState.Idle;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		currentAttack = AttackType.None;
		if (idleAttackClick != IdleAttackClick.None)
	{
			var input = DelusionInput.Instance;
			if (input != null && input.isPressingAttack && currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
				StartBowAttack();
			}
			else if (idleAttackClick == IdleAttackClick.NormalAttack)
	{
				StartAttackOne();
			}
			else if (idleAttackClick == IdleAttackClick.PowerAttack)
	{
				CalculatePowerAttack();
			}
		}
		idleAttackClick = IdleAttackClick.None;
		bowReadyToFire = false;
	}

	private void AttackClickedDuringReturnToIdle()
	{
		var input = DelusionInput.Instance;
		if (input != null && input.isPressingAttack && currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
			StartBowAttack();
			idleAttackClick = IdleAttackClick.None;
			return;
		}
		if (idleAttackClick == IdleAttackClick.NormalAttack)
	{
			StartAttackOne();
			idleAttackClick = IdleAttackClick.None;
			return;
		}
		if (idleAttackClick == IdleAttackClick.PowerAttack)
	{
			CalculatePowerAttack();
			idleAttackClick = IdleAttackClick.None;
		}
	}

	private void ResetPlayerActionsToIdle()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
	}

	private void SetWeaponActionState(WeaponState newState, bool playerStaysIdle)
	{
		_currentWeaponState = newState;
		if (newState == WeaponState.Holstered || newState == WeaponState.Switching || newState == WeaponState.Inactive)
	{
			cwkWpnIsTransformed = false;
		}
		if (newState == WeaponState.Holstered || newState == WeaponState.Idle)
	{
			var actions = DelusionPlayerActions.Instance;
			if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
				actions.playerState = DelusionPlayerActions.PlayerState.Idle;
			}
			currentAttack = AttackType.None;
			return;
		}
		if (!playerStaysIdle)
	{
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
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
		if (playerAnims == null) return false;
		string clip = playerAnims.GetWeaponAnimationClipName();
		return clip.Contains("idle") || clip.Contains("idleAlt") || clip.Contains("cwk_Idle") || clip.Contains("idle_bows") || clip.Contains("idle_bowsStealth") || clip.Contains("cwk_Idle_bows") || clip.Contains("idle_bowsSprint") || clip.Contains("BowAttackReturn_bows") || clip.Contains("BowAttackReturn_bowsStealth") || clip.Contains("idle_DaggersAlt") || clip.Contains("idle_DaggersBored") || clip.Contains("runLoop_DaggersAlt") || clip.Contains("idle_DaggersSteath") || clip.Contains("cwk_Idle_Daggers") || clip.Contains("idle_GSwords") || clip.Contains("runLoop_GSwordsAlt") || clip.Contains("idle_GSwordsStealth") || clip.Contains("bored_GSwords") || clip.Contains("cwk_Idle_GSwords") || clip.Contains("runLoop") || clip.Contains("runLoopAlt") || clip.Contains("runStart") || clip.Contains("runEnd") || clip.Contains("bored") || clip.Contains("stealth") || clip.Contains("sprint");
	}

	internal bool CheckWeaponIsEquipped()
	{
		var eq = DelusionEquipment.Instance;
		if (eq != null)
	{
			eq.RefreshQuickWeapons();
			eq.RefreshAmmo();
		}
		if (currentWeapon != null && currentWeapon.isEquipped) return true;
		cwkWpnIsTransformed = false;
		_currentWeaponState = WeaponState.Holstered;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		currentAttack = AttackType.None;
		return false;
	}

	public bool CheckShroomweaveWeapon()
	{
		if (!CheckWeaponIsEquipped() || currentWeapon == null) return false;
		return currentWeaponRarity == ItemRarity.Shroomweave;
	}

	internal void UnholsteredWeaponSwitch()
	{
		if (!CheckWeaponAnimationIsIdle()) return;
		_currentWeaponState = WeaponState.Switching;
		cwkWpnIsTransformed = false;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("holster");
	}

	internal void HolsterWeapon()
	{
		if (!CheckWeaponAnimationIsIdle()) return;
		_currentWeaponState = WeaponState.Holstering;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("holster");
		ApplyWeaponRigVisibility(true);
	}

	public void InstantHolster()
	{
		if (_currentWeaponState == WeaponState.Holstered) return;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponAnimation("away");
			playerAnims.DisableAllWeapons();
		}
		_currentWeaponState = WeaponState.Holstered;
		cwkWpnIsTransformed = false;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		currentAttack = AttackType.None;
		ApplyWeaponRigVisibility(true);
	}

	internal void HolsterAnim()
	{
		if (playerAnims != null) playerAnims.DisableAllWeapons();
		if (_currentWeaponState == WeaponState.Switching)
	{
			var eq = DelusionEquipment.Instance;
			if (eq != null) eq.SwitchWeapon();
			UnholsterWeapon();
		}
		if (_currentWeaponState == WeaponState.Holstering)
	{
			_currentWeaponState = WeaponState.Holstered;
			cwkWpnIsTransformed = false;
			var actions = DelusionPlayerActions.Instance;
			if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
				actions.playerState = DelusionPlayerActions.PlayerState.Idle;
			}
			currentAttack = AttackType.None;
		}
	}

	internal void UnholsterWeapon()
	{
		if (!CheckWeaponIsEquipped()) return;
		_currentWeaponState = WeaponState.ReturningToIdle;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		if (playerAnims != null)
	{
			playerAnims.CalculateActiveWeapon(currentWeapon);
			playerAnims.SetWeaponAnimation("unsheathe");
		}
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.weaponDraw);
	var input = DelusionInput.Instance;
	if (input != null) input._isPressingAttack = 0f;
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed && playerAnims != null && playerAnims.bowWeapon != null)
	{
			if (!CheckAmmo()) playerAnims.bowWeapon.ToggleArrows(false);
			else playerAnims.bowWeapon.ToggleSingleArrow(currentWeaponRarity, true);
		}
		ApplyWeaponRigVisibility(false);
	}

	private IEnumerator AttackClickDelay()
	{
		attackIsDelayed = true;
		yield return new WaitForSeconds(attackClickDelay);
		attackIsDelayed = false;
	}

	public bool AmmoWeaponEquipped()
	{
		return NormalBowEquipped() || ClockworkGunEquipped();
	}

	private bool NormalBowEquipped()
	{
		return currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed;
	}

	private bool ClockworkGunEquipped()
	{
		return (currentWeaponType == WeaponType.Dagger || currentWeaponType == WeaponType.Greatsword) && cwkWpnIsTransformed;
	}

	public bool CheckDaggerEquipped()
	{
		return currentWeaponType == WeaponType.Dagger;
	}

	internal void AttackHeld()
	{
		if (currentWeaponType != WeaponType.Bow || cwkWpnIsTransformed) return;
		var actions = DelusionPlayerActions.Instance;
		if (actions == null || !actions.CheckIfPlayerActive()) return;
		if (actions.playerState != DelusionPlayerActions.PlayerState.Idle) return;
		if (_currentWeaponState != WeaponState.Idle) return;
		if (currentWeaponType != WeaponType.Bow || cwkWpnIsTransformed) return;
		StartBowAttack();
		attackHeldLastFrame = true;
	}

	internal void AttackReleased()
	{
		var input = DelusionInput.Instance;
		if (input != null && input.isPressingAttack == attackHeldLastFrame)
	{
			attackHeldLastFrame = false;
			return;
		}
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed) BowRelease();
		attackHeldLastFrame = false;
	}

	internal void AttackRoot()
	{
		if (attackIsDelayed)
	{
			var input = DelusionInput.Instance;
			if (input != null) input._isPressingAttack = 0f;
			return;
		}
		if (!CheckWeaponIsEquipped()) return;
		if (playerAnims != null) playerAnims.CalculateActiveWeapon(currentWeapon);
		var actions = DelusionPlayerActions.Instance;
		bool playerActive = actions != null && actions.CheckIfPlayerActive();
		if (playerActive && actions.playerState == DelusionPlayerActions.PlayerState.Idle)
	{
			if (_currentWeaponState == WeaponState.Holstered) UnholsterWeapon();
			else if (_currentWeaponState == WeaponState.Idle) StartAttackOne();
		}
		else
	{
			if (_currentWeaponState == WeaponState.Attacking)
	{
				if (currentAttack == AttackType.AttackOne)
	{
					if (nextAttack == AttackType.None) nextAttack = AttackType.AttackTwo;
				}
				else if (currentAttack == AttackType.AttackTwo)
	{
					if (nextAttack == AttackType.None) nextAttack = AttackType.AttackOne;
				}
				else if (currentAttack == AttackType.BowFire)
	{
					var input = DelusionInput.Instance;
					if (input != null) input._isPressingAttack = 0f;
				}
				else
	{
					if (nextAttack == AttackType.None) nextAttack = AttackType.AttackOne;
				}
				if (playerAnims != null) playerAnims.SetWeaponBool("attack1", true);
			}
			else if (_currentWeaponState == WeaponState.ReturningToIdle || _currentWeaponState == WeaponState.StrongReturningToIdle)
	{
				// Оригинал: switch по currentAttack (jump table восстановлен по блокам ISIL).
				switch (currentAttack)
	{
					case AttackType.AttackTwo:
						StartAttackTwo();
						break;
					case AttackType.AttackOne:
						ComboAttackOne();
						break;
					case AttackType.Clockwork:
						ClockworkAttack();
						break;
					default:
						idleAttackClick = IdleAttackClick.NormalAttack;
						break;
				}
			}
			else if (_currentWeaponState == WeaponState.Blocking)
	{
				StartAttackOne();
				BlockCancel();
			}
			else if (_currentWeaponState == WeaponState.Transforming)
	{
				if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
					var input = DelusionInput.Instance;
					if (input != null) input._isPressingAttack = 0f;
				}
			}
		}
		if (!overrideAttackDelayForUnfiredBow)
	{
			StopAllCoroutines();
			StartCoroutine(AttackClickDelay());
		}
		overrideAttackDelayForUnfiredBow = false;
	}

	internal void PowerAttackRoot()
	{
		if (!CheckWeaponIsEquipped()) return;
		if (playerAnims != null) playerAnims.CalculateActiveWeapon(currentWeapon);
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed) return;
		var st = _currentWeaponState;
		if (st <= WeaponState.Idle)
	{
			if (st == WeaponState.Holstered) UnholsterWeapon();
			else if (st == WeaponState.Idle) CalculatePowerAttack();
			return;
		}
		if (st == WeaponState.ReturningToIdle || st == WeaponState.StrongReturningToIdle)
	{
			if (currentAttack == AttackType.None)
	{
				idleAttackClick = IdleAttackClick.PowerAttack;
				return;
			}
			CalculatePowerAttack();
			return;
		}
		if (st == WeaponState.Blocking)
	{
			CalculatePowerAttack();
			BlockCancel();
			return;
		}
		if (st != WeaponState.Attacking) return;
		if (currentAttack != AttackType.AttackOne && currentAttack != AttackType.AttackTwo) return;
		if (playerAnims != null) playerAnims.SetWeaponBool("attack1", false);
		if (nextAttack == AttackType.None)
	{
			var actions = DelusionPlayerActions.Instance;
			bool thrust = actions != null && actions.moveState == DelusionPlayerActions.MoveState.movingForwards;
			nextAttack = thrust ? AttackType.Thrust : AttackType.Vertical;
		}
	}

	private void AttackFromTransition()
	{
		// Оригинал: jump table по currentAttack (восстановлен по блокам AttackRoot ISIL).
		switch (currentAttack)
	{
			case AttackType.AttackTwo:
				StartAttackTwo();
				break;
			case AttackType.AttackOne:
				ComboAttackOne();
				break;
			case AttackType.Clockwork:
				ClockworkAttack();
				break;
			default:
				idleAttackClick = IdleAttackClick.NormalAttack;
				break;
		}
	}

	private void PowerFromTransition()
	{
		if (currentAttack == AttackType.None)
	{
			idleAttackClick = IdleAttackClick.PowerAttack;
			return;
		}
		CalculatePowerAttack();
	}

	private void CalculateNextAttack(bool wasPower = false)
	{
		bowReadyToFire = false;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponBool("attack1", false);
			playerAnims.DisableAllWeaponClips();
		}
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
			nextAttack = AttackType.None;
			if (playerAnims != null && playerAnims.bowWeapon != null)
	{
				if (!CheckAmmo()) playerAnims.bowWeapon.ToggleArrows(false);
				else playerAnims.bowWeapon.ToggleSingleArrow(currentWeaponRarity, true);
			}
		}
		if (currentWeaponType == WeaponType.Dagger && !cwkWpnIsTransformed) nextAttack = AttackType.None;
		if (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed) nextAttack = AttackType.None;
		switch (nextAttack)
	{
			case AttackType.AttackOne:
				ComboAttackOne();
				nextAttack = AttackType.None;
				return;
			case AttackType.AttackTwo:
				StartAttackTwo();
				nextAttack = AttackType.None;
				return;
			case AttackType.Vertical:
				StartVertical();
				nextAttack = AttackType.None;
				return;
			case AttackType.Thrust:
				StartThrust();
				nextAttack = AttackType.None;
				return;
			default:
				_currentWeaponState = wasPower ? WeaponState.StrongReturningToIdle : WeaponState.ReturningToIdle;
				var actions = DelusionPlayerActions.Instance;
				if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
				nextAttack = AttackType.None;
				return;
		}
	}

	private bool CheckAmmo()
	{
		var inv = DelusionInventory.Instance;
		var item = inv != null ? inv.GetItemFromInvAnyRarity("ammo") : null;
		var eq = DelusionEquipment.Instance;
		if (eq != null) eq.RefreshAmmo();
		return item != null && item.amount >= 1;
	}

	private void StartBowAttack()
	{
		if (currentWeaponType != WeaponType.Bow) return;
		if (!CheckAmmo())
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("ammo", "NOTE_AMMO_DEPLETED", false);
			if (playerAnims != null && playerAnims.bowWeapon != null) playerAnims.bowWeapon.ToggleArrows(false);
			return;
		}
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.bowDraw);
		if (playerAnims != null && playerAnims.bowWeapon != null)
	{
			if (!CheckAmmo()) playerAnims.bowWeapon.ToggleArrows(false);
			else playerAnims.bowWeapon.ToggleSingleArrow(currentWeaponRarity, true);
		}
		_currentWeaponState = WeaponState.BowCharging;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.BowFire;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponBool("bowCharging", true);
			playerAnims.SetWeaponAnimation("bowCharge");
		}
	}

	public void BowRelease()
	{
		if (!CheckWeaponIsEquipped()) return;
		if (playerAnims != null) playerAnims.CalculateActiveWeapon(currentWeapon);
		if (currentWeaponType != WeaponType.Bow || cwkWpnIsTransformed) return;
		if (!bowReadyToFire) { CancelBowAttack(); return; }
		DepleteAmmo();
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeStamina(largeStaminaAttack, false, 1f);
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.bowFire);
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.BowFire;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponTrigger("bowFire");
			playerAnims.SetWeaponBool("bowCharging", false);
		}
		bowReadyToFire = false;
		if (playerAnims != null && playerAnims.bowWeapon != null) playerAnims.bowWeapon.ToggleArrows(false);
		// Порт: синхронный рейкаст-урон (стрельный пул — анимационный пайплайн).
		ShootBowHitscan();
	}

	private int CalculateDamage(bool usesStamina, bool isPower)
	{
		if (currentWeapon == null) return 0;
		float dmg = (float)currentWeapon.ReturnStatValue();
		dmg = (int)Math.Round(dmg * 0.9f * 1.5f);
		if (isPower) dmg = (int)Math.Round(dmg + dmg);
		var ds = DelusionStats.Instance;
		if (ds == null) return (int)dmg;
		if (!usesStamina) return ds.CalculateFullWeaponDamage((int)dmg);
		return ds.CalculateStamReducedWpnDamage((int)dmg);
	}

	public int GetCurrentWeaponStatModifiers()
	{
		if (currentWeapon == null || currentWeapon.item == null) return 0;
		string id = currentWeapon.item.itemID ?? "";
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return 0;
		var cs = ds.characterStats;
		float a = cs.damage != null ? cs.damage.GetValue() : 0f;
		float b = cs.agility != null ? cs.agility.GetValue() : 0f;
		if (id.Contains("bow") || id.Contains("dagger"))
	{
			return (int)(a * 0.7f + b * 0.3f);
		}
		if (id.Contains("greatsword"))
	{
			return (int)a;
		}
		return (int)(a * 0.9f + b * 0.1f);
	}

	private void StartAttackOne()
	{
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
			overrideAttackDelayForUnfiredBow = true;
			return;
		}
		if (currentWeaponRarity == (ItemRarity)4 && cwkWpnIsTransformed)
	{
			ClockworkAttack();
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(smallStaminaAttack, false, 1f)) return;
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.weaponSlash);
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.AttackOne;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("attack1Trig");
		// Порт: синхронный рейкаст-урон (анимационный пайплайн PlayerAnimations — стаб).
		MeleeRaycastDamage(false);
	}

	private void ComboAttackOne()
	{
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed) return;
		if (currentWeaponType == WeaponType.Dagger && cwkWpnIsTransformed) return;
		if (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed) return;
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(smallStaminaAttack, false, 1f)) return;
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.AttackOne;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("combo1Trig");
		MeleeRaycastDamage(false);
	}

	private void StartAttackTwo()
	{
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed) return;
		if (currentWeaponType == WeaponType.Dagger && cwkWpnIsTransformed) return;
		if (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed) return;
		if (currentWeaponRarity == (ItemRarity)4 && cwkWpnIsTransformed)
	{
			ClockworkAttack();
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(smallStaminaAttack, false, 1f)) return;
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.AttackTwo;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("combo2Trig");
		MeleeRaycastDamage(false);
	}

	private void StartVertical()
	{
		if (currentWeaponType == WeaponType.Bow)
	{
			if (!cwkWpnIsTransformed) return;
			if (currentWeaponRarity == (ItemRarity)4) { ClockworkPowerAttack(); return; }
		}
		else if (currentWeaponType == WeaponType.Dagger && cwkWpnIsTransformed) { ClockworkAttack(); return; }
		else if (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed) { ClockworkAttack(); return; }
		else if (currentWeaponRarity == (ItemRarity)4 && cwkWpnIsTransformed) { ClockworkPowerAttack(); return; }
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(largeStaminaAttack, false, 1f)) return;
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.Vertical;
		if (playerAnims != null) playerAnims.SetWeaponAnimation("attackVerticalCharge");
		MeleeRaycastDamage(false);
	}

	private void StartThrust()
	{
		if (currentWeaponType == WeaponType.Bow)
	{
			if (!cwkWpnIsTransformed) return;
			if (currentWeaponRarity == (ItemRarity)4) { ClockworkPowerAttack(); return; }
		}
		else if (currentWeaponType == WeaponType.Dagger && cwkWpnIsTransformed) { ClockworkAttack(); return; }
		else if (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed) { ClockworkAttack(); return; }
		else if (currentWeaponRarity == (ItemRarity)4 && cwkWpnIsTransformed) { ClockworkPowerAttack(); return; }
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(largeStaminaAttack, false, 1f)) return;
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.Thrust;
		if (playerAnims != null) playerAnims.SetWeaponAnimation("attackThrustCharge");
		MeleeRaycastDamage(true);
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
		int dmg = CalculateDamage(true, isPower);
		var ds = DelusionStats.Instance;
		bool staminaOk = ds != null && ds.CheckStamina(staminaCost);
		if (playerAnims != null) playerAnims.EnableWeaponEffects(dmg, isPower, !staminaOk);
	}

	private void EnableClockworkWeapon(bool isPower)
	{
		int dmg = CalculateDamage(true, isPower);
		if (playerAnims != null) playerAnims.EnableClockworkTransformEffects(dmg, isPower);
	}

	private void ShootClockworkGun()
	{
		if (currentWeapon == null) return;
		int dmg = (int)Math.Round((float)currentWeapon.ReturnStatValue() * 0.9f * 1.5f);
		var ds = DelusionStats.Instance;
		if (ds != null) dmg = ds.CalculateFullWeaponDamage(dmg);
		if (playerAnims != null) playerAnims.EnableClockworkTransformEffects(dmg, false);
		DepleteAmmo();
	}

	private void QueueAttackOne()
	{
		if (nextAttack == AttackType.None) nextAttack = AttackType.AttackOne;
		if (playerAnims != null) playerAnims.SetWeaponBool("attack1", true);
	}

	private void QueueAttackTwo()
	{
		if (nextAttack == AttackType.None) nextAttack = AttackType.AttackTwo;
		if (playerAnims != null) playerAnims.SetWeaponBool("attack1", true);
	}

	private void CalculatePowerAttack()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.moveState == DelusionPlayerActions.MoveState.movingForwards) StartThrust();
		else StartVertical();
	}

	private void QueuePowerAttack()
	{
		if (playerAnims != null) playerAnims.SetWeaponBool("attack1", false);
		if (nextAttack == AttackType.None)
	{
			var actions = DelusionPlayerActions.Instance;
			bool thrust = actions != null && actions.moveState == DelusionPlayerActions.MoveState.movingForwards;
			nextAttack = thrust ? AttackType.Thrust : AttackType.Vertical;
		}
	}

	private void DepleteAmmo()
	{
		var inv = DelusionInventory.Instance;
		if (inv == null) return;
		var item = inv.GetItemFromInvAnyRarity("ammo");
		if (item != null) inv.DepleteStackableItem(item, 1);
		var eq = DelusionEquipment.Instance;
		if (eq != null) eq.RefreshAmmo();
	}

	private void ShootBowHitscan()
	{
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
			}
		}
	}

	private void FireBowAttack()
	{
		DepleteAmmo();
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeStamina(largeStaminaAttack, false, 1f);
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.BowFire;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponTrigger("bowFire");
			playerAnims.SetWeaponBool("bowCharging", false);
		}
		bowReadyToFire = false;
		if (playerAnims != null && playerAnims.bowWeapon != null) playerAnims.bowWeapon.ToggleArrows(false);
	}

	private void CancelBowAttack()
	{
		_currentWeaponState = WeaponState.Idle;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.WeaponAction)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		currentAttack = AttackType.None;
		if (playerAnims != null) playerAnims.SetWeaponBool("bowCharging", false);
		bowReadyToFire = false;
	}

	internal void BlockRoot()
	{
		if (!CheckWeaponIsEquipped()) return;
		if (playerAnims != null) playerAnims.CalculateActiveWeapon(currentWeapon);
		if (currentWeaponType == WeaponType.Bow && !cwkWpnIsTransformed)
	{
			if (bowReadyToFire) { CancelBowAttack(); return; }
			if (currentWeaponRarity == (ItemRarity)4) { BlockWithClockworkWeapon(); return; }
			return;
		}
		if (currentWeaponRarity == (ItemRarity)4) { BlockWithClockworkWeapon(); return; }
		if (playerAnims == null) return;
		if (playerAnims.GetWeaponAnimationClipName().Contains("blockStart")) return;
		if (playerAnims.GetWeaponAnimationClipName().Contains("blockLoop")) return;
		if (_currentWeaponState == WeaponState.Idle || _currentWeaponState == WeaponState.ReturningToIdle || _currentWeaponState == WeaponState.Blocking)
	{
			BlockStart();
		}
	}

	private void BlockStart()
	{
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeStamina(smallStaminaAttack, true, 1f);
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.weaponSlash);
		_currentWeaponState = WeaponState.Blocking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		if (playerAnims != null)
	{
			playerAnims.SetWeaponBool("blocking", true);
			playerAnims.SetWeaponAnimation("blockStart");
		}
		parryActive = parryTimer;
		isBlocking = true;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("parryBuckler")) parryActive *= 1.5f;
	}

	public void BlockConstant()
	{
	}

	private bool CheckBlockAnimPlaying()
	{
		if (playerAnims == null) return false;
		if (playerAnims.GetWeaponAnimationClipName().Contains("blockStart")) return true;
		if (playerAnims.GetWeaponAnimationClipName().Contains("blockLoop")) return true;
		return playerAnims.GetWeaponAnimationClipName().Contains("blockEnd");
	}

	public bool TryBlockEnemy(bool isParry)
	{
		if (!isBlocking) return false;
		var ds = DelusionStats.Instance;
		bool ok = ds != null && ds.ChangeStamina(smallStaminaAttack, true, 1f);
		if (!ok)
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("[BLOCK] fail, no stamina");
			if (CheckBlockAnimPlaying() && playerAnims != null) playerAnims.SetWeaponAnimation("blockNoStam");
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(audio.outOfBreath);
			isBlocking = false;
			if (playerAnims != null) playerAnims.SetWeaponBool("blocking", false);
			return false;
		}
		if (CheckBlockAnimPlaying() && playerAnims != null) playerAnims.SetWeaponAnimation("blockDamage");
		if (isParry)
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.weaponParry);
		}
		return true;
	}

	public void BlockCancel()
	{
		isBlocking = false;
		if (playerAnims != null) playerAnims.SetWeaponBool("blocking", false);
	}

	private IEnumerator DelayedBlockActivate()
	{
		yield return new WaitForSeconds(0.05f);
		isBlocking = true;
	}

	public bool CheckCanParry()
	{
		if (parryActive <= 0f) return false;
		return isBlocking;
	}

	public bool CheckIsBlocking()
	{
		return isBlocking;
	}

	public int ReduceBlockDamage(float enemyDamage)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float denom = cs != null && cs.maxStamina != null ? cs.maxStamina.GetValue() : 0f;
		float ratio = denom != 0f ? cs.currentStamina / denom : float.PositiveInfinity;
		ratio = Mathf.Clamp01(ratio);
		float mult = Mathf.Clamp01(0.5f - ratio);
		float reduced = mult * enemyDamage;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("ringSturdy")) reduced *= 0.25f;
		return (int)reduced;
	}

	public bool CheckEnemyInView(GameObject enemy)
	{
		var dm = DelusionManager.Instance;
		var playerGo = dm != null ? dm.GetPlayer(false) : null;
		var raycast = playerGo != null ? playerGo.GetComponent<PlayerRaycast>() : null;
		if (raycast == null) return false;
		bool inView = raycast.EnemyInView(enemy);
		if (!inView)
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("[BLOCK] Failed, out of range");
		}
		return raycast.EnemyInView(enemy);
	}

	private void BlockUpdateEverySecond()
	{
		if (!isBlocking) return;
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeStamina(-2, true, 1f);
	}

	private void ConstantBlockUpdate()
	{
		if (parryActive > 0f) parryActive -= Time.deltaTime;
	}

	private void BlockWithClockworkWeapon()
	{
		if (cwkWpnIsTransformed)
	{
			if (_currentWeaponState == WeaponState.Idle || _currentWeaponState == WeaponState.ReturningToIdle)
	{
				_currentWeaponState = WeaponState.Transforming;
				var actions = DelusionPlayerActions.Instance;
				if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
				cwkWpnIsTransformed = false;
				if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkTransBack");
				CheckAmmo();
			}
			return;
		}
		if (_currentWeaponState == WeaponState.Idle || _currentWeaponState == WeaponState.ReturningToIdle)
	{
			_currentWeaponState = WeaponState.Transforming;
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
			cwkWpnIsTransformed = true;
			if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkTrans");
			CheckAmmo();
		}
	}

	private void ClockworkTransform()
	{
		_currentWeaponState = WeaponState.Transforming;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		cwkWpnIsTransformed = true;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkTrans");
		CheckAmmo();
	}

	private void ClockworkTransformBack()
	{
		_currentWeaponState = WeaponState.Transforming;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		cwkWpnIsTransformed = false;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkTransBack");
		CheckAmmo();
	}

	private void ClockworkAttack()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(smallStaminaAttack, false, 1f)) return;
		bool needsAmmo = (currentWeaponType == WeaponType.Dagger && cwkWpnIsTransformed) || (currentWeaponType == WeaponType.Greatsword && cwkWpnIsTransformed);
		if (needsAmmo && !CheckAmmo())
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("ammo", "NOTE_AMMO_DEPLETED", false);
			return;
		}
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.Clockwork;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkAttack");
	}

	private void ClockworkPowerAttack()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.ChangeStamina(largeStaminaAttack, false, 1f)) return;
		_currentWeaponState = WeaponState.Attacking;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.WeaponAction;
		currentAttack = AttackType.Clockwork;
		if (playerAnims != null) playerAnims.SetWeaponTrigger("cwkPower");
	}

	internal void BowReady()
	{
		bowReadyToFire = true;
	}

	internal void BlockStateEnter()
	{
		isBlocking = true;
	}

	internal void BlockStateExit()
	{
		isBlocking = false;
	}

	internal void AttackAnimStart()
	{
		EnableWeapon(false, smallStaminaAttack);
	}

	internal void PowerAnimStart()
	{
		EnableWeapon(true, largeStaminaAttack);
	}

	internal void ClockworkAttackAnimStart()
	{
		if ((currentWeaponType == WeaponType.Dagger || currentWeaponType == WeaponType.Greatsword) && cwkWpnIsTransformed)
	{
			ShootClockworkGun();
			return;
		}
		if (currentWeapon == null) return;
		int dmg = (int)Math.Round((float)currentWeapon.ReturnStatValue() * 0.9f * 1.5f);
		var ds = DelusionStats.Instance;
		if (ds != null) dmg = ds.CalculateStamReducedWpnDamage(dmg);
		if (playerAnims != null) playerAnims.EnableClockworkTransformEffects(dmg, false);
	}

	internal void ClockworkPowerAnimStart()
	{
		int dmg = CalculateDamage(true, true);
		if (playerAnims != null) playerAnims.EnableClockworkTransformEffects(dmg, true);
	}

	internal void AttackClockworkEnd()
	{
		CalculateNextAttack(false);
	}

	internal void AttackClockworkPowerEnd()
	{
		CalculateNextAttack(true);
	}

	internal void AttackEnd()
	{
		CalculateNextAttack(false);
	}

	internal void PowerEnd()
	{
		CalculateNextAttack(true);
	}

	internal void WeaponAnimationComplete()
	{
	}

	internal void RefreshQuickWeapons()
	{
		var eq = DelusionEquipment.Instance;
		if (eq != null)
	{
			eq.RefreshQuickWeapons();
			eq.RefreshAmmo();
		}
	}

	internal void UpdateCurrentWeapon(ItemInstance wpnItemInst)
	{
		currentWeapon = wpnItemInst;
		if (wpnItemInst == null) return;
		currentWeaponRarity = wpnItemInst.rarity;
		string id = wpnItemInst.item != null ? (wpnItemInst.item.itemID ?? "") : "";
		if (id.Contains("sword")) currentWeaponType = WeaponType.Sword;
		else if (id.Contains("dagger")) currentWeaponType = WeaponType.Dagger;
		else if (id.Contains("greatsword")) currentWeaponType = WeaponType.Greatsword;
		else if (id.Contains("bow")) currentWeaponType = WeaponType.Bow;
		else UnityEngine.Debug.LogError("[Player Weapon Error] Trying to update weapon (DelusionPlayerWeapon.UpdateCurrentWeapon) but the weapon ID is not in the list: " + id);
	}
}
