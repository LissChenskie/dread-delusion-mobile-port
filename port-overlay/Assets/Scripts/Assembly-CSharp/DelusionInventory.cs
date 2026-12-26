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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
	// UI-отображение (Refresh/Fill/Scroll...) реализовано в DelusionCharPanels (порт batch58+).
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

	internal ItemInstance GetItemFromInv(string itemID, ItemRarity rarity, bool rarityMatters)
	{
		var list = InvList();
		if (list == null) return null;
		foreach (var it in list)
	{
			if (it == null || it.item == null) continue;
			if (!it.item.itemID.Contains(itemID)) continue;
			if (!rarityMatters) return it;
			if (it.rarity == rarity) return it;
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
		else if (list.Count == 0 && UnityEngine.PlayerPrefs.HasKey(PortSaveSlots.Key("PortSaveInventory")))
		{
			LoadInventoryFromPrefs();
		}
		UnityEngine.Debug.Log($"[DelusionInventory] Init (port): {list.Count} items, cap={inventoryItemCap}");
	}

	public override void OnDestroy()
	{
	base.OnDestroy();
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.ScrollDown -= ScrollDownList;
		DelusionInput.Instance.ScrollUp -= ScrollUpList;
	}
	}

	public void CheckInventoryForAchievements()
	{
		var list = InvList();
		if (list == null) return;
		var dm = DelusionManager.Instance;
		foreach (var item in list)
	{
			if (item == null || item.item == null) continue;
			string id = item.item.itemID;
			if (dm == null) continue;
			if (id.Contains("deedManor")) dm.TriggerSteamAchievement("44_THORNWOOD");
			if (id.Contains("deedSepulchre")) dm.TriggerSteamAchievement("45_HOUSE_SEP");
			if (id.Contains("deedFerropolis")) dm.TriggerSteamAchievement("46_HOUSE_FER");
			if (id.Contains("deedAirship")) dm.TriggerSteamAchievement("08_MQ_AIRSHIP");
		}
	}

	public bool CheckItemNull(ItemInstance itemInst)
	{
		if (itemInst == null || itemInst.item == null) return true;
		if (itemInst.item.itemID != null && itemInst.item.itemID.Contains("Null_Item")) return true;
		return string.IsNullOrEmpty(itemInst.item.itemID);
	}

	public void ValidateItemFact(ItemInstance itemInstance)
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null || itemInstance == null || itemInstance.item == null) return;
		save.Facts.SetFact(itemInstance.itemInstanceID, 0);
		ChangeItemFact(itemInstance, true, itemInstance.item.isStackable);
	}

	private void ChangeItemFact(ItemInstance itemInstance, bool isAdding, bool isStackable)
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null || itemInstance == null) return;
		string id = itemInstance.itemInstanceID;
		int amountToSet;
		if (isStackable)
	{
			UnityEngine.Debug.Log("[INVENTORY] setting item fact ~ ID: " + id + " amount: " + itemInstance.amount + " and isStackable");
			amountToSet = itemInstance.amount;
		}
		else if (!isAdding)
	{
			int factAmt;
			bool has = save.Facts.GetFact(id, out factAmt);
			if (!has)
	{
				UnityEngine.Debug.Log("[INVENTORY] setting item fact ~ ID: " + id + " amount: 0 (hard-coded) and NOT Stackable / removing / doesn't have fact");
				amountToSet = 0;
			}
			else
	{
				int v = factAmt - 1;
				if (v < 0) v = 0;
				else if (v > 999999) v = 999999;
				UnityEngine.Debug.Log("[INVENTORY] setting item fact ~ ID: " + id + " amount: " + v + " and NOT Stackable / removing / already has fact");
				amountToSet = v;
			}
		}
		else
	{
			int factAmt;
			bool has = save.Facts.GetFact(id, out factAmt);
			if (!has)
	{
				UnityEngine.Debug.Log("[INVENTORY] setting item fact ~ ID: " + id + " amount: 1 (hard-coded) and NOT Stackable / adding / doesn't have fact");
				amountToSet = 1;
			}
			else
	{
				factAmt++;
				UnityEngine.Debug.Log("[INVENTORY] setting item fact ~ ID: " + id + " amount: " + factAmt + " and NOT Stackable / adding / already has fact");
				amountToSet = factAmt;
			}
		}
		save.Facts.SetFact(id, amountToSet);
		int factAmt2;
		save.Facts.GetFact(id, out factAmt2);
		var note = DelusionNote.Instance;
		if (note != null) note.DebugAndConsole("[ITEM] " + id + " [INV AMT]: " + itemInstance.amount + " [FACT AMT]: " + factAmt2);
	}

	public bool StoreItemFromShop(ItemInstance itemInstance, ItemPopupMode itemPopupMode, int itemAmountOverride)
	{
		if (itemInstance == null || itemInstance.item == null) return false;
		UnityEngine.Debug.Log("[INVENTORY] Storing item from shop. ID: " + itemInstance.item.itemID + " amount: " + itemInstance.amount);
		if (itemInstance.item.itemID.Contains("lockpick"))
	{
			var lcd = LockpickCounterDisplay.instance;
			if (lcd != null) lcd.RevealPickDisplay(3f);
			var ds = DelusionStats.Instance;
			if (ds != null)
	{
				if (ds.CheckIfPicksAreFull(true)) return false;
				ds.IncreaseLockpics(itemAmountOverride > 0 ? itemAmountOverride : 1, true);
			}
			return true;
		}
		var clone = itemInstance.CloneItem();
		if (clone == null) return false;
		clone.amount = itemAmountOverride;
		return StoreItem(clone, itemPopupMode, itemAmountOverride, false);
	}

	public bool StoreItem(ItemInstance itemInstance, ItemPopupMode itemPopupMode, int itemAmountOverride, bool saveAfter = true)
	{
		if (itemInstance == null || !itemInstance.CalculateItemInstance()) return false;
		if (itemAmountOverride <= 0)
	{
			itemAmountOverride = itemInstance.amount;
			if (itemAmountOverride < 1) itemAmountOverride = 1;
			else if (itemAmountOverride > inventoryItemCap) itemAmountOverride = inventoryItemCap;
		}
		itemInstance.amount = itemAmountOverride;
		if (itemInstance.item != null && itemInstance.item.itemID.Contains("journal"))
	{
			var ds0 = DelusionStats.Instance;
			if (ds0 != null && ds0.characterStats != null) ds0.characterStats.playerHasInvJournal = true;
		}
		if (itemInstance.item != null && itemInstance.item.isStackable)
	{
			var list = InvList();
			for (int i = 0; i < list.Count; i++)
	{
				var existing = list[i];
				if (existing == null || existing.item == null) continue;
				if (!existing.item.itemID.Contains(itemInstance.item.itemID)) continue;
				if (existing.item.hasRarity && existing.rarity != itemInstance.rarity) continue;
				if (existing.amount >= inventoryItemCap)
	{
					UnityEngine.Debug.Log("inventoryData.inventoryDataList[i].amount: " + existing.amount + " is more than inventoryItemCap : " + inventoryItemCap);
					var note0 = DelusionNote.Instance;
					var textFiles0 = DelusionTextFiles.Instance;
					if (note0 != null && textFiles0 != null) note0.StartNewNote(null, textFiles0.GetText("NOTE_CANT_STORE"), false);
					return false;
				}
				if (existing.amount + itemAmountOverride > inventoryItemCap)
	{
					UnityEngine.Debug.LogWarning(itemInstance.ReturnItemName() + " was over the item cap limit; some of its amount was trimmed.");
				}
				if (itemPopupMode == ItemPopupMode.ForcePopup)
	{
					ShowItemTooltip(itemInstance);
				}
				else if (itemPopupMode != ItemPopupMode.NoNote)
	{
					var textFiles = DelusionTextFiles.Instance;
					var note = DelusionNote.Instance;
					if (textFiles != null && note != null)
	{
						string text = textFiles.GetText("NOTE_GAINED") + " " + itemInstance.ReturnItemName();
						note.StartNewNote(itemInstance.ReturnItemSprite(), text, true);
					}
				}
				existing.amount += itemAmountOverride;
				ChangeItemFact(existing, true, true);
				var equip = DelusionEquipment.Instance;
				if (equip != null) equip.RefreshEquipment();
				return true;
			}
		}
		AddItem(itemInstance, itemPopupMode);
		ChangeItemFact(itemInstance, true, false);
		var equip2 = DelusionEquipment.Instance;
		if (equip2 != null) equip2.RefreshEquipment();
		CheckInventoryForAchievements();
		var dm = DelusionManager.Instance;
		if (saveAfter && (dm == null || !dm.debugMode))
	{
			var saveInst = DelusionSave.Instance;
			if (saveInst != null) saveInst.Save();
		}
		return true;
	}

	public bool CheckItemMatchesIDAndRarity(ItemInstance itemFromList, ItemInstance newItemToStore)
	{
		if (itemFromList == null || newItemToStore == null || itemFromList.item == null || newItemToStore.item == null) return false;
		if (!itemFromList.item.itemID.Contains(newItemToStore.item.itemID)) return false;
		return !itemFromList.item.hasRarity || itemFromList.rarity == newItemToStore.rarity;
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
		if (list == null) return;
		foreach (var it in list)
	{
			if (it == null) continue;
			it.CalculateItemInstance();
		}
	}

	public ItemInstance CreateItem(string itemID, ItemRarity quality, int amount)
	{
		var db = DelusionItemDatabase.Instance;
		Item proto = new Item();
		Item found = db != null ? db.GetItem(itemID) : null;
		if (found != null)
	{
			proto = found.CloneItemIdentical(found);
			UnityEngine.Debug.Log("newItem = " + proto.itemID);
		}
		else
	{
			UnityEngine.Debug.LogError("Cannot find Item in database: " + itemID);
			return null;
		}
		return new ItemInstance(proto, quality, amount);
	}

	private void AddItem(ItemInstance itemInstance, ItemPopupMode itemPopupMode)
	{
		InvList().Add(itemInstance);
		var save = DelusionSave.Instance;
		bool known = false;
		if (save != null && save.Facts != null) save.Facts.GetFact(itemInstance.itemInstanceID, out known);
		if (!known)
	{
			if (itemPopupMode != ItemPopupMode.NoNote) ShowItemTooltip(itemInstance);
		}
		else if (itemPopupMode != ItemPopupMode.NoNote)
	{
			var textFiles = DelusionTextFiles.Instance;
			var note = DelusionNote.Instance;
			if (textFiles != null && note != null)
	{
				string text = textFiles.GetText("NOTE_ITEM_GAINED") + " " + itemInstance.ReturnItemName();
				note.StartNewNote(itemInstance.ReturnItemSprite(), text, true);
			}
		}
		UnityEngine.Debug.Log("[INVENTORY] Added item to inventory: " + itemInstance.ReturnItemName() + " , rarity: " + itemInstance.rarity);
	}

	public bool RemoveItem(ItemInstance itemInstance, int amountToRemove, bool hasNote)
	{
		var list = InvList();
		if (list == null || itemInstance == null) return false;
		bool removedAny = false;
		for (int i = list.Count - 1; i >= 0; i--)
	{
			if (list[i] != itemInstance) continue;
			if (itemInstance.isEquipped) itemInstance.OnUnequip();
			bool isStackable = itemInstance.item != null && itemInstance.item.isStackable;
			if (!isStackable)
	{
				list.Remove(itemInstance);
			}
			else
	{
				if (itemInstance.ReduceAmount_TrueIfDepleted(amountToRemove, false)) list.Remove(itemInstance);
			}
			ChangeItemFact(itemInstance, false, isStackable);
			UnityEngine.Debug.Log("[INVENTORY] Removed item from inventory: " + itemInstance.ReturnItemName() + " , rarity: " + itemInstance.rarity);
			removedAny = true;
		}
		var equip = DelusionEquipment.Instance;
		if (equip != null) equip.RefreshEquipment();
		if (!hasNote && removedAny)
	{
			var note = DelusionNote.Instance;
			var textFiles = DelusionTextFiles.Instance;
			if (note != null && textFiles != null)
	{
				string text = textFiles.GetText("NOTE_ITEM_REMOVED") + " " + itemInstance.ReturnItemName();
				note.StartNewNote(itemInstance.ReturnItemSprite(), text, true);
			}
		}
		return removedAny;
	}

	public bool DepleteStackableItem(ItemInstance stackable, int amount)
	{
		if (stackable == null || stackable.item == null || !stackable.item.isStackable) return true;
		var list = InvList();
		if (list == null) return true;
		ItemInstance found = null;
		foreach (var it in list)
	{
			if (it != null && it.item != null && it.item.itemID == stackable.item.itemID && it.rarity == stackable.rarity) { found = it; break; }
		}
		if (found == null) return true;
		if (!found.ReduceAmount_TrueIfDepleted(amount)) return true;
		list.Remove(found);
		list.TrimExcess();
		return false;
	}

	public void StoreItemInShop(ItemInstance itemInstance, int amountToAdd)
	{
		if (itemInstance == null) return;
		itemInstance.CalculateItemInstance();
		if (actualShopList == null) actualShopList = new List<ItemInstance>();
		if (itemInstance.item != null && itemInstance.item.isStackable)
	{
			for (int i = 0; i < actualShopList.Count; i++)
	{
				var existing = actualShopList[i];
				if (existing == null || existing.item == null) continue;
				if (!existing.item.itemID.Contains(itemInstance.item.itemID)) continue;
				if (existing.item.hasRarity && existing.rarity != itemInstance.rarity) continue;
				existing.amount += amountToAdd;
				return;
			}
		}
		var clone = itemInstance.CloneItem();
		if (clone == null) return;
		clone.soldToShop = true;
		clone.amount = amountToAdd;
		actualShopList.Add(clone);
	}

	public bool RemoveItemFromShop(ItemInstance itemInstance, int amountToRemove)
	{
		if (actualShopList == null || itemInstance == null || itemInstance.item == null) return false;
		bool removed = false;
		for (int i = actualShopList.Count - 1; i >= 0; i--)
	{
			if (actualShopList[i] != itemInstance) continue;
			removed = true;
			if (!itemInstance.item.isStackable) actualShopList.Remove(itemInstance);
			else DepleteShopStackable(itemInstance, amountToRemove);
		}
		return removed;
	}

	public void DepleteShopStackable(ItemInstance stackable, int amount)
	{
		if (stackable == null || stackable.item == null || !stackable.item.isStackable) return;
		if (!stackable.ReduceAmount_TrueIfDepleted(amount)) return;
		if (actualShopList == null) return;
		actualShopList.Remove(stackable);
		actualShopList.TrimExcess();
	}

	// Порт (batch55): публичный доступ к живому списку для оружейной системы.
	public List<ItemInstance> InvListPublicForWeapons()
	{
		return InvList();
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

		public int slot;

		public bool hasSlot;

		public bool sold;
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
				equipped = it.isEquipped,
				slot = (int)it.equippedSlot,
				hasSlot = true,
				sold = it.soldToShop
			});
		}
		UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveInventory"), UnityEngine.JsonUtility.ToJson(data));
		UnityEngine.PlayerPrefs.Save();
	}

	// Порт: очистка инвентаря в памяти при переключении на другой/пустой слот сохранения.
	public void ResetInventoryForNewSlot()
	{
		var list = InvList();
		if (list != null)
		{
			list.Clear();
		}
	}

	public void LoadInventoryFromPrefs()
	{
		string json = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveInventory"), null);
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
				inst.equippedSlot = e.hasSlot ? (EquippedSlot)e.slot : EquippedSlot.None;
				// в старых сейвах слота нет: такой предмет нужно надеть заново
				inst.isEquipped = e.equipped && inst.equippedSlot != EquippedSlot.None;
				inst.soldToShop = e.sold;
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
		SwitchInventoryCategory(activeInvCat, false);
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.ActivateItem();
		if (infoContextual != null) infoContextual.ShowTooltip(itemInstance);
		StartCoroutine(DelayedItemRefresh(itemInstance));
	}

	[IteratorStateMachine(typeof(_003CDelayedItemRefresh_003Ed__84))]
	private IEnumerator DelayedItemRefresh(ItemInstance itemInt)
	{
		yield return null;
		if (infoContextual != null) infoContextual.ShowTooltip(itemInt);
	}

	// Порт (batch54): отображение — слоты сцены наполняем ItemInstance'ами, скролл по страницам слотов.
	private GameObject[] ActiveSlots()
	{
		return gridType == GridType.smallGrid && smallGridDisplaySlots != null && smallGridDisplaySlots.Length > 0
			? smallGridDisplaySlots
			: inventoryDisplaySlots;
	}

	private int SlotCount()
	{
		var slots = ActiveSlots();
		return slots != null ? slots.Length : 0;
	}

	public void ScrollDownList()
	{
		if (!scrollDownPossible)
		{
			return;
		}
		currentTopRow += SlotCount() > 0 ? SlotCount() : 12;
		FillInventoryDisplay(currentlyShownItemsList);
		RefreshScrollButtons();
	}

	public void ScrollUpList()
	{
		if (!scrollUpPossible)
		{
			return;
		}
		currentTopRow -= SlotCount() > 0 ? SlotCount() : 12;
		if (currentTopRow < 0)
		{
			currentTopRow = 0;
		}
		FillInventoryDisplay(currentlyShownItemsList);
		RefreshScrollButtons();
	}

	// Порт (batch62): выбор апгрейда (дубликаты следующего тира редкости), алхимии и экипировки.
	private bool HasUpgradeMats(ItemUpgradeMats mats)
	{
		if (mats == null || mats.noItem || string.IsNullOrEmpty(mats.itemID))
		{
			return false;
		}
		var owned = GetItemFromInventory(mats.itemID, mats.rarity);
		return owned != null && owned.amount >= mats.amount;
	}

	private void ConsumeUpgradeMats(ItemUpgradeMats mats)
	{
		if (mats == null || mats.noItem)
		{
			return;
		}
		RemoveItemByID(mats.itemID, mats.rarity, true, mats.amount, false);
	}

	public void StartUpgradeSelection(ItemInstance itemInst)
	{
		itemToUpgrade = itemInst;
		UnityEngine.Debug.Log("[[1]START UPGRADE SELECTION.");
		activeSelectionMode = SelectionMode.UpgradeSelect;
		if (invCategoryTabsParent != null) invCategoryTabsParent.SetActive(false);
		if (inventoryGridOfTwelve != null) inventoryGridOfTwelve.SetActive(false);
		if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(false);
		if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(true);
		gridType = GridType.smallGrid;
		PopulateCraftingList((CraftType)1);
		PopulateInventoryListGeneric(PossibleUpgradeList(itemToUpgrade));
		var es = UnityEngine.EventSystems.EventSystem.current;
		if (es != null) es.SetSelectedGameObject(firstSelectedSmallGrid);
	}

	internal void UpgradeSelect(ItemInstance itemInst)
	{
		UnityEngine.Debug.Log("UPGRADE SELECT");
		tempUpgradedItem = itemInst;
		var menu = DelusionMenu.Instance;
		if (menu != null)
	{
			var panel = menu.GetComponent<ConfirmPanel_Upgrade>();
			if (panel == null) panel = new ConfirmPanel_Upgrade();
			menu.ActivateConfirmScreen(panel, false);
		}
	}

	public void FinishUpgradeSelection()
	{
		var wpn = DelusionPlayerWeapons.Instance;
		if (wpn != null) wpn.InstantHolster();
		if (tempUpgradedItem == null || itemToUpgrade == null) return;
		var matsNeeded = tempUpgradedItem.ReturnUpgradeMatsNeeded();
		if (matsNeeded == null) return;
		if (matsNeeded.noItem)
	{
			UnityEngine.Debug.Log("[NULL ITEM]");
			return;
		}
		var list = InvList();
		if (list != null)
	{
			for (int i = list.Count - 1; i >= 0; i--)
	{
				var entry = list[i];
				if (entry == null || entry.item == null) continue;
				if (!entry.item.itemID.Contains(matsNeeded.itemID)) continue;
				if (entry.rarity != matsNeeded.rarity) continue;
				if (entry.amount < matsNeeded.amount) continue;
				RemoveItem(entry, matsNeeded.amount, false);
			}
		}
		itemToUpgrade.rarity = tempUpgradedItem.rarity;
		var dm = DelusionManager.Instance;
		if (dm != null) dm.CheckUpgradeIsAchievement(itemToUpgrade);
		if (itemToUpgrade.isEquipped)
	{
			itemToUpgrade.OnUnequip();
			itemToUpgrade.OnEquip();
		}
		if (invCategoryTabsParent != null) invCategoryTabsParent.SetActive(true);
		ShowItemTooltip(itemToUpgrade);
		var equip = DelusionEquipment.Instance;
		if (equip != null) equip.RefreshEquipment();
	}

	public List<ItemInstance> PossibleUpgradeList(ItemInstance upgradeItem)
	{
		UnityEngine.Debug.Log("[[5]POSSIBLE UPGRADE LIST:]");
		var result = new List<ItemInstance>();
		if (upgradeItem == null || upgradeItem.item == null || !upgradeItem.item.hasRarity) return result;
		var upgrades = upgradeItem.CalculatePossibleUpgrades();
		if (upgrades == null) return result;
		if (upgrades.commonPossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Common;
			result.Add(c);
		}
		else if (upgrades.commonPossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Common, true));
		if (upgrades.finePossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Fine;
			result.Add(c);
		}
		else if (upgrades.finePossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Fine, true));
		if (upgrades.emberianPossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Emberian;
			result.Add(c);
		}
		else if (upgrades.emberianPossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Emberian, true));
		if (upgrades.shroomPossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Shroomweave;
			result.Add(c);
		}
		else if (upgrades.shroomPossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Shroomweave, true));
		if (upgrades.clockPossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Clockwork;
			result.Add(c);
		}
		else if (upgrades.clockPossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Clockwork, true));
		if (upgrades.voidPossible == CraftPossible.Possible)
	{
			var c = upgradeItem.CloneItem();
			c.rarity = ItemRarity.Void;
			result.Add(c);
		}
		else if (upgrades.voidPossible == CraftPossible.NotEnoughMats) result.Add(CloneAndUpgradeDummy(upgradeItem, ItemRarity.Void, true));
		UnityEngine.Debug.Log("[[5]POSSIBLE UPGRADE LIST LENGTH:]" + result.Count);
		return result;
	}

	private ItemInstance CloneAndUpgradeDummy(ItemInstance oldItem, ItemRarity newRarity)
	{
		return CloneAndUpgradeDummy(oldItem, newRarity, false);
	}

	private ItemInstance CloneAndUpgradeDummy(ItemInstance oldItem, ItemRarity newRarity, bool notEnoughMats)
	{
		if (oldItem == null) return null;
		var clone = oldItem.CloneItem();
		UnityEngine.Debug.Log("Item upgrade possible, but not enough mats.");
		if (clone == null) return null;
		clone.rarity = newRarity;
		clone.notEnoughUpgradeMats = notEnoughMats;
		return clone;
	}

	internal void StartAirshipPartSelection(AirshipUpgradeSystem.AirshipPartSlot slot)
	{
	activeSelectionMode = SelectionMode.AirshipEquipSelect;
	airshipSlotToFill = slot;
	invCategoryTabsParent.SetActive(false);
	currentTopRow = 1;
	inventoryGridOfTwelve.SetActive(false);
	inventoryGridOfThree.SetActive(false);
	inventoryGridOfTwelve.SetActive(true);
	gridType = GridType.largeGrid;
	if (slot == AirshipUpgradeSystem.AirshipPartSlot.Hull)
	{
		ChangeItemCategorySpecific(ActiveInventoryCategory.airshipParts, SubItemCategory.Hull);
	}
	else if (slot == AirshipUpgradeSystem.AirshipPartSlot.Sails)
	{
		ChangeItemCategorySpecific(ActiveInventoryCategory.airshipParts, SubItemCategory.Sails);
	}
	else if (slot == AirshipUpgradeSystem.AirshipPartSlot.Cabin)
	{
		ChangeItemCategorySpecific(ActiveInventoryCategory.airshipParts, SubItemCategory.Cabin);
	}
	DelusionCharPanels.Instance.ActivateEquipmentSelect();
	RefreshInventory();
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(firstSelected);
	}

	internal void FinishAirshipPartSelection(ItemInstance itemInst)
	{
		if (itemInst != null)
		{
			itemInst.OnEquip();
			SaveInventoryToPrefs();
		}
		ReturnToAirshipScreen();
	}

	internal void ReturnToAirshipScreen()
	{
		activeSelectionMode = SelectionMode.AirshipRoot;
		RefreshInventory();
	}

	internal void StartAlchemySelection(AlchemySlot alchemySlot)
	{
		alchemySlotToFill = alchemySlot;
		activeSelectionMode = SelectionMode.AlchemySelect;
		var ingredients = new List<ItemInstance>();
		var list = InvList();
		if (list != null)
		{
			foreach (var it in list)
			{
				if (it != null && it.item != null && it.item.isAlchemyIngredient)
				{
					ingredients.Add(it);
				}
			}
		}
		PopulateInventoryListGeneric(ingredients);
		RefreshInventory();
		UnityEngine.Debug.Log($"[DelusionInventory] StartAlchemySelection slot={alchemySlot} ingredients={ingredients.Count}");
	}

	internal void FinishAlchemySelection(ItemInstance itemInst)
	{
		var alchemy = DelusionAlchemy.Instance;
		if (alchemy != null)
		{
			alchemy.SelectAlchemyItem(itemInst, alchemySlotToFill);
		}
		activeSelectionMode = SelectionMode.AlchemyRoot;
		RefreshInventory();
	}

	public void StartEquipmentSelection(EquippedSlot equipSlot, ActiveInventoryCategory newCategory, SubItemCategory subItemCategory)
	{
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.equipSlot);
	activeSelectionMode = SelectionMode.EquipmentSelect;
	equipmentSlotToFill = equipSlot;
	invCategoryTabsParent.SetActive(false);
	currentTopRow = 1;
	inventoryGridOfTwelve.SetActive(false);
	inventoryGridOfThree.SetActive(false);
	inventoryGridOfTwelve.SetActive(true);
	gridType = GridType.largeGrid;
	ChangeItemCategorySpecific(newCategory, subItemCategory);
	DelusionCharPanels.Instance.ActivateEquipmentSelect();
	RefreshInventory();
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(firstSelected);
	}

	public void FinishEquipmentSelection(ItemInstance itemInst)
	{
		if (itemInst == null)
		{
			return;
		}
		// Batch70: каноническая экипировка через DelusionEquipment (стат-моды, кнопки, баффы предметов).
		var equipment = DelusionEquipment.Instance;
		if (equipment != null)
		{
			equipment.EquipItem(itemInst, equipmentSlotToFill);
			ReturnToEquipmentScreen();
			return;
		}
		var list = InvList();
		if (list != null)
		{
			foreach (var other in list)
			{
				if (other != null && other.isEquipped && other.equippedSlot == equipmentSlotToFill && !ReferenceEquals(other, itemInst))
				{
					other.OnUnequip();
				}
			}
		}
		itemInst.equippedSlot = equipmentSlotToFill;
		itemInst.OnEquip();
		SaveInventoryToPrefs();
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.RestartStates("equip");
		}
		ReturnToEquipmentScreen();
	}

	public void ReturnToEquipmentScreen()
	{
		activeSelectionMode = SelectionMode.defaultInventory;
		RefreshInventory();
	}

	public void ReturnToAlchemyScreen()
	{
		activeSelectionMode = SelectionMode.AlchemyRoot;
		var alchemy = DelusionAlchemy.Instance;
		if (alchemy != null)
		{
			alchemy.StartAlchemy();
		}
		RefreshInventory();
	}

	public void ReturnToCraftingScreen()
	{
		activeSelectionMode = SelectionMode.CraftingRoot;
		RefreshInventory();
	}

	private void DisplayEssentials()
	{
	if (invCategoryTabsParent != null) invCategoryTabsParent.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null && panels.itemPanel != null) panels.itemPanel.SetActive(true);
	}

	public void StartInventoryDisplay()
	{
	inventoryGridOfTwelve.SetActive(false);
	activeSelectionMode = SelectionMode.defaultInventory;
	inventoryGridOfThree.SetActive(false);
	inventoryGridOfTwelve.SetActive(true);
	gridType = GridType.largeGrid;
	invCategoryTabsParent.SetActive(true);
	DelusionCharPanels.Instance.itemPanel.SetActive(true);
	SwitchInventoryCategory(activeInvCat, false);
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(firstSelected);
	}

	internal void StartCraft()
	{
	inventoryGridOfTwelve.SetActive(false);
	lastUsedCraftMode = CraftType.Craft;
	inventoryGridOfThree.SetActive(false);
	inventoryGridOfTwelve.SetActive(true);
	gridType = GridType.largeGrid;
	invCategoryTabsParent.SetActive(true);
	DelusionCharPanels.Instance.itemPanel.SetActive(true);
	activeSelectionMode = SelectionMode.CraftingRoot;
	PopulateCraftingList(CraftType.Craft);
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(firstSelected);
	}

	internal void StartWeave()
	{
	inventoryGridOfTwelve.SetActive(false);
	lastUsedCraftMode = CraftType.Weave;
	inventoryGridOfThree.SetActive(false);
	inventoryGridOfTwelve.SetActive(true);
	gridType = GridType.largeGrid;
	invCategoryTabsParent.SetActive(true);
	DelusionCharPanels.Instance.itemPanel.SetActive(true);
	activeSelectionMode = SelectionMode.CraftingRoot;
	PopulateCraftingList(CraftType.Weave);
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(firstSelected);
	}

	public void StartShop(List<ItemInstance> itemList, SellCategory[] sellCategories)
	{
	foreach (var it in itemList) it.CalculateItemInstance();
	activeSellCategories = sellCategories;
	actualShopList = itemList;
	duplicateShopList.Clear();
	CaluclateBarterPrices(itemList);
	duplicateShopList.AddRange(itemList);
	currentTopRow = 1;
	BuyDisplayEssentials();
	}

	private void SellDisplay()
	{
		activeSelectionMode = SelectionMode.Sell;
		var sellable = new List<ItemInstance>();
		var list = InvList();
		if (list != null)
		{
			foreach (var it in list)
			{
				if (it != null && it.item != null && it.item.isSellable && !it.isEquipped)
				{
					if (activeSellCategories == null || activeSellCategories.Length == 0 || Array.IndexOf(activeSellCategories, it.item.sellCategory) >= 0)
					{
						sellable.Add(it);
					}
				}
			}
		}
		currentlyShownItemsList = sellable;
		currentTopRow = 0;
		RefreshSell();
	}

	private void RefreshSell()
	{
		FillInventoryDisplay(currentlyShownItemsList);
		RefreshScrollButtons();
	}

	private void SellDisplayEssentials()
	{
	if (inventoryGridOfTwelve != null) inventoryGridOfTwelve.SetActive(false);
	if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(false);
	if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(true);
	gridType = GridType.smallGrid;
	DisplayEssentials();
	activeSelectionMode = SelectionMode.Sell;
	SwitchInventoryCategory(activeInvCat, true);
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(firstSelectedSmallGrid);
	if (coinsPanel != null) coinsPanel.SetActive(true);
	}

	private void BuyDisplay()
	{
		activeSelectionMode = SelectionMode.Buy;
		PopulateBuyList(actualShopList);
		RefreshBuy();
	}

	private void RefreshBuy()
	{
		FillInventoryDisplay(currentlyShownItemsList);
		RefreshScrollButtons();
	}

	private void BuyDisplayEssentials()
	{
	if (inventoryGridOfTwelve != null) inventoryGridOfTwelve.SetActive(false);
	if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(false);
	if (inventoryGridOfThree != null) inventoryGridOfThree.SetActive(true);
	gridType = GridType.smallGrid;
	DisplayEssentials();
	activeSelectionMode = SelectionMode.Buy;
	SwitchCategoryEssentials();
	if (categoryItemList == null) categoryItemList = new List<ItemInstance>();
	categoryItemList.Clear();
	if (duplicateShopList != null) categoryItemList.AddRange(duplicateShopList);
	categoryItemList.Sort();
	currentlyUsedList = categoryItemList;
	RefreshInventory();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(firstSelectedSmallGrid);
	if (coinsPanel != null) coinsPanel.SetActive(true);
	}

	private void EnableGrid(GridType newGridType)
	{
		gridType = newGridType;
		if (inventoryGridOfTwelve != null)
		{
			inventoryGridOfTwelve.SetActive(newGridType == GridType.largeGrid);
		}
		if (inventoryGridOfThree != null)
		{
			inventoryGridOfThree.SetActive(newGridType == GridType.smallGrid);
		}
		if (newGridType == GridType.smallGrid)
		{
			SmallGridCalculate();
		}
		else
		{
			LargeGridCalculate();
		}
	}

	private void SwitchCategoryEssentials()
	{
		currentTopRow = 0;
		RefreshScrollButtons();
		CalculateExitButton();
	}

	private void PopulateBuyList(List<ItemInstance> buyList)
	{
		currentlyShownItemsList = buyList != null ? new List<ItemInstance>(buyList) : new List<ItemInstance>();
		currentTopRow = 0;
	}

	public void PopulateCraftingList(CraftType craftType)
	{
		lastUsedCraftMode = craftType;
		var result = new List<ItemInstance>();
		var list = InvList();
		if (list != null)
		{
			foreach (var it in list)
			{
				if (it != null && it.item != null && it.CalculateCraftType() == craftType && it.CheckIfAnyUpgradesPossible())
				{
					result.Add(it);
				}
			}
		}
		PopulateInventoryListGeneric(result);
		RefreshInventory();
		UnityEngine.Debug.Log($"[DelusionInventory] PopulateCraftingList {craftType}: {result.Count} upgradeable");
	}

	private void PopulateInventoryListGeneric(List<ItemInstance> listToUse)
	{
		currentlyShownItemsList = listToUse != null ? new List<ItemInstance>(listToUse) : new List<ItemInstance>();
		currentlyShownItemsList.RemoveAll(it => it == null || it.item == null || it.amount <= 0);
		currentTopRow = 0;
	}

	private List<ItemInstance> GetCategoryList(ActiveInventoryCategory category)
	{
		var result = new List<ItemInstance>();
		var list = InvList();
		if (list == null)
		{
			return result;
		}
		ItemCategory wanted;
		switch (category)
		{
			case ActiveInventoryCategory.accessories: wanted = ItemCategory.ACCESSORY; break;
			case ActiveInventoryCategory.useables: wanted = ItemCategory.USEABLE; break;
			case ActiveInventoryCategory.spells: wanted = ItemCategory.SPELL; break;
			case ActiveInventoryCategory.key: wanted = ItemCategory.KEY; break;
			case ActiveInventoryCategory.airshipParts: wanted = ItemCategory.AIRSHIP; break;
			default: wanted = ItemCategory.EQUIPMENT; break;
		}
		foreach (var it in list)
		{
			if (it != null && it.item != null && it.item.itemCategory == wanted)
			{
				result.Add(it);
			}
		}
		return result;
	}

	public void SwitchInventoryCategory(ActiveInventoryCategory newCategory, bool isSelling)
	{
		activeInvCat = newCategory;
		if (isSelling)
		{
			SellDisplay();
			return;
		}
		PopulateInventoryListGeneric(GetCategoryList(newCategory));
		SwitchCategoryEssentials();
		RefreshInventory();
	}

	private bool ItemInSellList(SellCategory sellCat, SellCategory[] sellCatsToCheck)
	{
	if (sellCatsToCheck != null && sellCatsToCheck.Length >= 1)
	{
		for (int i = 0; i < sellCatsToCheck.Length; i++)
		{
			if (sellCatsToCheck[i] == sellCat)
			{
				UnityEngine.Debug.Log("[SELL] Sell Category Match: " + sellCat.ToString() + " and " + sellCatsToCheck[i].ToString());
				return true;
			}
		}
	}
	return false;
	}

	public void RefreshInventory()
	{
		FillInventoryDisplay(currentlyShownItemsList);
		RefreshScrollButtons();
		CalculateExitButton();
		if (firstSelected != null)
		{
			firstSelected.SetActive(true);
		}
	}

	private void SmallGridCalculate()
	{
		inventoryColumns = 3;
		inventoryRows = 4;
		numberOfRows = CalculateRows(currentlyShownItemsList != null ? currentlyShownItemsList.Count : 0);
	}

	private void LargeGridCalculate()
	{
		inventoryColumns = 4;
		inventoryRows = 3;
		numberOfRows = CalculateRows(currentlyShownItemsList != null ? currentlyShownItemsList.Count : 0);
	}

	private void CalculateCurrentRange(List<ItemInstance> itemList)
	{
		currentlyShownItemsList = itemList;
	}

	private void FillInventoryDisplay(List<ItemInstance> invList)
	{
		var slots = ActiveSlots();
		if (slots == null || slots.Length == 0)
		{
			UnityEngine.Debug.LogWarning("[DelusionInventory] FillInventoryDisplay (port): no display slots assigned in scene");
			return;
		}
		int count = invList != null ? invList.Count : 0;
		for (int i = 0; i < slots.Length; i++)
		{
			var slotGo = slots[i];
			if (slotGo == null)
			{
				continue;
			}
			var slotBase = slotGo.GetComponentInChildren<SlotBase>(true);
			if (slotBase == null)
			{
				slotBase = slotGo.GetComponent<SlotBase>();
			}
			int itemIndex = currentTopRow + i;
			ItemInstance item = invList != null && itemIndex >= 0 && itemIndex < count ? invList[itemIndex] : null;
			slotGo.SetActive(item != null);
			if (slotBase != null)
			{
				slotBase.itemInst = item;
				slotBase.ItemSlotInteractible(item != null);
			}
		}
	}

	private void ChangeItemCategorySpecific(ActiveInventoryCategory newCategory, SubItemCategory subItemCategory)
	{
	SwitchInventoryCategory(newCategory, false);
	foreach (var itemInst in categoryItemList)
	{
		bool include = true;
		if (activeSelectionMode == SelectionMode.EquipmentSelect)
		{
			if (itemInst.item.itemCategory == ItemCategory.USEABLE && !itemInst.item.usableEquip) include = false;
		}
		if (activeSelectionMode == SelectionMode.AlchemySelect)
		{
			if (!itemInst.item.isAlchemyIngredient) include = false;
		}
		if (include && itemInst.item.subItemCategory == subItemCategory)
		{
			subCategoryItemList.Add(itemInst);
		}
	}
	currentlyUsedList = subCategoryItemList;
	}

	private void RemoveNullItemsFromLists()
	{
		var list = InvList();
		if (list != null)
		{
			list.RemoveAll(it => it == null || it.item == null || it.amount <= 0);
		}
		if (currentlyShownItemsList != null)
		{
			currentlyShownItemsList.RemoveAll(it => it == null || it.item == null || it.amount <= 0);
		}
	}

	public void SwitchToEquipment()
	{
		SwitchInventoryCategory(ActiveInventoryCategory.equipment, false);
	}

	public void SwitchToAccessories()
	{
		SwitchInventoryCategory(ActiveInventoryCategory.accessories, false);
	}

	public void SwitchToUseables()
	{
		SwitchInventoryCategory(ActiveInventoryCategory.useables, false);
	}

	public void SwitchToSpells()
	{
		SwitchInventoryCategory(ActiveInventoryCategory.spells, false);
	}

	public void SwitchToKeys()
	{
		SwitchInventoryCategory(ActiveInventoryCategory.key, false);
	}

	internal void SwitchToSell()
	{
		SellDisplay();
	}

	internal void SwitchToBuy()
	{
		BuyDisplay();
	}

	private int CalculateTotalRows(List<ItemInstance> itemList)
	{
		return CalculateRows(itemList != null ? itemList.Count : 0);
	}

	private int CalculateTotalQuestRows(List<Task> questList)
	{
		return CalculateRows(questList != null ? questList.Count : 0);
	}

	private int CalculateRows(int listCount)
	{
		int cols = inventoryColumns > 0 ? inventoryColumns : 4;
		return listCount <= 0 ? 0 : (listCount + cols - 1) / cols;
	}

	[IteratorStateMachine(typeof(_003CScrollDelay_003Ed__138))]
	public IEnumerator ScrollDelay()
	{
	scrollUpPossible = true;
	yield return new UnityEngine.WaitForSecondsRealtime(0.3f);
	scrollUpPossible = false;
	}

	private void CalculatePageScrollbar(List<ItemInstance> itemList)
	{
	if (itemList == null || inventoryColumns == 0) return;
	numberOfRows = (int)System.Math.Round(itemList.Count / (double)inventoryColumns);
	scrollUpPossible = numberOfRows >= inventoryRows;
	scrollDownPossible = numberOfRows >= inventoryRows;
	if (currentTopRow <= 1) scrollUpPossible = false;
	numberOfRows = (int)System.Math.Round(itemList.Count / (double)inventoryColumns);
	if (currentTopRow - 1 + inventoryRows >= numberOfRows) scrollDownPossible = false;
	if (scrollDown != null) scrollDown.interactable = scrollDownPossible;
	if (scrollUp != null) scrollUp.interactable = scrollUpPossible;
	}

	public void RefreshScrollButtons()
	{
		int shown = currentlyShownItemsList != null ? currentlyShownItemsList.Count : 0;
		scrollUpPossible = currentTopRow > 0;
		scrollDownPossible = currentTopRow + SlotCount() < shown;
		if (scrollUp != null)
		{
			scrollUp.interactable = scrollUpPossible;
		}
		if (scrollDown != null)
		{
			scrollDown.interactable = scrollDownPossible;
		}
		if (scrollBarObject != null)
		{
			scrollBarObject.SetActive(shown > SlotCount() && SlotCount() > 0);
		}
	}

	public void CalculateExitButton()
	{
		if (noItemCancelBtn != null)
		{
			bool empty = currentlyShownItemsList == null || currentlyShownItemsList.Count == 0;
			noItemCancelBtn.SetActive(empty);
		}
	}

	private List<Task> BuildQuestListFromPersistent(bool completed)
	{
		var result = new List<Task>();
		var tasks = DelusionTasks.Instance;
		var tf = DelusionTextFiles.Instance;
		if (tasks == null || tf == null)
		{
			return result;
		}
		var data = tasks.GetPersistentTaskData();
		if (data == null || data.list == null)
		{
			return result;
		}
		foreach (var entry in data.list)
		{
			bool isComplete = entry.stage >= 9999;
			if (isComplete != completed)
			{
				continue;
			}
			var table = tf.ReturnTask(entry.id);
			if (table == null)
			{
				continue;
			}
			var clone = table.CloneTask();
			if (isComplete)
			{
				clone.isComplete = true;
			}
			else
			{
				clone.activeStage = tasks.GetStage(clone, entry.stage);
			}
			result.Add(clone);
		}
		result.Sort((a, b) => a.sortNum.CompareTo(b.sortNum));
		return result;
	}

	public void StartActiveQuests()
	{
	activeQuestCat = ActiveQuestCategory.active;
	QuestScreen();
	}

	public void StartCompletedQuests()
	{
		activeQuestCat = ActiveQuestCategory.completed;
		PopulateQuestList(activeQuestCat, BuildQuestListFromPersistent(true));
		QuestScreen();
	}

	private void QuestScreen()
	{
		RefreshQuests();
		UnityEngine.Debug.Log($"[DelusionInventory] QuestScreen (port): cat={activeQuestCat} count={(currentlyShownQuestsList != null ? currentlyShownQuestsList.Count : 0)}");
	}

	public void SwitchQuestsToActive()
	{
		StartActiveQuests();
	}

	public void SwitchQuestsToComplete()
	{
		StartCompletedQuests();
	}

	private void PopulateQuestList(ActiveQuestCategory questCat, List<Task> questList)
	{
		activeQuestCat = questCat;
		currentlyShownQuestsList = questList != null ? new List<Task>(questList) : new List<Task>();
		currentTopRow = 0;
	}

	private void RefreshQuests()
	{
		FillQuestDisplay(currentlyShownQuestsList);
		CalculateQuestScrollbar(currentlyShownQuestsList);
	}

	private void CalculateQuestRange(List<Task> questList)
	{
		currentlyShownQuestsList = questList;
	}

	private void FillQuestDisplay(List<Task> questList)
	{
		var slots = ActiveSlots();
		if (slots == null || slots.Length == 0)
		{
			UnityEngine.Debug.LogWarning("[DelusionInventory] FillQuestDisplay (port): no display slots assigned");
			return;
		}
		int count = questList != null ? questList.Count : 0;
		for (int i = 0; i < slots.Length; i++)
		{
			var slotGo = slots[i];
			if (slotGo == null)
			{
				continue;
			}
			var slotBase = slotGo.GetComponentInChildren<SlotBase>(true);
			int idx = currentTopRow + i;
			Task task = questList != null && idx >= 0 && idx < count ? questList[idx] : null;
			slotGo.SetActive(task != null);
			if (slotBase != null)
			{
				slotBase.SetQuest(task);
				slotBase.ItemSlotInteractible(task != null);
			}
		}
	}

	private void CalculateQuestScrollbar(List<Task> questList)
	{
	if (questList == null || inventoryColumns == 0) return;
	numberOfRows = (int)System.Math.Round(questList.Count / (double)inventoryColumns);
	scrollUpPossible = numberOfRows >= inventoryRows;
	scrollDownPossible = numberOfRows >= inventoryRows;
	if (currentTopRow <= 1) scrollUpPossible = false;
	numberOfRows = (int)System.Math.Round(questList.Count / (double)inventoryColumns);
	if (currentTopRow - 1 + inventoryRows >= numberOfRows) scrollDownPossible = false;
	if (scrollDown != null) scrollDown.interactable = scrollDownPossible;
	if (scrollUp != null) scrollUp.interactable = scrollUpPossible;
	}

	public int ReturnTotalStackablePrice(int multiple)
	{
		tradeAmount = multiple;
		multipleTradePrice = multiple * currentPrice;
		return multipleTradePrice;
	}

	private int CurrentShopPrice(ItemInstance item)
	{
		if (item == null)
		{
			return 0;
		}
		var ds = DelusionStats.Instance;
		int basePrice = item.ReturnItemBuyValue();
		if (activeSelectionMode == SelectionMode.Sell)
		{
			return ds != null ? ds.CalculateSellPrice(basePrice, item.barterValue) : basePrice / 2;
		}
		return ds != null ? ds.CalculateBuyPrice(basePrice, item.barterValue) : basePrice;
	}

	private bool PlayerCanAfford(int price)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			return ds.characterStats.coin >= price;
		}
		var save = DelusionSave.Instance;
		int coin = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("coin", out coin);
		}
		return coin >= price;
	}

	private void PayCoin(int price)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			ds.ChangeCoin(-price, false, false);
		}
	}

	private void EarnCoin(int price)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			ds.ChangeCoin(price, false, true);
		}
		else
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				int coin;
				save.Facts.GetFact("coin", out coin);
				save.Facts.SetFact("coin", coin + price);
			}
		}
	}

	public bool CanAffordStackableAmount()
	{
		var ds = DelusionStats.Instance;
		if (ds == null) return false;
		return !ds.CheckEnoughCoin(multipleTradePrice);
	}

	public void StartBuyItem(ItemInstance itemToBuy)
	{
		isSellingStackables = false;
		itemToTrade = itemToBuy;
		var ds = DelusionStats.Instance;
		currentPrice = ds != null && itemToBuy != null ? ds.CalculateBuyPrice(itemToBuy.ReturnItemBuyValue(), itemToBuy.barterValue) : 0;
		if (itemToBuy != null && itemToBuy.item != null && itemToBuy.item.itemID.Contains("lockpick"))
	{
			if (ds != null && ds.CheckIfPicksAreFull(true)) return;
		}
		if (ds != null && !ds.CheckEnoughCoin(currentPrice))
	{
			var note = DelusionNote.Instance;
			var db = DelusionItemDatabase.Instance;
			var tf = DelusionTextFiles.Instance;
			if (note != null && db != null && tf != null) note.StartNewNote(db.ReturnSprite("EmblemCoins"), tf.GetText("NOTE_NO_COIN"), false);
			return;
		}
		var menu = DelusionMenu.Instance;
		if (itemToBuy != null && itemToBuy.item != null && itemToBuy.item.isStackable && itemToBuy.amount > 1)
	{
			if (itemToBuy.item.itemID.Contains("lockpick"))
	{
				int missing = 1;
				if (ds != null && ds.characterStats != null) missing = ds.characterStats.maxPicks - ds.characterStats.picks;
				maxStackableAmt = itemToBuy.amount < 1 ? 1 : (itemToBuy.amount <= missing ? itemToBuy.amount : missing);
			}
			else maxStackableAmt = itemToBuy.amount;
			if (menu != null)
	{
				var panel = menu.GetComponent<ConfirmPanel_BuyStackable>();
				if (panel == null) panel = new ConfirmPanel_BuyStackable();
				menu.ActivateConfirmScreen(panel, true);
			}
			return;
		}
		if (menu != null)
	{
			var panel = menu.GetComponent<ConfirmPanel_Buy>();
			if (panel == null) panel = new ConfirmPanel_Buy();
			menu.ActivateConfirmScreen(panel, false);
		}
	}

	public void FinishBuyItem(bool sellingMultiple)
	{
		if (itemToTrade == null)
	{
			UnityEngine.Debug.LogError("Item to buy is NULL");
			return;
		}
		if (!sellingMultiple) tradeAmount = 1;
		bool stored = StoreItemFromShop(itemToTrade, ItemPopupMode.ForceNote, tradeAmount);
		if (stored)
	{
			int price = ReturnBargain(sellingMultiple ? multipleTradePrice : currentPrice);
			var ds = DelusionStats.Instance;
			if (ds != null) ds.ChangeCoin(-price, false, true);
			if (actualShopList != null)
	{
				for (int i = actualShopList.Count - 1; i >= 0; i--)
	{
					if (actualShopList[i] != itemToTrade) continue;
					if (itemToTrade.item != null && !itemToTrade.item.isStackable) actualShopList.Remove(itemToTrade);
					else DepleteShopStackable(itemToTrade, tradeAmount);
				}
			}
		}
		if (shopSaveItemList != null) shopSaveItemList.listChanged = true;
		if (duplicateShopList != null)
	{
			duplicateShopList.Clear();
			if (actualShopList != null) duplicateShopList.AddRange(actualShopList);
		}
		BuyDisplayEssentials();
	}

	private int ReturnBargain(int basePrice)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs == null || !buffs.CheckItemBuffs("guildMask")) return basePrice;
		if (basePrice < 2)
	{
			UnityEngine.Debug.Log("Can't get bargain; item only costs 1 coin.");
			return basePrice;
		}
		// Порог [0x181DAFD44] не разрешён; принят 0.3f (скидка по логу — тоже 0.3f).
		if (UnityEngine.Random.value >= 0.33f) return basePrice;
		float discountRemoved = basePrice * 0.3f;
		UnityEngine.Debug.Log("discountRemoved = basePrice * 0.3f:" + discountRemoved);
		int discountInt = (int)discountRemoved;
		if (discountInt < 1) discountInt = 1;
		else if (discountInt > 999) discountInt = 999;
		UnityEngine.Debug.Log("discountInt = " + discountInt);
		int result = basePrice - discountInt;
		if (result < 1) result = 1;
		else if (result > 999) result = 999;
		var tf = DelusionTextFiles.Instance;
		var db = DelusionItemDatabase.Instance;
		var note = DelusionNote.Instance;
		if (tf != null && db != null && note != null) note.StartNewNote(db.ReturnSprite("IconCoins"), discountInt + " " + tf.GetText("NOTE_BARGAIN"), true);
		return result;
	}

	public void StartSellItem(ItemInstance itemToSell)
	{
		isSellingStackables = true;
		itemToTrade = itemToSell;
		if (itemToSell != null && itemToSell.item != null) UnityEngine.Debug.Log("Selling item: ID:" + itemToSell.item.itemID + " name: " + itemToSell.ReturnItemName() + " rarity: " + itemToSell.rarity);
		var ds = DelusionStats.Instance;
		currentPrice = ds != null && itemToSell != null ? ds.CalculateSellPrice(itemToSell.ReturnItemBuyValue(), itemToSell.barterValue) : 0;
		var menu = DelusionMenu.Instance;
		if (itemToSell != null && itemToSell.item != null && itemToSell.item.isStackable && itemToSell.amount > 1)
	{
			maxStackableAmt = itemToSell.amount;
			if (menu != null)
	{
				var panel = menu.GetComponent<ConfirmPanel_SellStackable>();
				if (panel == null) panel = new ConfirmPanel_SellStackable();
				menu.ActivateConfirmScreen(panel, true);
			}
			return;
		}
		if (menu != null)
	{
			var panel = menu.GetComponent<ConfirmPanel_Sell>();
			if (panel == null) panel = new ConfirmPanel_Sell();
			menu.ActivateConfirmScreen(panel, false);
		}
	}

	public void FinishSellItem(bool sellingMultiple)
	{
		if (itemToTrade == null)
	{
			UnityEngine.Debug.LogError("Item to sell is NULL");
			return;
		}
		if (itemToTrade.item != null) UnityEngine.Debug.Log("Finish Selling item: ID:" + itemToTrade.item.itemID + " name: " + itemToTrade.ReturnItemName() + " rarity: " + itemToTrade.rarity);
		if (!sellingMultiple) tradeAmount = 1;
		int price = sellingMultiple ? multipleTradePrice : currentPrice;
		var ds = DelusionStats.Instance;
		if (ds != null) ds.ChangeCoin(price, false, true);
		StoreItemInShop(itemToTrade, tradeAmount);
		RemoveItem(itemToTrade, tradeAmount, false);
		var wpn = DelusionPlayerWeapons.Instance;
		if (wpn != null) wpn.InstantHolster();
		if (shopSaveItemList != null) shopSaveItemList.listChanged = true;
		if (duplicateShopList != null)
	{
			duplicateShopList.Clear();
			if (actualShopList != null) duplicateShopList.AddRange(actualShopList);
		}
		SellDisplayEssentials();
	}

	public void SetBarterValues(List<ItemInstance> expensiveItems, List<ItemInstance> cheapItems, SaveItemList saveItemList)
	{
		expensiveGoods = expensiveItems;
		cheapGoods = cheapItems;
		shopSaveItemList = saveItemList;
	}

	private void CaluclateBarterPrices(List<ItemInstance> itemList)
	{
		if (itemList == null) return;
		foreach (var it in itemList) if (it != null) it.barterValue = ItemInstance.BarterValue.Normal;
		SortBarterPrices(expensiveGoods, itemList, ItemInstance.BarterValue.Expensive);
		SortBarterPrices(cheapGoods, itemList, ItemInstance.BarterValue.Cheap);
	}

	private void ResetBarterPrices(List<ItemInstance> itemList)
	{
		if (itemList == null) return;
		foreach (var it in itemList) if (it != null) it.barterValue = ItemInstance.BarterValue.Normal;
	}

	private void SortBarterPrices(List<ItemInstance> barterList, List<ItemInstance> itemList, ItemInstance.BarterValue barterValue)
	{
		if (barterList == null || itemList == null || barterList.Count < 1) return;
		foreach (var b in barterList) if (b != null) b.CalculateItemInstance();
		for (int i = 0; i < itemList.Count; i++)
	{
			var item = itemList[i];
			if (item == null || item.item == null) continue;
			bool match = false;
			for (int j = 0; j < barterList.Count; j++)
	{
				var barter = barterList[j];
				if (barter == null || barter.item == null) continue;
				if (!barter.item.itemID.Contains(item.item.itemID)) { match = false; continue; }
				if (!barter.item.hasRarity) { match = true; continue; }
				UnityEngine.Debug.Log("barterList[barter].rarity: " + barter.rarity + "itemList[item].rarity: " + item.rarity);
				if (barter.rarity == item.rarity) match = true;
			}
			if (match)
	{
				item.barterValue = barterValue;
				UnityEngine.Debug.Log("[Barter] Item: " + item.itemInstanceID + "MATCH: " + barterValue);
			}
		}
	}

	private void AddItemToHotBar(InventoryEntry itemForHotBar)
	{
	}

	public void UseItemFromJournal(ItemInstance itemInst)
	{
		itemToUseFromJournal = itemInst;
		if (itemInst == null || itemInst.item == null) return;
		var cat = itemInst.item.itemCategory;
		if (cat == ItemCategory.ACCESSORY || cat == ItemCategory.SPELL)
	{
			ActivateEquipItemConfirm();
			return;
		}
		if (cat == ItemCategory.USEABLE && itemInst.item.subItemCategory == SubItemCategory.Useable) ActivateUseItemConfirm();
	}

	private void ActivateEquipItemConfirm()
	{
		itemToUseFromJournalNote = "CONFIRM_EQUIP_ITEM";
		var menu = DelusionMenu.Instance;
		if (menu != null)
	{
			var panel = menu.GetComponent<ConfirmPanel_UseItem>();
			if (panel == null) panel = new ConfirmPanel_UseItem();
			menu.ActivateConfirmScreen(panel, false);
		}
	}

	private void ActivateUseItemConfirm()
	{
		itemToUseFromJournalNote = "CONFIRM_USE_ITEM";
		var menu = DelusionMenu.Instance;
		if (menu != null)
	{
			var panel = menu.GetComponent<ConfirmPanel_UseItem>();
			if (panel == null) panel = new ConfirmPanel_UseItem();
			menu.ActivateConfirmScreen(panel, false);
		}
	}

	public void ConfirmJournalItem()
	{
	switch (itemToUseFromJournal.item.subItemCategory)
	{
		case SubItemCategory.Weapon:
			DelusionPlayerWeapons.Instance.InstantHolster();
			EquipItemFromJournal(true);
			break;
		case SubItemCategory.Head:
		case SubItemCategory.Body:
		case SubItemCategory.Accessory:
		case SubItemCategory.Ring:
			EquipItemFromJournal(true);
			break;
		case SubItemCategory.Useable:
			if (!itemToUseFromJournal.item.usableEquip) return;
			DelusionGUI.Instance.DeactivateGUI();
			DelusionPlayerActions.Instance.UseItemFromInv(itemToUseFromJournal);
			break;
		case SubItemCategory.Spell:
			EquipItemFromJournal(false);
			DelusionCharPanels.Instance.ActivateUsablesSubCat();
			break;
	}
	}

	private void EquipItemFromJournal(bool switchToEquipment)
	{
		var equip = DelusionEquipment.Instance;
		if (equip == null) return;
		var slot = equip.ReturnEmptyEquipSlot(itemToUseFromJournal);
		equip.EquipItem(itemToUseFromJournal, slot);
		if (switchToEquipment)
	{
			var panels = DelusionCharPanels.Instance;
			if (panels != null) panels.ActivateEquipmentSubCat();
		}
	}
}
