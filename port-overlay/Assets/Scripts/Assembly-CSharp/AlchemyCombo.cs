using System;

[Serializable]
public class AlchemyCombo
{
	public string itemID_End;

	public ItemRarity itemRarity_End;

	public string itemID_A;

	public ItemRarity itemRarity_A;

	public bool itemA_AcceptsAnyRarity;

	public string itemID_B;

	public ItemRarity itemRarity_B;

	public bool itemB_AcceptsAnyRarity;

	public AlchemyCombo(string id_end, ItemRarity rarity_end, string id_A, ItemRarity rarity_A, bool a_AnyRarity, string id_B, ItemRarity rarity_B, bool b_AnyRarity)
	{
		itemID_End = id_end;
				itemRarity_End = rarity_end;
				itemID_A = id_A;
				itemRarity_A = rarity_A;
				itemA_AcceptsAnyRarity = a_AnyRarity;
				itemID_B = id_B;
				itemRarity_B = rarity_B;
				itemB_AcceptsAnyRarity = b_AnyRarity;
	}

	public AlchemyCombo(string id_A, ItemRarity rarity_A, string id_B, ItemRarity rarity_B)
	{
		itemID_A = id_A;
				itemRarity_A = rarity_A;
				itemID_B = id_B;
				itemRarity_B = rarity_B;
	}
}
