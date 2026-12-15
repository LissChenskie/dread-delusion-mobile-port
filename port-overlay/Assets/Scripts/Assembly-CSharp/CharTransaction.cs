using UnityEngine;

public class CharTransaction : MonoBehaviour
{
	public enum TransactionCost
	{
		coin = 0,
		item = 1,
		variableItem = 2,
		free = 3
	}

	public enum TransactionReward
	{
		bed = 0,
		lockpicks = 1,
		item = 2,
		gatebridge = 3,
		FactionRep = 4
	}

	[Header("Transaction cost / reward")]
	public TransactionCost transactionCost;

	public TransactionReward transactionReward;

	[Tooltip("This will mean the cost won't be depleted. E.g. if you want to check the player has an item, but you don't want to REMOVE that item.")]
	public bool dontDepleteCost;

	[Header("Transaction cost details")]
	public int coinCost;

	public int itemCostAmount;

	public string itemCostID;

	public bool usesRarity;

	public ItemRarity itemCostRarity;

	private ItemInstance itemCostInstance;

	[Header("Transaction reward details")]
	public int buyAmount;

	public string itemRewardID;

	public ItemRarity itemRewardRarity;

	[Header("Faction Reputation")]
	public int repAmount;

	public int factionCoin;

	public Factions[] positiveRep;

	public Factions[] negativeRep;

	[Header("Restable Bed:")]
	public RestableBed restableBedScript;

	[Header("Gatebridge:")]
	public Gatebridge gatebridgeScript;

	public bool CheckTransactionReqsMet()
	{
		return CheckTransactionReqsLogic();
	}

	private bool CheckTransactionReqsLogic()
	{
		switch (transactionCost)
				{
					case TransactionCost.coin:
						return CheckCoinCost();
					case TransactionCost.item:
						return CheckItemCost();
					case TransactionCost.variableItem:
						return itemCostInstance != null && itemCostInstance.amount > 0;
					case TransactionCost.free:
						return true;
					default:
						return true;
				}
	}

	private bool CheckCoinCost()
	{
		var ds = DelusionStats.Instance;
				return ds != null && ds.CheckEnoughCoin(coinCost);
	}

	private bool CheckItemCost()
	{
		var inv = DelusionInventory.Instance;
				if (inv == null || string.IsNullOrEmpty(itemCostID))
				{
					return false;
				}
				var owned = usesRarity ? inv.GetItemFromInventory(itemCostID, itemCostRarity) : inv.GetItemFromInvAnyRarity(itemCostID);
				itemCostInstance = owned;
				return owned != null && owned.amount >= (itemCostAmount > 0 ? itemCostAmount : 1);
	}

	private int DepleteCost(int depleteAmt, bool depleteAllItems)
	{
		int depleted = 0;
				var ds = DelusionStats.Instance;
				var inv = DelusionInventory.Instance;
				switch (transactionCost)
				{
					case TransactionCost.coin:
						if (ds != null && !dontDepleteCost)
						{
							int cost = depleteAmt > 0 ? depleteAmt : coinCost;
							ds.ChangeCoin(-cost, true, true);
							depleted = cost;
						}
						break;
					case TransactionCost.item:
						if (inv != null && !dontDepleteCost)
						{
							var owned = itemCostInstance != null ? itemCostInstance : (usesRarity ? inv.GetItemFromInventory(itemCostID, itemCostRarity) : inv.GetItemFromInvAnyRarity(itemCostID));
							if (owned != null)
							{
								int remove = depleteAllItems ? owned.amount : (depleteAmt > 0 ? depleteAmt : itemCostAmount);
								if (remove > 0)
								{
									inv.RemoveItem(owned, remove, true);
									depleted = remove;
								}
							}
						}
						break;
					case TransactionCost.variableItem:
						if (inv != null && !dontDepleteCost && itemCostInstance != null)
						{
							int remove = depleteAllItems ? itemCostInstance.amount : (depleteAmt > 0 ? depleteAmt : 1);
							if (remove > 0)
							{
								inv.RemoveItem(itemCostInstance, remove, true);
								depleted = remove;
							}
						}
						break;
				}
				return depleted;
	}

	public bool Transaction(int variableItemAmt, bool depleteAll)
	{
		if (!CheckTransactionReqsMet())
				{
					var note = DelusionNote.Instance;
					if (note != null)
					{
						note.StartSimpleNote(null, "TRANSACTION_FAIL", false);
					}
					UnityEngine.Debug.LogWarning($"[CharTransaction] '{name}': requirements not met ({transactionCost}/{transactionReward})");
					return false;
				}
				DepleteCost(variableItemAmt, depleteAll);
				switch (transactionReward)
				{
					case TransactionReward.bed:
						BuyBed();
						break;
					case TransactionReward.lockpicks:
						BuyPicks();
						break;
					case TransactionReward.item:
						BuyItem();
						break;
					case TransactionReward.gatebridge:
						BuyBridge();
						break;
					case TransactionReward.FactionRep:
						FactionReward(repAmount > 0 ? repAmount : 1);
						break;
				}
				UnityEngine.Debug.Log($"[CharTransaction] '{name}': transaction complete ({transactionCost} -> {transactionReward})");
				return true;
	}

	private bool BedAlreadyRestable()
	{
		return restableBedScript != null && restableBedScript.saveData != null && restableBedScript.saveData.IsActive();
	}

	private void BuyBed()
	{
		if (restableBedScript != null)
				{
					restableBedScript.EnableResting();
					UnityEngine.Debug.Log($"[CharTransaction] '{name}': bed purchased");
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[CharTransaction] '{name}': BuyBed but no RestableBed assigned");
				}
	}

	private void BuyPicks()
	{
		var ds = DelusionStats.Instance;
				if (ds != null)
				{
					ds.IncreaseLockpics(buyAmount > 0 ? buyAmount : 1, true);
				}
	}

	private void BuyItem()
	{
		var inv = DelusionInventory.Instance;
				if (inv == null || string.IsNullOrEmpty(itemRewardID))
				{
					return;
				}
				var item = inv.CreateItem(itemRewardID, itemRewardRarity, buyAmount > 0 ? buyAmount : 1);
				if (item != null)
				{
					inv.StoreItem(item, ItemPopupMode.PopupIfNew, buyAmount > 0 ? buyAmount : 1, true);
				}
	}

	private void BuyBridge()
	{
		if (gatebridgeScript != null)
				{
					gatebridgeScript.UnlockBridge();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[CharTransaction] '{name}': BuyBridge but no Gatebridge assigned");
				}
	}

	private void FactionReward(int numberGiven)
	{
		var ds = DelusionStats.Instance;
				if (ds == null)
				{
					return;
				}
				if (positiveRep != null)
				{
					foreach (var faction in positiveRep)
					{
						ds.ChangeFactionAllegiance(faction, numberGiven);
					}
				}
				if (negativeRep != null)
				{
					foreach (var faction in negativeRep)
					{
						ds.ChangeFactionAllegiance(faction, -numberGiven);
					}
				}
				if (factionCoin != 0)
				{
					ds.ChangeCoin(factionCoin, true, true);
				}
	}
}
