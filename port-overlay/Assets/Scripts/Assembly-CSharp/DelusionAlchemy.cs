using System.Collections.Generic;
using UnityEngine;

public class DelusionAlchemy : MonoSingleton<DelusionAlchemy>
{
	[Header("Game Objects")]
	public SlotAlchemy slotItemA;

	public SlotAlchemy slotItemB;

	public SlotAlchemy slotItemEnd;

	[Header("Items")]
	[HideInInspector]
	private ItemInstance itemA;

	[HideInInspector]
	private ItemInstance itemB;

	[HideInInspector]
	private ItemInstance itemEnd;

	[Header("Alchemy Combos")]
	private AlchemyCombo dummyCombo;

	private AlchemyCombo endItemCombo;

	private bool ingredientsReady;

	// Порт (batch62): алхимия 2 ингредиента -> результат по master-комбо (batch43), провал — "unknown".
	public override void Init()
	{
		dummyCombo = new AlchemyCombo("", ItemRarity.Poor, "", ItemRarity.Poor, true, "", ItemRarity.Poor, true);
		UnityEngine.Debug.Log("[DelusionAlchemy] Init (port)");
	}

	internal void StartAlchemy()
	{
		ClearAllSlots();
		RefreshAlchemy();
	}

	public void SelectAlchemyItem(ItemInstance itemInst, AlchemySlot slotToFill)
	{
		SetAlchemySlot(itemInst, slotToFill);
		RefreshAlchemy();
	}

	private void SetAlchemySlot(ItemInstance newItem, AlchemySlot slotToChange)
	{
		switch (slotToChange)
		{
			case AlchemySlot.ItemA:
				itemA = newItem;
				if (slotItemA != null) slotItemA.itemInst = newItem;
				break;
			case AlchemySlot.ItemB:
				itemB = newItem;
				if (slotItemB != null) slotItemB.itemInst = newItem;
				break;
			case AlchemySlot.EndItem:
				itemEnd = newItem;
				if (slotItemEnd != null) slotItemEnd.itemInst = newItem;
				break;
		}
	}

	internal void RefreshAlchemy()
	{
		ingredientsReady = !ItemNull(itemA) && !ItemNull(itemB);
		endItemCombo = null;
		itemEnd = null;
		if (slotItemEnd != null)
		{
			slotItemEnd.itemInst = null;
		}
		if (!ingredientsReady)
		{
			return;
		}
		var check = new AlchemyCombo(itemA.itemInstanceID, itemA.rarity, itemB.itemInstanceID, itemB.rarity);
		check.itemID_A = itemA.itemInstanceID;
		check.itemRarity_A = itemA.rarity;
		check.itemID_B = itemB.itemInstanceID;
		check.itemRarity_B = itemB.rarity;
		var db = DelusionItemDatabase.Instance;
		if (db != null && db.database != null && db.database.alchemyMasterComboList != null)
		{
			endItemCombo = CheckAlchemyComboMatch(check, db.database.alchemyMasterComboList);
		}
		var inv = DelusionInventory.Instance;
		if (endItemCombo != null && inv != null)
		{
			var end = inv.CreateItem(endItemCombo.itemID_End, endItemCombo.itemRarity_End, 1);
			SetAlchemySlot(end, AlchemySlot.EndItem);
		}
		else
		{
			var fail = CalculateFailItem();
			SetAlchemySlot(fail, AlchemySlot.EndItem);
		}
		UnityEngine.Debug.Log($"[DelusionAlchemy] ingredientsReady={ingredientsReady} combo={(endItemCombo != null ? endItemCombo.itemID_End : "none(fail)")}");
	}

	private bool ItemNull(ItemInstance itemInst)
	{
		return itemInst == null || itemInst.item == null || itemInst.amount <= 0;
	}

	public void CreateAlchemy()
	{
		if (!ingredientsReady)
		{
			UnityEngine.Debug.LogWarning("[DelusionAlchemy] CreateAlchemy: ingredients not ready");
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		var result = itemEnd != null ? itemEnd.CloneItem() : CalculateFailItem();
		inv.RemoveItem(itemA, 1, false);
		inv.RemoveItem(itemB, 1, false);
		if (result != null)
		{
			inv.StoreItem(result, ItemPopupMode.PopupIfNew, 1, true);
			UnityEngine.Debug.Log($"[DelusionAlchemy] created '{result.ReturnItemName()}'");
		}
		ClearSlot(AlchemySlot.ItemA);
		ClearSlot(AlchemySlot.ItemB);
		RefreshAlchemy();
	}

	public ItemInstance CalculateFailItem()
	{
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return null;
		}
		return inv.CreateItem("unknown", ItemRarity.Poor, 1);
	}

	public void ClearSlot(AlchemySlot slotToClear)
	{
		switch (slotToClear)
		{
			case AlchemySlot.ItemA:
				itemA = null;
				if (slotItemA != null) slotItemA.itemInst = null;
				break;
			case AlchemySlot.ItemB:
				itemB = null;
				if (slotItemB != null) slotItemB.itemInst = null;
				break;
			case AlchemySlot.EndItem:
				itemEnd = null;
				if (slotItemEnd != null) slotItemEnd.itemInst = null;
				break;
		}
		RefreshAlchemy();
	}

	public void ClearAllSlots()
	{
		itemA = null;
		itemB = null;
		itemEnd = null;
		endItemCombo = null;
		ingredientsReady = false;
		if (slotItemA != null) slotItemA.itemInst = null;
		if (slotItemB != null) slotItemB.itemInst = null;
		if (slotItemEnd != null) slotItemEnd.itemInst = null;
	}

	private bool CrossReferenceCombo(string comboID, ItemRarity comboRarity, string listID, ItemRarity listRarity, bool acceptsAnyRarity)
	{
		if (string.IsNullOrEmpty(comboID) || comboID != listID)
		{
			return false;
		}
		return acceptsAnyRarity || comboRarity == listRarity;
	}

	public AlchemyCombo CheckAlchemyComboMatch(AlchemyCombo combotoCheck, List<AlchemyCombo> listToCheck)
	{
		if (combotoCheck == null || listToCheck == null)
		{
			return null;
		}
		foreach (var combo in listToCheck)
		{
			if (combo == null)
			{
				continue;
			}
			bool direct = CrossReferenceCombo(combotoCheck.itemID_A, combotoCheck.itemRarity_A, combo.itemID_A, combo.itemRarity_A, combo.itemA_AcceptsAnyRarity)
				&& CrossReferenceCombo(combotoCheck.itemID_B, combotoCheck.itemRarity_B, combo.itemID_B, combo.itemRarity_B, combo.itemB_AcceptsAnyRarity);
			bool swapped = CrossReferenceCombo(combotoCheck.itemID_A, combotoCheck.itemRarity_A, combo.itemID_B, combo.itemRarity_B, combo.itemB_AcceptsAnyRarity)
				&& CrossReferenceCombo(combotoCheck.itemID_B, combotoCheck.itemRarity_B, combo.itemID_A, combo.itemRarity_A, combo.itemA_AcceptsAnyRarity);
			if (direct || swapped)
			{
				return combo;
			}
		}
		return null;
	}
}
