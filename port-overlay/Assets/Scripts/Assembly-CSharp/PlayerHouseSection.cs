using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerHouseSection : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedObjectActivate_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerHouseSection _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedObjectActivate_003Ed__19(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CDelayedRestCheck_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerHouseSection _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedRestCheck_003Ed__14(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	[Header("Essential Info")]
	public PlayerHouse masterHouse;

	public string sectionID;

	public PlayerHouseRoom sectionType;

	[Header("UI Info")]
	public Sprite imageUI;

	public string HeaderRef;

	public PlayerHouseState sectionState;

	public GameObject[] unbuiltObjects;

	public GameObject[] constructionObjects;

	public GameObject[] builtObjects;

	[Header("Section Furnishings")]
	public PlayerHouseFurnishings furnishings;

	[Header("Upgrade Data")]
	public List<PlayerHouseUpgradeMats> sectionUpgrades;

	private bool isInitiated;

	// Порт (batch64): секция дома — состояния unbuilt/constructing/unfurnished/furnished, апгрейды за материалы.
	private bool m_subscribed;

	private void Start()
	{
		if (masterHouse == null)
		{
			masterHouse = GetComponentInParent<PlayerHouse>();
		}
		isInitiated = true;
		OnHouseRefresh_Activate();
	}

	public void OnEnable()
	{
		if (masterHouse == null)
		{
			masterHouse = GetComponentInParent<PlayerHouse>();
		}
		if (masterHouse != null && !m_subscribed)
		{
			masterHouse.PlayerHouseChange += OnHouseRefreshed;
			m_subscribed = true;
		}
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.OnRest -= OnPlayerRest;
			dn.OnRest += OnPlayerRest;
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedRestCheck_003Ed__14))]
	private IEnumerator DelayedRestCheck()
	{
	yield return null;
	if (masterHouse == null) yield break;
	if ((int)sectionState != 1) yield break;
	if (masterHouse == null) yield break;
	switch (sectionState)
	{
		case PlayerHouseState.unbuilt:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)1);
			break;
		case PlayerHouseState.constructing:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)2);
			break;
		case PlayerHouseState.unfurnished:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)3);
			break;
	}
	}

	private void OnDestroy()
	{
		if (masterHouse != null && m_subscribed)
		{
			masterHouse.PlayerHouseChange -= OnHouseRefreshed;
			m_subscribed = false;
		}
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.OnRest -= OnPlayerRest;
		}
	}

	private void OnPlayerRest()
	{
	if ((int)sectionState != 1) return;
	if (masterHouse == null) return;
	switch (sectionState)
	{
		case PlayerHouseState.unbuilt:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)1);
			break;
		case PlayerHouseState.constructing:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)2);
			break;
		case PlayerHouseState.unfurnished:
			masterHouse.ChangeHouseState(sectionType, (PlayerHouseState)3);
			break;
	}
	}

	public void ChangeSectionState(PlayerHouseState newState)
	{
		sectionState = newState;
		if (masterHouse != null && masterHouse.houseSaveData != null)
		{
			var data = masterHouse.houseSaveData;
			switch (sectionType)
			{
				case PlayerHouseRoom.library: data.library = newState; break;
				case PlayerHouseRoom.workshop: data.workshop = newState; break;
				case PlayerHouseRoom.garden: data.garden = newState; break;
				default: data.main = newState; break;
			}
			data.isChangedFromDefault = true;
		}
		OnHouseRefresh_Activate();
		var masterFurnish = masterHouse != null && masterHouse.houseSaveData != null ? masterHouse.houseSaveData.masterFurnishState : FurnishState.unfurnished;
		CalculateFurnishings(newState, masterFurnish);
		UnityEngine.Debug.Log($"[PlayerHouseSection] '{sectionID}' -> {newState}");
	}

	private void OnHouseRefreshed()
	{
		OnHouseRefresh_Activate();
	}

	[IteratorStateMachine(typeof(_003CDelayedObjectActivate_003Ed__19))]
	private IEnumerator DelayedObjectActivate()
	{
	yield return null;
	OnHouseRefresh_Activate();
	}

	private void OnHouseRefresh_Activate()
	{
		DisableAllObjects();
		GameObject[] target = null;
		switch (sectionState)
		{
			case PlayerHouseState.unbuilt:
				target = unbuiltObjects;
				break;
			case PlayerHouseState.constructing:
				target = constructionObjects;
				break;
			default:
				target = builtObjects;
				break;
		}
		if (target != null)
		{
			foreach (var go in target)
			{
				if (go != null) go.SetActive(true);
			}
		}
	}

	private void CalculateFurnishings(PlayerHouseState sectionState, FurnishState masterFurnishState)
	{
		if (furnishings != null)
		{
			furnishings.RefreshFurnishOverride(sectionState, masterFurnishState);
		}
	}

	private void DisableAllObjects()
	{
		GameObject[][] groups = new[] { unbuiltObjects, constructionObjects, builtObjects };
		foreach (var group in groups)
		{
			if (group == null) continue;
			foreach (var go in group)
			{
				if (go != null) go.SetActive(false);
			}
		}
	}

	private List<PlayerHouseUpgradeMats> GetAllUpgradeData()
	{
		if (sectionUpgrades != null && sectionUpgrades.Count > 0)
		{
			return sectionUpgrades;
		}
		var result = new List<PlayerHouseUpgradeMats>();
		if (masterHouse != null && masterHouse.upgradeData != null)
		{
			foreach (var entry in masterHouse.upgradeData)
			{
				if (entry != null && entry.sectionID == sectionID)
				{
					result.Add(entry);
				}
			}
		}
		return result;
	}

	private int CurrentBuiltLevel()
	{
		switch (sectionState)
		{
			case PlayerHouseState.unbuilt: return 0;
			case PlayerHouseState.unfurnished: return 1;
			default: return -1;
		}
	}

	public PlayerHouseUpgradeMats GetNextUpgrade()
	{
		int level = CurrentBuiltLevel();
		if (level < 0)
		{
			return null;
		}
		return GetLevel(level);
	}

	public bool CheckUpgradeRequirementsMet()
	{
		var next = GetNextUpgrade();
		if (next == null)
		{
			return false;
		}
		int coin = 0;
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			coin = ds.characterStats.coin;
		}
		else
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null) save.Facts.GetFact("coin", out coin);
		}
		if (coin < next.coinsNeeded)
		{
			return false;
		}
		if (next.itemsNeeded != null)
		{
			foreach (var mats in next.itemsNeeded)
			{
				if (!CheckItemGot(mats))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void PayForNextUpgrade()
	{
		var next = GetNextUpgrade();
		if (next == null)
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouseSection] '{sectionID}': no next upgrade");
			return;
		}
		if (!CheckUpgradeRequirementsMet())
		{
			UnityEngine.Debug.LogWarning($"[PlayerHouseSection] '{sectionID}' lvl{next.upgradeLevel}: requirements not met");
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null && next.coinsNeeded > 0)
		{
			ds.ChangeCoin(-next.coinsNeeded, false, false);
		}
		if (next.itemsNeeded != null)
		{
			foreach (var mats in next.itemsNeeded)
			{
				DepleteItem(mats);
			}
		}
		ChangeSectionState(PlayerHouseState.constructing);
		UnityEngine.Debug.Log($"[PlayerHouseSection] '{sectionID}' paid lvl{next.upgradeLevel} coins={next.coinsNeeded} -> constructing");
	}

	private bool CheckItemGot(ItemUpgradeMats itemUpgradeMats)
	{
		if (itemUpgradeMats == null || itemUpgradeMats.noItem || string.IsNullOrEmpty(itemUpgradeMats.itemID))
		{
			return true;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return false;
		}
		var owned = inv.GetItemFromInventory(itemUpgradeMats.itemID, itemUpgradeMats.rarity);
		return owned != null && owned.amount >= itemUpgradeMats.amount;
	}

	private void DepleteItem(ItemUpgradeMats itemUpgradeMats)
	{
		if (itemUpgradeMats == null || itemUpgradeMats.noItem || string.IsNullOrEmpty(itemUpgradeMats.itemID))
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.RemoveItemByID(itemUpgradeMats.itemID, itemUpgradeMats.rarity, true, itemUpgradeMats.amount, false);
		}
	}

	private bool CheckItemInInv(ItemInstance itemToFind)
	{
		if (itemToFind == null)
		{
			return false;
		}
		var inv = DelusionInventory.Instance;
		return inv != null && inv.CheckItemInInventory(itemToFind.itemInstanceID, itemToFind.rarity, true);
	}

	private PlayerHouseUpgradeMats GetLevel(int level)
	{
		var all = GetAllUpgradeData();
		if (all == null)
		{
			return null;
		}
		foreach (var entry in all)
		{
			if (entry != null && entry.upgradeLevel == level)
			{
				return entry;
			}
		}
		return null;
	}
}
