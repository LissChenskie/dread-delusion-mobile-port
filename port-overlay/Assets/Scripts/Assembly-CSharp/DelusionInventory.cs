using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DelusionInventory : MonoSingleton<DelusionInventory>
{
	public enum SelectionMode
	{
		defaultInventory = 0,
		EquipmentSelect = 1,
		Buy = 2,
		Sell = 3,
		CraftingRoot = 4,
		UpgradeSelect = 5,
		AlchemySelect = 6,
		Quests = 7,
		AlchemyRoot = 8,
		AirshipRoot = 9,
		AirshipEquipSelect = 10
	}

	public enum GridType
	{
		largeGrid = 0,
		smallGrid = 1
	}

	public enum ActiveInventoryCategory
	{
		equipment = 1,
		accessories = 2,
		useables = 3,
		spells = 4,
		key = 5,
		airshipParts = 6
	}

	public enum ActiveQuestCategory
	{
		active = 1,
		completed = 2
	}

	[CompilerGenerated]
	private sealed class _003CDelayedItemRefresh_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionInventory _003C_003E4__this;

		public ItemInstance itemInt;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedItemRefresh_003Ed__84(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CScrollDelay_003Ed__138 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionInventory _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CScrollDelay_003Ed__138(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	[Header("Reset")]
	private bool resetOnAwake;

	[Header("Inventory Data SO")]
	public InventoryData inventoryData;

	[Header("GUI GameObjects and Data")]
	public GameObject[] inventoryDisplaySlots;

	public GameObject[] smallGridDisplaySlots;

	private int inventoryColumns;

	private int inventoryRows;

	public Button scrollUp;

	public Button scrollDown;

	public Sprite blankSprite;

	public GameObject firstSelected;

	public GameObject firstSelectedSmallGrid;

	public GameObject inventoryGridOfTwelve;

	public GameObject inventoryGridOfThree;

	public GameObject coinsPanel;

	public GameObject noItemCancelBtn;

	[Header("Standalone Item Box")]
	[SerializeField]
	protected InfoContextual infoContextual;

	[HideInInspector]
	[Header("Used by confirm panel")]
	public int currentPrice;

	[HideInInspector]
	public int tradeAmount;

	[HideInInspector]
	public ItemInstance itemToTrade;

	[HideInInspector]
	public ItemInstance itemToUpgrade;

	[HideInInspector]
	public ItemInstance tempUpgradedItem;

	private GridType gridType;

	[Header("Variables")]
	public SelectionMode activeSelectionMode;

	private int numberOfRows;

	public int inventoryItemCap;

	private List<ItemInstance> actualShopList;

	private List<ItemInstance> duplicateShopList;

	private List<ItemInstance> categoryItemList;

	private List<ItemInstance> subCategoryItemList;

	private List<ItemInstance> currentlyUsedList;

	public List<ItemInstance> currentlyShownItemsList;

	private List<Task> currentTaskList;

	private List<Task> currentlyShownQuestsList;

	private bool listIsEmpty;

	[Header("Shop Barter Values")]
	private List<ItemInstance> expensiveGoods;

	private List<ItemInstance> cheapGoods;

	private SaveItemList shopSaveItemList;

	[HideInInspector]
	public bool isSellingStackables;

	[HideInInspector]
	public int maxStackableAmt;

	private int multipleTradePrice;

	public ActiveInventoryCategory activeInvCat;

	public SellCategory[] activeSellCategories;

	public ActiveQuestCategory activeQuestCat;

	[Header("Page ScrollingVariables")]
	public int currentTopRow;

	public bool scrollUpPossible;

	public bool scrollDownPossible;

	private bool scrollDelay;

	public GameObject scrollBarObject;

	private Scrollbar scrollbar;

	public GameObject scrollBarFakeObject;

	private Scrollbar scrollbarFake;

	[Header("InventorySubTypes")]
	public GameObject invCategoryTabsParent;

	public GameObject[] invCategoryObjs;

	private EquippedSlot equipmentSlotToFill;

	private AlchemySlot alchemySlotToFill;

	private AirshipUpgradeSystem.AirshipPartSlot airshipSlotToFill;

	public CraftType lastUsedCraftMode;

	private ItemInstance itemToUseFromJournal;

	public string itemToUseFromJournalNote;

	// Порт (batch42): минимальное рабочее хранение на InventoryData.inventoryDataList (SO сцены).
	// UI-отображение (Refresh/Fill/Scroll...) остаётся заглушкой до порта CharPanels.
	private List<ItemInstance> InvList()
	{
		if (inventoryData == null)
		{
			return null;
		}
		if (inventoryData.inventoryDataList == null)
		{
			inventoryData.inventoryDataList = new List<ItemInstance>();
		}
		return inventoryData.inventoryDataList;
	}

	private ItemInstance GetItemFromInv(string itemID, ItemRarity rarity, bool rarityMatters)
	{
		var list = InvList();
		if (list == null || string.IsNullOrEmpty(itemID))
		{
			return null;
		}
		foreach (var it in list)
		{
			if (it == null || it.item == null)
			{
				continue;
			}
			string id = !string.IsNullOrEmpty(it.itemInstanceID) ? it.itemInstanceID : it.item.itemID;
			if (id != itemID)
			{
				continue;
			}
			if (rarityMatters && it.item.hasRarity && it.rarity != rarity)
			{
				continue;
			}
			return it;
		}
		return null;
	}

	public override void Init()
	{
		var list = InvList();
		if (list == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionInventory] Init (port): inventoryData SO not assigned, storage unavailable");
			return;
		}
		if (resetOnAwake)
		{
			list.Clear();
		}
		else if (list.Count == 0 && UnityEngine.PlayerPrefs.HasKey("PortSaveInventory"))
		{
			LoadInventoryFromPrefs();
		}
		UnityEngine.Debug.Log($"[DelusionInventory] Init (port): {list.Count} items, cap={inventoryItemCap}");
	}

	public override void OnDestroy()
	{
	}

	public void CheckInventoryForAchievements()
	{
	}

	public bool CheckItemNull(ItemInstance itemInst)
	{
		return itemInst == null || itemInst.item == null || itemInst.amount <= 0;
	}

	public void ValidateItemFact(ItemInstance itemInstance)
	{
		ChangeItemFact(itemInstance, true, itemInstance != null && itemInstance.item != null && itemInstance.item.isStackable);
	}

	private void ChangeItemFact(ItemInstance itemInstance, bool isAdding, bool isStackable)
	{
		// Порт: int/bool факт по itemID = текущее количество в инвентаре (кондиции диалогов/квестов).
		var save = DelusionSave.Instance;
		if (save == null || itemInstance == null || itemInstance.item == null)
		{
			return;
		}
		string key = !string.IsNullOrEmpty(itemInstance.itemInstanceID) ? itemInstance.itemInstanceID : itemInstance.item.itemID;
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		var owned = GetItemFromInv(key, itemInstance.rarity, itemInstance.item.hasRarity);
		int amt = owned != null ? owned.amount : 0;
		save.Facts.SetFact(key, amt);
		save.Facts.SetFact(key, amt > 0);
	}

	public bool StoreItemFromShop(ItemInstance itemInstance, ItemPopupMode itemPopupMode, int itemAmountOverride)
	{
		return StoreItem(itemInstance, itemPopupMode, itemAmountOverride, false);
	}

	public bool StoreItem(ItemInstance itemInstance, ItemPopupMode itemPopupMode, int itemAmountOverride, bool saveAfter = true)
	{
		var list = InvList();
		if (CheckItemNull(itemInstance) || list == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionInventory] StoreItem (port): null item or no storage");
			return false;
		}
		if (itemAmountOverride > 0)
		{
			itemInstance.amount = itemAmountOverride;
		}
		// Стакающиеся предметы с тем же ID+rarity суммируются в существующий стек.
		if (itemInstance.item.isStackable)
		{
			var existing = GetItemFromInv(itemInstance.itemInstanceID, itemInstance.rarity, itemInstance.item.hasRarity);
			if (existing != null && !ReferenceEquals(existing, itemInstance))
			{
				existing.amount += itemInstance.amount;
				ValidateItemFact(existing);
				UnityEngine.Debug.Log($"[DelusionInventory] StoreItem stacked '{itemInstance.itemInstanceID}' -> x{existing.amount}");
				if (saveAfter)
				{
					SaveInventoryToPrefs();
				}
				return true;
			}
		}
		if (inventoryItemCap > 0 && list.Count >= inventoryItemCap)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInventory] StoreItem (port): inventory full (cap={inventoryItemCap}), item '{itemInstance.itemInstanceID}' not stored");
			return false;
		}
		list.Add(itemInstance);
		itemInstance.CalculateItemInstance();
		ValidateItemFact(itemInstance);
		UnityEngine.Debug.Log($"[DelusionInventory] StoreItem '{itemInstance.ReturnItemName()}' x{itemInstance.amount} rarity={itemInstance.rarity} total={list.Count}");
		if (saveAfter)
		{
			SaveInventoryToPrefs();
		}
		return true;
	}

	public bool CheckItemMatchesIDAndRarity(ItemInstance itemFromList, ItemInstance newItemToStore)
	{
		if (itemFromList == null || newItemToStore == null || itemFromList.item == null || newItemToStore.item == null)
		{
			return false;
		}
		if (itemFromList.itemInstanceID != newItemToStore.itemInstanceID)
		{
			return false;
		}
		return !newItemToStore.item.hasRarity || itemFromList.rarity == newItemToStore.rarity;
	}

	public bool CheckItemInInventory(string itemID, ItemRarity rarity, bool rarityMatters)
	{
		return GetItemFromInv(itemID, rarity, rarityMatters) != null;
	}

	public ItemInstance GetItemFromInventory(string itemID, ItemRarity rarity)
	{
		return GetItemFromInv(itemID, rarity, true);
	}

	public ItemInstance GetItemFromInvAnyRarity(string itemID)
	{
		return GetItemFromInv(itemID, ItemRarity.Poor, false);
	}

	public bool RemoveItemByID(string itemID, ItemRarity rarity, bool rarityMatters, int amtToRemove, bool hasNote)
	{
		var found = GetItemFromInv(itemID, rarity, rarityMatters);
		if (found == null)
		{
			return false;
		}
		return RemoveItem(found, amtToRemove, hasNote);
	}

	public void RefreshAllItemsFromDatabase()
	{
		var list = InvList();
		var db = DelusionItemDatabase.Instance;
		if (list == null || db == null)
		{
			return;
		}
		foreach (var it in list)
		{
			if (it == null || it.item == null)
			{
				continue;
			}
			var fresh = db.GetItem(it.item.itemID);
			if (fresh != null)
			{
				it.item = fresh.CloneItemIdentical(fresh);
				it.CalculateItemInstance();
			}
		}
	}

	public ItemInstance CreateItem(string itemID, ItemRarity quality, int amount)
	{
		var db = DelusionItemDatabase.Instance;
		if (db == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInventory] CreateItem (port): no DelusionItemDatabase for '{itemID}'");
			return null;
		}
		var dbItem = db.GetItem(itemID);
		if (dbItem == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInventory] CreateItem (port): item '{itemID}' not in database");
			return null;
		}
		var inst = new ItemInstance(dbItem.CloneItemIdentical(dbItem), quality, amount > 0 ? amount : 1);
		inst.CalculateItemInstance();
		return inst;
	}

	private void AddItem(ItemInstance itemInstance, ItemPopupMode itemPopupMode)
	{
		StoreItem(itemInstance, itemPopupMode, 0, true);
	}

	public bool RemoveItem(ItemInstance itemInstance, int amountToRemove, bool hasNote)
	{
		var list = InvList();
		if (itemInstance == null || list == null)
		{
			return false;
		}
		var owned = list.Contains(itemInstance)
			? itemInstance
			: GetItemFromInv(itemInstance.itemInstanceID, itemInstance.rarity, false);
		if (owned == null)
		{
			return false;
		}
		bool depleted = owned.ReduceAmount_TrueIfDepleted(amountToRemove > 0 ? amountToRemove : 1, false);
		if (depleted)
		{
			list.Remove(owned);
			UnityEngine.Debug.Log($"[DelusionInventory] RemoveItem '{owned.itemInstanceID}' depleted, total={list.Count}");
		}
		ChangeItemFact(owned, false, owned.item != null && owned.item.isStackable);
		SaveInventoryToPrefs();
		return depleted;
	}

	public bool DepleteStackableItem(ItemInstance stackable, int amount)
	{
		return RemoveItem(stackable, amount, false);
	}

	public void StoreItemInShop(ItemInstance itemInstance, int amountToAdd)
	{
		if (actualShopList == null)
		{
			actualShopList = new List<ItemInstance>();
		}
		if (itemInstance == null)
		{
			return;
		}
		if (amountToAdd > 0)
		{
			itemInstance.amount = amountToAdd;
		}
		actualShopList.Add(itemInstance);
	}

	public bool RemoveItemFromShop(ItemInstance itemInstance, int amountToRemove)
	{
		if (actualShopList == null || itemInstance == null)
		{
			return false;
		}
		if (!actualShopList.Contains(itemInstance))
		{
			return false;
		}
		bool depleted = itemInstance.ReduceAmount_TrueIfDepleted(amountToRemove > 0 ? amountToRemove : 1, false);
		if (depleted)
		{
			actualShopList.Remove(itemInstance);
		}
		return depleted;
	}

	public void DepleteShopStackable(ItemInstance stackable, int amount)
	{
		RemoveItemFromShop(stackable, amount);
	}

	// Порт (batch42): персистентность инвентаря в PlayerPrefs (id/rarity/amount/equipped).
	// Требует DelusionItemDatabase.GetItem для восстановления Item-объектов при загрузке.
	[Serializable]
	private class PortInvEntry
	{
		public string id;
		public int rarity;
		public int amount;
		public bool equipped;
	}

	[Serializable]
	private class PortInvSave
	{
		public List<PortInvEntry> entries;
	}

	public void SaveInventoryToPrefs()
	{
		var list = InvList();
		if (list == null)
		{
			return;
		}
		var data = new PortInvSave();
		data.entries = new List<PortInvEntry>();
		foreach (var it in list)
		{
			if (it == null || it.item == null)
			{
				continue;
			}
			data.entries.Add(new PortInvEntry
			{
				id = it.item.itemID,
				rarity = (int)it.rarity,
				amount = it.amount,
				equipped = it.isEquipped
			});
		}
		UnityEngine.PlayerPrefs.SetString("PortSaveInventory", UnityEngine.JsonUtility.ToJson(data));
		UnityEngine.PlayerPrefs.Save();
	}

	public void LoadInventoryFromPrefs()
	{
		string json = UnityEngine.PlayerPrefs.GetString("PortSaveInventory", null);
		if (string.IsNullOrEmpty(json))
		{
			UnityEngine.Debug.Log("[DelusionInventory] LoadInventory (port): no saved inventory");
			return;
		}
		try
		{
			var data = UnityEngine.JsonUtility.FromJson<PortInvSave>(json);
			var list = InvList();
			if (data == null || data.entries == null || list == null)
			{
				return;
			}
			list.Clear();
			int restored = 0;
			foreach (var e in data.entries)
			{
				if (e == null || string.IsNullOrEmpty(e.id))
				{
					continue;
				}
				var inst = CreateItem(e.id, (ItemRarity)e.rarity, e.amount);
				if (inst == null)
				{
					continue;
				}
				inst.isEquipped = e.equipped;
				list.Add(inst);
				restored++;
			}
			UnityEngine.Debug.Log($"[DelusionInventory] LoadInventory (port): restored {restored}/{data.entries.Count} items");
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInventory] LoadInventory (port) failed: {ex.Message}");
		}
	}

	private void ShowItemTooltip(ItemInstance itemInstance)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedItemRefresh_003Ed__84))]
	private IEnumerator DelayedItemRefresh(ItemInstance itemInt)
	{
		return null;
	}

	public void ScrollDownList()
	{
	}

	public void ScrollUpList()
	{
	}

	public void StartUpgradeSelection(ItemInstance itemInst)
	{
	}

	internal void UpgradeSelect(ItemInstance itemInst)
	{
	}

	public void FinishUpgradeSelection()
	{
	}

	public List<ItemInstance> PossibleUpgradeList(ItemInstance upgradeItem)
	{
		return null;
	}

	private ItemInstance CloneAndUpgradeDummy(ItemInstance oldItem, ItemRarity newRarity)
	{
		return null;
	}

	private ItemInstance CloneAndUpgradeDummy(ItemInstance oldItem, ItemRarity newRarity, bool notEnoughMats)
	{
		return null;
	}

	internal void StartAirshipPartSelection(AirshipUpgradeSystem.AirshipPartSlot slot)
	{
	}

	internal void FinishAirshipPartSelection(ItemInstance itemInst)
	{
	}

	internal void ReturnToAirshipScreen()
	{
	}

	internal void StartAlchemySelection(AlchemySlot alchemySlot)
	{
	}

	internal void FinishAlchemySelection(ItemInstance itemInst)
	{
	}

	public void StartEquipmentSelection(EquippedSlot equipSlot, ActiveInventoryCategory newCategory, SubItemCategory subItemCategory)
	{
	}

	public void FinishEquipmentSelection(ItemInstance itemInst)
	{
	}

	public void ReturnToEquipmentScreen()
	{
	}

	public void ReturnToAlchemyScreen()
	{
	}

	public void ReturnToCraftingScreen()
	{
	}

	private void DisplayEssentials()
	{
	}

	public void StartInventoryDisplay()
	{
	}

	internal void StartCraft()
	{
	}

	internal void StartWeave()
	{
	}

	public void StartShop(List<ItemInstance> itemList, SellCategory[] sellCategories)
	{
	}

	private void SellDisplay()
	{
	}

	private void RefreshSell()
	{
	}

	private void SellDisplayEssentials()
	{
	}

	private void BuyDisplay()
	{
	}

	private void RefreshBuy()
	{
	}

	private void BuyDisplayEssentials()
	{
	}

	private void EnableGrid(GridType newGridType)
	{
	}

	private void SwitchCategoryEssentials()
	{
	}

	private void PopulateBuyList(List<ItemInstance> buyList)
	{
	}

	public void PopulateCraftingList(CraftType craftType)
	{
	}

	private void PopulateInventoryListGeneric(List<ItemInstance> listToUse)
	{
	}

	public void SwitchInventoryCategory(ActiveInventoryCategory newCategory, bool isSelling)
	{
	}

	private bool ItemInSellList(SellCategory sellCat, SellCategory[] sellCatsToCheck)
	{
		return false;
	}

	public void RefreshInventory()
	{
	}

	private void SmallGridCalculate()
	{
	}

	private void LargeGridCalculate()
	{
	}

	private void CalculateCurrentRange(List<ItemInstance> itemList)
	{
	}

	private void FillInventoryDisplay(List<ItemInstance> invList)
	{
	}

	private void ChangeItemCategorySpecific(ActiveInventoryCategory newCategory, SubItemCategory subItemCategory)
	{
	}

	private void RemoveNullItemsFromLists()
	{
	}

	public void SwitchToEquipment()
	{
	}

	public void SwitchToAccessories()
	{
	}

	public void SwitchToUseables()
	{
	}

	public void SwitchToSpells()
	{
	}

	public void SwitchToKeys()
	{
	}

	internal void SwitchToSell()
	{
	}

	internal void SwitchToBuy()
	{
	}

	private int CalculateTotalRows(List<ItemInstance> itemList)
	{
		return 0;
	}

	private int CalculateTotalQuestRows(List<Task> questList)
	{
		return 0;
	}

	private int CalculateRows(int listCount)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CScrollDelay_003Ed__138))]
	public IEnumerator ScrollDelay()
	{
		return null;
	}

	private void CalculatePageScrollbar(List<ItemInstance> itemList)
	{
	}

	public void RefreshScrollButtons()
	{
	}

	public void CalculateExitButton()
	{
	}

	public void StartActiveQuests()
	{
	}

	public void StartCompletedQuests()
	{
	}

	private void QuestScreen()
	{
	}

	public void SwitchQuestsToActive()
	{
	}

	public void SwitchQuestsToComplete()
	{
	}

	private void PopulateQuestList(ActiveQuestCategory questCat, List<Task> questList)
	{
	}

	private void RefreshQuests()
	{
	}

	private void CalculateQuestRange(List<Task> questList)
	{
	}

	private void FillQuestDisplay(List<Task> questList)
	{
	}

	private void CalculateQuestScrollbar(List<Task> questList)
	{
	}

	public int ReturnTotalStackablePrice(int multiple)
	{
		return 0;
	}

	public bool CanAffordStackableAmount()
	{
		return false;
	}

	public void StartBuyItem(ItemInstance itemToBuy)
	{
	}

	public void FinishBuyItem(bool sellingMultiple)
	{
	}

	private int ReturnBargain(int basePrice)
	{
		return 0;
	}

	public void StartSellItem(ItemInstance itemToSell)
	{
	}

	public void FinishSellItem(bool sellingMultiple)
	{
	}

	public void SetBarterValues(List<ItemInstance> expensiveItems, List<ItemInstance> cheapItems, SaveItemList saveItemList)
	{
	}

	private void CaluclateBarterPrices(List<ItemInstance> itemList)
	{
	}

	private void ResetBarterPrices(List<ItemInstance> itemList)
	{
	}

	private void SortBarterPrices(List<ItemInstance> barterList, List<ItemInstance> itemList, ItemInstance.BarterValue barterValue)
	{
	}

	private void AddItemToHotBar(InventoryEntry itemForHotBar)
	{
	}

	public void UseItemFromJournal(ItemInstance itemInst)
	{
	}

	private void ActivateEquipItemConfirm()
	{
	}

	private void ActivateUseItemConfirm()
	{
	}

	public void ConfirmJournalItem()
	{
	}

	private void EquipItemFromJournal(bool switchToEquipment)
	{
	}
}
