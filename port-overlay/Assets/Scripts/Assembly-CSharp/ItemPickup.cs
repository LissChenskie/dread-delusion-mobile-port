using UnityEngine;

public class ItemPickup : MonoBehaviour, ISaveable
{
	[Header("Respawn Timer")]
	public RespawnTimer respawn;

	public bool canRespawn;

	public int maxDaysUntilRespawn;

	[Header("Variables")]
	public AudioClip itemPickupSound;

	public ItemInstance itemInstance;

	public BoxCollider boxCollider;

	public GameObject itemModel;

	[Header("Variable Graphics")]
	[Tooltip("This basically allows us to swap between two types of model, based either on an item 'amount' threshold or a 'rarity' threshold. ")]
	public bool hasUpgradeGraphics;

	public int amountToUpgrade;

	public ItemRarity rarityToUpgrade;

	public GameObject[] upgradeGraphicsOff;

	public GameObject[] upgradeGraphicsOn;

	private GameObject foundStats;

	private bool isAdding;

	private bool hasBeenInitialized;

	// Порт (batch42): подбор предмета триггером игрока -> DelusionInventory.StoreItem.
	private void Start()
	{
		SetupVariableGraphics();
		hasBeenInitialized = true;
	}

	private void OnEnable()
	{
		if (hasBeenInitialized)
		{
			SetupVariableGraphics();
		}
	}

	private void SetupVariableGraphics()
	{
		if (!hasUpgradeGraphics || itemInstance == null)
		{
			return;
		}
		bool upgraded = itemInstance.amount >= amountToUpgrade || itemInstance.rarity >= rarityToUpgrade;
		if (upgradeGraphicsOff != null)
		{
			foreach (var g in upgradeGraphicsOff)
			{
				if (g != null)
				{
					g.SetActive(!upgraded);
				}
			}
		}
		if (upgradeGraphicsOn != null)
		{
			foreach (var g in upgradeGraphicsOn)
			{
				if (g != null)
				{
					g.SetActive(upgraded);
				}
			}
		}
	}

	private void OnDisable()
	{
	}

	private void StoreItem()
	{
		if (itemInstance == null || itemInstance.item == null)
		{
			return;
		}
		isAdding = true;
		var inv = DelusionInventory.Instance;
		bool stored;
		if (itemInstance.instantUse != ItemInstance.InstantUse.None)
		{
			InstantUse();
			stored = true;
		}
		else if (inv != null)
		{
			stored = inv.StoreItem(itemInstance, ItemPopupMode.PopupIfNew, 0, true);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[ItemPickup] StoreItem (port): no DelusionInventory instance, item left in world");
			stored = false;
		}
		if (!stored)
		{
			isAdding = false;
			return;
		}
		if (itemPickupSound != null)
		{
			var audio = DelusionAudio.Instance;
			if (audio != null)
			{
				audio.PlayAudio(itemPickupSound);
			}
			else
			{
				UnityEngine.AudioSource.PlayClipAtPoint(itemPickupSound, transform.position);
			}
		}
		TriggerQuest(false);
		NullifyItem();
		if (boxCollider != null)
		{
			boxCollider.enabled = false;
		}
		if (itemModel != null)
		{
			itemModel.SetActive(false);
		}
		isAdding = false;
	}

	private void PlayerRest()
	{
	if (respawn == null) return;
	if (respawn.IsActive()) return;
	if (!canRespawn) return;
	if (!respawn.CheckIfDaysPassed(maxDaysUntilRespawn) && respawn.daysUntilRespawn > 0) return;
	RespawnItem();
	}

	private void DayPassed()
	{
		CheckRespawn();
	}

	public void CheckRespawn()
	{
		if (!canRespawn || respawn == null || isAdding)
		{
			return;
		}
		if (respawn.daysUntilRespawn <= 0)
		{
			RespawnItem();
		}
	}

	private void RespawnItem()
	{
		if (itemModel != null)
		{
			itemModel.SetActive(true);
		}
		if (boxCollider != null)
		{
			boxCollider.enabled = true;
		}
		SetupVariableGraphics();
		UnityEngine.Debug.Log($"[ItemPickup] respawned '{name}'");
	}

	private void NullifyItem()
	{
	if (respawn != null)
	{
		respawn.ToggleActivate(false);
		if (canRespawn) respawn.OverrideDaysUntilSpawn(maxDaysUntilRespawn);
	}
	if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
	if (boxCollider != null) boxCollider.enabled = false;
	if (itemModel != null) itemModel.SetActive(false);
	else UnityEngine.Debug.Log("ItemModel is null " + name);
	}

	public void InstantUse()
	{
		if (itemInstance == null)
		{
			return;
		}
		var save = DelusionSave.Instance;
		string key = itemInstance.itemInstanceID;
		UnityEngine.Debug.Log($"[ItemPickup] InstantUse '{key}' type={itemInstance.instantUse} amount={itemInstance.amount} value={itemInstance.ReturnItemBuyValue()}");
		if (save != null && !string.IsNullOrEmpty(key))
		{
			switch (itemInstance.instantUse)
			{
				case ItemInstance.InstantUse.Coin:
					int coin;
					save.Facts.GetFact("coin", out coin);
					save.Facts.SetFact("coin", coin + itemInstance.amount * Mathf.Max(1, itemInstance.ReturnItemBuyValue()));
					break;
				case ItemInstance.InstantUse.Delusion:
					int del;
					save.Facts.GetFact("delusions", out del);
					save.Facts.SetFact("delusions", del + itemInstance.amount);
					break;
				case ItemInstance.InstantUse.Pick:
					int picks;
					save.Facts.GetFact("picks", out picks);
					save.Facts.SetFact("picks", picks + itemInstance.amount);
					break;
				default:
					save.Facts.SetFact(key, true);
					break;
			}
			save.TriggerFactEvent();
		}
	}

	private void TriggerQuest(bool mustHaveQuest)
	{
		var qo = GetComponent<QuestObject>();
		if (qo != null)
		{
			qo.CallUsed();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null || isAdding)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		StoreItem();
	}

	object ISaveable.CaptureState()
	{
		// Порт (batch42): picked = модель скрыта после подбора.
		return itemModel != null && !itemModel.activeSelf;
	}

	void ISaveable.RestoreState(object state)
	{
		if (state is bool picked && picked)
		{
			if (itemModel != null)
			{
				itemModel.SetActive(false);
			}
			if (boxCollider != null)
			{
				boxCollider.enabled = false;
			}
		}
	}
}
