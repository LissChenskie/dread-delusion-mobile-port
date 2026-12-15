using UnityEngine;

public class SlotEquipment : SlotBase
{
	public EquippedSlot equipSlot;

	private DelusionInventory.ActiveInventoryCategory rootCategory;

	private SubItemCategory subCategory;

	public GameObject backgroundImage;

	public bool usable;

	protected void OnEnable()
	{
		CalulateCategories();
				ItemSlotInteractible(usable);
				if (backgroundImage != null)
				{
					backgroundImage.SetActive(itemInst != null);
				}
	}

	protected override void OnDisable()
	{
		var input = DelusionInput.Instance;
				if (input != null)
				{
					input.MapToggleLandmarks -= DelusionInput_MapToggleLandmarks;
				}
	}

	private void DelusionInput_MapToggleLandmarks()
	{
		CalulateCategories();
	}

	public override void OnItemChange()
	{
		if (backgroundImage != null)
				{
					backgroundImage.SetActive(itemInst != null && itemInst.item != null);
				}
	}

	public override void OnUse()
	{
		if (!usable || itemInst == null)
				{
					var invNone = DelusionInventory.Instance;
					if (invNone != null)
					{
						CalulateCategories();
						invNone.StartEquipmentSelection(equipSlot, rootCategory, subCategory);
					}
					return;
				}
				var inv = DelusionInventory.Instance;
				if (inv != null)
				{
					CalulateCategories();
					inv.StartEquipmentSelection(equipSlot, rootCategory, subCategory);
				}
	}

	public override void OnAlternate()
	{
		UnityEngine.Debug.Log($"[SlotEquipment] alternate on slot {equipSlot} (unequip via inventory equip screen)");
	}

	private void CalulateCategories()
	{
		switch (equipSlot)
				{
					case EquippedSlot.Weapon1:
					case EquippedSlot.Weapon2:
						rootCategory = DelusionInventory.ActiveInventoryCategory.equipment;
						subCategory = SubItemCategory.Weapon;
						break;
					case EquippedSlot.Head:
						rootCategory = DelusionInventory.ActiveInventoryCategory.equipment;
						subCategory = SubItemCategory.Head;
						break;
					case EquippedSlot.Body:
						rootCategory = DelusionInventory.ActiveInventoryCategory.equipment;
						subCategory = SubItemCategory.Body;
						break;
					case EquippedSlot.Accessory1:
					case EquippedSlot.Accessory2:
						rootCategory = DelusionInventory.ActiveInventoryCategory.accessories;
						subCategory = SubItemCategory.Accessory;
						break;
					case EquippedSlot.Ring1:
					case EquippedSlot.Ring2:
						rootCategory = DelusionInventory.ActiveInventoryCategory.accessories;
						subCategory = SubItemCategory.Ring;
						break;
					case EquippedSlot.Spell1:
					case EquippedSlot.Spell2:
					case EquippedSlot.Spell3:
					case EquippedSlot.Spell4:
					case EquippedSlot.Spell5:
					case EquippedSlot.Spell6:
						rootCategory = DelusionInventory.ActiveInventoryCategory.spells;
						subCategory = SubItemCategory.Spell;
						break;
					default:
						rootCategory = DelusionInventory.ActiveInventoryCategory.useables;
						subCategory = SubItemCategory.Useable;
						break;
				}
	}
}
