using System;

[Serializable]
public class PlayerHouseUpgradeMats
{
	public string houseID;

	public string sectionID;

	public int upgradeLevel;

	public int coinsNeeded;

	public ItemUpgradeMats[] itemsNeeded;

	public PlayerHouseUpgradeMats(string hseID, string secID, int lvl, int coin, ItemUpgradeMats[] items)
	{
		houseID = hseID;
				sectionID = secID;
				upgradeLevel = lvl;
				coinsNeeded = coin;
				itemsNeeded = items;
	}
}
