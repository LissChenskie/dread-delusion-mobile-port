using UnityEngine;

public class InventoryEntry
{
	public ItemPickup invEntry;

	public int stackSize;

	public int inventorySlot;

	public int hotBarSlot;

	public Sprite hbSprite;

	public InventoryEntry(int stackSize, ItemPickup invEntry, Sprite hbSprite)
	{
		this.stackSize = stackSize;
				this.invEntry = invEntry;
				this.hbSprite = hbSprite;
				inventorySlot = 0;
				hotBarSlot = -1;
	}
}
