using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionRegions : MonoSingleton<DelusionRegions>
{
	[Header("Current Regions")]
	public DreadMasterRegions currentMasterRegion;

	public DreadSubRegions currentSubRegion;

	[Header("Default Regions")]
	public DreadMasterRegions defaultMasterRegion;

	public DreadSubRegions defaultSubRegion;

	[CompilerGenerated]
	private Action m_OnAnyRegionChange;

	[CompilerGenerated]
	private Action m_JustBeforeMstrRegionChange;

	[CompilerGenerated]
	private Action m_OnMasterRegionChange;

	[CompilerGenerated]
	private Action m_OnSubRegionChange;

	private bool gameJustLoaded;

	public bool playerInSubRegion;

	[Header("Maps")]
	public bool playerNearMapLandmark;

	public bool mapIsLandmark;

	public string currentMapLandmark;

	[Header("Factions")]
	public int maxReputation;

	private List<DreadMasterRegions> currentlyActiveMasterRegions;

	private List<DreadSubRegions> currentlyActiveSubRegions;

	private DeathRespawnPoint[][] regionSpawns;

	private DeathRespawnPoint[][] subRegionSpawns;

	public DreadMasterRegions lastRegionSteppedOn;

	private bool disableSaving;

	// Порт (batch73): рабочие аксессоры событий регионов.
	public event Action OnAnyRegionChange
	{
		[CompilerGenerated]
		add { m_OnAnyRegionChange += value; }
		[CompilerGenerated]
		remove { m_OnAnyRegionChange -= value; }
	}

	public event Action JustBeforeMstrRegionChange
	{
		[CompilerGenerated]
		add { m_JustBeforeMstrRegionChange += value; }
		[CompilerGenerated]
		remove { m_JustBeforeMstrRegionChange -= value; }
	}

	public event Action OnMasterRegionChange
	{
		[CompilerGenerated]
		add { m_OnMasterRegionChange += value; }
		[CompilerGenerated]
		remove { m_OnMasterRegionChange -= value; }
	}

	public event Action OnSubRegionChange
	{
		[CompilerGenerated]
		add { m_OnSubRegionChange += value; }
		[CompilerGenerated]
		remove { m_OnSubRegionChange -= value; }
	}

	// Порт (batch73): трекинг активных регионов, спавн-точек и репутаций фракций (факты faction_*).
	private void EnsureLists()
	{
		if (currentlyActiveMasterRegions == null) currentlyActiveMasterRegions = new List<DreadMasterRegions>();
		if (currentlyActiveSubRegions == null) currentlyActiveSubRegions = new List<DreadSubRegions>();
	}

	private static void InvokeSafe(Action action, string label)
	{
		if (action == null)
		{
			return;
		}
		try
		{
			action.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionRegions] {label} failed: {ex.Message}");
		}
	}

	public override void Init()
	{
		EnsureLists();
		gameJustLoaded = true;
		UnityEngine.Debug.Log($"[DelusionRegions] Init (port): master={currentMasterRegion} sub={currentSubRegion}");
	}

	public void ResetRegions()
	{
		EnsureLists();
		currentlyActiveMasterRegions.Clear();
		currentlyActiveSubRegions.Clear();
		currentMasterRegion = defaultMasterRegion;
		currentSubRegion = defaultSubRegion;
		playerInSubRegion = false;
		InvokeSafe(m_OnAnyRegionChange, "OnAnyRegionChange");
	}

	internal void OnTeleport()
	{
		UpdateRegions();
	}

	public void Update()
	{
		if (gameJustLoaded)
		{
			gameJustLoaded = false;
			UpdateRegions();
		}
	}

	public void DisableSaving(bool value)
	{
		disableSaving = value;
	}

	public void FillSpawnInfo(DeathRespawnPoint[] pts, bool isMaster, int myIndex)
	{
		if (isMaster)
		{
			if (regionSpawns == null || regionSpawns.Length <= myIndex)
			{
				var grown = new DeathRespawnPoint[Mathf.Max(myIndex + 1, 25)][];
				if (regionSpawns != null) Array.Copy(regionSpawns, grown, Mathf.Min(regionSpawns.Length, grown.Length));
				regionSpawns = grown;
			}
			regionSpawns[myIndex] = pts;
		}
		else
		{
			if (subRegionSpawns == null || subRegionSpawns.Length <= myIndex)
			{
				var grown = new DeathRespawnPoint[Mathf.Max(myIndex + 1, 23)][];
				if (subRegionSpawns != null) Array.Copy(subRegionSpawns, grown, Mathf.Min(subRegionSpawns.Length, grown.Length));
				subRegionSpawns = grown;
			}
			subRegionSpawns[myIndex] = pts;
		}
	}

	public bool CheckMasterRegion(DreadMasterRegions newRegion)
	{
		EnsureLists();
		return currentlyActiveMasterRegions.Contains(newRegion);
	}

	public bool RegisterMasterRegion(DreadMasterRegions newRegion)
	{
		EnsureLists();
		bool added = false;
		if (!currentlyActiveMasterRegions.Contains(newRegion))
		{
			currentlyActiveMasterRegions.Add(newRegion);
			added = true;
		}
		lastRegionSteppedOn = newRegion;
		ChangeMasterRegionLogic(newRegion);
		return added;
	}

	public void UnregisterMasterRegion(DreadMasterRegions newRegion)
	{
		EnsureLists();
		currentlyActiveMasterRegions.Remove(newRegion);
		DefineMasterRegionFromList();
		UpdateRegions();
	}

	public ReadOnlyCollection<DreadMasterRegions> GetCurrentlyActiveMasterRegions()
	{
		EnsureLists();
		return new ReadOnlyCollection<DreadMasterRegions>(currentlyActiveMasterRegions);
	}

	private void UpdateRegions()
	{
		EnsureLists();
		DefineMasterRegionFromList();
		int idx = (int)currentMasterRegion;
		if (regionSpawns != null && idx >= 0 && idx < regionSpawns.Length)
		{
			SetSpawnPoints(regionSpawns[idx], true);
		}
		int subIdx = (int)currentSubRegion;
		if (subRegionSpawns != null && subIdx >= 0 && subIdx < subRegionSpawns.Length)
		{
			SetSpawnPoints(subRegionSpawns[subIdx], true);
		}
	}

	private void DefineMasterRegionFromList()
	{
		EnsureLists();
		currentMasterRegion = currentlyActiveMasterRegions.Count > 0
			? currentlyActiveMasterRegions[currentlyActiveMasterRegions.Count - 1]
			: defaultMasterRegion;
	}

	private void ChangeMasterRegionLogic(DreadMasterRegions newRegion)
	{
		InvokeSafe(m_JustBeforeMstrRegionChange, "JustBeforeMstrRegionChange");
		currentMasterRegion = newRegion;
		MasterRegionChange();
	}

	public void LeaveSubRegion(DreadSubRegions oldRegion)
	{
		EnsureLists();
		currentlyActiveSubRegions.Remove(oldRegion);
		playerInSubRegion = currentlyActiveSubRegions.Count > 0;
		currentSubRegion = playerInSubRegion ? currentlyActiveSubRegions[currentlyActiveSubRegions.Count - 1] : defaultSubRegion;
		SubRegionChange();
	}

	public void ChangeSubRegion(DreadSubRegions newRegion)
	{
		SetSubRegion(newRegion);
		SubRegionChange();
	}

	private void SetSubRegion(DreadSubRegions newRegion)
	{
		EnsureLists();
		if (!currentlyActiveSubRegions.Contains(newRegion))
		{
			currentlyActiveSubRegions.Add(newRegion);
		}
		currentSubRegion = newRegion;
		playerInSubRegion = true;
	}

	public ReadOnlyCollection<DreadSubRegions> GetCurrentlyActiveSubRegions()
	{
		EnsureLists();
		return new ReadOnlyCollection<DreadSubRegions>(currentlyActiveSubRegions);
	}

	private void AnyRegionChange()
	{
		InvokeSafe(m_OnAnyRegionChange, "OnAnyRegionChange");
	}

	public void TriggerRegionEvent()
	{
		AnyRegionChange();
		InvokeSafe(m_OnMasterRegionChange, "OnMasterRegionChange");
		InvokeSafe(m_OnSubRegionChange, "OnSubRegionChange");
		NotifyMusic();
	}

	private void NotifyMusic()
	{
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.ChangeRegions((int)currentMasterRegion, (int)currentSubRegion);
		}
	}

	private void MasterRegionChange()
	{
		InvokeSafe(m_OnMasterRegionChange, "OnMasterRegionChange");
		AnyRegionChange();
		NotifyMusic();
		UpdateRegions();
	}

	private void SubRegionChange()
	{
		InvokeSafe(m_OnSubRegionChange, "OnSubRegionChange");
		AnyRegionChange();
		NotifyMusic();
	}

	private void SetSpawnPoints(DeathRespawnPoint[] deathSpawnPoints, bool isActive)
	{
		if (deathSpawnPoints == null)
		{
			return;
		}
		foreach (var point in deathSpawnPoints)
		{
			if (point != null)
			{
				point.ActivatePoint(isActive);
			}
		}
	}

	private void InitSpawnArray(DeathRespawnPoint[][] d)
	{
		regionSpawns = d;
	}

	public void EnterMapLandmark(string landmarkName, bool isLandmark)
	{
		playerNearMapLandmark = true;
		mapIsLandmark = isLandmark;
		currentMapLandmark = landmarkName;
		var ds = DelusionStats.Instance;
		if (ds != null && !string.IsNullOrEmpty(landmarkName))
		{
			ds.AddToMapList(landmarkName);
		}
		UnityEngine.Debug.Log($"[DelusionRegions] EnterMapLandmark '{landmarkName}' landmark={isLandmark}");
	}

	public void ExitMapLandmark(string landmarkName)
	{
		if (currentMapLandmark == landmarkName)
		{
			playerNearMapLandmark = false;
			mapIsLandmark = false;
			currentMapLandmark = null;
		}
	}

	public void ChangeFactionAllegiance(Factions factionToChange, int changeAmount)
	{
		int oldAmount = GetFactionFact(factionToChange);
		int newAmount = ClampReputation(oldAmount + changeAmount);
		SetFactionFact(factionToChange, newAmount);
		OnFactionChanged(factionToChange, oldAmount, newAmount);
	}

	public FactionReputations CheckFactionReputation(Factions faction)
	{
		return CheckReputationAmt(GetFactionFact(faction));
	}

	public bool CheckFactionExists(Factions faction)
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		int value;
		return save.Facts.GetFact("faction_" + faction, out value);
	}

	public string GetFactionRepAsString(Factions faction)
	{
		return CheckFactionReputation(faction).ToString();
	}

	public string GetFactionNameAsString(Factions faction)
	{
		return faction.ToString();
	}

	public void SetFactionFact(Factions faction, int value)
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			if (disableSaving)
			{
				return;
			}
			save.Facts.SetFact("faction_" + faction, ClampReputation(value));
			save.TriggerFactEvent();
		}
	}

	public int GetFactionFact(Factions faction)
	{
		var save = DelusionSave.Instance;
		int value = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("faction_" + faction, out value);
		}
		return value;
	}

	public int ClampReputation(int amount)
	{
		int max = maxReputation > 0 ? maxReputation : 100;
		return Mathf.Clamp(amount, -max, max);
	}

	private FactionReputations CheckReputationAmt(int amount)
	{
		// Оригинал (batch105, декомпиляция): полосы от maxReputation: >=3/4 Loved, >=1/2 Friendly, >=1/4 Accepted, >-1/4 Neutral, >-1/2 Disliked, >-3/4 Enemy, иначе Hated.
		int max = maxReputation > 0 ? maxReputation : 100;
		int quarter = max / 4;
		if (amount >= max - quarter) return FactionReputations.Loved;
		if (amount >= max / 2) return FactionReputations.Friendly;
		if (amount >= quarter) return FactionReputations.Accepted;
		if (amount > -quarter) return FactionReputations.Neutral;
		if (amount > -(max / 2)) return FactionReputations.Disliked;
		if (amount > -(max - quarter)) return FactionReputations.Enemy;
		return FactionReputations.Hated;
	}

	internal bool CheckIfReputationChanged(Factions faction, int oldAmount, int newAmount)
	{
		return CheckReputationAmt(oldAmount) != CheckReputationAmt(newAmount);
	}

	public void OnFactionChanged(Factions faction, int oldAmount, int newAmount)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			// Факт уже записан SetFactionFact выше — только рефреш статов (без повторного сложения).
			ds.RefreshStats();
		}
		if (CheckIfReputationChanged(faction, oldAmount, newAmount))
		{
			UnityEngine.Debug.Log($"[DelusionRegions] faction '{faction}' reputation {CheckReputationAmt(oldAmount)} -> {CheckReputationAmt(newAmount)} ({oldAmount}->{newAmount})");
		}
	}

	public string GetFactionString(Factions faction, bool isSprite, bool isContextInfo)
	{
		if (isSprite)
		{
			return "faction_" + faction;
		}
		if (isContextInfo)
		{
			return GetFactionRepAsString(faction);
		}
		return faction.ToString();
	}

	public string GetReputationString(FactionReputations rep)
	{
		return rep.ToString();
	}

	public bool CheckHostileToPlayer(Factions faction)
	{
		var rep = CheckFactionReputation(faction);
		return rep == FactionReputations.Enemy || rep == FactionReputations.Hated;
	}

	public bool CheckPlayerIsEnemy(Factions faction)
	{
		return CheckFactionReputation(faction) == FactionReputations.Enemy;
	}

	public bool CheckPlayerIsFriend(Factions faction)
	{
		var rep = CheckFactionReputation(faction);
		return rep == FactionReputations.Friendly || rep == FactionReputations.Loved || rep == FactionReputations.Accepted;
	}

	public bool isHostileToPlayerByDefault(Factions faction)
	{
		switch (faction)
		{
			case Factions.DeathGod:
			case Factions.Undead:
			case Factions.Machine:
			case Factions.Vierme:
			case Factions.CreatureSettler:
				return true;
			default:
				return false;
		}
	}

	public bool PlayerIsDisguisedAsFaction(Factions faction)
	{
		var save = DelusionSave.Instance;
		bool disguised = false;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("disguise_" + faction, out disguised);
		}
		return disguised;
	}

	private bool ItemBuffCheck(string itemToCheck)
	{
		var buffs = DelusionBuffs.Instance;
		return buffs != null && buffs.CheckItemBuffs(itemToCheck);
	}
}
