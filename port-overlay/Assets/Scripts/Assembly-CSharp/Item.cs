using System;

[Serializable]
public class Item
{
	public string itemID;

	[NonSerialized]
	public string[] itemNames;

	public ItemCategory itemCategory;

	public SubItemCategory subItemCategory;

	public SellCategory sellCategory;

	private string[] SpriteIDs;

	[NonSerialized]
	public string[] itemDescriptions;

	public bool isStackable;

	public bool isSellable;

	public bool hasRarity;

	public bool usableEquip;

	public bool isAlchemyIngredient;

	public int[] buyValues;

	public int[] statValues;

	public float castTime;

	public SkillType skillModifier;

	public int skillModAmount;

	public float skillModMultiplier;

	// Порт (batch42): бэкинг-поле SpriteIDs реально используется (база возвращала null).
	public string[] spriteIDs
	{
		get
		{
			return SpriteIDs;
		}
		set
		{
			SpriteIDs = value;
		}
	}

	public Item CloneItemIdentical(Item databaseItem)
	{
		// Порт (batch42): полная копия полей базы предметов в новый Item.
		if (databaseItem == null)
		{
			return null;
		}
		var copy = new Item();
		copy.itemID = databaseItem.itemID;
		copy.itemNames = databaseItem.itemNames;
		copy.itemCategory = databaseItem.itemCategory;
		copy.subItemCategory = databaseItem.subItemCategory;
		copy.sellCategory = databaseItem.sellCategory;
		copy.SpriteIDs = databaseItem.SpriteIDs;
		copy.itemDescriptions = databaseItem.itemDescriptions;
		copy.isStackable = databaseItem.isStackable;
		copy.isSellable = databaseItem.isSellable;
		copy.hasRarity = databaseItem.hasRarity;
		copy.usableEquip = databaseItem.usableEquip;
		copy.isAlchemyIngredient = databaseItem.isAlchemyIngredient;
		copy.buyValues = databaseItem.buyValues;
		copy.statValues = databaseItem.statValues;
		copy.castTime = databaseItem.castTime;
		copy.skillModifier = databaseItem.skillModifier;
		copy.skillModAmount = databaseItem.skillModAmount;
		copy.skillModMultiplier = databaseItem.skillModMultiplier;
		return copy;
	}
}
