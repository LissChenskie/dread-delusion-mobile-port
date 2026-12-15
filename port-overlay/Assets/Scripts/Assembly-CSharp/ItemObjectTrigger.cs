using UnityEngine;

public class ItemObjectTrigger : UsableBase, ISaveable
{
	public enum ItemPickupType
	{
		GiveToPlayer = 0,
		RemoveFromPlayer = 1
	}

	[Header("Trigger Type")]
	public ItemPickupType itemPickupType;

	[Header("Popup Type")]
	public ItemPopupMode itemPopupMode;

	[Header("Variables")]
	public AudioSource itemPickupSound;

	public ItemInstance itemInstance;

	public bool mustMatchRarity;

	public bool destroyItemOnUse;

	public GameObject[] objsToActivate;

	public GameObject[] objsToDeactivate;

	private bool isAdding;

	[HideInInspector]
	public SaveData saveData;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				if (saveData == null)
				{
					saveData = new SaveData();
				}
				if (saveData.IsActive())
				{
					NullifyItem();
				}
	}

	public override void PlayerUse()
	{
		if (isAdding)
				{
					return;
				}
				if (itemPickupType == ItemPickupType.GiveToPlayer)
				{
					GiveToPlayer();
				}
				else
				{
					RemoveFromPlayer();
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void GiveToPlayer()
	{
		if (itemInstance == null || itemInstance.item == null)
				{
					UnityEngine.Debug.LogWarning($"[ItemObjectTrigger] '{name}': no item assigned");
					return;
				}
				isAdding = true;
				var inv = DelusionInventory.Instance;
				if (inv != null)
				{
					inv.StoreItem(itemInstance.CloneItem(), itemPopupMode, itemInstance.amount, true);
				}
				PlayPickupSound();
				ApplyObjectState();
				MarkUsed();
				isAdding = false;
				UnityEngine.Debug.Log($"[ItemObjectTrigger] '{name}': gave '{itemInstance.ReturnItemName()}'");
	}

	private void RemoveFromPlayer()
	{
		if (itemInstance == null || itemInstance.item == null)
				{
					UnityEngine.Debug.LogWarning($"[ItemObjectTrigger] '{name}': no item assigned");
					return;
				}
				var inv = DelusionInventory.Instance;
				if (inv == null)
				{
					return;
				}
				var owned = mustMatchRarity ? inv.GetItemFromInventory(itemInstance.itemInstanceID, itemInstance.rarity) : inv.GetItemFromInvAnyRarity(itemInstance.itemInstanceID);
				if (owned == null)
				{
					var note = DelusionNote.Instance;
					if (note != null)
					{
						note.StartSimpleNote(null, "ITEM_REQUIRED", false);
					}
					UnityEngine.Debug.LogWarning($"[ItemObjectTrigger] '{name}': player lacks '{itemInstance.ReturnItemName()}'");
					return;
				}
				int toRemove = itemInstance.amount > 0 ? itemInstance.amount : 1;
				isAdding = true;
				inv.RemoveItem(owned, toRemove, true);
				PlayPickupSound();
				ApplyObjectState();
				MarkUsed();
				isAdding = false;
	}

	private void StoreItem()
	{
		GiveToPlayer();
	}

	private void NullifyItem()
	{
		ApplyObjectState();
				var col = GetComponent<Collider>();
				if (col != null)
				{
					col.enabled = false;
				}
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) NullifyItem();
	}
	private void ApplyObjectState()
	{
		if (objsToActivate != null)
		{
			foreach (var go in objsToActivate)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (objsToDeactivate != null)
		{
			foreach (var go in objsToDeactivate)
			{
				if (go != null) go.SetActive(false);
			}
		}
	}

	private void PlayPickupSound()
	{
		if (itemPickupSound != null)
		{
			itemPickupSound.Play();
		}
	}

	private void MarkUsed()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
	}
}
