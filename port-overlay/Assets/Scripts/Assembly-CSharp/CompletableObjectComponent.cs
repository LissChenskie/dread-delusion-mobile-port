using UnityEngine;

[RequireComponent(typeof(SaveableObject))]
public class CompletableObjectComponent : MonoBehaviour, ISaveable
{
	public string itemID;

	public ItemRarity itemRarity;

	public bool usesRarity;

	public int amount;

	public GameObject[] graphicsWhenOn;

	private bool hasBeenInitialized;

	[HideInInspector]
	public SaveData saveData;

	private void Start()
	{
		if (saveData == null)
				{
					saveData = new SaveData();
				}
				ActivateItemGraphics(saveData.IsActive());
	}

	private void OnEnable()
	{
		if (saveData == null)
				{
					saveData = new SaveData();
				}
	}

	private ItemInstance GetItem()
	{
		var inv = DelusionInventory.Instance;
				if (inv == null || string.IsNullOrEmpty(itemID))
				{
					return null;
				}
				return usesRarity ? inv.GetItemFromInventory(itemID, itemRarity) : inv.GetItemFromInvAnyRarity(itemID);
	}

	public bool CheckItemReqsMet()
	{
		var owned = GetItem();
				return owned != null && owned.amount >= (amount > 0 ? amount : 1);
	}

	public void CompleteItem()
	{
		var inv = DelusionInventory.Instance;
				var owned = GetItem();
				if (inv != null && owned != null)
				{
					inv.RemoveItem(owned, amount > 0 ? amount : 1, true);
				}
				if (saveData == null)
				{
					saveData = new SaveData();
				}
				saveData.ToggleActivate(true);
				ActivateItemGraphics(true);
				UnityEngine.Debug.Log($"[CompletableObjectComponent] '{name}': completed item '{itemID}' x{amount}");
	}

	private void ActivateItemGraphics(bool isActive)
	{
		if (graphicsWhenOn == null)
				{
					return;
				}
				foreach (var go in graphicsWhenOn)
				{
					if (go != null)
					{
						go.SetActive(isActive);
					}
				}
	}

	object ISaveable.CaptureState()
	{
	if (saveData == null) return null;
	if (saveData.CheckDefaultChanged()) return saveData;
	UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive())
	{
		var mgr = DelusionManager.Instance;
		if (mgr != null) mgr.ToggleObjectArray(graphicsWhenOn, true);
	}
	}
}
