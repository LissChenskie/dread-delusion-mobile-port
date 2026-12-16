using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionBuffs : MonoSingleton<DelusionBuffs>
{
	[CompilerGenerated]
	private sealed class _003CCheckDrunkNote_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionBuffs _003C_003E4__this;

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
		public _003CCheckDrunkNote_003Ed__44(int _003C_003E1__state)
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
	private sealed class _003CDelayedAddDrunk_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionBuffs _003C_003E4__this;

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
		public _003CDelayedAddDrunk_003Ed__47(int _003C_003E1__state)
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
	private sealed class _003CPeriodicCheckBuffs_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionBuffs _003C_003E4__this;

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
		public _003CPeriodicCheckBuffs_003Ed__17(int _003C_003E1__state)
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

	[Header("Assignments")]
	public GameObject[] cooldownPrefabs;

	public GameObject cooldownParent;

	public GameObject[] cooldownPrefabsJournal;

	public GameObject cooldownParentJournal;

	[Header("Buff List")]
	public Dictionary<string, GameObject> cooldownPrefabDict;

	[Header("Ability Assignments")]
	public BuffsDatabase buffData;

	public Buff checkBuffResult;

	// Порт (batch67): живые баффы игрока на CharacterStats.allBuffs/simpleBuffs,
	// способности — через флаги DelusionStats (batch46 CalulateRegen читает тот же список).
	private readonly System.Collections.Generic.Dictionary<Buff, GameObject> m_icons = new System.Collections.Generic.Dictionary<Buff, GameObject>();
	private readonly System.Collections.Generic.HashSet<string> m_appliedBoostIds = new System.Collections.Generic.HashSet<string>();
	private float m_periodicTimer;
	private float m_poisonTimer;

	private CharacterStats Stats()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.characterStats : null;
	}

	private System.Collections.Generic.List<Buff> BuffList()
	{
		var stats = Stats();
		if (stats == null)
		{
			return null;
		}
		if (stats.allBuffs == null)
		{
			stats.allBuffs = new System.Collections.Generic.List<Buff>();
		}
		return stats.allBuffs;
	}

	private void SimpleBuffAdd(string name)
	{
		var stats = Stats();
		if (stats == null || string.IsNullOrEmpty(name))
		{
			return;
		}
		if (stats.simpleBuffs == null)
		{
			stats.simpleBuffs = new System.Collections.Generic.List<string>();
		}
		if (!stats.simpleBuffs.Contains(name))
		{
			stats.simpleBuffs.Add(name);
		}
	}

	private void SimpleBuffRemove(string name)
	{
		var stats = Stats();
		if (stats != null && stats.simpleBuffs != null)
		{
			stats.simpleBuffs.Remove(name);
		}
	}

	private Stat StatForSkill(SkillType skillType)
	{
		var stats = Stats();
		if (stats == null)
		{
			return null;
		}
		switch (skillType)
		{
			case SkillType.Health: return stats.maxHealth;
			case SkillType.Mana: return stats.maxMana;
			case SkillType.Stamina: return stats.maxStamina;
			case SkillType.Regen: return stats.regen;
			case SkillType.Damage: return stats.damage;
			case SkillType.Lockpick: return stats.lockpick;
			case SkillType.Charm: return stats.charm;
			case SkillType.Lore: return stats.lore;
			case SkillType.Defence: return stats.defence;
			case SkillType.Agility: return stats.agility;
			case SkillType.Casting: return stats.casting;
			case SkillType.Barter: return stats.barter;
			default: return null;
		}
	}

	private void RemoveModsFromSource(object source)
	{
		var stats = Stats();
		if (stats == null || stats.allStatsList == null)
		{
			return;
		}
		foreach (var stat in stats.allStatsList)
		{
			if (stat != null)
			{
				stat.RemoveAllModifiersFromSource(source);
			}
		}
	}

	public override void Init()
	{
		DisableAllButtons();
		if (buffData == null) buffData = new BuffsDatabase();
		StartCoroutine(PeriodicCheckBuffs());
	}

	public void Restart()
	{
		ResetAllBuffs();
		DisableAllButtons();
	}

	private void DisableAllButtons()
	{
		if (cooldownParent != null)
		{
			foreach (Transform child in cooldownParent.transform)
			{
				child.gameObject.SetActive(false);
			}
		}
		if (cooldownParentJournal != null)
		{
			foreach (Transform child in cooldownParentJournal.transform)
			{
				child.gameObject.SetActive(false);
			}
		}
	}

	public override void OnDestroy()
	{
	base.OnDestroy();
	CancelInvoke();
	}

	public void RestartStates(string sceneName)
	{
		if (!sceneName.Contains("DelusionMenu")) ResetAllBuffs();
	}

	public bool CheckIfBuffPresent(string buffNameToCheck)
	{
		checkBuffResult = null;
		var list = BuffList();
		if (list == null) return false;
		bool found = false;
		foreach (var buff in list)
	{
			if (buff != null && buff.buffName != null && buff.buffName.Contains(buffNameToCheck))
	{
				checkBuffResult = buff;
				found = true;
			}
		}
		return found;
	}

	public Buff GetBuff(string buffName)
	{
		Buff result = null;
		var list = BuffList();
		if (list == null) return null;
		foreach (var buff in list)
	{
			if (buff != null && buff.buffName != null && buff.buffName.Contains(buffName)) result = buff;
		}
		return result;
	}

	public bool CheckItemBuffs(string itemIDtoCheck)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.simpleBuffs == null) return false;
		return ds.characterStats.simpleBuffs.Contains(itemIDtoCheck);
	}

	public void ResetAllBuffs()
	{
		var list = BuffList();
		if (list != null)
		{
			var copy = new System.Collections.Generic.List<Buff>(list);
			foreach (var buff in copy)
			{
				RemoveBuff(buff);
			}
			list.Clear();
		}
		var stats = Stats();
		if (stats != null)
		{
			stats.ClearBuffs();
		}
		DisableAllButtons();
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RefreshStats();
		}
		UnityEngine.Debug.Log("[DelusionBuffs] ResetAllBuffs (port)");
	}

	private void Update()
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.allBuffs == null || ds.characterStats.allBuffs.Count == 0) return;
		var list = ds.characterStats.allBuffs;
		for (int i = list.Count - 1; i >= 0; i--)
	{
			var buff = list[i];
			if (buff == null) continue;
			if (buff.infiniteTimer) continue;
			buff.buffCountdown -= Time.deltaTime;
			var rsm = RegionSceneManager.Instance;
			if (rsm != null && rsm.IsLoadingOrUnloading()) continue;
			if (buff.buffCountdown <= 0f) RemoveBuff(buff);
		}
	}

	private IEnumerator PeriodicCheckBuffs()
	{
		while (enabled)
	{
			yield return new WaitForSeconds(0.2f);
			UpdateCooldownIcons();
			PeriodicCheckDrunk();
		}
	}

	private void PeriodicCheckBuffsTick()
	{
		PeriodicCheckDrunk();
	}

	private void UpdateCooldownIcons()
	{
		foreach (var kv in m_icons)
		{
			var buff = kv.Key;
			var icon = kv.Value;
			if (buff == null || icon == null)
			{
				continue;
			}
			if (!buff.infiniteTimer && buff.buffMaxCountdown > 0f)
			{
				float fraction = Mathf.Clamp01(buff.buffCountdown / buff.buffMaxCountdown);
				icon.transform.localScale = new Vector3(1f, fraction, 1f);
			}
		}
	}

	private void CalculateBuffIcons(GameObject[] array, int number, Buff buff)
	{
		if (array == null || number < 0 || number >= array.Length || buff == null)
		{
			return;
		}
		GameObject prefab;
		if (cooldownPrefabDict == null || !cooldownPrefabDict.TryGetValue(buff.buffName, out prefab) || prefab == null)
		{
			return;
		}
		var parent = array[number] != null ? array[number].transform : null;
		if (parent == null)
		{
			return;
		}
		var icon = UnityEngine.Object.Instantiate(prefab, parent);
		icon.SetActive(true);
		m_icons[buff] = icon;
	}

	private void PeriodicCheckDrunk()
	{
		var drunk = GetBuff("Drunk");
		if (drunk != null)
		{
			PeriodicCheckDrunk(drunk);
		}
	}

	public string GetBuffContextText(string buffID, bool isTitle)
	{
		if (buffData != null)
		{
			return buffData.BuffContextTextRef(buffID, isTitle);
		}
		return buffID ?? "";
	}

	public bool CreateBuff()
	{
		return checkBuffResult != null && AddBuff(checkBuffResult);
	}

	public bool AddBuff(Buff buffToAdd)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || buffToAdd == null) return false;
		var list = BuffList();
		if (list != null && list.Count > 0 && !buffToAdd.canStack)
	{
			foreach (var existing in list)
	{
				if (existing == null) continue;
				if (existing == buffToAdd || (existing.buffName != null && buffToAdd.buffName != null && existing.buffName.Contains(buffToAdd.buffName)))
	{
					if (existing.infiniteTimer)
	{
						UnityEngine.Debug.Log("Infinite version of buff already exists.");
						return true;
					}
					if (RemoveBuff(existing))
	{
						AddBuff(buffToAdd);
					}
					UnityEngine.Debug.Log("Replaced old buff with new buff.");
					return true;
				}
			}
		}
		bool applied = CaluclateAbilities(buffToAdd.abilityBuff, true, buffToAdd.buffValue);
		var cs = ds.characterStats;
		Stat targetStat = null;
		switch (buffToAdd.statType)
	{
			case SkillType.Health: targetStat = cs.maxHealth; break;
			case SkillType.Agility: targetStat = cs.agility; break;
			case SkillType.Regen: targetStat = cs.regen; break;
			case SkillType.Casting: targetStat = cs.casting; break;
			case SkillType.Damage: targetStat = cs.damage; break;
			case SkillType.Lockpick: targetStat = cs.lockpick; break;
			case SkillType.Charm: targetStat = cs.charm; break;
			case SkillType.Lore: targetStat = cs.lore; break;
			case SkillType.Defence: targetStat = cs.defence; break;
			case SkillType.Barter: targetStat = cs.barter; break;
			case SkillType.Mana: targetStat = cs.maxMana; break;
			case SkillType.Stamina: targetStat = cs.maxStamina; break;
		}
		if (targetStat != null) targetStat.AddBuff(buffToAdd);
		bool added = applied;
		if (list != null)
	{
			list.Add(buffToAdd);
			added = true;
		}
		return added;
	}

	public void RemoveAllInfiniteBuffs()
	{
		var list = BuffList();
		if (list == null) return;
		var copy = new System.Collections.Generic.List<Buff>(list);
		foreach (var buff in copy)
	{
			if (buff != null && buff.infiniteTimer) RemoveBuff(buff);
		}
	}

	public void DispellAllBuffs()
	{
		var list = BuffList();
		if (list == null) return;
		for (int i = list.Count - 1; i >= 0; i--)
	{
			var buff = list[i];
			if (buff != null && buff.canBeDispelled) RemoveBuff(buff);
		}
	}

	public void RemoveBuffByName(string buffName)
	{
		var list = BuffList();
		if (list == null) return;
		for (int i = list.Count - 1; i >= 0; i--)
	{
			var buff = list[i];
			if (buff != null && buff.buffName != null && buff.buffName.Contains(buffName)) RemoveBuff(buff);
		}
	}

	private bool RemoveBuff(Buff singleBuff)
	{
		bool applied = CaluclateAbilities(singleBuff.abilityBuff, false, singleBuff.buffValue);
		var ds = DelusionStats.Instance;
		if (singleBuff.abilityBuff == Buff.AbilityBuff.RevealTruth && ds != null && !ds.playerManaDrain_Truth)
	{
			RemoveRevealTruth();
		}
		bool removed = applied;
		if (ds != null && ds.characterStats != null)
	{
			var cs = ds.characterStats;
			Stat targetStat = null;
			switch (singleBuff.statType)
	{
				case SkillType.Health: targetStat = cs.maxHealth; break;
				case SkillType.Agility: targetStat = cs.agility; break;
				case SkillType.Regen: targetStat = cs.regen; break;
				case SkillType.Casting: targetStat = cs.casting; break;
				case SkillType.Damage: targetStat = cs.damage; break;
				case SkillType.Lockpick: targetStat = cs.lockpick; break;
				case SkillType.Charm: targetStat = cs.charm; break;
				case SkillType.Lore: targetStat = cs.lore; break;
				case SkillType.Defence: targetStat = cs.defence; break;
				case SkillType.Barter: targetStat = cs.barter; break;
				case SkillType.Mana: targetStat = cs.maxMana; break;
				case SkillType.Stamina: targetStat = cs.maxStamina; break;
			}
			if (targetStat != null) targetStat.RemoveBuff(singleBuff);
			removed = true;
			var list = BuffList();
			if (list != null)
	{
				list.Remove(singleBuff);
				list.TrimExcess();
			}
		}
		var equip = DelusionEquipment.Instance;
		if (equip != null) equip.CalculateSpellSlots();
		return removed;
	}

	public bool CaluclateAbilities(Buff.AbilityBuff buffAbility, bool isActive, int abilityValue)
	{
		var ds = DelusionStats.Instance;
		switch (buffAbility)
	{
			case Buff.AbilityBuff.Regen:
				if (ds == null) return false;
				ds.playerIsRegen = isActive ? Mathf.Clamp(abilityValue, 1, 9999) : 0;
				return true;
			case Buff.AbilityBuff.Poison:
				if (ds == null) return false;
				ds.playerIsPoisoned = isActive ? Mathf.Clamp(abilityValue, 1, 9999) : 0;
				return true;
			case Buff.AbilityBuff.Fatigue:
				FatigueLogic(isActive);
				return true;
			case Buff.AbilityBuff.Curse:
				CurseLogic(isActive);
				return true;
			case Buff.AbilityBuff.RevealTruth:
				if (ds != null) ds.playerIsCursed = isActive;
				RevealTruthLogic(isActive, true);
				return true;
			case Buff.AbilityBuff.Luck:
				LuckLogic(isActive);
				return true;
			case Buff.AbilityBuff.Drunk:
				DrunkLogic(isActive, abilityValue);
				return true;
			case Buff.AbilityBuff.RegenPotion:
				if (ds == null) return false;
				ds.regenPotion = isActive && abilityValue != 0;
				return true;
			case Buff.AbilityBuff.Agility_SpeedOnly:
				if (ds == null) return false;
				ds.playerIsAgility = isActive && abilityValue != 0;
				return true;
			default:
				return true;
		}
	}

	private void RegenLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsRegen = isActive ? buffValue : 0;
	}

	private void RegenPotionLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.regenPotion = isActive ? buffValue != 0 : true;
	}

	private void PoisonLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsPoisoned = isActive ? buffValue : 0;
	}

	private void FatigueLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsFatigued = isActive;
		if (!ds.playerIsFatigued)
	{
			ds.SetThresholdToHalfStam();
			UnityEngine.Debug.Log("Fatigue removed, stamina threshold reset to half.");
		}
	}

	private void CurseLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsCursed = isActive;
		if (!ds.playerIsFatigued) ds.SetThresholdToHalfStam();
	}

	private void AgilityLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsAgility = isActive;
	}

	private void LuckLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return;
		ds.playerIsLucky = isActive;
		if (!ds.playerIsFatigued) ds.SetThresholdToHalfStam();
	}

	public void RevealTruthLogic(bool isActive, bool isBuff)
	{
		if (isBuff)
	{
			if (!isActive)
	{
				var ds2 = DelusionStats.Instance;
				if (ds2 != null && ds2.playerManaDrain_Truth == isActive) RemoveRevealTruth();
				return;
			}
			TruthVisualEffect.active = true;
			return;
		}
		if (!isActive)
	{
			if (!CheckIfBuffPresent("Reveal Truth"))
	{
				UnityEngine.Debug.Log("removingTruth");
				TruthVisualEffect.active = false;
			}
			return;
		}
		TruthVisualEffect.active = true;
	}

	private void AddRevealTruth()
	{
		TruthVisualEffect.active = true;
	}

	private void RemoveRevealTruth()
	{
		UnityEngine.Debug.Log("removingTruth");
		TruthVisualEffect.active = false;
	}

	private void DrunkLogic(bool isActive, int amount)
	{
		if (isActive)
	{
			AddDrunk(amount);
			return;
		}
		var settings = DelusionSettings.Instance;
		if (settings != null) settings.DrunkFilters(0);
		RemoveDrunkStatMods();
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("PlayerIsDrunk", false);
		StartCoroutine(CheckDrunkNote());
	}

	private void AddDrunk(int amount)
	{
		int clamped = Mathf.Clamp(amount, 1, 4);
		var settings = DelusionSettings.Instance;
		if (settings != null) settings.DrunkFilters(clamped);
		UpdateDrunkAbilityBuffs(amount);
		var note = DelusionNote.Instance;
		if (note != null)
	{
			switch (clamped)
	{
				case 4: note.StartSimpleNote("winePoor", "NOTE_DRUNK_4", false); break;
				case 3: note.StartSimpleNote("winePoor", "NOTE_DRUNK_3", false); break;
				case 2: note.StartSimpleNote("winePoor", "NOTE_DRUNK_2", false); break;
				default: note.StartSimpleNote("winePoor", "NOTE_DRUNK_1", false); break;
			}
		}
	}

	private void UpdateDrunkAbilityBuffs(int amount)
	{
		amount = Mathf.Clamp(amount, 0, 4);
		var posMod = new StatModifier(amount * 2, StatModifier.StatModType.Drunk, this);
		var negMod = new StatModifier(-amount * 2, StatModifier.StatModType.Drunk, this);
		RemoveDrunkStatMods();
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		if (cs == null) return;
		cs.regen?.AddModifier(posMod);
		cs.charm?.AddModifier(posMod);
		cs.agility?.AddModifier(negMod);
		cs.defence?.AddModifier(negMod);
		cs.lockpick?.AddModifier(negMod);
	}

	private void RemoveDrunk()
	{
		var settings = DelusionSettings.Instance;
		if (settings != null) settings.DrunkFilters(0);
		RemoveDrunkStatMods();
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null) save.Facts.SetFact("PlayerIsDrunk", false);
		StartCoroutine(CheckDrunkNote());
	}

	private void RemoveDrunkStatMods()
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		if (cs == null) return;
		cs.damage?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
		cs.charm?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
		cs.regen?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
		cs.agility?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
		cs.defence?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
		cs.lockpick?.RemoveAllModsOfType(StatModifier.StatModType.Drunk);
	}

	private IEnumerator CheckDrunkNote()
	{
		yield return null;
		if (!CheckIfBuffPresent("Drunk"))
	{
			var note = DelusionNote.Instance;
			if (note != null) note.StartSimpleNote("winePoor", "NOTE_DRUNK_0", false);
		}
	}

	private void PeriodicCheckDrunk(Buff drunkBuff)
	{
		UnityEngine.Debug.Log("PeriodicCheckDrunk. ");
		if (drunkBuff == null) return;
		var settings = DelusionSettings.Instance;
		if (drunkBuff.buffCountdown < 20f && drunkBuff.buffValue >= 4)
	{
			drunkBuff.buffValue = 3;
			if (settings != null) settings.DrunkFilters(3);
			UpdateDrunkAbilityBuffs(3);
			return;
		}
		if (drunkBuff.buffCountdown < 12f && drunkBuff.buffValue >= 3)
	{
			drunkBuff.buffValue = 2;
			if (settings != null) settings.DrunkFilters(2);
			UpdateDrunkAbilityBuffs(2);
			return;
		}
		if (drunkBuff.buffCountdown < 6f && drunkBuff.buffValue >= 2)
	{
			drunkBuff.buffValue = 1;
			if (settings != null) settings.DrunkFilters(1);
			UpdateDrunkAbilityBuffs(1);
		}
	}

	private bool ReduceDrunk(Buff drunkBuff, float countdownLimit, int currentDrunkLimit, int newDrunkAmt)
	{
		if (drunkBuff == null) return false;
		if (!(countdownLimit < drunkBuff.buffCountdown && drunkBuff.buffValue >= currentDrunkLimit)) return false;
		int newAmt = newDrunkAmt;
		drunkBuff.buffValue = newAmt;
		var settings = DelusionSettings.Instance;
		if (settings != null) settings.DrunkFilters(newAmt);
		UpdateDrunkAbilityBuffs(newAmt);
		return true;
	}

	private IEnumerator DelayedAddDrunk()
	{
		yield return null;
		if (buffData != null) buffData.ApplyDrunk(1, 20f);
	}

	internal void ItemEquippedOrRemoved(string itemID, ItemRarity rarity, bool isEquipped)
	{
		if (itemID.Contains("accessoryWizardRight")) WizardRight(itemID, rarity, isEquipped);
		else if (itemID.Contains("accessoryWizardLeft")) WizardLeft(itemID, rarity, isEquipped);
		else if (itemID.Contains("specs")) LoreSpecs(itemID, rarity, isEquipped);
		else if (itemID.Contains("paeguthParasite")) TruthItem(itemID, rarity, isEquipped);
		else if (itemID.Contains("ringRejuvinateWeak")) HealthRejuvination(itemID, rarity, isEquipped);
		else if (itemID.Contains("rejuv") && itemID.Contains("mana")) ManaRejuvination(itemID, rarity, isEquipped);
		else if (itemID.Contains("rejuv")) HealthRejuvination(itemID, rarity, isEquipped);
		else if (itemID.Contains("spellTeleport")) SpellTeleport(itemID, rarity, isEquipped);
		else if (itemID.Contains("clothesEntice") || itemID.Contains("enticeAmp")) EnticeBuff(itemID, rarity, isEquipped);
		else if (itemID.Contains("threshold")) StaminaThresholdItem(itemID, isEquipped);
		else if (itemID.Contains("stamina") && itemID.Contains("charm")) StaminaCharm(itemID, rarity, isEquipped);
		else SimpleItemBuff(itemID, isEquipped);
	}

	private ItemInstance FindItemInstance(string itemID)
	{
		var inv = DelusionInventory.Instance;
		return inv != null ? inv.GetItemFromInvAnyRarity(itemID) : null;
	}

	private void ApplyItemStatMod(string itemID, bool isEquipped, SkillType skillType)
	{
		var stat = StatForSkill(skillType);
		if (stat == null)
		{
			return;
		}
		if (isEquipped)
		{
			var item = FindItemInstance(itemID);
			int value = item != null ? item.ReturnMajorStatMod() : 0;
			if (value == 0 && item != null)
			{
				value = item.ReturnStatValue();
			}
			var mod = new StatModifier(value, StatModifier.StatModType.Equipment, itemID);
			mod.modValue = value;
			mod.modType = StatModifier.StatModType.Equipment;
			mod.source = itemID;
			stat.AddModifier(mod);
			m_appliedBoostIds.Add(itemID);
		}
		else
		{
			stat.RemoveAllModifiersFromSource(itemID);
			m_appliedBoostIds.Remove(itemID);
		}
	}

	private void EnticeBuff(string itemID, ItemRarity rarity, bool isEquipped)
	{
		SimpleItemBuff(itemID + rarity.ToString(), isEquipped);
	}

	private void StaminaThresholdItem(string itemID, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.stamThresholdBuff = isEquipped;
		if (!isEquipped) ds.characterStats.simpleBuffs.Remove(itemID);
		else ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void HealthRejuvination(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		if (!isEquipped)
	{
			ds.healthRegenerates = false;
			ds.characterStats.simpleBuffs.Remove(itemID);
			return;
		}
		ds.healthRegenerates = true;
		if (itemID.Contains("ringRejuvinateWeak")) ds.healthRegenFactor = 0.333f;
		ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void ManaRejuvination(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.manaRegenerates = isEquipped;
		if (!isEquipped) ds.characterStats.simpleBuffs.Remove(itemID);
		else ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void WizardLeft(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		if (cs == null) return;
		if (!isEquipped)
	{
			cs.casting?.RemoveAllModifiersFromSource(itemID);
			cs.damage?.RemoveAllModifiersFromSource(itemID);
			return;
		}
		var mod = new StatModifier(33, StatModifier.StatModType.Equipment, itemID);
		// Порт: негативный мод считается по таблице @FF10 (не разрешена, значение 0).
		var negMod = new StatModifier(0, StatModifier.StatModType.Equipment, itemID);
		cs.casting?.AddModifier(mod);
		cs.damage?.AddModifier(negMod);
	}

	private void WizardRight(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		if (cs == null) return;
		if (!isEquipped)
	{
			cs.casting?.RemoveAllModifiersFromSource(itemID);
			cs.defence?.RemoveAllModifiersFromSource(itemID);
			return;
		}
		var mod = new StatModifier(33, StatModifier.StatModType.Equipment, itemID);
		var negMod = new StatModifier(0, StatModifier.StatModType.Equipment, itemID);
		cs.casting?.AddModifier(mod);
		cs.defence?.AddModifier(negMod);
	}

	private void LoreSpecs(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var dm = DelusionManager.Instance;
		var playerGo = dm != null ? dm.GetPlayer(true) : null;
		var cam = playerGo != null ? playerGo.GetComponentInParent<Camera>() : null;
		var ds = DelusionStats.Instance;
		if (!isEquipped)
	{
			if (cam != null) cam.cullingMask &= ~(1 << LayerMask.NameToLayer("LoreSpecs"));
			if (ds != null && ds.characterStats != null) ds.characterStats.simpleBuffs.Remove(itemID);
			return;
		}
		if (cam != null) cam.cullingMask |= (1 << LayerMask.NameToLayer("LoreSpecs"));
		if (ds != null && ds.characterStats != null) ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void StaminaCharm(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.playerManaDrain_Stamina = isEquipped;
		if (!isEquipped) ds.characterStats.simpleBuffs.Remove(itemID);
		else ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void TruthItem(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.playerManaDrain_Truth = isEquipped;
		if (!isEquipped)
	{
			if (!CheckIfBuffPresent("Reveal Truth"))
	{
				UnityEngine.Debug.Log("removingTruth");
				TruthVisualEffect.active = false;
			}
			ds.characterStats.simpleBuffs.Remove(itemID);
			return;
		}
		TruthVisualEffect.active = true;
		ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void SpellTeleport(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var spellSys = DelusionPlayerSpell.Instance;
		var ds = DelusionStats.Instance;
		if (!isEquipped)
	{
			if (spellSys != null) spellSys.teleportEquipped = false;
			if (ds != null && ds.characterStats != null) ds.characterStats.simpleBuffs.Remove(itemID);
			return;
		}
		if (spellSys != null) spellSys.teleportEquipped = true;
		if (ds != null && ds.characterStats != null) ds.characterStats.simpleBuffs.Add(itemID);
	}

	private void SimpleItemBuff(string itemID, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.simpleBuffs == null) return;
		if (isEquipped) ds.characterStats.simpleBuffs.Add(itemID);
		else ds.characterStats.simpleBuffs.Remove(itemID);
	}

	internal void CheckAllBoostItems()
	{
		var sharedMod = new StatModifier(10, StatModifier.StatModType.ItemBoost, this);
		var ds = DelusionStats.Instance;
		if (ds != null) ds.RemoveItemBoostStatMods();
		var inv = DelusionInventory.Instance;
		var list = inv != null ? inv.InvListPublicForWeapons() : null;
		if (list == null) return;
		foreach (var item in list)
	{
			if (item == null || item.item == null) continue;
			CheckBoostItem(item.item.itemID, sharedMod);
		}
	}

	private void CheckBoostItem(string itemID, StatModifier mod)
	{
		var ds = DelusionStats.Instance;
		var cs = ds != null ? ds.characterStats : null;
		if (cs == null || mod == null) return;
		Stat target = null;
		if (itemID.Contains("spectralFinger")) target = cs.lockpick;
		else if (itemID.Contains("loreBoost")) target = cs.lore;
		else if (itemID.Contains("charmBoost")) target = cs.charm;
		else if (itemID.Contains("barterBoost")) target = cs.barter;
		else if (itemID.Contains("agilityBoost")) target = cs.agility;
		else if (itemID.Contains("spellcastBoost")) target = cs.casting;
		if (target != null) target.AddModifier(mod);
	}
}
