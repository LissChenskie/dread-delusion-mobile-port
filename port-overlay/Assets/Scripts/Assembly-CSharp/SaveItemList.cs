using System;
using System.Collections.Generic;

[Serializable]
public class SaveItemList
{
	public bool listChanged;

	public List<ItemInstance> itemList;

	public int lastDayRestocked;

	public int lastDayWipedItems;

	public int daysTillRestock;
}
