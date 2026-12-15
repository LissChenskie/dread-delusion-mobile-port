using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "EquipmentData", menuName = "CharacterDataObjs/New EquipmentData", order = 2)]
public class EquipmentData : ScriptableObject
{
	[Header("Equipment Slots")]
	public ItemInstance eqpWeapon1;

	public ItemInstance eqpWeapon2;

	public ItemInstance eqpHead;

	public ItemInstance eqpBody;

	public ItemInstance[] eqpAccessories;

	public ItemInstance[] eqpRings;

	public ItemInstance[] eqpUseables;

	public ItemInstance[] eqpSpells;

	public List<ItemInstance> equipmentAsList;

	public SpecificItemData specificItemToReturn;

	public void ClearEquipment()
	{
		eqpWeapon1 = null;
				eqpWeapon2 = null;
				eqpHead = null;
				eqpBody = null;
				eqpAccessories = null;
				eqpRings = null;
				eqpUseables = null;
				eqpSpells = null;
				if (equipmentAsList != null)
				{
					equipmentAsList.Clear();
				}
	}

	public void CombineEquipmentIntoList()
	{
		equipmentAsList = new List<ItemInstance>();
				AddIfItemNotNull(eqpWeapon1);
				AddIfItemNotNull(eqpWeapon2);
				AddIfItemNotNull(eqpHead);
				AddIfItemNotNull(eqpBody);
				AddArrayIfNotNull(eqpAccessories);
				AddArrayIfNotNull(eqpRings);
				AddArrayIfNotNull(eqpUseables);
				AddArrayIfNotNull(eqpSpells);
	}

	private void AddIfItemNotNull(ItemInstance itemInst)
	{
		if (itemInst == null || itemInst.item == null)
				{
					return;
				}
				if (equipmentAsList == null)
				{
					equipmentAsList = new List<ItemInstance>();
				}
				if (!equipmentAsList.Contains(itemInst))
				{
					equipmentAsList.Add(itemInst);
				}
	}

	public SpecificItemData FindSpecificItem(ItemInstance itemToFind)
	{
		specificItemToReturn = null;
				if (itemToFind == null)
				{
					return null;
				}
				CombineEquipmentIntoList();
				if (equipmentAsList == null)
				{
					return null;
				}
				foreach (var candidate in equipmentAsList)
				{
					if (candidate == null)
					{
						continue;
					}
					bool same = candidate == itemToFind
						|| (candidate.itemInstanceID == itemToFind.itemInstanceID && candidate.rarity == itemToFind.rarity);
					if (!same)
					{
						continue;
					}
					var result = new SpecificItemData();
					result.itemInstToReturn = candidate;
					result.slotToReturn = SlotOf(candidate);
					specificItemToReturn = result;
					return result;
				}
				return null;
	}
	private void AddArrayIfNotNull(ItemInstance[] array)
	{
		if (array == null)
		{
			return;
		}
		foreach (var item in array)
		{
			AddIfItemNotNull(item);
		}
	}

	private EquippedSlot SlotOf(ItemInstance item)
	{
		if (item == eqpWeapon1) return EquippedSlot.Weapon1;
		if (item == eqpWeapon2) return EquippedSlot.Weapon2;
		if (item == eqpHead) return EquippedSlot.Head;
		if (item == eqpBody) return EquippedSlot.Body;
		if (eqpAccessories != null && System.Array.IndexOf(eqpAccessories, item) == 0) return EquippedSlot.Accessory1;
		if (eqpAccessories != null && System.Array.IndexOf(eqpAccessories, item) == 1) return EquippedSlot.Accessory2;
		if (eqpRings != null && System.Array.IndexOf(eqpRings, item) == 0) return EquippedSlot.Ring1;
		if (eqpRings != null && System.Array.IndexOf(eqpRings, item) == 1) return EquippedSlot.Ring2;
		if (eqpUseables != null)
		{
			int useIdx = System.Array.IndexOf(eqpUseables, item);
			if (useIdx >= 0) return (EquippedSlot)(5 + useIdx);
		}
		if (eqpSpells != null)
		{
			int spellIdx = System.Array.IndexOf(eqpSpells, item);
			if (spellIdx >= 0) return (EquippedSlot)(9 + spellIdx);
		}
		return EquippedSlot.None;
	}
}
