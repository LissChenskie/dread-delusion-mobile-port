using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DelusionPlayerSpell : MonoSingleton<DelusionPlayerSpell>
{
	private delegate void Callback();

	public enum SpellState
	{
		None = 0,
		Charging = 1,
		Cancelling = 2,
		Firing = 3,
		Lore = 4,
		SpellShield = 5
	}

	public enum SummonType
	{
		Skeleton = 0,
		Archer = 1,
		Shield = 2,
		Caster = 3,
		Spider = 4
	}

	[Serializable]
	public class SummonReferences
	{
		public SummonType type;

		public GameObject summonPrefab;

		public int namePoolSize;

		public string namePoolPrefix;

		[NonSerialized]
		public int namePoolIndex;

		public string GetNewSummonName()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public DelusionPlayerSpell _003C_003E4__this;

		public int spawnerIndex;

		internal void _003CDelayedSummon_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDelayedReturnToIdle_003Ed__52 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerSpell _003C_003E4__this;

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
		public _003CDelayedReturnToIdle_003Ed__52(int _003C_003E1__state)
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
	private sealed class _003CDelayedSpellShield_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerSpell _003C_003E4__this;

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
		public _003CDelayedSpellShield_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CDelayedSummon_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerSpell _003C_003E4__this;

		public int spawnerIndex;

		public Vector3 position;

		public float delay;

		private _003C_003Ec__DisplayClass81_0 _003C_003E8__1;

		public SummonType type;

		public bool useCharm;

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
		public _003CDelayedSummon_003Ed__81(int _003C_003E1__state)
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
	private sealed class _003CTurnOffBook_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerSpell _003C_003E4__this;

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
		public _003CTurnOffBook_003Ed__54(int _003C_003E1__state)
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

	[Header("Values")]
	public float cancelTime;

	[Header("Assignments")]
	public GameObject castBarParent;

	private Image castBar;

	private ItemInstance currentSpell;

	[SerializeField]
	private SpellState _currentSpellState;

	private float castCharge;

	private float chargeOverTime;

	[HideInInspector]
	public PlayerAnimations playerAnims;

	private GameObject player;

	public SpellEffectActivator spellEffects;

	public SpellEffect summonEffect;

	public float summonDelay;

	private int loreManaCost;

	private LoreTrigger loreTriggerScript;

	private CharmTrigger charmTriggerScript;

	private bool loreNotCharm;

	public bool teleportEquipped;

	public bool canTeleport;

	public bool teleportBlocked;

	public bool spellShieldActive;

	public Transform teleportTransform;

	private float cancelTimer;

	public SummonReferences[] summonReferences;

	private List<EnemySpawner> summonSpawners;

	private Dictionary<SummonType, SummonReferences> summons;

	private EnemyController charmed;

	// Порт (batch56): каст спеллов — зарядка/отмена/огонь, мана-стоимости, эффекты по ID предмета.
	// Пулы ракет берём с PlayerAnimations (fireballPool и др. — поля сцены).
	public SpellState currentSpellState => _currentSpellState;

	private float m_shieldDrainTimer;
	private float m_charmTimer;

	public override void Init()
	{
		summons = new Dictionary<SummonType, SummonReferences>();
		charmed = null;
		if (summonReferences != null)
	{
			foreach (var r in summonReferences)
	{
				if (r == null) continue;
				summons[r.type] = r;
				r.namePoolIndex = UnityEngine.Random.Range(0, r.namePoolSize);
			}
		}
		if (castBarParent != null)
	{
			castBar = castBarParent.GetComponentInParent<Image>();
			castBarParent.SetActive(false);
		}
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.OnPlayerDeath += ReturnToIdle;
		var sc = DelusionSceneControl.Instance;
		if (sc != null && sc.OnSceneSwitch != null)
	{
			sc.OnSceneSwitch.AddListener(RestartStates);
		}
		else
	{
			UnityEngine.Debug.LogError("PlayerActions cannot find the SceneControl OnSceneSwitch Unity Event.");
		}
	}

	public override void OnDestroy()
	{
	}

	public void RestartStates(string sceneName)
	{
		CancelSpellShield();
		ReturnToIdle();
		EndCharm();
	}

	private void Update()
	{
		switch (_currentSpellState)
		{
			case SpellState.Charging:
				UpdateCharging();
				break;
			case SpellState.Cancelling:
				UpdateCancelling();
				break;
			case SpellState.Firing:
				UpdateFiring();
				break;
			case SpellState.Lore:
				UpdateLore();
				break;
			case SpellState.SpellShield:
				UpdateSpellShield();
				break;
		}
		if (charmed != null)
		{
			m_charmTimer -= Time.unscaledDeltaTime;
			if (m_charmTimer <= 0f)
			{
				EndCharm();
			}
		}
	}

	private void UpdateCharging()
	{
		castCharge += Time.unscaledDeltaTime;
		float total = CastTime();
		if (castBar != null)
		{
			castBar.fillAmount = total > 0f ? Mathf.Clamp01(castCharge / total) : 1f;
		}
		if (castCharge >= total)
		{
			FireSpell();
		}
	}

	private void StartSpellShield()
	{
		_currentSpellState = SpellState.SpellShield;
		spellShieldActive = true;
		m_shieldDrainTimer = 0f;
		if (playerAnims != null)
		{
			playerAnims.ToggleSpellEffect(playerAnims.blockSpellEffect, true);
		}
		UnityEngine.Debug.Log("[DelusionPlayerSpell] spell shield raised");
	}

	[IteratorStateMachine(typeof(_003CDelayedSpellShield_003Ed__38))]
	private IEnumerator DelayedSpellShield()
	{
		return null;
	}

	private void UpdateSpellShield()
	{
		m_shieldDrainTimer += Time.unscaledDeltaTime;
		if (m_shieldDrainTimer >= 1f)
		{
			m_shieldDrainTimer = 0f;
			var ds = DelusionStats.Instance;
			if (ds == null || ds.characterStats == null || ds.characterStats.currentMana < 2f)
			{
				CancelSpellShield();
				return;
			}
			ds.ChangeMana(-2);
		}
	}

	private void CancelSpellShield()
	{
		if (!spellShieldActive)
		{
			return;
		}
		spellShieldActive = false;
		if (playerAnims != null)
		{
			playerAnims.ToggleSpellEffect(playerAnims.blockSpellEffect, false);
		}
		if (_currentSpellState == SpellState.SpellShield)
		{
			_currentSpellState = SpellState.None;
		}
	}

	private void UpdateLore()
	{
		castCharge += Time.unscaledDeltaTime;
		if (castCharge >= CastTime())
		{
			FinishLore();
		}
	}

	private void UpdateCancelling()
	{
		cancelTimer -= Time.unscaledDeltaTime;
		castCharge = Mathf.Max(0f, castCharge - Time.unscaledDeltaTime * 2f);
		if (castBar != null)
		{
			castBar.fillAmount = CastTime() > 0f ? Mathf.Clamp01(castCharge / CastTime()) : 0f;
		}
		if (cancelTimer <= 0f)
		{
			ReturnToIdle();
		}
	}

	private void UpdateFiring()
	{
		_currentSpellState = SpellState.None;
	}

	public void StartCharging(ItemInstance spellToUse)
	{
		var actions = DelusionPlayerActions.Instance;
		UnityEngine.Debug.Log("[START CAST] spellState:" + _currentSpellState.ToString() + " /Player state: " + (actions != null ? actions.playerState.ToString() : "null"));
		currentSpell = spellToUse;
		if (playerAnims != null) playerAnims.StartCastAnim();
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.CastingSpell;
		SpellSprite(spellToUse);
		if (spellToUse != null && spellToUse.item != null && spellToUse.item.itemID.Contains("spellShield"))
	{
			_currentSpellState = SpellState.SpellShield;
			if (playerAnims != null) playerAnims.ToggleSpellEffect(playerAnims.blockSpellEffect, true);
			StopCoroutine("DelayedSpellShield");
			StartCoroutine("DelayedSpellShield");
			return;
		}
		_currentSpellState = SpellState.Charging;
		chargeOverTime = spellToUse.item.castTime * 50f;
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.currentWeaponRarity == ItemRarity.Shroomweave) chargeOverTime *= 1.5f;
		if (castBarParent != null) castBarParent.SetActive(true);
	}

	private float CastTime()
	{
		if (_currentSpellState == SpellState.Lore || loreTriggerScript != null || charmTriggerScript != null)
		{
			return loreManaCost > 0 ? Mathf.Max(0.5f, loreManaCost * 0.1f) : 1.5f;
		}
		if (currentSpell != null && currentSpell.item != null && currentSpell.item.castTime > 0f)
		{
			return currentSpell.item.castTime;
		}
		return 1f;
	}

	public void StartChargingLore(int manaCost, LoreTrigger newTriggerScript)
	{
		loreManaCost = manaCost;
		loreTriggerScript = newTriggerScript;
		charmTriggerScript = null;
		loreNotCharm = true;
		currentSpell = null;
		castCharge = 0f;
		_currentSpellState = SpellState.Lore;
		if (castBarParent != null)
		{
			castBarParent.SetActive(true);
		}
		UnityEngine.Debug.Log($"[DelusionPlayerSpell] StartChargingLore cost={manaCost} trigger={(newTriggerScript != null ? newTriggerScript.name : "null")}");
	}

	public void StartChargingCharm(CharmTrigger newTriggerScript)
	{
		charmTriggerScript = newTriggerScript;
		loreTriggerScript = null;
		loreNotCharm = false;
		loreManaCost = 10;
		currentSpell = null;
		castCharge = 0f;
		_currentSpellState = SpellState.Lore;
		if (castBarParent != null)
		{
			castBarParent.SetActive(true);
		}
		UnityEngine.Debug.Log($"[DelusionPlayerSpell] StartChargingCharm trigger={(newTriggerScript != null ? newTriggerScript.name : "null")} required={(newTriggerScript != null ? newTriggerScript.charmRequired : 0)}");
	}

	public void CancelCharging()
	{
		if (_currentSpellState != SpellState.Charging && _currentSpellState != SpellState.Lore)
		{
			return;
		}
		_currentSpellState = SpellState.Cancelling;
		cancelTimer = cancelTime > 0f ? cancelTime : 0.4f;
		if (playerAnims != null)
		{
			playerAnims.CancelCastAnim();
		}
	}

	private void FireSpell()
	{
		_currentSpellState = SpellState.Firing;
		if (castBarParent != null)
		{
			castBarParent.SetActive(false);
		}
		DepleteSpellCost();
		if (playerAnims != null)
		{
			playerAnims.CastFireAnim();
		}
		SpellDivert(currentSpell);
		UpdateFiring();
	}

	private void FinishLore()
	{
		DepleteSpellCost();
		if (charmTriggerScript != null)
		{
			var ds = DelusionStats.Instance;
			int charm = ds != null ? ds.GetCharmSkill() : 0;
			if (charm >= charmTriggerScript.charmRequired)
			{
				var save = DelusionSave.Instance;
				if (save != null && !string.IsNullOrEmpty(charmTriggerScript.factKey))
				{
					save.Facts.SetFact(charmTriggerScript.factKey, true);
					save.TriggerFactEvent();
				}
				charmTriggerScript.Callback_FactIsTrue();
				UnityEngine.Debug.Log($"[DelusionPlayerSpell] charm SUCCESS '{charmTriggerScript.name}' charm={charm}");
			}
			else
			{
				UnityEngine.Debug.LogWarning($"[DelusionPlayerSpell] charm FAILED '{charmTriggerScript.name}' charm={charm}/{charmTriggerScript.charmRequired}");
			}
			ReturnToIdleFromLore();
			return;
		}
		if (loreTriggerScript != null)
		{
			loreTriggerScript.Activation(false);
			UnityEngine.Debug.Log($"[DelusionPlayerSpell] lore activated '{loreTriggerScript.name}'");
		}
		ReturnToIdleFromLore();
	}

	private void ReturnToIdleFromLore()
	{
		loreTriggerScript = null;
		charmTriggerScript = null;
		loreManaCost = 0;
		ReturnToIdle();
	}

	[IteratorStateMachine(typeof(_003CDelayedReturnToIdle_003Ed__52))]
	private IEnumerator DelayedReturnToIdle()
	{
		return null;
	}

	private void ReturnToIdle()
	{
		_currentSpellState = SpellState.None;
		castCharge = 0f;
		currentSpell = null;
		if (castBarParent != null)
		{
			castBarParent.SetActive(false);
		}
		if (playerAnims != null)
		{
			playerAnims.CancelCastAnim();
		}
	}

	[IteratorStateMachine(typeof(_003CTurnOffBook_003Ed__54))]
	private IEnumerator TurnOffBook()
	{
		return null;
	}

	internal void SpellBookClosing()
	{
		CancelCharging();
	}

	private void SpellDivert(ItemInstance spell)
	{
		if (spell == null)
		{
			return;
		}
		string id = (spell.itemInstanceID ?? "").ToLowerInvariant();
		UnityEngine.Debug.Log($"[DelusionPlayerSpell] divert '{spell.ReturnItemName()}' id={id}");
		if (id.Contains("teleport") || id.Contains("home"))
		{
			SpellTeleport();
		}
		else if (id.Contains("regen") || id.Contains("heal"))
		{
			SpellRegen();
		}
		else if (id.Contains("slow"))
		{
			SpellSlow();
		}
		else if (id.Contains("time") || id.Contains("pass"))
		{
			SpellPassTime();
		}
		else if (id.Contains("dispel") || id.Contains("cleanse"))
		{
			SpellDispel();
		}
		else if (id.Contains("fade") || id.Contains("invis"))
		{
			SpellFade();
		}
		else if (id.Contains("burn") || id.Contains("fire"))
		{
			SpellBurn();
		}
		else if (id.Contains("ultima"))
		{
			SpellUltima();
		}
		else if (id.Contains("poison"))
		{
			SpellPoisonFlechette();
		}
		else if (id.Contains("flechette") || id.Contains("dagger"))
		{
			SpellFlechette();
		}
		else if (id.Contains("charm") || id.Contains("entice"))
		{
			SpellCharm();
		}
		else if (id.Contains("shield") || id.Contains("ward"))
		{
			StartSpellShield();
		}
		else if (id.Contains("summon"))
		{
			SpellSummon(SummonType.Skeleton, false);
		}
		else if (id.Contains("missile") || id.Contains("bolt") || id.Contains("spell"))
		{
			SpellMissile();
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerSpell] unknown spell id '{id}', treating as missile");
			SpellMissile();
		}
	}

	public void DepleteSpellCost()
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		int cost = _currentSpellState == SpellState.Lore || loreTriggerScript != null || charmTriggerScript != null
			? (loreManaCost > 0 ? loreManaCost : 10)
			: GetSpellCost(currentSpell);
		if (cost > 0)
		{
			ds.ChangeMana(-cost);
		}
	}

	public static int GetSpellCost(ItemInstance spell)
	{
		int cost = spell.ReturnStatValue();
		var dm = DelusionManager.Instance;
		if (dm != null && dm.CheckHardMode()) cost = (int)Math.Round(cost * 1.1f);
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.CheckWeaponIsEquipped() && weapons.currentWeapon != null && weapons.currentWeapon.rarity == ItemRarity.Shroomweave)
	{
			return (int)(cost * 0.7f);
		}
		return cost;
	}

	public int CalculateSpellValue(int baseValue, float dmgPerStat, bool usesCritical, bool usesCharm = false)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float stat = 0f;
		if (cs != null)
	{
			var st = usesCharm ? cs.charm : cs.casting;
			if (st != null) stat = st.GetValue();
		}
		float value = stat * dmgPerStat;
		if (usesCritical)
	{
			var buffs = DelusionBuffs.Instance;
			if (buffs != null && buffs.CheckItemBuffs("ringSpellcraft") && UnityEngine.Random.value < 0.25f)
	{
				// Порт: звук крита (DelusionAudio @104) опущен.
				var note = DelusionNote.Instance;
				if (note != null) note.StartSimpleNote("IconCasting", "NOTE_CRITICAL_CAST", false);
				value *= 1.3f;
			}
		}
		return baseValue + (int)Math.Round(value);
	}

	private float SpellCritical()
	{
		var ds = DelusionStats.Instance;
		int wisdom = ds != null && ds.characterStats != null && ds.characterStats.wisdom != null ? ds.characterStats.wisdom.GetValue(true) : 0;
		return Mathf.Clamp01(wisdom * 0.02f);
	}

	private void SpellSpeed()
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsAgility = true;
			ds.agilityBuffAmount = 1.5f;
		}
		UnityEngine.Debug.Log("[DelusionPlayerSpell] speed buff (agility pending in PlayerMove)");
	}

	private void SpellHome()
	{
		SpellTeleport();
	}

	private void SpellAirshipReturn()
	{
		// Batch60: варп ближайшего дирижабля к игроку.
		var ship = FindObjectOfType<AirshipController>();
		if (ship != null)
		{
			ship.WarpToClosestDockToPlayer();
		}
		else
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerSpell] airship return: no AirshipController in scene");
		}
	}

	private bool CheckCanTeleport()
	{
		return teleportEquipped && canTeleport && !teleportBlocked;
	}

	private void SpellRegen()
	{
		var ds = DelusionStats.Instance;
		int heal = CalculateSpellValue(30, 2f, false);
		if (ds != null)
		{
			ds.ChangeHealth(heal, false);
		}
		UnityEngine.Debug.Log($"[DelusionPlayerSpell] regen heal +{heal}");
	}

	private void SpellSlow()
	{
		if (player == null)
		{
			return;
		}
		int dmg = CalculateSpellValue(10, 1f, false);
		foreach (var stats in FindObjectsOfType<EnemyStats>())
		{
			if (stats == null || stats.enemyIsDying)
			{
				continue;
			}
			if (Vector3.Distance(stats.transform.position, player.transform.position) <= 7f)
			{
				stats.ApplySlow(0.5f);
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
			}
		}
	}

	private void SpellTeleport()
	{
		if (!CheckCanTeleport() || teleportTransform == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerSpell] teleport blocked equipped={teleportEquipped} can={canTeleport} blocked={teleportBlocked} target={teleportTransform != null}");
			return;
		}
		PortPositionStore.Teleport(PlayerMove.instance, teleportTransform.position);
		UnityEngine.Debug.Log("[DelusionPlayerSpell] teleported");
	}

	private void SpellPassTime()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.PassTime(240f);
		}
	}

	private void SpellDispel()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			ds.characterStats.ClearBuffs();
			ds.RefreshStats();
		}
		UnityEngine.Debug.Log("[DelusionPlayerSpell] dispelled buffs");
	}

	private void SpellFade()
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("playerFaded", true);
			save.TriggerFactEvent();
		}
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsLucky = true;
		}
		UnityEngine.Debug.Log("[DelusionPlayerSpell] fade active (enemies ignore unprovoked player)");
	}

	private void SpellBurn()
	{
		if (player == null)
		{
			return;
		}
		int dmg = CalculateSpellValue(20, 2f, true);
		foreach (var stats in FindObjectsOfType<EnemyStats>())
		{
			if (stats == null || stats.enemyIsDying)
			{
				continue;
			}
			if (Vector3.Distance(stats.transform.position, player.transform.position) <= 6f)
			{
				stats.ApplyBurn(5);
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
			}
		}
	}

	private void FireFromPool(MissilePool pool, int dmg, int explosionDmg, int burn, int poison)
	{
		if (pool == null || playerAnims == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerSpell] spell pool not assigned on PlayerAnimations");
			return;
		}
		pool.SelectNextMissile(dmg, explosionDmg, burn, poison, 0);
	}

	private void SpellMissile()
	{
		int dmg = CalculateSpellValue(20, 2f, true);
		FireFromPool(playerAnims != null ? playerAnims.fireballPool : null, dmg, dmg / 2, 0, 0);
	}

	private void SpellFlechette()
	{
		int dmg = CalculateSpellValue(15, 2f, true);
		FireFromPool(playerAnims != null ? playerAnims.flechettePool : null, dmg, 0, 0, 0);
	}

	private void SpellUltima()
	{
		int dmg = CalculateSpellValue(40, 3f, true);
		if (player == null) return;
		foreach (var stats in FindObjectsOfType<EnemyStats>())
		{
			if (stats != null && !stats.enemyIsDying && Vector3.Distance(stats.transform.position, player.transform.position) <= 10f)
			{
				stats.EnemyTakesDamage(dmg, 0f, true, true, null);
			}
		}
		FireFromPool(playerAnims != null ? playerAnims.ultimaPool : null, dmg, dmg, 0, 0);
	}

	private void SpellPoisonFlechette()
	{
		int dmg = CalculateSpellValue(12, 2f, false);
		FireFromPool(playerAnims != null ? playerAnims.poisonFlechettePool : null, dmg, 0, 0, 5);
	}

	private void SpellCharm()
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return;
		}
		if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, 12f))
		{
			var ec = hit.collider.GetComponentInParent<EnemyController>();
			if (ec != null)
			{
				CharmEnemy(ec);
				return;
			}
		}
		UnityEngine.Debug.LogWarning("[DelusionPlayerSpell] SpellCharm: no enemy in view");
	}

	public int EnticePower()
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		int power = cs != null && cs.charm != null ? (int)Math.Round(cs.charm.GetValue()) : 0;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
	{
			if (buffs.CheckItemBuffs("clothesEnticePoor")) power += 10;
			else if (buffs.CheckItemBuffs("clothesEnticeCommon")) power += 20;
			else if (buffs.CheckItemBuffs("clothesEnticeFine")) power += 30;
			if (buffs.CheckItemBuffs("enticeRing")) power += 20;
			if (buffs.CheckItemBuffs("hypnoticBrooch")) power += 10;
		}
		return power;
	}

	public void CharmEnemy(EnemyController e)
	{
		if (e == charmed) return;
		if (charmed != null)
	{
			if (charmed.myStats != null) charmed.myStats.isCharmed = 0;
			if (charmed.myStats != null) charmed.myStats.RecoverCharmed();
		}
		charmed = e;
	}

	private int SummonLimit(bool useCharm = false)
	{
		return useCharm ? 1 : 2;
	}

	public bool SpellSummon(SummonType type, bool useCharm = false)
	{
		// Призыв через EnemySpawner-сцены (summonReferences) — пока лог: спавнеры не портированы.
		int existing = summonSpawners != null ? summonSpawners.Count : 0;
		if (existing >= SummonLimit(useCharm))
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerSpell] SpellSummon: limit {SummonLimit(useCharm)} reached");
			return false;
		}
		UnityEngine.Debug.Log($"[DelusionPlayerSpell] SpellSummon {type} useCharm={useCharm} (spawners pending)");
		return false;
	}

	[IteratorStateMachine(typeof(_003CDelayedSummon_003Ed__81))]
	private IEnumerator DelayedSummon(float delay, int spawnerIndex, Vector3 position, bool useCharm, SummonType type)
	{
		return null;
	}

	private void KillAllSummons()
	{
		if (summonSpawners != null)
		{
			foreach (var spawner in summonSpawners)
			{
				if (spawner != null)
				{
					Destroy(spawner.gameObject);
				}
			}
			summonSpawners.Clear();
		}
		EndCharm();
	}

	private void EndCharm()
	{
		if (charmed != null)
		{
			var stats = charmed.GetComponent<EnemyStats>();
			if (stats != null)
			{
				stats.RecoverCharmed();
			}
			charmed = null;
		}
		m_charmTimer = 0f;
	}

	private void SpellSprite(ItemInstance spell)
	{
		if (playerAnims != null && spell != null)
		{
			playerAnims.ChangeSpellSprite(spell.itemInstanceID);
		}
		if (playerAnims != null && playerAnims.spellSprite != null && spell != null)
		{
			playerAnims.spellSprite.sprite = spell.ReturnItemSprite();
		}
	}
}
