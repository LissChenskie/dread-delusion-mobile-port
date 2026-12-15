using UnityEngine;

public class SlotAlchemy : SlotBase
{
	public AlchemySlot alchemySlot;

	public GameObject backgroundImage;

	// Порт (batch62): слот алхимии — клик открывает выбор ингредиента, альт-клик очищает.
	public override void OnItemChange()
	{
		if (backgroundImage != null)
		{
			backgroundImage.SetActive(itemInst != null);
		}
	}

	public override void OnUse()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.StartAlchemySelection(alchemySlot);
		}
	}

	public override void OnAlternate()
	{
		var alchemy = DelusionAlchemy.Instance;
		if (alchemy != null)
		{
			alchemy.ClearSlot(alchemySlot);
		}
	}
}
