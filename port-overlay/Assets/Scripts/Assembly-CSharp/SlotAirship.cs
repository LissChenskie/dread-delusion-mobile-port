using UnityEngine;

public class SlotAirship : SlotBase
{
	public AirshipUpgradeSystem.AirshipPartSlot slot;

	public GameObject backgroundImage;

	public override void OnItemChange()
	{
		if (backgroundImage != null)
				{
					backgroundImage.SetActive(itemInst != null && itemInst.item != null);
				}
	}

	public override void OnUse()
	{
		var system = AirshipUpgradeSystem.Instance;
				if (system != null)
				{
					system.StartSelection();
				}
				var inv = DelusionInventory.Instance;
				if (inv != null)
				{
					SubItemCategory sub = SubItemCategory.None;
					switch (slot)
					{
						case AirshipUpgradeSystem.AirshipPartSlot.Hull: sub = SubItemCategory.Hull; break;
						case AirshipUpgradeSystem.AirshipPartSlot.Sails: sub = SubItemCategory.Sails; break;
						case AirshipUpgradeSystem.AirshipPartSlot.Cabin: sub = SubItemCategory.Cabin; break;
					}
					inv.StartEquipmentSelection(EquippedSlot.None, DelusionInventory.ActiveInventoryCategory.airshipParts, sub);
				}
	}

	public override void OnAlternate()
	{
		var system = AirshipUpgradeSystem.Instance;
				if (system != null)
				{
					system.RemoveInSlot(slot);
				}
	}
}
