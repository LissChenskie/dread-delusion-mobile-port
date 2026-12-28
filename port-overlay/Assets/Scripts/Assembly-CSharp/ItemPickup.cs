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
		Subscribe();
	}

	private void OnEnable()
	{
		if (hasBeenInitialized)
		{
			SetupVariableGraphics();
		}
		Subscribe();
	}

	private void Subscribe()
	{
		var dn = DelusionDayNight.Instance;
		if (dn == null) return;
		dn.DayPassed -= DayPassed;
		dn.OnRest -= PlayerRest;
		dn.DayPassed += DayPassed;
		dn.OnRest += PlayerRest;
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
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.DayPassed -= DayPassed;
			dn.OnRest -= PlayerRest;
		}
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
			stored = InstantUse();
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
		if (respawn != null) respawn.ToggleActivate(true);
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

	// false — предмет остаётся лежать (отмычки полны).
	public bool InstantUse()
	{
		if (itemInstance == null) return false;
		var ds = DelusionStats.Instance;
		if (ds == null) return false;
		switch (itemInstance.instantUse)
		{
			case ItemInstance.InstantUse.Coin:
				ds.ChangeCoin(itemInstance.amount, true, false);
				var coins = FindObjectOfType<CoinCounterDisplay>();
				if (coins != null) coins.RevealCoinDisplay(3f);
				break;
			case ItemInstance.InstantUse.Delusion:
				ds.IncreaseGlimmers(itemInstance.amount, true, true);
				break;
			case ItemInstance.InstantUse.Pick:
				if (ds.CheckIfPicksAreFull(true)) return false;
				ds.IncreaseLockpics(itemInstance.amount, true);
				break;
		}
		return true;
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
	if (respawn != null && respawn.CheckDefaultChanged()) return respawn;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is RespawnTimer restored) respawn = restored;
	if (respawn != null && !respawn.IsActive()) NullifyItem();
	}
}
