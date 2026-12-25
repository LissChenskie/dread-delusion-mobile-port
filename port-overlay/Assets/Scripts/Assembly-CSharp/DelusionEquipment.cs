using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DelusionEquipment : MonoSingleton<DelusionEquipment>
{
	[Header("Reset")]
	[SerializeField]
	private bool resetOnAwake;

	private List<ItemInstance> invList;

	[Header("Equipment GUI Buttons")]
	public GameObject weaponBtn1;

	public GameObject weaponBtn2;

	public GameObject headBtn;

	public GameObject bodyBtn;

	public GameObject[] accessoriesBtns;

	public GameObject[] ringsBtns;

	public GameObject[] useableBtns;

	public GameObject[] spellBtns;

	public GameObject[] spellBtnsFaded;

	[Header("Equipment QuickSlot Buttons")]
	public GameObject[] quickWeapons;

	public GameObject[] quickItems;

	public GameObject[] quickSpells;

	public GameObject ammoSlot;

	public Text ammoText;

	[Header("Equipment Slots")]
	public ItemInstance[] eqpWeapons;

	public ItemInstance eqpHead;

	public ItemInstance eqpBody;

	public ItemInstance[] eqpAccessories;

	public ItemInstance[] eqpRings;

	public ItemInstance[] eqpUseables;

	public ItemInstance[] eqpSpells;

	private bool suspendSpellUnequip;

	// Порт (batch70): канонический слой экипировки поверх ItemInstance.isEquipped/equippedSlot (batch42/54).
	// Массивы eqp* — сценные ссылки; синхронизируются из инвентаря, стат-моды вешаются в RefreshEquipment.
	private System.Collections.Generic.List<ItemInstance> Inv()
	{
		var inv = DelusionInventory.Instance;
		invList = inv != null ? inv.InvListPublicForWeapons() : null;
		return invList;
	}

	private void EnsureArrays()
	{
		if (eqpWeapons == null) eqpWeapons = new ItemInstance[2];
		if (eqpAccessories == null) eqpAccessories = new ItemInstance[2];
		if (eqpRings == null) eqpRings = new ItemInstance[2];
		if (eqpUseables == null) eqpUseables = new ItemInstance[6];
		if (eqpSpells == null) eqpSpells = new ItemInstance[6];
	}

	private void SyncArraysFromInventory()
	{
		EnsureArrays();
		for (int i = 0; i < eqpWeapons.Length; i++) eqpWeapons[i] = null;
		eqpHead = null;
		eqpBody = null;
		for (int i = 0; i < eqpAccessories.Length; i++) eqpAccessories[i] = null;
		for (int i = 0; i < eqpRings.Length; i++) eqpRings[i] = null;
		for (int i = 0; i < eqpUseables.Length; i++) eqpUseables[i] = null;
		for (int i = 0; i < eqpSpells.Length; i++) eqpSpells[i] = null;
		var list = Inv();
		if (list == null)
		{
			return;
		}
		foreach (var item in list)
		{
			if (item == null || !item.isEquipped || item.item == null)
			{
				continue;
			}
			switch (item.equippedSlot)
			{
				case EquippedSlot.Weapon1: if (eqpWeapons.Length > 0) eqpWeapons[0] = item; break;
				case EquippedSlot.Weapon2: if (eqpWeapons.Length > 1) eqpWeapons[1] = item; break;
				case EquippedSlot.Head: eqpHead = item; break;
				case EquippedSlot.Body: eqpBody = item; break;
				case EquippedSlot.Accessory1: if (eqpAccessories.Length > 0) eqpAccessories[0] = item; break;
				case EquippedSlot.Accessory2: if (eqpAccessories.Length > 1) eqpAccessories[1] = item; break;
				case EquippedSlot.Ring1: if (eqpRings.Length > 0) eqpRings[0] = item; break;
				case EquippedSlot.Ring2: if (eqpRings.Length > 1) eqpRings[1] = item; break;
				default:
					if (item.equippedSlot >= EquippedSlot.Useable1 && item.equippedSlot <= EquippedSlot.Useable6)
					{
						int idx = (int)item.equippedSlot - (int)EquippedSlot.Useable1;
						if (idx >= 0 && idx < eqpUseables.Length) eqpUseables[idx] = item;
					}
					else if (item.equippedSlot >= EquippedSlot.Spell1 && item.equippedSlot <= EquippedSlot.Spell6)
					{
						int idx = (int)item.equippedSlot - (int)EquippedSlot.Spell1;
						if (idx >= 0 && idx < eqpSpells.Length) eqpSpells[idx] = item;
					}
					break;
			}
		}
	}

	private Stat StatForEquipped(ItemInstance item)
	{
		var ds = DelusionStats.Instance;
		var stats = ds != null ? ds.characterStats : null;
		if (stats == null || item == null)
		{
			return null;
		}
		switch (item.equippedSlot)
		{
			case EquippedSlot.Weapon1: return stats.weapon1Damage;
			case EquippedSlot.Weapon2: return stats.weapon2Damage;
			case EquippedSlot.Head:
			case EquippedSlot.Body: return stats.armour;
			default: break;
		}
		if (item.item == null)
		{
			return null;
		}
		switch (item.item.skillModifier)
		{
			case SkillType.Damage: return stats.damage;
			case SkillType.Defence: return stats.defence;
			case SkillType.Agility: return stats.agility;
			case SkillType.Casting: return stats.casting;
			case SkillType.Charm: return stats.charm;
			case SkillType.Lore: return stats.lore;
			case SkillType.Lockpick: return stats.lockpick;
			case SkillType.Barter: return stats.barter;
			case SkillType.Health: return stats.maxHealth;
			case SkillType.Mana: return stats.maxMana;
			case SkillType.Stamina: return stats.maxStamina;
			case SkillType.Regen: return stats.regen;
			default: return null;
		}
	}

	public override void Init()
	{
		EnsureArrays();
		SyncArraysFromInventory();
		if (resetOnAwake)
		{
			UnequipAllItems();
		}
		RefreshEquipment();
		UnityEngine.Debug.Log("[DelusionEquipment] Init (port)");
	}

	public override void OnDestroy()
	{
	base.OnDestroy();
	}

	public void EquipItem(ItemInstance itemInst, EquippedSlot equippedSlot)
	{
		if (itemInst == null || itemInst.item == null)
		{
			return;
		}
		UnequipSlot(equippedSlot);
		itemInst.equippedSlot = equippedSlot;
		itemInst.OnEquip();
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.SaveInventoryToPrefs();
		}
		SyncArraysFromInventory();
		RefreshEquipment();
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.RestartStates("equip");
		}
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
		{
			buffs.ItemEquippedOrRemoved(itemInst.itemInstanceID, itemInst.rarity, true);
		}
		UnityEngine.Debug.Log($"[DelusionEquipment] equipped '{itemInst.ReturnItemName()}' -> {equippedSlot}");
	}

	public void UnequipAllItems()
	{
		var list = Inv();
		if (list != null)
		{
			foreach (var item in new System.Collections.Generic.List<ItemInstance>(list))
			{
				if (item != null && item.isEquipped)
				{
					UnequipItemInstance(item);
				}
			}
		}
		SyncArraysFromInventory();
		RefreshEquipment();
	}

	public void ReEquipAllItems()
	{
		var list = Inv();
		if (list == null)
		{
			return;
		}
		var equipped = new System.Collections.Generic.List<ItemInstance>();
		foreach (var item in list)
		{
			if (item != null && item.isEquipped)
			{
				equipped.Add(item);
			}
		}
		foreach (var item in equipped)
		{
			item.OnUnequip();
			item.OnEquip();
		}
		SyncArraysFromInventory();
		RefreshEquipment();
	}

	public void UnequipItem(EquippedSlot equippedSlot)
	{
		var list = Inv();
		if (list == null)
		{
			return;
		}
		foreach (var item in list)
		{
			if (item != null && item.isEquipped && item.equippedSlot == equippedSlot)
			{
				UnequipItemInstance(item);
				break;
			}
		}
		SyncArraysFromInventory();
		RefreshEquipment();
	}

	private void UnequipItemInstance(ItemInstance itemInst)
	{
		if (itemInst == null)
		{
			return;
		}
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
		{
			buffs.ItemEquippedOrRemoved(itemInst.itemInstanceID, itemInst.rarity, false);
		}
		itemInst.OnUnequip();
		itemInst.equippedSlot = EquippedSlot.None;
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.SaveInventoryToPrefs();
		}
	}

	private void UnequipSlot(EquippedSlot equippedSlot)
	{
		UnequipItem(equippedSlot);
	}

	public void RefreshEquipment()
	{
		SyncArraysFromInventory();
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RemoveEquipmentStatMods();
			var list = Inv();
			if (list != null)
			{
				foreach (var item in list)
				{
					if (item == null || !item.isEquipped || item.item == null)
					{
						continue;
					}
					var stat = StatForEquipped(item);
					if (stat != null)
					{
						var mod = new StatModifier(item.ReturnStatValue(), StatModifier.StatModType.Equipment, item);
						mod.modValue = item.ReturnStatValue();
						mod.modType = StatModifier.StatModType.Equipment;
						mod.source = item;
						stat.AddModifier(mod);
					}
				}
			}
			ds.RefreshStats();
		}
		CalculateSpellSlots();
		EquipmentButtonRefresh();
		RefreshQuickWeapons();
		RefreshQuickItems();
		RefreshQuickSpells();
		RefreshAmmo();
		CrosshairCheck();
	}

	public void EquipmentButtonRefresh()
	{
		AssignEquipmentButton(weaponBtn1, eqpWeapons != null && eqpWeapons.Length > 0 ? eqpWeapons[0] : null);
		AssignEquipmentButton(weaponBtn2, eqpWeapons != null && eqpWeapons.Length > 1 ? eqpWeapons[1] : null);
		AssignEquipmentButton(headBtn, eqpHead);
		AssignEquipmentButton(bodyBtn, eqpBody);
		if (accessoriesBtns != null)
		{
			for (int i = 0; i < accessoriesBtns.Length && eqpAccessories != null && i < eqpAccessories.Length; i++)
			{
				AssignEquipmentButton(accessoriesBtns[i], eqpAccessories[i]);
			}
		}
		if (ringsBtns != null)
		{
			for (int i = 0; i < ringsBtns.Length && eqpRings != null && i < eqpRings.Length; i++)
			{
				AssignEquipmentButton(ringsBtns[i], eqpRings[i]);
			}
		}
		if (useableBtns != null)
		{
			for (int i = 0; i < useableBtns.Length && eqpUseables != null && i < eqpUseables.Length; i++)
			{
				AssignEquipmentButton(useableBtns[i], eqpUseables[i]);
			}
		}
		if (spellBtns != null)
		{
			for (int i = 0; i < spellBtns.Length && eqpSpells != null && i < eqpSpells.Length; i++)
			{
				AssignEquipmentButton(spellBtns[i], eqpSpells[i]);
			}
		}
	}

	private void AssignEquipmentButton(GameObject button, ItemInstance itemInst)
	{
		if (button == null)
		{
			return;
		}
		var slot = button.GetComponentInChildren<SlotBase>(true);
		if (slot != null)
		{
			slot.itemInst = itemInst;
			slot.ItemSlotInteractible(itemInst != null);
		}
	}

	private void ClearSlots()
	{
		EnsureArrays();
		for (int i = 0; i < eqpWeapons.Length; i++) eqpWeapons[i] = null;
		eqpHead = null;
		eqpBody = null;
		for (int i = 0; i < eqpAccessories.Length; i++) eqpAccessories[i] = null;
		for (int i = 0; i < eqpRings.Length; i++) eqpRings[i] = null;
		for (int i = 0; i < eqpUseables.Length; i++) eqpUseables[i] = null;
		for (int i = 0; i < eqpSpells.Length; i++) eqpSpells[i] = null;
		EquipmentButtonRefresh();
	}

	private int UnlockedSpellSlots()
	{
		var save = DelusionSave.Instance;
		int bonus = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("spellSlotBonus", out bonus);
		}
		return Mathf.Clamp(4 + bonus, 1, 6);
	}

	public void CalculateSpellSlots()
	{
		int unlocked = UnlockedSpellSlots();
		int total = spellBtns != null ? spellBtns.Length : 6;
		for (int i = 0; i < total; i++)
		{
			ToggleSpellButton(i, i < unlocked);
			if (i >= unlocked)
			{
				TryUnequipSpellSlot(i);
			}
		}
	}

	private void ToggleSpellButton(int num, bool isActive)
	{
		if (spellBtns != null && num >= 0 && num < spellBtns.Length && spellBtns[num] != null)
		{
			spellBtns[num].SetActive(isActive);
		}
		if (spellBtnsFaded != null && num >= 0 && num < spellBtnsFaded.Length && spellBtnsFaded[num] != null)
		{
			spellBtnsFaded[num].SetActive(!isActive);
		}
	}

	private void TryUnequipSpellSlot(int num)
	{
		if (suspendSpellUnequip)
		{
			return;
		}
		var slot = (EquippedSlot)((int)EquippedSlot.Spell1 + num);
		var list = Inv();
		if (list != null)
		{
			foreach (var item in list)
			{
				if (item != null && item.isEquipped && item.equippedSlot == slot)
				{
					UnequipItemInstance(item);
					break;
				}
			}
		}
	}

	public void LockedSpellSlotMessage()
	{
	DelusionNote.Instance.StartSimpleNote("IconSpells", "NOTE_SPELL_SLOT_LOCKED", false);
	}

	public void UnequipSpellMessage()
	{
	DelusionNote.Instance.StartSimpleNote("IconSpells", "NOTE_SPELL_UNEQUIPPED", false);
	}

	private ItemInstance NextEquippedInArray(ItemInstance[] array)
	{
		if (array == null || array.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].isEquipped)
			{
				return array[(i + 1) % array.Length];
			}
		}
		return ReturnFirstItemFound(array);
	}

	public void SwitchItem()
	{
		SyncArraysFromInventory();
		var current = ReturnFirstItemFound(eqpUseables);
		var next = NextEquippedInArray(eqpUseables);
		if (next == null || ReferenceEquals(next, current))
		{
			UnityEngine.Debug.Log("[DelusionEquipment] SwitchItem: no rotation possible");
			return;
		}
		UnityEngine.Debug.Log($"[DelusionEquipment] SwitchItem -> '{next.ReturnItemName()}'");
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.UseItemFromJournal(next);
		}
	}

	public void SwitchSpell()
	{
		SyncArraysFromInventory();
		var next = NextEquippedInArray(eqpSpells);
		if (next == null)
		{
			UnityEngine.Debug.Log("[DelusionEquipment] SwitchSpell: no equipped spells");
			return;
		}
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys != null)
		{
			spellSys.StartCharging(next);
		}
	}

	public void SwitchWeapon()
	{
		SyncArraysFromInventory();
		if (eqpWeapons == null || eqpWeapons.Length < 2 || eqpWeapons[0] == null || eqpWeapons[1] == null)
		{
			UnityEngine.Debug.Log("[DelusionEquipment] SwitchWeapon: single weapon equipped");
			return;
		}
		var first = eqpWeapons[0];
		var second = eqpWeapons[1];
		UnequipItemInstance(first);
		UnequipItemInstance(second);
		EquipItem(second, EquippedSlot.Weapon1);
		EquipItem(first, EquippedSlot.Weapon2);
	}

	public int CheckEquippedWeaponsNumber()
	{
		SyncArraysFromInventory();
		return CheckNumberOfEquippables(eqpWeapons);
	}

	public ItemInstance ReturnWeaponFromSlot(int slot0or1)
	{
		SyncArraysFromInventory();
		if (eqpWeapons == null || slot0or1 < 0 || slot0or1 >= eqpWeapons.Length)
		{
			return null;
		}
		return eqpWeapons[slot0or1];
	}

	public void RefreshQuickWeapons()
	{
		if (quickWeapons == null)
		{
			return;
		}
		for (int i = 0; i < quickWeapons.Length; i++)
		{
			AssignEquipmentButton(quickWeapons[i], eqpWeapons != null && i < eqpWeapons.Length ? eqpWeapons[i] : null);
		}
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons == null || eqpWeapons == null)
		{
			return;
		}
		var active = eqpWeapons.Length > 0 ? eqpWeapons[0] : null;
		if (active == null && eqpWeapons.Length > 1) active = eqpWeapons[1];
		if (active == null) weapons.InstantHolster();
		weapons.UpdateCurrentWeapon(active);
		CrosshairCheck();
	}

	public void DepleteEquippedStackableItem(int slot, int amount)
	{
		SyncArraysFromInventory();
		if (eqpUseables == null || slot < 0 || slot >= eqpUseables.Length)
		{
			return;
		}
		var item = eqpUseables[slot];
		var inv = DelusionInventory.Instance;
		if (inv != null && item != null)
		{
			inv.RemoveItem(item, amount, false);
		}
		SyncArraysFromInventory();
		RefreshQuickItems();
	}

	public void RefreshAmmo()
	{
		var inv = DelusionInventory.Instance;
		var ammo = inv != null ? inv.GetItemFromInvAnyRarity("ammo") : null;
		if (ammoText != null)
		{
			ammoText.text = ammo != null ? ammo.amount.ToString() : "0";
		}
		if (ammoSlot != null)
		{
			var weapons = DelusionPlayerWeapons.Instance;
			ammoSlot.SetActive(weapons != null && weapons.AmmoWeaponEquipped());
		}
	}

	public void RefreshQuickItems()
	{
		if (quickItems == null)
		{
			return;
		}
		for (int i = 0; i < quickItems.Length; i++)
		{
			AssignEquipmentButton(quickItems[i], eqpUseables != null && i < eqpUseables.Length ? eqpUseables[i] : null);
		}
	}

	private void CrosshairCheck()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			bool show = CheckEquippedWeaponsNumber() > 0 && weapons.currentWeaponState != DelusionPlayerWeapons.WeaponState.Holstered;
			weapons.ToggleCrosshairUI(show);
		}
	}

	private void RefreshQuickSpells()
	{
		if (quickSpells == null)
		{
			return;
		}
		for (int i = 0; i < quickSpells.Length; i++)
		{
			AssignEquipmentButton(quickSpells[i], eqpSpells != null && i < eqpSpells.Length ? eqpSpells[i] : null);
		}
	}

	private int CheckNumberOfEquippables(ItemInstance[] itemArray)
	{
		if (itemArray == null)
		{
			return 0;
		}
		int count = 0;
		foreach (var item in itemArray)
		{
			if (item != null)
			{
				count++;
			}
		}
		return count;
	}

	private ItemInstance ReturnFirstItemFound(ItemInstance[] itemArray)
	{
		if (itemArray == null)
		{
			return null;
		}
		foreach (var item in itemArray)
		{
			if (item != null)
			{
				return item;
			}
		}
		return null;
	}

	private bool SearchForCurrentItem(int startSearchPos, int slotNum)
	{
		var slot = (EquippedSlot)((int)EquippedSlot.Useable1 + Mathf.Clamp(slotNum, 0, 5));
		var list = Inv();
		if (list == null)
		{
			return false;
		}
		for (int i = Mathf.Max(0, startSearchPos); i < list.Count; i++)
		{
			if (list[i] != null && list[i].isEquipped && list[i].equippedSlot == slot)
			{
				return true;
			}
		}
		return false;
	}

	private bool SearchForNextItem(int startSearchPos, int slotNum)
	{
		return SearchForCurrentItem(startSearchPos + 1, slotNum);
	}

	private bool SearchForCurrentSpell(int startSearchPos, int slotNum)
	{
		var slot = (EquippedSlot)((int)EquippedSlot.Spell1 + Mathf.Clamp(slotNum, 0, 5));
		var list = Inv();
		if (list == null)
		{
			return false;
		}
		for (int i = Mathf.Max(0, startSearchPos); i < list.Count; i++)
		{
			if (list[i] != null && list[i].isEquipped && list[i].equippedSlot == slot)
			{
				return true;
			}
		}
		return false;
	}

	private bool SearchForNextSpell(int startSearchPos, int slotNum)
	{
		return SearchForCurrentSpell(startSearchPos + 1, slotNum);
	}

	public EquippedSlot ReturnEmptyEquipSlot(ItemInstance itemInst)
	{
		if (itemInst == null || itemInst.item == null)
		{
			return EquippedSlot.None;
		}
		SyncArraysFromInventory();
		switch (itemInst.item.itemCategory)
		{
			case ItemCategory.EQUIPMENT:
				switch (itemInst.item.subItemCategory)
				{
					case SubItemCategory.Head:
						return eqpHead == null ? EquippedSlot.Head : EquippedSlot.None;
					case SubItemCategory.Body:
						return eqpBody == null ? EquippedSlot.Body : EquippedSlot.None;
					default:
						if (eqpWeapons == null || eqpWeapons.Length == 0 || eqpWeapons[0] == null) return EquippedSlot.Weapon1;
						if (eqpWeapons.Length > 1 && eqpWeapons[1] == null) return EquippedSlot.Weapon2;
						return EquippedSlot.None;
				}
			case ItemCategory.ACCESSORY:
				if (itemInst.item.subItemCategory == SubItemCategory.Ring)
				{
					if (eqpRings == null || eqpRings.Length == 0 || eqpRings[0] == null) return EquippedSlot.Ring1;
					if (eqpRings.Length > 1 && eqpRings[1] == null) return EquippedSlot.Ring2;
					return EquippedSlot.None;
				}
				if (eqpAccessories == null || eqpAccessories.Length == 0 || eqpAccessories[0] == null) return EquippedSlot.Accessory1;
				if (eqpAccessories.Length > 1 && eqpAccessories[1] == null) return EquippedSlot.Accessory2;
				return EquippedSlot.None;
			case ItemCategory.USEABLE:
				if (eqpUseables != null)
				{
					for (int i = 0; i < eqpUseables.Length; i++)
					{
						if (eqpUseables[i] == null) return (EquippedSlot)((int)EquippedSlot.Useable1 + i);
					}
				}
				return EquippedSlot.None;
			case ItemCategory.SPELL:
				int unlocked = UnlockedSpellSlots();
				if (eqpSpells != null)
				{
					for (int i = 0; i < eqpSpells.Length && i < unlocked; i++)
					{
						if (eqpSpells[i] == null) return (EquippedSlot)((int)EquippedSlot.Spell1 + i);
					}
				}
				return EquippedSlot.None;
			default:
				if (itemInst.item.subItemCategory == SubItemCategory.Ring)
				{
					if (eqpRings == null || eqpRings.Length == 0 || eqpRings[0] == null) return EquippedSlot.Ring1;
					if (eqpRings.Length > 1 && eqpRings[1] == null) return EquippedSlot.Ring2;
				}
				return EquippedSlot.None;
		}
	}
}
