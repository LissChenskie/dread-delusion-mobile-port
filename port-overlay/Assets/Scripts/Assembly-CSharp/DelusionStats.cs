using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DelusionStats : MonoSingleton<DelusionStats>
{
	public enum CoreStats
	{
		Might = 0,
		Guile = 1,
		Wisdom = 2,
		Persona = 3
	}

	[SerializeField]
	[Header("Reset")]
	private bool resetOnAwake;

	[Header("Character Stats SO")]
	public CharacterStats characterStats;

	[Header("Character Stats GUI Objects")]
	[SerializeField]
	private GameObject healthBar;

	[SerializeField]
	private GameObject manaBar;

	[SerializeField]
	private GameObject staminaBar;

	[SerializeField]
	private GameObject stamThresholdBar;

	[SerializeField]
	private Text healthText;

	[SerializeField]
	private Text manaText;

	[SerializeField]
	private Text stamText;

	[SerializeField]
	private StaminaUI_FlashRed staminaFlashScript;

	public SummonUIParent summonUIParent;

	[SerializeField]
	private Text coinsAmt;

	[SerializeField]
	private Text delusionAmt;

	[SerializeField]
	private Text glimmersNeeded;

	[SerializeField]
	private Text lockpicksAmt;

	[SerializeField]
	private Slider glimmersBar;

	[SerializeField]
	private Text[] coreStatNums;

	[SerializeField]
	private Button[] coreStatLvlUpBtns;

	[SerializeField]
	private Slider[] coreStatSliders;

	[Header("Stats Variables")]
	[SerializeField]
	private int baseGlimmersNeeded;

	[SerializeField]
	private int[] delusionThresholds;

	[SerializeField]
	private float staminaDelayTime;

	private float staminaRegenDelayCounter;

	private float glimmersAsPercentage;

	private int totalGlimmersNeeded;

	[Header("GUI Bar Sizes")]
	private float defaultHeight;

	private float statBarSize;

	[CompilerGenerated]
	private Action m_OnSavePointChanged;

	[CompilerGenerated]
	private Action m_OnCharWorldStateChanged;

	[CompilerGenerated]
	private Action m_OnStatsRefreshed;

	[HideInInspector]
	[Header("Buff Variables")]
	public int playerIsPoisoned;

	[HideInInspector]
	public int playerIsRegen;

	[HideInInspector]
	public float healthRegenFactor;

	[HideInInspector]
	public bool healthRegenerates;

	[HideInInspector]
	public bool regenPotion;

	[HideInInspector]
	public bool manaRegenerates;

	[HideInInspector]
	public bool playerIsFatigued;

	[HideInInspector]
	public bool playerIsCursed;

	[HideInInspector]
	public bool playerIsAgility;

	[HideInInspector]
	public float agilityBuffAmount;

	[HideInInspector]
	public bool playerManaDrain_Truth;

	[HideInInspector]
	public bool playerManaDrain_Stamina;

	public bool playerIsLucky;

	[HideInInspector]
	public bool stamThresholdBuff;

	public const float maxPierceMulti = 0.5f;

	private bool staminaWarningDelay;

	private int oldPicks;

	private int oldCoins;

	private CoreStats coreStat;

	// Порт (batch46): события с рабочими add/remove (в базе аксессоры были пусты).
	public event Action OnSavePointChanged
	{
		[CompilerGenerated]
		add { m_OnSavePointChanged += value; }
		[CompilerGenerated]
		remove { m_OnSavePointChanged -= value; }
	}

	public event Action OnCharWorldStateChanged
	{
		[CompilerGenerated]
		add { m_OnCharWorldStateChanged += value; }
		[CompilerGenerated]
		remove { m_OnCharWorldStateChanged -= value; }
	}

	public event Action OnStatsRefreshed
	{
		[CompilerGenerated]
		add { m_OnStatsRefreshed += value; }
		[CompilerGenerated]
		remove { m_OnStatsRefreshed -= value; }
	}

	// Порт (batch46): CharacterStats SO — источник правды HP/маны/стамины/монет.
	// Монеты дополнительно зеркалятся в int-факт "coin" (системы batch44/45 уже читают оттуда);
	// при Init факт имеет приоритет, если стат ещё нулевой.
	private float m_slowTimer;
	private float m_stamWarnTimer;

	private int MaxHealth()
	{
		return characterStats != null && characterStats.maxHealth != null ? characterStats.maxHealth.GetValue() : 100;
	}

	private int MaxMana()
	{
		return characterStats != null && characterStats.maxMana != null ? characterStats.maxMana.GetValue() : 0;
	}

	private int MaxStamina()
	{
		return characterStats != null && characterStats.maxStamina != null ? characterStats.maxStamina.GetValue() : 100;
	}

	private int StatVal(Stat stat)
	{
		return stat != null ? stat.GetValue() : 0;
	}

	private int CoreVal(StatCore core)
	{
		return core != null ? core.GetValue(true) : 0;
	}

	private void SyncCoinFromFactIfNeeded()
	{
		if (characterStats == null)
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return;
		}
		int factCoin;
		if (save.Facts.GetFact("coin", out factCoin) && factCoin != characterStats.coin)
		{
			// Факт писали ChangePlayerCoin/TaskStageTrigger до инициализации статов.
			characterStats.coin = factCoin;
		}
	}

	public override void Init()
	{
		// Порт: синхронизация монеты из факта и зеркала фактов (в оригинале Init только ResetStats).
		SyncCoinFromFactIfNeeded();
		if (characterStats != null) characterStats.ResetStats();
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null && characterStats != null)
	{
			save.Facts.SetFact("charm", GetCharmSkill());
			save.Facts.SetFact("coin", characterStats.coin);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	private void OnEnable()
	{
		InvokeRepeating("SlowUpdate", 1f, 1f);
		InvokeRepeating("StaminaWarningDelay", 1f, 1f);
		InvokeRepeating("CheckSpareDelusions", 300f, 300f);
	}

	private void OnDisable()
	{
		CancelInvoke("SlowUpdate");
		CancelInvoke("StaminaWarningDelay");
		CancelInvoke("CheckSpareDelusions");
	}

	// Порт: троттлинг SlowUpdate (в оригинале его дёргал менеджер; здесь — свой таймер).

	private void SlowUpdate()
	{
		var cs = characterStats;
		if (cs == null) return;
		if (playerIsPoisoned > 0)
	{
			int dmg = (StatVal(cs.maxHealth) / 100) * playerIsPoisoned;
			ChangeHealth(-dmg, true);
		}
		if (playerIsRegen > 0)
	{
			UnityEngine.Debug.Log("playerRegen: " + playerIsRegen);
			ChangeHealth(playerIsRegen, false);
		}
		var dm = DelusionManager.Instance;
		bool godMode = dm != null && dm.godMode;
		if (playerManaDrain_Truth && !godMode)
	{
			cs.currentMana = Mathf.Clamp(cs.currentMana - 1f, 0f, StatVal(cs.maxMana));
			UpdateCharacterGUI();
		}
		if (playerManaDrain_Stamina && !godMode)
	{
			cs.currentMana = Mathf.Clamp(cs.currentMana - 1f, 0f, StatVal(cs.maxMana));
			UpdateCharacterGUI();
		}
		var spell = DelusionPlayerSpell.Instance;
		if (spell != null && spell.spellShieldActive) spell.DepleteSpellCost();
	}

	private void StaminaWarningDelay()
	{
		staminaWarningDelay = false;
	}

	private void BuffColouredText(StatCore stat, Text text)
	{
		if (stat == null || text == null) return;
		int withBuffs = stat.GetValue(true);
		int raw = stat.GetValue(false);
		if (withBuffs < raw) text.color = Color.red;
		else if (withBuffs > raw) text.color = new Color(1f, 235f / 255f, 4f / 255f, 1f);
		else text.color = Color.white;
	}

	public void ResetAllStats()
	{
		if (characterStats != null) characterStats.ResetStats();
		playerIsPoisoned = 0;
		healthRegenerates = false;
		manaRegenerates = false;
		playerManaDrain_Truth = false;
	}

	public void RefreshStats()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.CheckAllBoostItems();
		CheckCursed();
		var cs = characterStats;
		if (cs == null) return;
		var save = DelusionSave.Instance;
		var facts = save != null ? save.Facts : null;
		if (facts != null)
	{
			bool picksFull = cs.picks >= cs.maxPicks;
			facts.SetFact("PicksFull", picksFull);
			if (oldPicks != cs.picks) facts.SetFact("playerPicks", cs.picks);
			if (oldCoins != cs.coin) facts.SetFact("playerCoin", cs.coin);
		}
		oldPicks = cs.picks;
		oldCoins = cs.coin;
		if (coreStatNums != null)
	{
			if (coreStatNums.Length > 0 && cs.might != null) coreStatNums[0].text = cs.might.GetValue(true).ToString();
			if (coreStatNums.Length > 1 && cs.guile != null) coreStatNums[1].text = cs.guile.GetValue(true).ToString();
			if (coreStatNums.Length > 2 && cs.wisdom != null) coreStatNums[2].text = cs.wisdom.GetValue(true).ToString();
			if (coreStatNums.Length > 3 && cs.persona != null) coreStatNums[3].text = cs.persona.GetValue(true).ToString();
		}
		if (coreStatNums != null)
	{
			if (coreStatNums.Length > 0) BuffColouredText(cs.might, coreStatNums[0]);
			if (coreStatNums.Length > 1) BuffColouredText(cs.guile, coreStatNums[1]);
			if (coreStatNums.Length > 2) BuffColouredText(cs.wisdom, coreStatNums[2]);
			if (coreStatNums.Length > 3) BuffColouredText(cs.persona, coreStatNums[3]);
		}
		if (coreStatSliders != null)
	{
			if (coreStatSliders.Length > 0 && cs.might != null) coreStatSliders[0].normalizedValue = cs.might.GetValue(false) / 10f;
			if (coreStatSliders.Length > 1 && cs.guile != null) coreStatSliders[1].normalizedValue = cs.guile.GetValue(false) / 10f;
			if (coreStatSliders.Length > 2 && cs.wisdom != null) coreStatSliders[2].normalizedValue = cs.wisdom.GetValue(false) / 10f;
			if (coreStatSliders.Length > 3 && cs.persona != null) coreStatSliders[3].normalizedValue = cs.persona.GetValue(false) / 10f;
		}
		UpdateCharacterGUI();
		if (coreStatLvlUpBtns != null)
	{
			bool canLevel = cs.delusions >= 1;
			foreach (var btn in coreStatLvlUpBtns)
	{
				if (btn != null) btn.interactable = canLevel;
			}
		}
		CheckStatsFull();
		try
	{
			m_OnStatsRefreshed?.Invoke();
		}
		catch (Exception ex)
	{
			UnityEngine.Debug.LogWarning($"[DelusionStats] OnStatsRefreshed failed: {ex.Message}");
		}
	}

	private void CheckStatsFull()
	{
		var cs = characterStats;
		if (cs == null || coreStatLvlUpBtns == null) return;
		var cores = new StatCore[] { cs.might, cs.guile, cs.wisdom, cs.persona };
		for (int i = 0; i < cores.Length && i < coreStatLvlUpBtns.Length; i++)
	{
			if (cores[i] != null && cores[i].GetValue(false) >= 10 && coreStatLvlUpBtns[i] != null)
	{
				coreStatLvlUpBtns[i].interactable = false;
			}
		}
	}

	private System.Collections.Generic.List<Stat> AllStats()
	{
		if (characterStats == null)
		{
			return null;
		}
		if (characterStats.allStatsList == null)
		{
			characterStats.allStatsList = new System.Collections.Generic.List<Stat>
			{
				characterStats.maxHealth, characterStats.maxMana, characterStats.maxStamina, characterStats.regen,
				characterStats.damage, characterStats.lockpick, characterStats.charm, characterStats.lore,
				characterStats.defence, characterStats.agility, characterStats.casting, characterStats.barter,
				characterStats.armour, characterStats.weapon1Damage, characterStats.weapon2Damage
			};
		}
		return characterStats.allStatsList;
	}

	public void RemoveEquipmentStatMods()
	{
		RemoveAllModsOfType(StatModifier.StatModType.Equipment);
	}

	public void RemoveItemBoostStatMods()
	{
		RemoveAllModsOfType(StatModifier.StatModType.ItemBoost);
	}

	public void RemoveAllModsOfType(StatModifier.StatModType modType)
	{
		var cs = characterStats;
		if (cs == null) return;
		cs.maxHealth?.RemoveAllModsOfType(modType);
		cs.maxMana?.RemoveAllModsOfType(modType);
		cs.maxStamina?.RemoveAllModsOfType(modType);
		cs.regen?.RemoveAllModsOfType(modType);
		cs.damage?.RemoveAllModsOfType(modType);
		cs.lockpick?.RemoveAllModsOfType(modType);
		cs.lore?.RemoveAllModsOfType(modType);
		cs.charm?.RemoveAllModsOfType(modType);
		cs.agility?.RemoveAllModsOfType(modType);
		cs.casting?.RemoveAllModsOfType(modType);
		cs.defence?.RemoveAllModsOfType(modType);
		cs.barter?.RemoveAllModsOfType(modType);
		cs.armour?.RemoveAllModsOfType(modType);
		cs.weapon1Damage?.RemoveAllModsOfType(modType);
		cs.weapon2Damage?.RemoveAllModsOfType(modType);
	}

	public void RefreshStoryModifiers()
	{
		var cs = characterStats;
		if (cs == null) return;
		cs.damage?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.lockpick?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.lore?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.charm?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.agility?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.casting?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.defence?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		cs.barter?.RemoveAllModsOfType(StatModifier.StatModType.CharacterCreation);
		var mod1 = new StatModifier(20, StatModifier.StatModType.CharacterCreation, this);
		var mod2 = new StatModifier(20, StatModifier.StatModType.CharacterCreation, this);
		switch (cs.charStoryCareer)
	{
			case CharBackstoryStat.Might: cs.damage?.AddModifier(mod1); break;
			case CharBackstoryStat.Guile: cs.lockpick?.AddModifier(mod1); break;
			case CharBackstoryStat.Wisdom: cs.lore?.AddModifier(mod1); break;
			case CharBackstoryStat.Persona: cs.charm?.AddModifier(mod1); break;
		}
		switch (cs.charStoryDownfall)
	{
			case CharBackstoryStat.Might: cs.defence?.AddModifier(mod2); break;
			case CharBackstoryStat.Guile: cs.agility?.AddModifier(mod2); break;
			case CharBackstoryStat.Wisdom: cs.casting?.AddModifier(mod2); break;
			case CharBackstoryStat.Persona: cs.barter?.AddModifier(mod2); break;
		}
	}

	public void ResetDelusions()
	{
		UnityEngine.Debug.LogWarning("WARNING: Resetting player delusions.");
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("Resetting player delusions.");
		var cs = characterStats;
		if (cs == null) return;
		cs.might?.ResetStat();
		cs.guile?.ResetStat();
		cs.wisdom?.ResetStat();
		cs.persona?.ResetStat();
	}

	public void ApplyCharCreationDelusions()
	{
		var cs = characterStats;
		if (cs == null) return;
		StatCore core = null;
		switch (cs.charStoryYouth)
	{
			case CharBackstoryStat.Might: core = cs.might; break;
			case CharBackstoryStat.Guile: core = cs.guile; break;
			case CharBackstoryStat.Wisdom: core = cs.wisdom; break;
			case CharBackstoryStat.Persona: core = cs.persona; break;
			default: UnityEngine.Debug.Log("No Char Creation delusion points to apply."); return;
		}
		if (core != null)
	{
			core.IncreaseCoreStat();
			core.IncreaseCoreStat();
		}
	}

	private static void SetBarValue(GameObject bar, float normalized)
	{
		if (bar == null)
		{
			return;
		}
		var slider = bar.GetComponentInChildren<Slider>(true);
		if (slider != null)
		{
			slider.normalizedValue = Mathf.Clamp01(normalized);
			return;
		}
		var image = bar.GetComponentInChildren<Image>(true);
		if (image != null && image.type == Image.Type.Filled)
		{
			image.fillAmount = Mathf.Clamp01(normalized);
		}
	}

	private void UpdateHealthGUI()
	{
		if (characterStats == null) return;
		float max = StatVal(characterStats.maxHealth);
		float frac = max != 0f ? characterStats.currentHealth / max : 0f;
		if (healthBar != null)
	{
			var rt = healthBar.GetComponentInChildren<RectTransform>(true);
			if (rt != null) rt.sizeDelta = new Vector2(max * statBarSize, defaultHeight);
			var slider = healthBar.GetComponentInChildren<Slider>(true);
			if (slider != null) slider.normalizedValue = frac;
		}
		if (healthText != null) healthText.text = ((int)characterStats.currentHealth).ToString() + " / " + StatVal(characterStats.maxHealth);
	}

	private void UpdateManaGUI()
	{
		if (characterStats == null) return;
		float max = StatVal(characterStats.maxMana);
		float frac = max != 0f ? characterStats.currentMana / max : 0f;
		if (manaBar != null)
	{
			var rt = manaBar.GetComponentInChildren<RectTransform>(true);
			if (rt != null) rt.sizeDelta = new Vector2(max * statBarSize, defaultHeight);
			var slider = manaBar.GetComponentInChildren<Slider>(true);
			if (slider != null) slider.normalizedValue = frac;
		}
		if (manaText != null) manaText.text = ((int)characterStats.currentMana).ToString() + " / " + StatVal(characterStats.maxMana);
	}

	private void UpdateCharacterGUI()
	{
		UpdateHealthGUI();
		UpdateManaGUI();
		UpdateStaminaGUI();
		if (characterStats == null) return;
		CalculateMaxPicks();
		if (lockpicksAmt != null) lockpicksAmt.text = characterStats.picks + "/" + characterStats.maxPicks;
		if (coinsAmt != null) coinsAmt.text = characterStats.coin.ToString();
		if (delusionAmt != null) delusionAmt.text = characterStats.delusions.ToString();
		int needed = CaluclateGlimmersNeeded();
		if (glimmersNeeded != null) glimmersNeeded.text = needed.ToString();
		if (glimmersBar != null) glimmersBar.normalizedValue = glimmersAsPercentage;
	}

	private void UpdateStaminaGUI()
	{
		if (characterStats == null) return;
		float max = StatVal(characterStats.maxStamina);
		float frac = max != 0f ? characterStats.currentStamina / max : 0f;
		float thrFrac = max != 0f ? characterStats.staminaThreshold / max : 0f;
		if (staminaBar != null)
	{
			var rt = staminaBar.GetComponentInChildren<RectTransform>(true);
			if (rt != null) rt.sizeDelta = new Vector2(max * statBarSize, defaultHeight);
			var slider = staminaBar.GetComponentInChildren<Slider>(true);
			if (slider != null) slider.normalizedValue = frac;
		}
		if (stamThresholdBar != null)
	{
			var rt2 = stamThresholdBar.GetComponentInChildren<RectTransform>(true);
			if (rt2 != null) rt2.sizeDelta = new Vector2(max * statBarSize, defaultHeight);
			var slider2 = stamThresholdBar.GetComponentInChildren<Slider>(true);
			if (slider2 != null) slider2.normalizedValue = thrFrac;
		}
		if (stamText != null) stamText.text = ((int)characterStats.currentStamina).ToString() + " / " + StatVal(characterStats.maxStamina);
	}

	public CharWorldState GetWorldState()
	{
		return characterStats != null ? characterStats.charWorldState : CharWorldState.NewGame;
	}

	public void ChangeCharWorldState(CharWorldState newState)
	{
		if (characterStats != null)
		{
			characterStats.charWorldState = newState;
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.ChangeWorldState(newState);
		}
		try
		{
			m_OnCharWorldStateChanged?.Invoke();
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[DelusionStats] OnCharWorldStateChanged failed: {ex.Message}");
		}
		Debug.Log($"[DelusionStats] ChangeCharWorldState -> {newState}");
	}

	public int CheckDaysPassed()
	{
		return characterStats != null ? characterStats.daysPlayed : 0;
	}

	private void CalculateMaxPicks()
	{
		if (characterStats == null) return;
		characterStats.maxPicks = StatVal(characterStats.lockpick) / 10 + 10;
	}

	public static int CalculateDefReduction(int atk, int def, float piercing)
	{
		if (atk < 1) atk = 1;
		if (def < 1) def = 1;
		float pierce = Mathf.Clamp01(piercing);
		float t = (1f - pierce * 0.5f) * def / 100f * atk * 0.75f;
		float dmg = atk - t;
		float minDmg = (int)(atk * 0.3f);
		if (dmg < minDmg) dmg = minDmg;
		if (dmg > atk) dmg = atk;
		UnityEngine.Debug.Log("[TAKES DMG] atk: [" + atk + "] Def: [" + def + "] fDmg: [" + dmg + "]");
		return (int)Math.Round(dmg);
	}

	public int CalculateFullWeaponDamage(int weaponDamage)
	{
		var weapons = DelusionPlayerWeapons.Instance;
		int mod = weapons != null ? weapons.GetCurrentWeaponStatModifiers() : 0;
		int result = (int)Math.Round((mod / 100f + 1f) * weaponDamage);
		if (result < 5) return 5;
		if (result > 999) return 999;
		return result;
	}

	public int SyphonRingDamageMod(int origValue)
	{
		int reduced = origValue - (int)(origValue * -0.2f);
		var buffs = DelusionBuffs.Instance;
		var cs = characterStats;
		if (buffs != null && buffs.CheckItemBuffs("ringBloodSyphon") && cs != null && cs.currentHealth > 1f)
	{
			ChangeHealth(-4, false);
			return reduced;
		}
		if (buffs != null && buffs.CheckItemBuffs("ringMindSyphon") && cs != null && cs.currentMana > 1f)
	{
			ChangeMana(-6);
			return reduced;
		}
		return origValue;
	}

	public int CalculateStamReducedWpnDamage(int weaponDamage)
	{
		int full = CalculateFullWeaponDamage(weaponDamage);
		int half = full / 2;
		var cs = characterStats;
		float frac = 0f;
		if (cs != null && cs.maxStamina != null && cs.maxStamina.GetValue() != 0f) frac = cs.currentStamina / cs.maxStamina.GetValue();
		var buffs = DelusionBuffs.Instance;
		float bonus = buffs != null && buffs.CheckItemBuffs("gemGlove") ? 0.75f : 0.5f;
		frac = Mathf.Clamp(frac + bonus, 0.5f, 1f);
		float scaled = full * frac;
		if (scaled < half) scaled = half;
		if (scaled > full) scaled = full;
		return (int)Math.Round(scaled);
	}

	public int CalculateDefencePlusArmour()
	{
		if (characterStats == null) return 0;
		return StatVal(characterStats.armour) / 2 + StatVal(characterStats.defence) / 2;
	}

	public void CheckCursed()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs == null) return;
		bool hasGasMask = buffs.CheckItemBuffs("gasMask");
		bool hasCurse = buffs.CheckIfBuffPresent("Curse");
		var regions = DelusionRegions.Instance;
		if (!hasCurse)
	{
			if (regions != null && regions.currentMasterRegion == (DreadMasterRegions)5 && hasGasMask)
	{
				if (buffs.buffData != null) buffs.buffData.ApplyCurse(0f, true);
				playerIsCursed = true;
			}
			return;
		}
		bool region5 = regions != null && regions.currentMasterRegion == (DreadMasterRegions)5;
		bool gasOrNotRegion = region5 ? hasGasMask : true;
		if (gasOrNotRegion)
	{
			playerIsCursed = false;
			if (buffs.buffData != null) buffs.buffData.RemoveCurse();
		}
	}

	public void ToggleHealthRegen()
	{
	}

	public void CalulateRegen()
	{
		// Порт: простые баффы по именам (simpleBuffs) включают регены; фактор — стат regen.
		if (characterStats == null)
		{
			return;
		}
		bool hasRegen = characterStats.simpleBuffs != null && characterStats.simpleBuffs.Contains("regen");
		bool hasRegenPotion = characterStats.simpleBuffs != null && characterStats.simpleBuffs.Contains("regenPotion");
		healthRegenerates = hasRegen || hasRegenPotion;
		regenPotion = hasRegenPotion;
		manaRegenerates = characterStats.simpleBuffs != null && characterStats.simpleBuffs.Contains("manaRegen");
		healthRegenFactor = StatVal(characterStats.regen);
		if (characterStats.allBuffs != null)
		{
			foreach (var buff in characterStats.allBuffs)
			{
				if (buff == null)
				{
					continue;
				}
				if (buff.abilityBuff == Buff.AbilityBuff.Regen)
				{
					healthRegenerates = true;
				}
				else if (buff.abilityBuff == Buff.AbilityBuff.RegenPotion)
				{
					healthRegenerates = true;
					regenPotion = true;
				}
				else if (buff.abilityBuff == Buff.AbilityBuff.Poison)
				{
					playerIsPoisoned = Mathf.Max(playerIsPoisoned, 1);
				}
				else if (buff.abilityBuff == Buff.AbilityBuff.Fatigue)
				{
					playerIsFatigued = true;
				}
				else if (buff.abilityBuff == Buff.AbilityBuff.Curse)
				{
					playerIsCursed = true;
				}
			}
		}
	}

	private void CalculateHealthRegen()
	{
	if (characterStats == null || characterStats.regen == null) return;
	// Константы [0x181DAFC0C]/[0x181DAFC1C] не разрешены; приняты 0.3/16 (как в стамина-регене).
	float rate = (characterStats.regen.GetValue() * 0.01f + 0.5f) * healthRegenFactor;
	float newHp = characterStats.currentHealth + Time.deltaTime * rate;
	characterStats.currentHealth = Mathf.Clamp(newHp, 0f, characterStats.maxHealth.GetValue());
	UpdateHealthGUI();
	}

	private void CalculateManaRegen()
	{
	if (characterStats == null || characterStats.regen == null) return;
	float rate = characterStats.regen.GetValue() * 0.01f + 0.5f;
	float newMana = characterStats.currentMana + Time.deltaTime * rate;
	characterStats.currentMana = Mathf.Clamp(newMana, 0f, characterStats.maxMana.GetValue());
	UpdateManaGUI();
	}

	private void CalculateStaminaRegen()
	{
		if (characterStats == null) return;
		if (staminaRegenDelayCounter > 0f)
	{
			staminaRegenDelayCounter -= Time.deltaTime;
			return;
		}
		float regen = StatVal(characterStats.regen) * 0.3f + 16f;
		if (characterStats.currentMana > 0f) regen *= 1.3f;
		regen *= 2f;
		var dm = DelusionManager.Instance;
		if (dm != null && dm.CheckHardMode()) regen *= 0.8f;
		var weapons = DelusionPlayerWeapons.Instance;
		var actions = DelusionPlayerActions.Instance;
		bool penalized = (weapons != null && weapons.CheckIsBlocking()) || (actions != null && actions.isSprinting);
		float amount = penalized ? 0f : Time.deltaTime * regen;
		characterStats.currentStamina = Mathf.Clamp(characterStats.currentStamina + amount, 0f, characterStats.staminaThreshold);
		UpdateStaminaGUI();
	}

	private bool CheckCanRegenStamina()
	{
		return staminaRegenDelayCounter <= 0f && !playerIsFatigued;
	}

	public void TakeBuffDamage(int amount, bool canDie)
	{
		ChangeHealth(-Math.Abs(amount), canDie);
	}

	public void TakeDamage(int amount, bool canDie, bool modByDefence, bool flashRed)
	{
		TakeDamage(amount, 0f, canDie, modByDefence, flashRed);
	}

	public void TakeDamage(int amount, float pierce, bool canDie, bool modByDefence, bool flashRed)
	{
		if (modByDefence && characterStats != null)
	{
			int def = StatVal(characterStats.armour) / 2 + StatVal(characterStats.defence) / 2;
			amount = CalculateDefReduction(amount, def, pierce);
		}
		if (amount > 0) amount = -amount;
		bool alive = ChangeHealth(amount, canDie);
		if (!alive) return;
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[ENEMY DMG]: " + amount);
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.PlayerDamagedAnims(flashRed);
		var spell = DelusionPlayerSpell.Instance;
		if (spell != null && spell.currentSpellState == DelusionPlayerSpell.SpellState.Lore) spell.CancelCharging();
		if (actions != null) actions.CheckIfUsingEquipmentOrItem(true);
	}

	public void RestoreAllStats()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null)
	{
			buffs.buffData.RemoveFatigue();
			buffs.buffData.RemoveCurse();
		}
		playerIsFatigued = false;
		if (characterStats == null) return;
		characterStats.currentHealth = StatVal(characterStats.maxHealth);
		characterStats.currentMana = StatVal(characterStats.maxMana);
		characterStats.currentStamina = StatVal(characterStats.maxStamina);
		UpdateCharacterGUI();
	}

	public void RestoreHalfStats()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null) buffs.buffData.RemoveFatigue();
		playerIsFatigued = false;
		if (characterStats == null) return;
		characterStats.currentHealth = StatVal(characterStats.maxHealth) / 2;
		characterStats.currentMana = StatVal(characterStats.maxMana) / 2;
		characterStats.currentStamina = StatVal(characterStats.maxStamina) / 2;
		UpdateCharacterGUI();
	}

	public int CheckDeaths()
	{
		return characterStats != null ? characterStats.timesDied : 0;
	}

	public void IncreaseDeathCount()
	{
		if (characterStats != null)
		{
			characterStats.timesDied++;
		}
	}

	public bool ChangeHealth(int amount, bool canDie)
	{
		if (characterStats == null) return false;
		if (amount > 0 && characterStats.currentHealth >= StatVal(characterStats.maxHealth)) return false;
		var dm = DelusionManager.Instance;
		if (amount < 0 && dm != null && dm.godMode) return false;
		characterStats.currentHealth += amount;
		if (characterStats.currentHealth < 1f && canDie)
	{
			var actions = DelusionPlayerActions.Instance;
			if (actions != null && actions.StartPlayerDeath())
	{
				characterStats.currentHealth = 1f;
			}
		}
		characterStats.currentHealth = Mathf.Clamp(characterStats.currentHealth, 1f, StatVal(characterStats.maxHealth));
		UpdateCharacterGUI();
		return true;
	}

	public void ResetHealthOnDeath()
	{
		if (characterStats == null) return;
		characterStats.timesDied += 1;
		float hp = StatVal(characterStats.maxHealth) * 0.4f;
		characterStats.currentHealth = Mathf.Clamp(hp, 1f, StatVal(characterStats.maxHealth));
		UpdateCharacterGUI();
	}

	public void ChangeMana(int amount)
	{
		if (characterStats == null) return;
		if (amount > 0 && characterStats.currentMana >= StatVal(characterStats.maxMana)) return;
		var dm = DelusionManager.Instance;
		if (amount < 0 && dm != null && dm.godMode) return;
		characterStats.currentMana = Mathf.Clamp(characterStats.currentMana + amount, 0f, StatVal(characterStats.maxMana));
		UpdateCharacterGUI();
	}

	public bool CheckStamina(int amount)
	{
		return characterStats != null && characterStats.currentStamina + amount >= 0f;
	}

	private void StaminaThresholdMaxed(bool isMaxed)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs == null || buffs.buffData == null) return;
		if (!isMaxed)
	{
			buffs.buffData.RemoveFatigue();
			return;
		}
		if (!playerIsFatigued) buffs.buffData.ApplyFatigue();
	}

	public void SetThresholdToHalfStam()
	{
		if (characterStats == null || characterStats.maxStamina == null) return;
		characterStats.staminaThreshold = characterStats.maxStamina.GetValue() * 0.5f;
	}

	public void SetStamThresholdByPercentage(float percentOutOf1)
	{
		float pct = Mathf.Clamp01(percentOutOf1);
		if (characterStats == null || characterStats.maxStamina == null) return;
		int amount = (int)Math.Round(characterStats.maxStamina.GetValue() * pct);
		ChangeStaminaThreshold(amount);
	}

	public void ChangeStaminaThreshold(int amount)
	{
		if (amount > 0)
	{
			if (stamThresholdBuff) amount = (int)(amount * 0.5f);
			if (amount > 0)
	{
				var dm = DelusionManager.Instance;
				if (dm != null && dm.CheckHardMode()) amount = (int)Math.Round(amount * 1.25f);
			}
		}
		if (characterStats == null) return;
		float maxHalf = StatVal(characterStats.maxStamina) * 0.5f;
		float maxFull = StatVal(characterStats.maxStamina);
		float newVal = characterStats.staminaThreshold + amount;
		if (newVal < maxHalf) newVal = maxHalf;
		else if (newVal > maxFull) newVal = maxFull;
		characterStats.staminaThreshold = newVal;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.buffData != null)
	{
			if (maxHalf >= newVal)
	{
				if (!playerIsFatigued) buffs.buffData.ApplyFatigue();
			}
			else
	{
				buffs.buffData.RemoveFatigue();
			}
		}
		UpdateStaminaGUI();
	}

	public void DelayStaminaRegen()
	{
		staminaRegenDelayCounter = staminaDelayTime;
	}

	public bool ChangeStamina(int amount, bool canFail, float staminaDelayMultiplier = 1f)
	{
		if (characterStats == null) return false;
		if (amount > 0 && characterStats.currentStamina >= characterStats.staminaThreshold) return true;
		if (canFail || amount < 0)
	{
			if (characterStats.currentStamina + amount < 0f)
	{
				LowStaminaWarning();
				return false;
			}
		}
		if (amount < 0)
	{
			if (characterStats.currentStamina + amount < 0f) LowStaminaWarning();
			float delay = staminaDelayMultiplier * staminaDelayTime;
			if (delay > staminaRegenDelayCounter) staminaRegenDelayCounter = delay;
		}
		characterStats.currentStamina = Mathf.Clamp(characterStats.currentStamina + amount, 0f, characterStats.staminaThreshold);
		UpdateCharacterGUI();
		return true;
	}

	public void LowStaminaWarning()
	{
		if (staminaWarningDelay) return;
		var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.outOfBreath);
		if (staminaFlashScript != null) staminaFlashScript.EnableFlashes();
		staminaWarningDelay = true;
	}

	public void ChangePicks(int amount)
	{
		if (characterStats == null) return;
		characterStats.picks += amount;
		characterStats.picks = Mathf.Clamp(characterStats.picks, 0, characterStats.maxPicks);
		var display = FindObjectOfType<LockpickCounterDisplay>();
		if (display != null) display.RevealPickDisplay(3f);
		UpdateCharacterGUI();
	}

	public void ChangeSavePoint(string savePointID)
	{
		if (characterStats != null)
		{
			characterStats.lastSavePoint = savePointID;
		}
		try
		{
			m_OnSavePointChanged?.Invoke();
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[DelusionStats] OnSavePointChanged failed: {ex.Message}");
		}
		Debug.Log($"[DelusionStats] ChangeSavePoint '{savePointID}'");
	}

	public void ReduceCoin(int amount, bool hasPopup)
	{
		ChangeCoin(-Mathf.Abs(amount), hasPopup, false);
	}

	public void ChangeCoin(int amount, bool hasPopup, bool hasAudio)
	{
		if (characterStats == null) return;
		characterStats.coin = Mathf.Clamp(characterStats.coin + amount, 0, 9999);
		RefreshStats();
		if (hasPopup)
	{
			var note = DelusionNote.Instance;
			var db = DelusionItemDatabase.Instance;
			var textFiles = DelusionTextFiles.Instance;
			if (note != null && db != null && textFiles != null)
	{
				var sprite = db.ReturnSprite("EmblemCoins");
				string text = textFiles.GenerateStringForStackablesFormat(amount, "NOTE_PILFERED_COIN", "NOTE_PILFERED_COINS");
				note.StartNewNote(sprite, text, true);
			}
		}
		if (hasAudio && amount != 0)
	{
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(audio.coinJingle);
		}
		// Порт: зеркало факта coin для SyncCoinFromFactIfNeeded (в оригинале монеты персистятся через CharacterStats).
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("coin", characterStats.coin);
	}

	public bool CheckEnoughCoin(int amount)
	{
		return characterStats != null && characterStats.coin >= amount;
	}

	public bool CheckIfPicksAreFull(bool popupIfFull)
	{
		if (characterStats == null)
		{
			return false;
		}
		CalculateMaxPicks();
		bool full = characterStats.picks >= characterStats.maxPicks;
		if (full && popupIfFull)
		{
			Debug.Log("[DelusionStats] lockpicks full (popup UI pending)");
		}
		return full;
	}

	public void IncreaseLockpics(int amount, bool hasPopup)
	{
		if (characterStats == null) return;
		characterStats.picks += amount;
		var display = FindObjectOfType<LockpickCounterDisplay>();
		if (display != null) display.RevealPickDisplay(1f);
		RefreshStats();
		if (!hasPopup) return;
		var note = DelusionNote.Instance;
		var db = DelusionItemDatabase.Instance;
		var textFiles = DelusionTextFiles.Instance;
		if (note == null || db == null || textFiles == null) return;
		var sprite = db.ReturnSprite("EmblemLockpicks");
		string text = textFiles.GenerateStringForStackablesFormat(amount, "NOTE_PILFERED_PICK", "NOTE_PILFERED_PICKS");
		note.StartNewNote(sprite, text, true);
	}

	public void AddToMapList(string stringToAdd)
	{
		if (characterStats == null || string.IsNullOrEmpty(stringToAdd))
		{
			return;
		}
		if (characterStats.mapMarkersList == null)
		{
			characterStats.mapMarkersList = new System.Collections.Generic.List<string>();
		}
		if (!characterStats.mapMarkersList.Contains(stringToAdd))
		{
			characterStats.mapMarkersList.Add(stringToAdd);
		}
	}

	public bool CheckMapList(string stringToCheck)
	{
		return characterStats != null && characterStats.mapMarkersList != null && stringToCheck != null && characterStats.mapMarkersList.Contains(stringToCheck);
	}

	public int CheckMapCount()
	{
		return characterStats != null && characterStats.mapMarkersList != null ? characterStats.mapMarkersList.Count : 0;
	}

	public void AddToBookList(string stringToAdd)
	{
		if (characterStats == null || string.IsNullOrEmpty(stringToAdd))
		{
			return;
		}
		if (characterStats.booksReadList == null)
		{
			characterStats.booksReadList = new System.Collections.Generic.List<string>();
		}
		if (!characterStats.booksReadList.Contains(stringToAdd))
		{
			characterStats.booksReadList.Add(stringToAdd);
		}
	}

	public bool CheckBookList(string stringToCheck)
	{
		return characterStats != null && characterStats.booksReadList != null && stringToCheck != null && characterStats.booksReadList.Contains(stringToCheck);
	}

	public void ChangeFactionAllegiance(Factions factionToChange, int changeAmount)
	{
		string fname = factionToChange.ToString();
		int current = GetFactionValue(fname);
		int newVal = current + changeAmount;
		var regions = DelusionRegions.Instance;
		int cap = regions != null ? regions.maxReputation : 0;
		newVal = Mathf.Clamp(newVal, -cap, cap);
		UnityEngine.Debug.Log("[FACTION] " + fname + " new value: " + newVal);
		regions?.CheckIfReputationChanged(factionToChange, current, newVal);
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("Faction" + fname, newVal);
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine(fname + " has changed rep to: " + newVal);
		UpdateFactionInList(fname, newVal);
	}

	private int GetFactionValue(string factionAsString)
	{
		if (characterStats == null || characterStats.factionList == null) return 0;
		foreach (var entry in characterStats.factionList)
	{
			if (string.IsNullOrEmpty(entry)) continue;
			var parts = entry.Split(',');
			if (parts.Length > 1 && parts[0].Trim() == factionAsString && int.TryParse(parts[1].Trim(), out int v)) return v;
		}
		return 0;
	}

	public bool CheckFactionAltered(string factionAsString)
	{
		return GetFactionValue(factionAsString) != 0;
	}

	private void UpdateFactionInList(string newFactionAsString, int newValue)
	{
		if (characterStats == null) return;
		if (characterStats.factionList == null) characterStats.factionList = new System.Collections.Generic.List<string>();
		string entry = newFactionAsString + "," + newValue;
		bool found = false;
		for (int i = 0; i < characterStats.factionList.Count; i++)
	{
			var parts = characterStats.factionList[i].Split(',');
			if (parts.Length > 0 && parts[0].Trim() == newFactionAsString)
	{
				characterStats.factionList[i] = entry;
				found = true;
			}
		}
		if (!found) characterStats.factionList.Add(entry);
	}

	public int CheckFactionRepAsInt(Factions factionToCheck)
	{
		return GetFactionValue(factionToCheck.ToString());
	}

	public int GetCharmSkill()
	{
		if (characterStats != null && characterStats.charm != null)
		{
			return characterStats.charm.GetValue();
		}
		var save = DelusionSave.Instance;
		int charm = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("charm", out charm);
		}
		return charm;
	}

	private int LoreThreshold(SkillDifficulty diff)
	{
		switch (diff)
		{
			case SkillDifficulty.veryEasy: return 5;
			case SkillDifficulty.easy: return 15;
			case SkillDifficulty.medium: return 30;
			case SkillDifficulty.hard: return 50;
			case SkillDifficulty.brutal: return 70;
			default: return 15;
		}
	}

	public bool CheckLoreSkill(SkillDifficulty diff)
	{
		int lore = characterStats != null ? StatVal(characterStats.lore) : 0;
		return lore >= LoreThreshold(diff);
	}

	public int CheckLoreManaNeeded(SkillDifficulty diff)
	{
		switch (diff)
		{
			case SkillDifficulty.veryEasy: return 10;
			case SkillDifficulty.easy: return 10;
			case SkillDifficulty.medium: return 15;
			case SkillDifficulty.hard: return 20;
			case SkillDifficulty.brutal: return 25;
			default: return 10;
		}
	}

	public int CalculateBuyPrice(int buyValue, ItemInstance.BarterValue barterValue)
	{
		return Mathf.Max(0, Mathf.RoundToInt(buyValue * MultiplyByBarter(1f, barterValue)));
	}

	public int CalculateSellPrice(int buyValue, ItemInstance.BarterValue barterValue)
	{
		// Продажа: половина базы, бартер инвертирован (дорогой товар магазин берёт охотнее).
		float mult = barterValue == ItemInstance.BarterValue.Expensive ? 1.25f : barterValue == ItemInstance.BarterValue.Cheap ? 0.75f : 1f;
		return Mathf.Max(0, Mathf.RoundToInt(buyValue * 0.5f * mult));
	}

	public float MultiplyByBarter(float value, ItemInstance.BarterValue barterValue)
	{
		if ((int)barterValue == 2) return value * 0.75f;
		if ((int)barterValue == 1) return value * 1.5f;
		return value;
	}

	public void IncreaseGlimmers(int newGlimmers, bool popupStacks, bool hasAudio)
	{
		int needed = CaluclateGlimmersNeeded();
		var cs = characterStats;
		if (cs == null) return;
		cs.totalGlimmersGained += newGlimmers;
		if (needed < 1) UnityEngine.Debug.LogError("Glimmers Needed should always be 1 or more, but is " + needed);
		if (newGlimmers < needed)
	{
			cs.glimmers += newGlimmers;
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("EmblemGlimmer", "NOTE_GLIMMER", popupStacks);
			if (hasAudio)
	{
				var audio = DelusionAudio.Instance;
				if (audio != null) audio.PlayAudio(audio.glimmerGet);
			}
		}
		else
	{
			int remaining = cs.glimmers + newGlimmers;
			int levels = (int)Math.Ceiling(remaining / (float)needed);
			cs.delusions += levels;
			cs.totalDelusions += levels;
			int gained = (int)Math.Ceiling(levels * (float)totalGlimmersNeeded);
			remaining -= gained;
			cs.glimmers = remaining;
			RefreshStats();
			var gui = DelusionGUI.Instance;
			if (gui != null) gui.FlashWhiteScreen();
			var db = DelusionItemDatabase.Instance;
			var textFiles = DelusionTextFiles.Instance;
			var note = DelusionNote.Instance;
			if (db != null && textFiles != null && note != null)
	{
				var sprite = db.ReturnSprite("EmblemDelusion");
				string text = textFiles.GetText("NOTE_LEVEL_UP");
				if (hasAudio)
	{
					var audio = DelusionAudio.Instance;
					if (audio != null) audio.PlayAudio(audio.glimmerGet);
				}
				note.StartNewNote(sprite, text, true);
			}
		}
		var note2 = DelusionNote.Instance;
		if (note2 != null) note2.DebugAndConsole("[GLIMMERS GAINED]: " + newGlimmers + " [CURRENT]: " + cs.glimmers + " [TOTAL]: " + cs.totalGlimmersGained + " [NEXT DEL]: " + needed);
	}

	public int CaluclateGlimmersNeeded()
	{
		int needed = baseGlimmersNeeded + 1;
		var cs = characterStats;
		if (delusionThresholds != null && delusionThresholds.Length > 0 && cs != null)
	{
			int total = cs.totalGlimmersGained;
			if (total > delusionThresholds[delusionThresholds.Length - 1]) needed = baseGlimmersNeeded + 4;
			else if (delusionThresholds.Length > 2 && total > delusionThresholds[2]) needed = baseGlimmersNeeded + 3;
			else if (delusionThresholds.Length > 1 && total > delusionThresholds[1]) needed = baseGlimmersNeeded + 2;
			else if (total > delusionThresholds[0]) needed = baseGlimmersNeeded + 1;
		}
		totalGlimmersNeeded = needed;
		float pct = cs != null && needed != 0 ? cs.glimmers / (float)needed : 0f;
		glimmersAsPercentage = pct;
		if (pct != 1f) UnityEngine.Debug.LogError("actualGlimmersNeeded is equal to " + needed);
		return needed;
	}

	private void CheckSpareDelusions()
	{
		if (characterStats == null)
		{
			return;
		}
		int needed = CaluclateGlimmersNeeded();
		while (needed > 0 && characterStats.glimmers >= needed)
		{
			characterStats.glimmers -= needed;
			characterStats.delusions++;
			characterStats.totalDelusions++;
			needed = CaluclateGlimmersNeeded();
			Debug.Log($"[DelusionStats] delusion gained! total={characterStats.totalDelusions} glimmers left={characterStats.glimmers}");
		}
	}

	public void RespecGlimmers()
	{
		var cs = characterStats;
		if (cs == null) return;
		cs.glimmers = cs.totalGlimmersGained;
		cs.glimmers = 0;
		cs.delusions = 0;
		IncreaseGlimmers(cs.totalGlimmersGained, false, false);
		cs.might?.ResetStat();
		cs.guile?.ResetStat();
		cs.wisdom?.ResetStat();
		cs.persona?.ResetStat();
	}

	public void LevelUpMight()
	{
		LevelUpCoreStat(CoreStats.Might);
	}

	public void LevelUpGuile()
	{
		LevelUpCoreStat(CoreStats.Guile);
	}

	public void LevelUpWisdom()
	{
		LevelUpCoreStat(CoreStats.Wisdom);
	}

	public void LevelUpPersona()
	{
		LevelUpCoreStat(CoreStats.Persona);
	}

	private void LevelUpCoreStat(CoreStats statToIncrease)
	{
		var cs = characterStats;
		if (cs == null) return;
		if (cs.delusions < 1)
	{
			UnityEngine.Debug.LogError("Trying to level up but Delusions are " + cs.delusions);
			return;
		}
		StatCore core = null;
		switch (statToIncrease)
	{
			case CoreStats.Might: core = cs.might; break;
			case CoreStats.Guile: core = cs.guile; break;
			case CoreStats.Wisdom: core = cs.wisdom; break;
			case CoreStats.Persona: core = cs.persona; break;
		}
		if (core == null || core.GetValue(false) >= 10)
	{
			UnityEngine.Debug.LogError("Failed to level up " + statToIncrease.ToString());
			return;
		}
		core.IncreaseCoreStat();
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("Stat levelled up: " + statToIncrease.ToString());
		cs.delusions -= 1;
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckIfBuffPresent("Fatigue"))
	{
			if (note != null) note.StartSimpleNote("debuffFatigue", "NOTE_FATIGUE_LEVEL", false);
		}
		cs.totalAttributePoints += 1;
		var dm = DelusionManager.Instance;
		if (dm != null)
	{
			dm.TriggerSteamAchievement_AndFact("31_DELUSION_1", "DelusionAchievement1");
			if (cs.totalAttributePoints > 35) dm.TriggerSteamAchievement_AndFact("32_DELUSION_2", "DelusionAchievement2");
		}
		RefreshStats();
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.glimmerGet);
	}
}
