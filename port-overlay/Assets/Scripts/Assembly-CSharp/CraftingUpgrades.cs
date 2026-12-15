using System;
using System.Collections.Generic;

[Serializable]
public class CraftingUpgrades
{
	private List<ItemInstance> inventoryUseables;

	public CraftPossible commonPossible;

	public CraftPossible finePossible;

	public CraftPossible shroomPossible;

	public CraftPossible clockPossible;

	public CraftPossible voidPossible;

	public CraftPossible emberianPossible;

	public CraftType craftType;

	public ItemRarity thisRarity;

	public string itemName;

	public bool upgradesPossible;

	// Порт (batch62): возможность апгрейда по тирам редкости выше текущей.
	public void UpgradesPossible()
	{
		upgradesPossible = commonPossible == CraftPossible.Possible || finePossible == CraftPossible.Possible
			|| shroomPossible == CraftPossible.Possible || clockPossible == CraftPossible.Possible
			|| voidPossible == CraftPossible.Possible || emberianPossible == CraftPossible.Possible;
	}

	public CraftingUpgrades(ItemRarity itemRarity, CraftType upgradeType, string itemName)
	{
		thisRarity = itemRarity;
		craftType = upgradeType;
		this.itemName = itemName;
		commonPossible = CraftPossible.NotPossible;
		finePossible = CraftPossible.NotPossible;
		shroomPossible = CraftPossible.NotPossible;
		clockPossible = CraftPossible.NotPossible;
		voidPossible = CraftPossible.NotPossible;
		emberianPossible = CraftPossible.NotPossible;
		upgradesPossible = false;
		var inv = DelusionInventory.Instance;
		inventoryUseables = inv != null ? inv.InvListPublicForWeapons() : new List<ItemInstance>();
	}

	public void CalculatePossibleUpgrades()
	{
		switch (craftType)
		{
			case CraftType.Weave:
				CaluclateWeave();
				break;
			case CraftType.CraftArmour:
				CalculateCraftArmour();
				break;
			default:
				CalculateCraft();
				break;
		}
		UpgradesPossible();
	}

	private CraftPossible CheckTier(ItemRarity targetRarity)
	{
		if (targetRarity <= thisRarity)
		{
			return CraftPossible.NotPossible;
		}
		var db = DelusionItemDatabase.Instance;
		if (db == null)
		{
			return CraftPossible.NotPossible;
		}
		// Материалы тира берём по фиктивному экземпляру текущей редкости этого предмета.
		var probeItem = db.GetItem(itemName);
		if (probeItem == null)
		{
			return CraftPossible.NotPossible;
		}
		var probe = new ItemInstance(probeItem, thisRarity, 1);
		var mats = db.GetUpgradeMatsFor(probe, targetRarity);
		return CheckEnoughMaterials(mats);
	}

	private void CalculateCraftArmour()
	{
		CalculateAllTiers();
	}

	private void CaluclateWeave()
	{
		CalculateAllTiers();
	}

	private void CalculateCraft()
	{
		CalculateAllTiers();
	}

	private void CalculateAllTiers()
	{
		commonPossible = CheckTier(ItemRarity.Common);
		finePossible = CheckTier(ItemRarity.Fine);
		shroomPossible = CheckTier(ItemRarity.Shroomweave);
		clockPossible = CheckTier(ItemRarity.Clockwork);
		voidPossible = CheckTier(ItemRarity.Void);
		emberianPossible = CheckTier(ItemRarity.Emberian);
	}

	private CraftPossible CheckEnoughMaterials(ItemUpgradeMats matsNeeded)
	{
		if (matsNeeded == null || matsNeeded.noItem || string.IsNullOrEmpty(matsNeeded.itemID))
		{
			return CraftPossible.NotPossible;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return CraftPossible.NotEnoughMats;
		}
		var owned = inv.InvListPublicForWeapons();
		int have = 0;
		if (owned != null)
		{
			foreach (var it in owned)
			{
				if (it != null && it.item != null && it.item.itemID == matsNeeded.itemID && it.rarity == matsNeeded.rarity)
				{
					have += it.amount;
				}
			}
		}
		if (have >= matsNeeded.amount)
		{
			return CraftPossible.Possible;
		}
		return have > 0 ? CraftPossible.NotEnoughMats : CraftPossible.NotPossible;
	}
}
