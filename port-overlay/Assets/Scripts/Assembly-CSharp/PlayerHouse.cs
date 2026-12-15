using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(SaveableObject))]
public class PlayerHouse : MonoBehaviour, ISaveable
{
	[CompilerGenerated]
	private Action m_PlayerHouseChange;

	public PlayerHouseData houseSaveData;

	public string houseID;

	public string houseTitleRef;

	public string houseDeedID;

	[Header("Upgrade Costs")]
	public List<PlayerHouseUpgradeMats> upgradeData;

	public int refurbishCost;

	public int buyCost;

	public PlayerHouseSection main;

	public PlayerHouseSection library;

	public PlayerHouseSection workshop;

	public PlayerHouseSection garden;

	public bool canBeFurnished;

	public bool currentlyRefurnishing;

	public bool bypassFurnitureUnlockFacts;

	// Порт (batch64): дом игрока — покупка по deedID, апгрейды секций за монеты+материалы, мебель по темам.
	public event Action PlayerHouseChange
	{
		[CompilerGenerated]
		add { m_PlayerHouseChange += value; }
		[CompilerGenerated]
		remove { m_PlayerHouseChange -= value; }
	}

	private bool m_subscribedDay;

	private void Start()
	{
		if (houseSaveData == null)
		{
			houseSaveData = new PlayerHouseData();
		}
		RefreshUpgradeData(false);
		ApplySavedStates();
	}

	private void OnEnable()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribedDay)
		{
			dn.DayPassed += RefreshHouseFromRegion;
			m_subscribedDay = true;
		}
	}

	private void OnDisable()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribedDay)
		{
			dn.DayPassed -= RefreshHouseFromRegion;
			m_subscribedDay = false;
		}
	}

	private void ApplySavedStates()
	{
		if (houseSaveData == null)
		{
			return;
		}
		if (main != null) main.ChangeSectionState(houseSaveData.main);
		if (library != null) library.ChangeSectionState(houseSaveData.library);
		if (workshop != null) workshop.ChangeSectionState(houseSaveData.workshop);
		if (garden != null) garden.ChangeSectionState(houseSaveData.garden);
	}

	private void SyncSaveDataFromSections()
	{
		if (houseSaveData == null)
		{
			houseSaveData = new PlayerHouseData();
		}
		if (main != null) houseSaveData.main = main.sectionState;
		if (library != null) houseSaveData.library = library.sectionState;
		if (workshop != null) houseSaveData.workshop = workshop.sectionState;
		if (garden != null) houseSaveData.garden = garden.sectionState;
	}

	private void InvokeHouseChange()
	{
		SyncSaveDataFromSections();
		if (houseSaveData != null)
		{
			houseSaveData.isChangedFromDefault = true;
		}
		try
		{
			m_PlayerHouseChange?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouse] PlayerHouseChange failed: {ex.Message}");
		}
	}

	public void RefreshUpgradeData(bool alwaysRefresh)
	{
		var db = DelusionItemDatabase.Instance;
		if (db == null)
		{
			return;
		}
		if (!alwaysRefresh && upgradeData != null && upgradeData.Count > 0)
		{
			return;
		}
		var loaded = db.GetPlayerHouseUpgrades(houseID);
		if (loaded != null && loaded.Count > 0)
		{
			upgradeData = loaded;
		}
		UnityEngine.Debug.Log($"[PlayerHouse] upgrade data for '{houseID}': {(upgradeData != null ? upgradeData.Count : 0)} entries");
	}

	private bool HasDeed()
	{
		if (string.IsNullOrEmpty(houseDeedID))
		{
			return true;
		}
		var inv = DelusionInventory.Instance;
		return inv != null && inv.CheckItemInInventory(houseDeedID, ItemRarity.Poor, false);
	}

	private int CurrentCoin()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			return ds.characterStats.coin;
		}
		var save = DelusionSave.Instance;
		int coin = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("coin", out coin);
		}
		return coin;
	}

	private void PayCoinAmount(int amount)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			ds.ChangeCoin(-amount, false, false);
		}
	}

	public bool CheckEnoughToBuy()
	{
		return CurrentCoin() >= buyCost && HasDeed();
	}

	public void BuyHouse()
	{
		if (CheckHouseOwned())
		{
			UnityEngine.Debug.Log($"[PlayerHouse] '{houseID}' already owned");
			return;
		}
		if (!CheckEnoughToBuy())
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouse] BuyHouse '{houseID}': coin={CurrentCoin()}/{buyCost} deed={HasDeed()}");
			return;
		}
		PayCoinAmount(buyCost);
		var inv = DelusionInventory.Instance;
		if (inv != null && !string.IsNullOrEmpty(houseDeedID))
		{
			inv.RemoveItemByID(houseDeedID, ItemRarity.Poor, false, 1, false);
		}
		if (houseSaveData == null)
		{
			houseSaveData = new PlayerHouseData();
		}
		houseSaveData.isBought = true;
		houseSaveData.isChangedFromDefault = true;
		ChangeHouseState(PlayerHouseRoom.main, PlayerHouseState.unfurnished);
		InvokeHouseChange();
		UnityEngine.Debug.Log($"[PlayerHouse] bought '{houseID}' for {buyCost}");
	}

	public bool CheckHouseOwned()
	{
		return houseSaveData != null && houseSaveData.isBought;
	}

	public void ActivateHouseUI()
	{
		var panel = FindObjectOfType<PlayerHousePanel>();
		if (panel != null)
		{
			panel.CalculateHousePanel(this);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivatePlayerHousePanel(this);
		}
	}

	public void PayForUpgrade(PlayerHouseSection sectionToUpgrade)
	{
		if (sectionToUpgrade == null)
		{
			return;
		}
		if (!sectionToUpgrade.CheckUpgradeRequirementsMet())
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouse] PayForUpgrade '{sectionToUpgrade.sectionID}': requirements not met");
			return;
		}
		sectionToUpgrade.PayForNextUpgrade();
		InvokeHouseChange();
	}

	public void UpgradeHouseSection(PlayerHouseSection sectionToUpgrade)
	{
		if (sectionToUpgrade == null)
		{
			return;
		}
		if (!sectionToUpgrade.CheckUpgradeRequirementsMet())
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouse] UpgradeHouseSection '{sectionToUpgrade.sectionID}': requirements not met");
			return;
		}
		sectionToUpgrade.PayForNextUpgrade();
		InvokeHouseChange();
	}

	public void ChangeHouseState(PlayerHouseRoom roomToChange, PlayerHouseState newState)
	{
		var section = GetHouseSectionScript(roomToChange);
		if (section != null)
		{
			section.ChangeSectionState(newState);
		}
		InvokeHouseChange();
	}

	private void RefreshHouseFromRegion()
	{
		// Строительство заканчивается за ночь.
		PlayerHouseSection[] sections = new[] { main, library, workshop, garden };
		foreach (var section in sections)
		{
			if (section != null && section.sectionState == PlayerHouseState.constructing)
			{
				section.ChangeSectionState(PlayerHouseState.unfurnished);
			}
		}
		InvokeHouseChange();
	}

	private void RefreshHouseObjects(bool isChanged)
	{
		PlayerHouseSection[] sections = new[] { main, library, workshop, garden };
		foreach (var section in sections)
		{
			if (section != null)
			{
				section.ChangeSectionState(section.sectionState);
			}
		}
	}

	public void ChangeHouseFurnishState(FurnishState newFurnishings)
	{
		if (currentlyRefurnishing)
		{
			UnityEngine.Debug.LogWarning("[PlayerHouse] ChangeHouseFurnishState: already refurbishing");
			return;
		}
		if (!canBeFurnished)
		{
			UnityEngine.Debug.LogWarning("[PlayerHouse] ChangeHouseFurnishState: canBeFurnished=false");
			return;
		}
		if (CurrentCoin() < refurbishCost)
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouse] refurbish: coin {CurrentCoin()}/{refurbishCost}");
			return;
		}
		PayCoinAmount(refurbishCost);
		currentlyRefurnishing = true;
		if (houseSaveData == null)
		{
			houseSaveData = new PlayerHouseData();
		}
		houseSaveData.masterFurnishState = newFurnishings;
		PlayerHouseSection[] sections = new[] { main, library, workshop, garden };
		foreach (var section in sections)
		{
			if (section != null && section.furnishings != null)
			{
				section.furnishings.RefreshFurnishOverride(section.sectionState, newFurnishings);
			}
		}
		currentlyRefurnishing = false;
		InvokeHouseChange();
		UnityEngine.Debug.Log($"[PlayerHouse] furnish state -> {newFurnishings} cost={refurbishCost}");
	}

	public PlayerHouseSection GetHouseSectionScript(PlayerHouseRoom roomToChange)
	{
		switch (roomToChange)
		{
			case PlayerHouseRoom.library: return library;
			case PlayerHouseRoom.workshop: return workshop;
			case PlayerHouseRoom.garden: return garden;
			default: return main;
		}
	}

	object ISaveable.CaptureState()
	{
	if (houseSaveData != null && houseSaveData.isChangedFromDefault) return houseSaveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is PlayerHouseData restored) houseSaveData = restored;
	if (houseSaveData != null && houseSaveData.isChangedFromDefault) RefreshHouseObjects(true);
	}
}
