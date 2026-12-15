using UnityEngine;

public class TriggerWithItem : MonoBehaviour
{
	public string itemID;

	public ItemRarity itemRarity;

	public bool rarityMatters;

	public bool needsAmount;

	public int minimumAmount;

	public bool checkOnFactChange;

	public GameObject[] turnOn;

	public GameObject[] turnOff;

	private void OnEnable()
	{
		if (checkOnFactChange)
				{
					var save = DelusionSave.Instance;
					if (save != null)
					{
						save.OnFactChange += OnFactChange;
					}
				}
				CheckItem();
	}

	private void OnDisable()
	{
		if (checkOnFactChange)
				{
					var save = DelusionSave.Instance;
					if (save != null)
					{
						save.OnFactChange -= OnFactChange;
					}
				}
	}

	private void OnFactChange()
	{
		CheckItem();
	}

	public void CheckItem()
	{
		if (needsAmount)
				{
					CheckItemAmount();
					return;
				}
				var inv = DelusionInventory.Instance;
				bool hasItem = inv != null && inv.CheckItemInInventory(itemID, itemRarity, rarityMatters);
				if (hasItem)
				{
					Activate();
				}
				else
				{
					Deactivate();
				}
	}

	public void CheckItemAmount()
	{
		var inv = DelusionInventory.Instance;
				if (inv == null)
				{
					Deactivate();
					return;
				}
				var owned = rarityMatters ? inv.GetItemFromInventory(itemID, itemRarity) : inv.GetItemFromInvAnyRarity(itemID);
				int have = owned != null ? owned.amount : 0;
				if (have >= (minimumAmount > 0 ? minimumAmount : 1))
				{
					Activate();
				}
				else
				{
					Deactivate();
				}
	}

	private void Activate()
	{
		SetArray(turnOn, true);
				SetArray(turnOff, false);
	}

	private void Deactivate()
	{
		SetArray(turnOn, false);
				SetArray(turnOff, true);
	}
	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null)
			{
				go.SetActive(isActive);
			}
		}
	}
}
