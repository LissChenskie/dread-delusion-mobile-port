using System;
using UnityEngine;

[Serializable]
public class ItemInstance : IComparable<ItemInstance>
{
	public enum InstantUse
	{
		None = 0,
		Coin = 1,
		Delusion = 2,
		Pick = 3,
		QuestOnly = 4
	}

	public enum BarterValue
	{
		Normal = 0,
		Expensive = 1,
		Cheap = 2
	}

	public string itemInstanceID;

	public Item item;

	public InstantUse instantUse;

	public ItemRarity rarity;

	public int amount;

	public bool isEquipped;

	public EquippedSlot equippedSlot;

	public bool notEnoughUpgradeMats;

	public bool soldToShop;

	public BarterValue barterValue;

	private StatModifier statModifier;

	// Порт (batch42): модификаторы берём из Item базы (в экспорте были заглушками 0/None).
	public SkillType skillModifier => item != null ? item.skillModifier : SkillType.None;

	public int skillModAmount => item != null ? item.skillModAmount : 0;

	public float rarityMultiplier => item != null && item.skillModMultiplier > 0f ? item.skillModMultiplier : 1f;

	public ItemInstance(Item item, ItemRarity quality, int amount)
	{
	rarity = quality;
	this.amount = amount;
	if (item != null)
	{
		itemInstanceID = item.itemID;
		if (!string.IsNullOrEmpty(itemInstanceID))
		{
			if (DelusionItemDatabase.Instance.GetItem(itemInstanceID) != null)
			{
				this.item = DelusionItemDatabase.Instance.GetItem(itemInstanceID);
				if (this.item.itemID == "ore" && rarity == ItemRarity.Emberian) rarity = ItemRarity.Fine;
				if (this.item.itemID == "hatEmberian" && rarity == ItemRarity.Common) rarity = ItemRarity.Emberian;
				if (!this.item.hasRarity) rarity = ItemRarity.Poor;
			}
			else
			{
				UnityEngine.Debug.LogError(itemInstanceID + ": itemInstance could not retrieve item from database.");
			}
		}
		else
		{
			UnityEngine.Debug.LogError(itemInstanceID + ": itemInstance could not retrieve item from database.");
		}
	}
	}

	public ItemInstance()
	{
	}

	public ItemInstance CloneItem()
	{
		var copy = new ItemInstance();
		copy.itemInstanceID = itemInstanceID;
		copy.item = item;
		copy.instantUse = instantUse;
		copy.rarity = rarity;
		copy.amount = amount;
		copy.isEquipped = isEquipped;
		copy.equippedSlot = equippedSlot;
		copy.notEnoughUpgradeMats = notEnoughUpgradeMats;
		copy.soldToShop = soldToShop;
		copy.barterValue = barterValue;
		copy.statModifier = statModifier;
		return copy;
	}

	public int CompareTo(ItemInstance other)
	{
		if (other == null)
		{
			return 1;
		}
		int byId = string.Compare(itemInstanceID, other.itemInstanceID, System.StringComparison.Ordinal);
		if (byId != 0)
		{
			return byId;
		}
		return ((int)rarity).CompareTo((int)other.rarity);
	}

	public Sprite ReturnItemSprite()
	{
		try
		{
			var db = DelusionItemDatabase.Instance;
			if (db == null || item == null || item.spriteIDs == null || item.spriteIDs.Length == 0)
			{
				return null;
			}
			int ri = Mathf.Clamp((int)rarity, 0, item.spriteIDs.Length - 1);
			return db.ReturnSprite(item.spriteIDs[ri]);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public string ReturnItemName()
	{
		if (item == null)
		{
			return itemInstanceID ?? "";
		}
		if (item.itemNames != null && item.itemNames.Length > 0)
		{
			int ri = Mathf.Clamp((int)rarity, 0, item.itemNames.Length - 1);
			if (!string.IsNullOrEmpty(item.itemNames[ri]))
			{
				return item.itemNames[ri];
			}
			if (!string.IsNullOrEmpty(item.itemNames[0]))
			{
				return item.itemNames[0];
			}
		}
		return item.itemID ?? itemInstanceID ?? "";
	}

	public int ReturnItemBuyValue()
	{
		if (item == null || item.buyValues == null || item.buyValues.Length == 0)
		{
			return 0;
		}
		int ri = Mathf.Clamp((int)rarity, 0, item.buyValues.Length - 1);
		return item.buyValues[ri];
	}

	public string ReturnItemDescription()
	{
		if (item == null || item.itemDescriptions == null || item.itemDescriptions.Length == 0)
		{
			return "";
		}
		int ri = Mathf.Clamp((int)rarity, 0, item.itemDescriptions.Length - 1);
		string desc = item.itemDescriptions[ri];
		if (string.IsNullOrEmpty(desc))
		{
			desc = item.itemDescriptions[0];
		}
		return desc != null ? desc.Replace("#", "\n") : "";
	}

	public int ReturnStatValue()
	{
		if (item == null || item.statValues == null || item.statValues.Length == 0)
		{
			return 0;
		}
		int ri = Mathf.Clamp((int)rarity, 0, item.statValues.Length - 1);
		return item.statValues[ri];
	}

	public bool ReduceAmount_TrueIfDepleted(int amountToReduce)
	{
		amount -= amountToReduce;
		if (amount < 0)
		{
			amount = 0;
		}
		return amount <= 0;
	}

	public bool ReduceAmount_TrueIfDepleted(int amountToReduce, bool saveFact)
	{
		bool depleted = ReduceAmount_TrueIfDepleted(amountToReduce);
		if (saveFact)
		{
			var save = DelusionSave.Instance;
			if (save != null && !string.IsNullOrEmpty(itemInstanceID))
			{
				save.Facts.SetFact(itemInstanceID, amount);
				save.Facts.SetFact(itemInstanceID, amount > 0);
			}
		}
		return depleted;
	}

	public int ReturnMajorStatMod()
	{
		return MultiplyModByRarity(skillModAmount);
	}

	public bool CalculateItemInstance()
	{
		if (item == null)
		{
			return false;
		}
		statModifier = new StatModifier(ReturnStatValue(), StatModifier.StatModType.Equipment, this);
		statModifier.modValue = ReturnStatValue();
		statModifier.modType = StatModifier.StatModType.Equipment;
		statModifier.source = this;
		return true;
	}

	private bool CheckIfArmourClothing(string nameToCheck)
	{
		if (item == null)
		{
			return false;
		}
		string n = (nameToCheck ?? itemInstanceID ?? "").ToLowerInvariant();
		return item.subItemCategory == SubItemCategory.Head || item.subItemCategory == SubItemCategory.Body
			|| n.Contains("armour") || n.Contains("armor") || n.Contains("clothing") || n.Contains("robe") || n.Contains("hat");
	}

	private bool CheckIfUpgradeableClothing(string nameToCheck)
	{
		if (item == null)
		{
			return false;
		}
		return CheckIfArmourClothing(nameToCheck) || CalculateCraftType() != CraftType.None;
	}

	// Порт (batch62): тип крафта по подкатегории и материалы следующего тира редкости.
	public CraftType CalculateCraftType()
	{
		if (item == null)
		{
			return CraftType.None;
		}
		switch (item.subItemCategory)
		{
			case SubItemCategory.Weapon:
				return CraftType.Craft;
			case SubItemCategory.Head:
			case SubItemCategory.Body:
				return CraftType.Weave;
			case SubItemCategory.Ring:
			case SubItemCategory.Accessory:
				return CraftType.CraftArmour;
			default:
				return item.itemCategory == ItemCategory.EQUIPMENT ? CraftType.Craft : CraftType.None;
		}
	}

	public CraftingUpgrades CalculatePossibleUpgrades()
	{
		var upgrades = new CraftingUpgrades(rarity, CalculateCraftType(), itemInstanceID);
		upgrades.CalculatePossibleUpgrades();
		return upgrades;
	}

	public bool CheckIfAnyUpgradesPossible()
	{
		var mats = ReturnUpgradeMatsNeeded();
		if (mats == null || mats.noItem || string.IsNullOrEmpty(mats.itemID))
		{
			return false;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return false;
		}
		var owned = inv.GetItemFromInventory(mats.itemID, mats.rarity);
		return owned != null && owned.amount >= mats.amount;
	}

	public ItemUpgradeMats ReturnUpgradeMatsNeeded()
	{
	if (item == null) return null;
	var db = DelusionItemDatabase.Instance;
	if (db == null || db.itemUpgradeData == null) return null;
	var d = db.itemUpgradeData;
	if (item.subItemCategory == SubItemCategory.Weapon)
	{
		switch (rarity)
		{
			case ItemRarity.Common:
				return barterValue == BarterValue.Cheap ? d.weaponCommonCheap : barterValue == BarterValue.Expensive ? d.weaponCommonExpensive : d.weaponCommon;
			case ItemRarity.Fine:
				return barterValue == BarterValue.Cheap ? d.weaponFineCheap : barterValue == BarterValue.Expensive ? d.weaponFineExpensive : d.weaponFine;
			case ItemRarity.Shroomweave:
				return d.weaponShroom;
			case ItemRarity.Clockwork:
				return d.weaponClockwork;
			case ItemRarity.Void:
				return d.weaponVoid;
			case ItemRarity.Emberian:
				return barterValue == BarterValue.Cheap ? d.weaponEmberianCheap : barterValue == BarterValue.Expensive ? d.weaponEmberianExpensive : d.weaponEmberian;
			default:
				return d.itemNull;
		}
	}
	bool emberianNamed = item.itemID != null && (item.itemID.Contains("hatEmberian") || item.itemID.Contains("clothesEmberian"));
	if (emberianNamed && rarity == ItemRarity.Emberian) return d.armourEmberian;
	if (item.subItemCategory == SubItemCategory.Head || item.subItemCategory == SubItemCategory.Body)
	{
		bool armour = CheckIfArmourClothing(item.itemID);
		if (emberianNamed)
		{
			if (armour) return d.armourCommon;
			return item.subItemCategory == SubItemCategory.Head ? d.hatsCommon : d.clothingCommon;
		}
		switch (rarity)
		{
			case ItemRarity.Common:
				if (armour) return d.armourCommon;
				return item.subItemCategory == SubItemCategory.Head ? d.hatsCommon : d.clothingCommon;
			case ItemRarity.Fine:
				UnityEngine.Debug.Log("[FINE CLOTHES]");
				if (armour) return d.armourFine;
				return item.subItemCategory == SubItemCategory.Head ? d.hatsFine : d.clothingFine;
			default:
				return d.itemNull;
		}
	}
	return null;
	}

	public void OnEquip()
	{
		isEquipped = true;
		CalculateItemInstance();
	}

	private int MultiplyModByRarity(int modifierAmt)
	{
		return Mathf.RoundToInt(modifierAmt * rarityMultiplier);
	}

	public void OnUnequip()
	{
		isEquipped = false;
	}
}
