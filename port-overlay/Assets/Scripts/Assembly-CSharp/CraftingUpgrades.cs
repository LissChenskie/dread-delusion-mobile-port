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
	upgradesPossible = false;
	if (commonPossible != CraftPossible.NotPossible) upgradesPossible = true;
	if (finePossible != CraftPossible.NotPossible) upgradesPossible = true;
	if (shroomPossible != CraftPossible.NotPossible) upgradesPossible = true;
	if (clockPossible != CraftPossible.NotPossible) upgradesPossible = true;
	if (voidPossible != CraftPossible.NotPossible) upgradesPossible = true;
	if (emberianPossible != CraftPossible.NotPossible) upgradesPossible = true;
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


	private void CalculateCraftArmour()
	{
	bool hatOrClothes = itemName != null && (itemName.Contains("hatEmberian") || itemName.Contains("clothesEmberian"));
	var data = DelusionItemDatabase.Instance.itemUpgradeData;
	if (hatOrClothes)
	{
		if (thisRarity != ItemRarity.Emberian) emberianPossible = CheckEnoughMaterials(data.armourEmberian);
		return;
	}
	if (thisRarity == ItemRarity.Poor) commonPossible = CheckEnoughMaterials(data.armourCommon);
	}

	private void CaluclateWeave()
	{
	var data = DelusionItemDatabase.Instance.itemUpgradeData;
	if (thisRarity == ItemRarity.Poor) commonPossible = CheckEnoughMaterials(data.clothingCommon);
	else if (thisRarity == ItemRarity.Common) finePossible = CheckEnoughMaterials(data.clothingFine);
	}

	private void CalculateCraft()
	{
	var data = DelusionItemDatabase.Instance.itemUpgradeData;
	switch (thisRarity)
	{
		case ItemRarity.Poor:
			commonPossible = CheckEnoughMaterials(data.weaponCommon);
			break;
		case ItemRarity.Common:
			finePossible = CheckEnoughMaterials(data.weaponFine);
			break;
		case ItemRarity.Fine:
			emberianPossible = CheckEnoughMaterials(data.weaponEmberian);
			break;
		case ItemRarity.Shroomweave:
			shroomPossible = CheckEnoughMaterials(data.weaponShroom);
			clockPossible = CheckEnoughMaterials(data.weaponClockwork);
			voidPossible = CheckEnoughMaterials(data.weaponVoid);
			break;
	}
	}


	private CraftPossible CheckEnoughMaterials(ItemUpgradeMats matsNeeded)
	{
	var result = CraftPossible.NotEnoughMats;
	if (inventoryUseables == null || matsNeeded == null || matsNeeded.itemID == null) return result;
	foreach (var it in inventoryUseables)
	{
		if (it == null || it.item == null) continue;
		if (!it.item.itemID.Contains(matsNeeded.itemID)) continue;
		if (it.rarity != matsNeeded.rarity) continue;
		if (it.amount >= matsNeeded.amount) { result = CraftPossible.Possible; break; }
	}
	return result;
	}
}
