using System.Collections.Generic;

public class ShopUse : UsableBase, ISaveable
{
	public List<ItemInstance> shopRestock;

	public List<ItemInstance> shopInventory;

	public SellCategory[] sellCategories;

	public override void PlayerUse()
	{
		if (shopInventory == null || shopInventory.Count == 0)
				{
					RestockShop();
				}
				var panels = DelusionCharPanels.Instance;
				if (panels != null)
				{
					panels.ActivateShop(shopInventory, sellCategories);
				}
				else
				{
					var inv = DelusionInventory.Instance;
					if (inv != null)
					{
						inv.StartShop(shopInventory, sellCategories);
					}
				}
				UnityEngine.Debug.Log($"[ShopUse] '{name}': shop opened items={(shopInventory != null ? shopInventory.Count : 0)}");
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void OnEnable()
	{
		if (shopInventory == null || shopInventory.Count == 0)
				{
					RestockShop();
				}
	}

	private void OnDisable()
	{
		
	}

	private void RestockShop()
	{
		shopInventory = new List<ItemInstance>();
				if (shopRestock != null)
				{
					foreach (var item in shopRestock)
					{
						if (item != null)
						{
							shopInventory.Add(item.CloneItem());
						}
					}
				}
	}

	object ISaveable.CaptureState()
	{
	return shopInventory;
	}

	void ISaveable.RestoreState(object state)
	{
	if (shopInventory != null) shopInventory.Clear();
	shopInventory = state as List<ItemInstance>;
	}
}
