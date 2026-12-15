using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopSpeaker : MonoBehaviour, ISaveable
{
	[Header("REMEMBER: Needs Saveable Object Script")]
	public List<ItemInstance> shopRestock;

	public List<ItemInstance> shopInventory;

	[Header("Sell Categories")]
	public SellCategory[] sellCategories;

	[Header("Unique Sell / Buy Prices.")]
	public List<ItemInstance> expensiveGoods;

	public List<ItemInstance> cheapGoods;

	private bool hasBeenInitialized;

	private bool shopLoaded;

	public SaveItemList savedShop;

	// Порт (batch86): торговец — инвентарь магазина, ресток по дням, сохранённые проданные вещи игрока.
	public void Awake()
	{
		hasBeenInitialized = true;
		if (shopInventory == null) shopInventory = new List<ItemInstance>();
		if (shopRestock == null) shopRestock = new List<ItemInstance>();
		if (savedShop == null) savedShop = new SaveItemList();
	}

	public void Activate()
	{
		if (!hasBeenInitialized)
		{
			Awake();
		}
		CheckIfShouldRestock();
		RemovePlayerItems();
		var panels = DelusionCharPanels.Instance;
		if (panels != null)
		{
			panels.ActivateShop(shopInventory, sellCategories);
		}
		else
		{
			var gui = DelusionGUI.instance;
			if (gui != null)
			{
				gui.ActivateShopCanvas(shopInventory, sellCategories);
			}
			var inv = DelusionInventory.Instance;
			if (inv != null)
			{
				inv.StartShop(shopInventory, sellCategories);
			}
		}
		shopLoaded = true;
		UnityEngine.Debug.Log($"[ShopSpeaker] '{name}' shop activated items={(shopInventory != null ? shopInventory.Count : 0)}");
	}

	private void Start()
	{
		Awake();
	}

	private void OnEnable()
	{
		if (!hasBeenInitialized)
		{
			Awake();
		}
	}

	private void OnDisable()
	{
	}

	private void CheckIfShouldRestock()
	{
		if (savedShop == null)
		{
			return;
		}
		int today = 0;
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			today = ds.characterStats.daysPlayed;
		}
		int interval = savedShop.daysTillRestock > 0 ? savedShop.daysTillRestock : 3;
		if (savedShop.lastDayRestocked == 0 || today - savedShop.lastDayRestocked >= interval)
		{
			RestockShop();
			savedShop.lastDayRestocked = today;
			savedShop.listChanged = true;
		}
	}

	private void RemovePlayerItems()
	{
		if (savedShop == null || savedShop.itemList == null || savedShop.itemList.Count == 0)
		{
			return;
		}
		if (shopInventory == null) shopInventory = new List<ItemInstance>();
		foreach (var item in savedShop.itemList)
		{
			if (item != null)
			{
				shopInventory.Add(item);
			}
		}
		savedShop.lastDayWipedItems = savedShop.lastDayRestocked;
		savedShop.itemList.Clear();
		savedShop.listChanged = false;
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
		if (expensiveGoods != null)
		{
			foreach (var item in expensiveGoods)
			{
				if (item != null) item.barterValue = ItemInstance.BarterValue.Expensive;
			}
		}
		if (cheapGoods != null)
		{
			foreach (var item in cheapGoods)
			{
				if (item != null) item.barterValue = ItemInstance.BarterValue.Cheap;
			}
		}
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.SetBarterValues(expensiveGoods, cheapGoods, savedShop);
		}
		UnityEngine.Debug.Log($"[ShopSpeaker] '{name}' restocked {shopInventory.Count} items");
	}

	object ISaveable.CaptureState()
	{
	UnityEngine.Debug.Log("[SHOP RESTOCK] - capturing shop data - " + (transform.parent != null ? transform.parent.name : name));
	savedShop.itemList = new List<ItemInstance>(shopInventory);
	return savedShop;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is List<ItemInstance> restoredList)
	{
		shopInventory = restoredList;
		return;
	}
	if (state is SaveItemList restored) savedShop = restored;
	if (savedShop == null) return;
	if (savedShop.listChanged && !shopLoaded)
	{
		shopInventory.Clear();
		shopInventory = new List<ItemInstance>(savedShop.itemList);
		shopLoaded = true;
		CheckIfShouldRestock();
		return;
	}
	RestockShop();
	shopLoaded = true;
	}
}
