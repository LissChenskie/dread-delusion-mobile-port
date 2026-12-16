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
			if (namePoolSize != 0)
			{
				string text = DelusionTextFiles.Instance.GetText(string.Format("{0}_{1}", namePoolPrefix, namePoolIndex));
				namePoolIndex = (namePoolIndex + 1) % namePoolSize;
				return text;
			}
			return string.Empty;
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.OnPlayerDeath -= ReturnToIdle;
		base.OnDestroy();
	}

	public void RestartStates(string sceneName)
	{
		_currentSpellState = SpellState.None;
		StopAllCoroutines();
		if (!sceneName.Contains("DelusionMenu"))
	{
			var dm = DelusionManager.Instance;
			player = dm != null ? dm.GetPlayer(false) : null;
			if (player != null) playerAnims = player.GetComponentInParent<PlayerAnimations>();
		}
	}

	private void Update()
	{
		if (_currentSpellState == SpellState.None) return;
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
			default:
				castCharge = 0f;
				break;
		}
	}

	private void UpdateCharging()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.Dying) CancelCharging();
		castCharge += Time.deltaTime * chargeOverTime;
		if (castCharge > 99f) FireSpell();
	}

	private void StartSpellShield()
	{
		_currentSpellState = SpellState.SpellShield;
		if (playerAnims != null) playerAnims.ToggleSpellEffect(playerAnims.blockSpellEffect, true);
		StopCoroutine("DelayedSpellShield");
		StartCoroutine("DelayedSpellShield");
	}

	private IEnumerator DelayedSpellShield()
	{
		yield return new WaitForSeconds(0.5f);
		spellShieldActive = true;
	}

	private void UpdateSpellShield()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.Dying) CancelCharging();
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || currentSpell == null) return;
		if (currentSpell.ReturnStatValue() > ds.characterStats.currentMana) CancelCharging();
	}

	private void CancelSpellShield()
	{
		if (playerAnims != null) playerAnims.ToggleSpellBool(playerAnims.blockSpellEffect, false);
	}

	private void UpdateLore()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.playerState == DelusionPlayerActions.PlayerState.Dying) CancelCharging();
		castCharge += Time.deltaTime * chargeOverTime;
		if (castCharge > 99f) FinishLore();
	}

	private void UpdateCancelling()
	{
		cancelTimer -= Time.deltaTime;
		if (cancelTimer < 0f) ReturnToIdle();
	}

	private void UpdateFiring()
	{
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
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.CheckWeaponIsEquipped() && weapons.currentWeapon != null && weapons.currentWeapon.rarity == ItemRarity.Shroomweave)
	{
			return currentSpell.item.castTime * 80f;
		}
		return currentSpell.item.castTime * 50f;
	}

	public void StartChargingLore(int manaCost, LoreTrigger newTriggerScript)
	{
		loreNotCharm = true;
		loreManaCost = manaCost;
		loreTriggerScript = newTriggerScript;
		_currentSpellState = SpellState.Lore;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.CastingSpell;
		currentSpell = null;
		castCharge = 0f;
		chargeOverTime = 99f;
		if (castBarParent != null) castBarParent.SetActive(true);
	}

	public void StartChargingCharm(CharmTrigger newTriggerScript)
	{
		loreNotCharm = false;
		loreManaCost = 0;
		charmTriggerScript = newTriggerScript;
		_currentSpellState = SpellState.Lore;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.CastingSpell;
		currentSpell = null;
		castCharge = 0f;
		chargeOverTime = 99f;
		if (castBarParent != null) castBarParent.SetActive(true);
	}

	public void CancelCharging()
	{
		if (_currentSpellState == SpellState.SpellShield && playerAnims != null)
	{
			playerAnims.ToggleSpellBool(playerAnims.blockSpellEffect, false);
		}
		if (_currentSpellState == SpellState.Lore)
	{
			ReturnToIdleFromLore();
		}
		else
	{
			if (playerAnims != null) playerAnims.CancelCastAnim();
			_currentSpellState = SpellState.Cancelling;
			cancelTimer = 2f;
		}
		spellShieldActive = false;
		currentSpell = null;
		if (castBarParent != null) castBarParent.SetActive(false);
		UnityEngine.Debug.Log("[CANCEL SPELL CHARGE]");
	}

	private void FireSpell()
	{
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[SPELL] - Spell is Firing.");
		UnityEngine.Debug.Log("Firing Spell");
		_currentSpellState = SpellState.Firing;
		SpellDivert(currentSpell);
		if (playerAnims != null) playerAnims.CastFireAnim();
		currentSpell = null;
		if (castBarParent != null) castBarParent.SetActive(false);
	}

	private void FinishLore()
	{
		if (loreNotCharm)
	{
			var ds = DelusionStats.Instance;
			if (ds != null) ds.ChangeMana(-loreManaCost);
			if (loreTriggerScript != null) loreTriggerScript.Activation(false);
		}
		else if (charmTriggerScript != null)
	{
			// Оригинал: виртуальный вызов слота 2 CharmTrigger (в порту — Callback_FactIsTrue).
			charmTriggerScript.Callback_FactIsTrue();
		}
		currentSpell = null;
		if (castBarParent != null) castBarParent.SetActive(false);
		ReturnToIdleFromLore();
	}

	private void ReturnToIdleFromLore()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.CancelPlayerForcedLook();
		var actions = DelusionPlayerActions.Instance;
		if (_currentSpellState != SpellState.None && actions != null && actions.playerState == DelusionPlayerActions.PlayerState.CastingSpell)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		_currentSpellState = SpellState.None;
		loreTriggerScript = null;
	}

	private IEnumerator DelayedReturnToIdle()
	{
		yield return new WaitForSeconds(cancelTime);
		ReturnToIdle();
		StopCoroutine("TurnOffBook");
		StartCoroutine("TurnOffBook");
	}

	private void ReturnToIdle()
	{
		var actions = DelusionPlayerActions.Instance;
		if (_currentSpellState != SpellState.None && actions != null && actions.playerState == DelusionPlayerActions.PlayerState.CastingSpell)
	{
			actions.playerState = DelusionPlayerActions.PlayerState.Idle;
		}
		_currentSpellState = SpellState.None;
	}

	private IEnumerator TurnOffBook()
	{
		yield return new WaitForSeconds(1f);
		if (_currentSpellState == SpellState.None && playerAnims != null) playerAnims.DisableAllSpells();
	}

	internal void SpellBookClosing()
	{
		if (_currentSpellState == SpellState.Cancelling || _currentSpellState == SpellState.Firing)
	{
			StopCoroutine("DelayedReturnToIdle");
			StartCoroutine("DelayedReturnToIdle");
		}
	}

	private void SpellDivert(ItemInstance spell)
	{
		if (currentSpell == null)
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("[SPELL] - Current spell is null.");
		}
		if (spell == null || spell.item == null) return;
		string id = spell.item.itemID;
		if (id.Contains("spellSummonCaster")) SpellSummon(SummonType.Caster, false);
		else if (id.Contains("spellSummonShield")) SpellSummon(SummonType.Shield, false);
		else if (id.Contains("spellSummonRanged")) SpellSummon(SummonType.Archer, false);
		else if (id.Contains("spellSummon")) SpellSummon(SummonType.Skeleton, false);
		else if (id.Contains("spellTime")) SpellPassTime();
		else if (id.Contains("spellHome")) SpellHome();
		else if (id.Contains("spellPoisonFlech")) SpellPoisonFlechette();
		else if (id.Contains("spellFade")) SpellFade();
		else if (id.Contains("spellMissile")) SpellMissile();
		else if (id.Contains("spellUltima")) SpellUltima();
		else if (id.Contains("spellCharm")) SpellCharm();
		else if (id.Contains("spellTeleport")) SpellTeleport();
		else if (id.Contains("spellAirship")) SpellAirshipReturn();
		else if (id.Contains("spellFlechette")) SpellFlechette();
		else if (id.Contains("spellSlow")) SpellSlow();
		else if (id.Contains("spellSpeed")) SpellSpeed();
		else if (id.Contains("spellHeal")) SpellRegen();
		else if (id.Contains("spellBurn")) SpellBurn();
		else if (id.Contains("spellDispel")) SpellDispel();
		else
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("[SPELL] - Wrong spell ID.");
		}
	}

	public void DepleteSpellCost()
	{
		if (currentSpell == null) return;
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeMana(-GetSpellCost(currentSpell));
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
				var audio = DelusionAudio.Instance;
				if (audio != null) audio.PlayAudio(audio.spellCrit);
				var note = DelusionNote.Instance;
				if (note != null) note.StartSimpleNote("IconCasting", "NOTE_CRITICAL_CAST", false);
				value *= 1.3f;
			}
		}
		return baseValue + (int)Math.Round(value);
	}

	private float SpellCritical()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("ringSpellcraft") && UnityEngine.Random.value < 0.25f)
	{
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(audio.spellCrit);
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("IconCasting", "NOTE_CRITICAL_CAST", false);
			return 1.3f;
		}
		return 1f;
	}

	private void SpellSpeed()
	{
		int duration = CalculateSpellValue(10, 0.16666667f, true, false);
		int amount = CalculateSpellValue(30, 1f, true, false);
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyAgility_SpeedOnly(amount, duration);
		var ds = DelusionStats.Instance;
		if (ds != null) ds.agilityBuffAmount = amount;
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[SPEED SPELL], casting value: " + (amount / 100f).ToString());
		if (spellEffects != null) spellEffects.ActivateSpeedStars(duration);
	}

	private void SpellHome()
	{
		if (CheckCanTeleport())
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("Home Spell [1]");
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.PlayerMagicRespawn(false);
		}
		else
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("EmblemCross", "NOTE_CANNOT_CAST", false);
		}
	}

	private void SpellAirshipReturn()
	{
		if (CheckCanTeleport())
	{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("Airship Return Spell");
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.PlayerMagicRespawn(true);
		}
		else
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("EmblemCross", "NOTE_CANNOT_CAST", false);
		}
	}

	private bool CheckCanTeleport()
	{
		var regions = DelusionRegions.Instance;
		if (regions != null && regions.currentMasterRegion == (DreadMasterRegions)5) return false;
		if (teleportBlocked) return false;
		var tasks = DelusionTasks.Instance;
		var task = tasks != null ? tasks.GetPlayerTask("mainQuest") : null;
		if (task != null && task.activeStage != null && task.activeStage.stageID == 30) return false;
		return true;
	}

	private void SpellRegen()
	{
		int heal = CalculateSpellValue(10, 0.033333335f, true, false);
		int dur = CalculateSpellValue(5, 0.13333334f, true, false);
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyRegenHeal(heal, dur);
		if (spellEffects != null) spellEffects.ActivateSpiral(dur);
	}

	private void SpellSlow()
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float casting = cs != null && cs.casting != null ? cs.casting.GetValue() : 0f;
		float slow = Mathf.Clamp(0.7f - ((int)casting / 10) / 3f, 0.3f, 0.7f);
		UnityEngine.Debug.Log("Calculating slow %: " + slow.ToString());
		if (playerAnims != null) playerAnims.FireSlowExplosion(0, slow);
	}

	private void SpellTeleport()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.PlayerTransitTeleport(teleportTransform, false, false);
	}

	private void SpellPassTime()
	{
		var dn = DelusionDayNight.Instance;
		if (dn == null || dn.RootPassTime(false, false)) return;
		var ds = DelusionStats.Instance;
		if (ds != null && currentSpell != null) ds.ChangeMana(currentSpell.ReturnStatValue());
		var note = DelusionNote.Instance;
		if (note != null) note.StartSimpleNote("IconCasting", "NOTE_CANT_PASS_TIME", true);
	}

	private void SpellDispel()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.DispellAllBuffs();
		int kills = 0;
		if (summonSpawners != null)
	{
			for (int i = 0; i < summonSpawners.Count; i++)
	{
				var spawner = summonSpawners[i];
				if (spawner == null || spawner.SpawnedInstanceForSpell == null) continue;
				if (!spawner.SpawnedInstanceForSpell.activeInHierarchy) continue;
				var ctrl = spawner.SpawnedInstanceForSpell.GetComponentInParent<EnemyController>();
				if (ctrl != null && ctrl.myStats != null)
	{
					ctrl.myStats.Die(false);
					kills++;
				}
			}
		}
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeMana(kills * 40);
		if (spellEffects != null) spellEffects.ActivateGlyphs(1f);
	}

	private void SpellFade()
	{
		int v = CalculateSpellValue(6, 0.13333334f, true, false);
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyFade(v);
		if (spellEffects != null) spellEffects.ActivateVignette(v);
	}

	private void SpellBurn()
	{
		int dmg = CalculateSpellValue(4, 0.3f, true, false);
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float casting = cs != null && cs.casting != null ? cs.casting.GetValue() : 0f;
		int shots = (int)Math.Round(casting * 0.4f) + 2;
		int burn = (int)Math.Round(casting * 0.075f) + 1;
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.Fireball, dmg, shots, burn, 0, 0);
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
		int dmg = CalculateSpellValue(2, 0.25f, true, false);
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float casting = cs != null && cs.casting != null ? cs.casting.GetValue() : 0f;
		int count = (int)Math.Round(casting * 0.25f) + 1;
		if (count < 2) count = 2;
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.Lightning, dmg, count, 0, 0, 0);
	}

	private void SpellFlechette()
	{
		int dmg = CalculateSpellValue(-1, 0.3f, true, false);
		if (dmg < 2) dmg = 2;
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float casting = cs != null && cs.casting != null ? cs.casting.GetValue() : 0f;
		int count = (int)Math.Round(casting * 0.1f) - 1;
		if (count < 2) count = 2;
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.Flechette, dmg, count, 0, 0, 0);
	}

	private void SpellUltima()
	{
		int dmg = CalculateSpellValue(10, 1.5f, true, false);
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.Ultima, 0, dmg, 0, 0, 0);
	}

	private void SpellPoisonFlechette()
	{
		int dmg = CalculateSpellValue(-1, 0.3f, true, false);
		if (dmg < 2) dmg = 2;
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float casting = cs != null && cs.casting != null ? cs.casting.GetValue() : 0f;
		int count = (int)Math.Round(casting * 0.1f) - 1;
		if (count < 2) count = 2;
		int poison = (int)Math.Round(casting * 0.1f) + 3;
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.PoisonFlechette, dmg, count, 0, poison, 0);
	}

	private void SpellCharm()
	{
		if (playerAnims != null) playerAnims.FireSpellMissile(PlayerAnimations.ActiveSpellType.Charm, 0, 0, 0, 0, EnticePower());
	}

	public int EnticePower()
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		int power = cs != null && cs.charm != null ? cs.charm.GetValue() : 0;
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
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float statVal = 0f;
		if (cs != null)
	{
			var st = useCharm ? cs.charm : cs.casting;
			if (st != null) statVal = st.GetValue();
		}
		int limit = (int)statVal / 10;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
	{
			if (buffs.CheckItemBuffs("summonAccessory")) limit += 1;
			if (buffs.CheckItemBuffs("summonRing")) limit += 1;
		}
		return limit + 1;
	}

	public bool SpellSummon(SummonType type, bool useCharm = false)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		float statVal = 0f;
		if (cs != null)
	{
			var st = useCharm ? cs.charm : cs.casting;
			if (st != null) statVal = st.GetValue();
		}
		int limit = SummonLimit(useCharm);
		int index;
		if (summonSpawners.Count < limit)
	{
			var refs = summons[type];
			var go = Instantiate(refs.summonPrefab, player.transform.position, Quaternion.identity);
			var newSpawner = go.GetComponentInParent<EnemySpawner>();
			summonSpawners.Add(newSpawner);
			index = summonSpawners.Count - 1;
		}
		else
	{
			index = -1;
			for (int i = 0; i < summonSpawners.Count; i++)
	{
				var sp = summonSpawners[i];
				if (sp == null || sp.SpawnedInstanceForSpell == null) continue;
				if (!sp.SpawnedInstanceForSpell.activeInHierarchy) { index = i; break; }
			}
			if (index < 0)
	{
				var note0 = DelusionNote.Instance;
				if (note0 != null) note0.StartSimpleNote("EmblemCross", "NOTE_CANNOT_SUMMON", false);
				return false;
			}
			var oldSpawner = summonSpawners[index];
			if (oldSpawner != null) Destroy(oldSpawner.gameObject);
			var refs2 = summons[type];
			var go2 = Instantiate(refs2.summonPrefab, player.transform.position, Quaternion.identity);
			summonSpawners[index] = go2.GetComponentInParent<EnemySpawner>();
		}
		Vector3 spawnPos = player.transform.position + player.transform.forward * 4f;
		UnityEngine.AI.NavMeshHit hit;
		if (!UnityEngine.AI.NavMesh.SamplePosition(spawnPos, out hit, 4f, -1))
	{
			UnityEngine.Debug.Log("failed to summon -- no navmesh hit");
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("EmblemCross", "NOTE_CANNOT_SUMMON", false);
			return false;
		}
		var spawner = summonSpawners[index];
		if (spawner != null)
	{
			if (statVal > 80f) spawner.myLevel = (EnemyController.CombatantLevel)2;
			else if (statVal > 50f) spawner.myLevel = (EnemyController.CombatantLevel)1;
			else spawner.myLevel = (EnemyController.CombatantLevel)0;
		}
		if (spawner != null && spawner.SpawnedInstanceForSpell != null && spawner.SpawnedInstanceForSpell.activeInHierarchy)
	{
			UnityEngine.Debug.Log("failed to summon -- skeleton already exists");
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("EmblemCross", "NOTE_CANNOT_SUMMON", false);
			return false;
		}
		StartCoroutine(DelayedSummon(summonDelay, index, hit.position, useCharm, type));
		var dm = DelusionManager.Instance;
		if (dm != null) dm.TriggerSteamAchievement_AndFact("47_SUMMON", "NoRoomInHell");
		return true;
	}

	private IEnumerator DelayedSummon(float delay, int spawnerIndex, Vector3 position, bool useCharm, SummonType type)
	{
		if (summonEffect != null)
	{
			summonEffect.transform.position = position;
			summonEffect.gameObject.SetActive(true);
			summonEffect.StartEffect();
		}
		yield return new WaitForSeconds(delay);
		var spawner = summonSpawners[spawnerIndex];
		spawner.transform.position = position;
		var monitor = spawner.SpawnedInstanceForSpell != null ? spawner.SpawnedInstanceForSpell.GetComponentInParent<SummonMonitor>() : null;
		var refs = summons[type];
		string summonName = string.Empty;
		if (refs != null && refs.namePoolSize != 0)
	{
			string key = string.Format("{0}_{1}", refs.namePoolPrefix, refs.namePoolIndex);
			var textFiles = DelusionTextFiles.Instance;
			summonName = textFiles != null ? textFiles.GetText(key) : key;
			refs.namePoolIndex = (refs.namePoolIndex + 1) % refs.namePoolSize;
		}
		if (monitor != null)
	{
			monitor.summonName = summonName;
			monitor.Initialize();
		}
		Action onRespawn = () =>
	{
			var sp = spawnerIndex >= 0 && spawnerIndex < summonSpawners.Count ? summonSpawners[spawnerIndex] : null;
			var ctrl = sp != null && sp.SpawnedInstanceForSpell != null ? sp.SpawnedInstanceForSpell.GetComponentInParent<EnemyController>() : null;
			var pa = player != null ? player.GetComponentInParent<PlayerAgent>() : null;
			if (ctrl != null && pa != null) ctrl.NotifyAgent(pa, 0, 0f);
			var det = sp != null && sp.SpawnedInstanceForSpell != null ? sp.SpawnedInstanceForSpell.GetComponentInParent<EnemyDetector>() : null;
			if (det != null) det.GetItemsInsideCollider();
			var aud = sp != null && sp.SpawnedInstanceForSpell != null ? sp.SpawnedInstanceForSpell.GetComponentInParent<EnemyAudio>() : null;
			if (aud != null) aud.EnemyAudioSummon();
		};
		spawner.RespawnEnemy(true, onRespawn);
		var selfDmg = spawner.SpawnedInstanceForSpell != null ? spawner.SpawnedInstanceForSpell.GetComponentInParent<SummonSelfDamage>() : null;
		if (selfDmg != null) selfDmg.useCharm = useCharm;
	}

	private void KillAllSummons()
	{
		if (summonSpawners == null) return;
		for (int i = 0; i < summonSpawners.Count; i++)
	{
			var spawner = summonSpawners[i];
			if (spawner == null || spawner.SpawnedInstanceForSpell == null) continue;
			if (!spawner.SpawnedInstanceForSpell.activeInHierarchy) continue;
			var ctrl = spawner.SpawnedInstanceForSpell.GetComponentInParent<EnemyController>();
			if (ctrl != null && ctrl.myStats != null) ctrl.myStats.Die(false);
		}
	}

	private void EndCharm()
	{
		if (charmed == null) return;
		if (charmed.myStats != null) charmed.myStats.isCharmed = 0;
		if (charmed.myStats != null) charmed.myStats.RecoverCharmed();
	}

	private void SpellSprite(ItemInstance spell)
	{
		if (spell == null || spell.item == null) return;
		string id = spell.item.itemID;
		string sprite = null;
		if (id.Contains("spellShield")) sprite = "smallShield";
		else if (id.Contains("spellSummonCaster")) sprite = "smallSummonCaster";
		else if (id.Contains("spellSummonShield")) sprite = "smallSummonShield";
		else if (id.Contains("spellSummonRanged")) sprite = "smallSummonRanged";
		else if (id.Contains("spellSummon")) sprite = "smallSummon";
		else if (id.Contains("spellTime")) sprite = "smallTime";
		else if (id.Contains("spellPoisonFlech")) sprite = "smallPoisonFlechette";
		else if (id.Contains("spellMissile")) sprite = "smallMissile";
		else if (id.Contains("spellUltima")) sprite = "smallUltima";
		else if (id.Contains("spellHome")) sprite = "smallHome";
		else if (id.Contains("spellTeleport")) sprite = "smallTeleport";
		else if (id.Contains("spellFade")) sprite = "smallFade";
		else if (id.Contains("spellAirship")) sprite = "smallAirship";
		else if (id.Contains("spellFlechette")) sprite = "smallFlechette";
		else if (id.Contains("spellCharm")) sprite = "smallEntice";
		else if (id.Contains("spellSpeed")) sprite = "smallSpeed";
		else if (id.Contains("spellHeal")) sprite = "smallHeal";
		else if (id.Contains("spellBurn")) sprite = "smallBurn";
		else if (id.Contains("spellSlow")) sprite = "smallSlow";
		else if (id.Contains("spellDispel")) sprite = "smallDispel";
		if (sprite != null && playerAnims != null) playerAnims.ChangeSpellSprite(sprite);
	}
}
