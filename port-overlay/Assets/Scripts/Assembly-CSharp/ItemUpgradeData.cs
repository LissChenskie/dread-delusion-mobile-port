public class ItemUpgradeData
{
	public ItemUpgradeMats itemNull;

	public ItemUpgradeMats weaponCommon;

	public ItemUpgradeMats weaponFine;

	public ItemUpgradeMats weaponEmberian;

	public ItemUpgradeMats weaponCommonCheap;

	public ItemUpgradeMats weaponFineCheap;

	public ItemUpgradeMats weaponEmberianCheap;

	public ItemUpgradeMats weaponCommonExpensive;

	public ItemUpgradeMats weaponFineExpensive;

	public ItemUpgradeMats weaponEmberianExpensive;

	public ItemUpgradeMats weaponShroom;

	public ItemUpgradeMats weaponClockwork;

	public ItemUpgradeMats weaponVoid;

	public ItemUpgradeMats armourCommon;

	public ItemUpgradeMats armourFine;

	public ItemUpgradeMats armourEmberian;

	public ItemUpgradeMats clothingCommon;

	public ItemUpgradeMats clothingFine;

	public ItemUpgradeMats hatsCommon;

	public ItemUpgradeMats hatsFine;

	public ItemUpgradeData()
	{
		itemNull = new ItemUpgradeMats(true);
		weaponCommon = new ItemUpgradeMats("ore", ItemRarity.Poor, 3);
		weaponFine = new ItemUpgradeMats("ore", ItemRarity.Common, 3);
		weaponEmberian = new ItemUpgradeMats("ore", ItemRarity.Fine, 3);
		weaponCommonCheap = new ItemUpgradeMats("ore", ItemRarity.Poor, 2);
		weaponFineCheap = new ItemUpgradeMats("ore", ItemRarity.Common, 2);
		weaponEmberianCheap = new ItemUpgradeMats("ore", ItemRarity.Fine, 2);
		weaponCommonExpensive = new ItemUpgradeMats("ore", ItemRarity.Poor, 4);
		weaponFineExpensive = new ItemUpgradeMats("ore", ItemRarity.Common, 4);
		weaponEmberianExpensive = new ItemUpgradeMats("ore", ItemRarity.Fine, 4);
		weaponShroom = new ItemUpgradeMats("ore", ItemRarity.Shroomweave, 1);
		weaponClockwork = new ItemUpgradeMats("ore", ItemRarity.Clockwork, 1);
		weaponVoid = new ItemUpgradeMats("ore", ItemRarity.Void, 1);
		armourCommon = new ItemUpgradeMats("ore", ItemRarity.Poor, 3);
		armourFine = new ItemUpgradeMats("ore", ItemRarity.Common, 3);
		armourEmberian = new ItemUpgradeMats("ore", ItemRarity.Fine, 3);
		clothingCommon = new ItemUpgradeMats("thread", ItemRarity.Poor, 2);
		clothingFine = new ItemUpgradeMats("thread", ItemRarity.Common, 2);
		hatsCommon = new ItemUpgradeMats("thread", ItemRarity.Poor, 2);
		hatsFine = new ItemUpgradeMats("thread", ItemRarity.Common, 2);
	}
}
