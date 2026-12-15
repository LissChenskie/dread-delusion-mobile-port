public class ItemUpgradeMats
{
	public bool noItem;

	public string itemID;

	public ItemRarity rarity;

	public int amount;

	// Порт (batch62): конструкторы данных апгрейда.
	public ItemUpgradeMats(string id, ItemRarity rare, int amt)
	{
	itemID = id;
	rarity = rare;
	amount = amt;
	}

	public ItemUpgradeMats(bool isNullItem)
	{
	noItem = true;
	}
}
