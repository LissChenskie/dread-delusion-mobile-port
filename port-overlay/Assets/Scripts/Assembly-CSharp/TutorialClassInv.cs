public class TutorialClassInv : UsableBase
{
	public ItemInstance[] classInventory;

	public CharBackstoryStat classStat;

	public override void PlayerUse()
	{
		AddInventory(classInventory);
				SetBackstory();
	}

	private void AddInventory(ItemInstance[] inventoryToAdd)
	{
		var inv = DelusionInventory.Instance;
				if (inv == null || inventoryToAdd == null)
				{
					return;
				}
				foreach (var template in inventoryToAdd)
				{
					if (template == null || template.item == null)
					{
						continue;
					}
					inv.StoreItem(template.CloneItem(), ItemPopupMode.PopupIfNew, template.amount > 0 ? template.amount : 1, true);
				}
	}

	private void SetBackstory()
	{
		var ds = DelusionStats.Instance;
				if (ds == null || ds.characterStats == null)
				{
					return;
				}
				ds.characterStats.charStoryYouth = classStat;
				ds.RefreshStats();
				UnityEngine.Debug.Log($"[TutorialClassInv] backstory set to {classStat}");
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
