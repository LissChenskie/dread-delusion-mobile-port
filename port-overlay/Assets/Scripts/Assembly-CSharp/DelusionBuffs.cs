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
		if (cooldownPrefabDict == null)
		{
			cooldownPrefabDict = new System.Collections.Generic.Dictionary<string, GameObject>();
		}
		if (cooldownPrefabs != null)
		{
			foreach (var go in cooldownPrefabs)
			{
				if (go != null && !cooldownPrefabDict.ContainsKey(go.name))
				{
					cooldownPrefabDict[go.name] = go;
				}
			}
		}
		if (buffData == null)
		{
			buffData = new BuffsDatabase();
		}
		UnityEngine.Debug.Log("[DelusionBuffs] Init (port)");
	}

	public void Restart()
	{
		ResetAllBuffs();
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
	}

	public void RestartStates(string sceneName)
	{
		m_appliedBoostIds.Clear();
		CheckAllBoostItems();
	}

	public bool CheckIfBuffPresent(string buffNameToCheck)
	{
		return GetBuff(buffNameToCheck) != null;
	}

	public Buff GetBuff(string buffName)
	{
		checkBuffResult = null;
		var list = BuffList();
		if (list == null || string.IsNullOrEmpty(buffName))
		{
			return null;
		}
		foreach (var buff in list)
		{
			if (buff != null && buff.buffName == buffName)
			{
				checkBuffResult = buff;
				return buff;
			}
		}
		return null;
	}

	public bool CheckItemBuffs(string itemIDtoCheck)
	{
		if (string.IsNullOrEmpty(itemIDtoCheck))
		{
			return false;
		}
		var list = BuffList();
		if (list == null)
		{
			return false;
		}
		foreach (var buff in list)
		{
			if (buff != null && buff.buffName != null && buff.buffName.Contains(itemIDtoCheck))
			{
				return true;
			}
		}
		return false;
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
		var list = BuffList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		float dt = Time.unscaledDeltaTime;
		var copy = new System.Collections.Generic.List<Buff>(list);
		foreach (var buff in copy)
		{
			if (buff == null)
			{
				continue;
			}
			if (!buff.infiniteTimer)
			{
				buff.buffCountdown -= dt;
				if (buff.buffCountdown <= 0f)
				{
					RemoveBuff(buff);
				}
			}
		}
		m_periodicTimer += dt;
		if (m_periodicTimer >= 1f)
		{
			m_periodicTimer = 0f;
			PeriodicCheckBuffsTick();
		}
		UpdateCooldownIcons();
	}

	private IEnumerator PeriodicCheckBuffs()
	{
		return null;
	}

	private void PeriodicCheckBuffsTick()
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		if (ds.playerIsPoisoned > 0)
		{
			m_poisonTimer += 1f;
			if (m_poisonTimer >= 1f)
			{
				m_poisonTimer = 0f;
				ds.TakeBuffDamage(Mathf.Max(1, ds.playerIsPoisoned), false);
			}
		}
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
		if (buffToAdd == null)
		{
			return false;
		}
		var list = BuffList();
		if (list == null)
		{
			return false;
		}
		if (!buffToAdd.canStack)
		{
			var existing = GetBuff(buffToAdd.buffName);
			if (existing != null && !ReferenceEquals(existing, buffToAdd))
			{
				RemoveBuff(existing);
			}
		}
		if (!list.Contains(buffToAdd))
		{
			list.Add(buffToAdd);
		}
		CaluclateAbilities(buffToAdd.abilityBuff, true, buffToAdd.buffValue);
		var stat = StatForSkill(buffToAdd.statType);
		if (stat != null && buffToAdd.buffValue != 0)
		{
			var mod = new StatModifier(buffToAdd.buffValue, StatModifier.StatModType.ItemBoost, buffToAdd);
			mod.modValue = buffToAdd.buffValue;
			mod.modType = StatModifier.StatModType.ItemBoost;
			mod.source = buffToAdd;
			stat.AddModifier(mod);
		}
		if (cooldownPrefabs != null && cooldownPrefabs.Length > 0)
		{
			CalculateBuffIcons(cooldownPrefabs, Mathf.Min(list.Count - 1, cooldownPrefabs.Length - 1), buffToAdd);
		}
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RefreshStats();
		}
		UnityEngine.Debug.Log($"[DelusionBuffs] AddBuff '{buffToAdd.buffName}' ability={buffToAdd.abilityBuff} value={buffToAdd.buffValue} timer={buffToAdd.buffCountdown:F0}");
		return true;
	}

	public void RemoveAllInfiniteBuffs()
	{
		var list = BuffList();
		if (list == null)
		{
			return;
		}
		var copy = new System.Collections.Generic.List<Buff>(list);
		foreach (var buff in copy)
		{
			if (buff != null && buff.infiniteTimer)
			{
				RemoveBuff(buff);
			}
		}
	}

	public void DispellAllBuffs()
	{
		ResetAllBuffs();
	}

	public void RemoveBuffByName(string buffName)
	{
		var buff = GetBuff(buffName);
		if (buff != null)
		{
			RemoveBuff(buff);
		}
	}

	private bool RemoveBuff(Buff singleBuff)
	{
		if (singleBuff == null)
		{
			return false;
		}
		var list = BuffList();
		if (list == null || !list.Contains(singleBuff))
		{
			return false;
		}
		CaluclateAbilities(singleBuff.abilityBuff, false, singleBuff.buffValue);
		RemoveModsFromSource(singleBuff);
		list.Remove(singleBuff);
		GameObject icon;
		if (m_icons.TryGetValue(singleBuff, out icon))
		{
			if (icon != null)
			{
				Destroy(icon);
			}
			m_icons.Remove(singleBuff);
		}
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RefreshStats();
		}
		UnityEngine.Debug.Log($"[DelusionBuffs] RemoveBuff '{singleBuff.buffName}'");
		return true;
	}

	public bool CaluclateAbilities(Buff.AbilityBuff buffAbility, bool isActive, int abilityValue)
	{
		switch (buffAbility)
		{
			case Buff.AbilityBuff.Regen:
				RegenLogic(isActive, abilityValue);
				break;
			case Buff.AbilityBuff.RegenPotion:
				RegenPotionLogic(isActive, abilityValue);
				break;
			case Buff.AbilityBuff.Poison:
				PoisonLogic(isActive, abilityValue);
				break;
			case Buff.AbilityBuff.Fatigue:
				FatigueLogic(isActive);
				break;
			case Buff.AbilityBuff.Curse:
				CurseLogic(isActive);
				break;
			case Buff.AbilityBuff.Agility_SpeedOnly:
				AgilityLogic(isActive);
				break;
			case Buff.AbilityBuff.Luck:
				LuckLogic(isActive);
				break;
			case Buff.AbilityBuff.RevealTruth:
				RevealTruthLogic(isActive, true);
				break;
			case Buff.AbilityBuff.Fade:
				{
					var save = DelusionSave.Instance;
					if (save != null && save.Facts != null)
					{
						save.Facts.SetFact("playerFaded", isActive);
					}
					break;
				}
			case Buff.AbilityBuff.Drunk:
				DrunkLogic(isActive, abilityValue);
				break;
			case Buff.AbilityBuff.PoisonedWeapons:
				{
					var save = DelusionSave.Instance;
					if (save != null && save.Facts != null)
					{
						save.Facts.SetFact("poisonedWeapons", isActive);
					}
					break;
				}
			default:
				break;
		}
		return true;
	}

	private void RegenLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		ds.healthRegenerates = isActive;
		ds.healthRegenFactor = buffValue;
		if (isActive) SimpleBuffAdd("regen");
		else SimpleBuffRemove("regen");
	}

	private void RegenPotionLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		ds.regenPotion = isActive;
		ds.healthRegenerates = isActive;
		if (isActive) SimpleBuffAdd("regenPotion");
		else SimpleBuffRemove("regenPotion");
	}

	private void PoisonLogic(bool isActive, int buffValue)
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		ds.playerIsPoisoned = isActive ? Mathf.Max(1, buffValue) : 0;
		if (isActive) SimpleBuffAdd("poisoned");
		else SimpleBuffRemove("poisoned");
	}

	private void FatigueLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsFatigued = isActive;
		}
		if (isActive) SimpleBuffAdd("fatigued");
		else SimpleBuffRemove("fatigued");
	}

	private void CurseLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsCursed = isActive;
		}
		if (isActive) SimpleBuffAdd("cursed");
		else SimpleBuffRemove("cursed");
	}

	private void AgilityLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsAgility = isActive;
		}
	}

	private void LuckLogic(bool isActive)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.playerIsLucky = isActive;
		}
	}

	public void RevealTruthLogic(bool isActive, bool isBuff)
	{
		if (isActive)
		{
			AddRevealTruth();
		}
		else
		{
			RemoveRevealTruth();
		}
	}

	private void AddRevealTruth()
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("truthRevealed", true);
			save.TriggerFactEvent();
		}
		SimpleBuffAdd("truth");
	}

	private void RemoveRevealTruth()
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("truthRevealed", false);
			save.TriggerFactEvent();
		}
		SimpleBuffRemove("truth");
	}

	private void DrunkLogic(bool isActive, int amount)
	{
		if (isActive)
		{
			AddDrunk(amount);
		}
		else
		{
			RemoveDrunk();
		}
	}

	private void AddDrunk(int amount)
	{
		var save = DelusionSave.Instance;
		int level = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("drunkLevel", out level);
			level += amount;
			save.Facts.SetFact("drunkLevel", level);
			save.TriggerFactEvent();
		}
		UpdateDrunkAbilityBuffs(level);
	}

	private void UpdateDrunkAbilityBuffs(int amount)
	{
		RemoveDrunkStatMods();
		if (amount <= 0)
		{
			return;
		}
		var stats = Stats();
		if (stats != null && stats.charm != null)
		{
			var mod = new StatModifier(-amount, StatModifier.StatModType.Drunk, "drunk");
			mod.modValue = -amount;
			mod.modType = StatModifier.StatModType.Drunk;
			mod.source = "drunk";
			stats.charm.AddModifier(mod);
		}
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.DrunkFilters(amount);
		}
	}

	private void RemoveDrunk()
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("drunkLevel", 0);
			save.TriggerFactEvent();
		}
		RemoveDrunkStatMods();
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.DrunkFilters(0);
		}
	}

	private void RemoveDrunkStatMods()
	{
		var stats = Stats();
		if (stats != null && stats.charm != null)
		{
			stats.charm.RemoveAllModifiersFromSource("drunk");
		}
	}

	private IEnumerator CheckDrunkNote()
	{
		return null;
	}

	private void PeriodicCheckDrunk(Buff drunkBuff)
	{
		if (drunkBuff == null)
		{
			return;
		}
		int level = 0;
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("drunkLevel", out level);
		}
		ReduceDrunk(drunkBuff, 0f, Mathf.Max(0, level), Mathf.Max(0, level - 1));
	}

	private bool ReduceDrunk(Buff drunkBuff, float countdownLimit, int currentDrunkLimit, int newDrunkAmt)
	{
		if (drunkBuff == null || drunkBuff.buffCountdown > countdownLimit)
		{
			return false;
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("drunkLevel", newDrunkAmt);
			save.TriggerFactEvent();
		}
		UpdateDrunkAbilityBuffs(newDrunkAmt);
		if (newDrunkAmt <= 0)
		{
			RemoveBuff(drunkBuff);
		}
		return true;
	}

	private IEnumerator DelayedAddDrunk()
	{
		return null;
	}

	internal void ItemEquippedOrRemoved(string itemID, ItemRarity rarity, bool isEquipped)
	{
		if (string.IsNullOrEmpty(itemID))
		{
			return;
		}
		string id = itemID.ToLowerInvariant();
		if (id.Contains("entice") || id.Contains("charm"))
		{
			EnticeBuff(itemID, rarity, isEquipped);
		}
		else if (id.Contains("threshold"))
		{
			StaminaThresholdItem(itemID, isEquipped);
		}
		else if (id.Contains("rejuv"))
		{
			if (id.Contains("mana")) ManaRejuvination(itemID, isEquipped);
			else HealthRejuvination(itemID, isEquipped);
		}
		else if (id.Contains("wizard") && id.Contains("left"))
		{
			WizardLeft(itemID, isEquipped);
		}
		else if (id.Contains("wizard") && id.Contains("right"))
		{
			WizardRight(itemID, isEquipped);
		}
		else if (id.Contains("lore") || id.Contains("specs") || id.Contains("glasses"))
		{
			LoreSpecs(itemID, isEquipped);
		}
		else if (id.Contains("stamina") && id.Contains("charm"))
		{
			StaminaCharm(itemID, isEquipped);
		}
		else if (id.Contains("truth"))
		{
			TruthItem(itemID, isEquipped);
		}
		else if (id.Contains("teleport"))
		{
			SpellTeleport(itemID, isEquipped);
		}
		else
		{
			SimpleItemBuff(itemID, isEquipped);
		}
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
		ApplyItemStatMod(itemID, isEquipped, SkillType.Charm);
	}

	private void StaminaThresholdItem(string itemID, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds == null)
		{
			return;
		}
		if (isEquipped)
		{
			ds.SetThresholdToHalfStam();
		}
		else if (ds.characterStats != null)
		{
			ds.characterStats.staminaThreshold = ds.characterStats.currentStamina * 0.25f;
		}
	}

	private void HealthRejuvination(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.healthRegenerates = isEquipped;
		}
	}

	private void ManaRejuvination(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.manaRegenerates = isEquipped;
		}
	}

	private void WizardLeft(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("wizardLeft", isEquipped);
			save.TriggerFactEvent();
		}
	}

	private void WizardRight(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("wizardRight", isEquipped);
			save.TriggerFactEvent();
		}
	}

	private void LoreSpecs(string itemID, ItemRarity rarity, bool isEquipped)
	{
		ApplyItemStatMod(itemID, isEquipped, SkillType.Lore);
	}

	private void StaminaCharm(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && isEquipped)
		{
			ds.ChangeStamina(20, false);
		}
	}

	private void TruthItem(string itemID, ItemRarity rarity, bool isEquipped)
	{
		RevealTruthLogic(isEquipped, false);
	}

	private void SpellTeleport(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys != null)
		{
			spellSys.teleportEquipped = isEquipped;
		}
	}

	private void SimpleItemBuff(string itemID, ItemRarity rarity, bool isEquipped)
	{
		var item = FindItemInstance(itemID);
		if (item != null && item.item != null && item.item.skillModifier != SkillType.None)
		{
			CheckBoostItem(itemID, null);
		}
	}

	internal void CheckAllBoostItems()
	{
		var inv = DelusionInventory.Instance;
		var list = inv != null ? inv.InvListPublicForWeapons() : null;
		if (list == null)
		{
			return;
		}
		foreach (var item in list)
		{
			if (item != null && item.isEquipped && item.itemInstanceID != null && !m_appliedBoostIds.Contains(item.itemInstanceID))
			{
				ItemEquippedOrRemoved(item.itemInstanceID, item.rarity, true);
			}
		}
	}

	private void CheckBoostItem(string itemID, StatModifier mod)
	{
		var item = FindItemInstance(itemID);
		if (item == null || item.item == null)
		{
			return;
		}
		ApplyItemStatMod(itemID, item.isEquipped, item.item.skillModifier);
	}
	private IEnumerator ItemEffectDuration(Callback callback, float duration)
	{
		return null;
	}

}
