using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHousePanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedRefurbish_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerHousePanel _003C_003E4__this;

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
		public _003CDelayedRefurbish_003Ed__30(int _003C_003E1__state)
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

	public PlayerHouse currentPlayerHouse;

	public ButtonPlayerHouse[] playerHouseButtons;

	public GameObject furnitureParentObj;

	public GameObject furnitureUnionBtn;

	public GameObject furnitureUnionBtn_selected;

	public GameObject furnitureOutlawBtn;

	public GameObject furnitureOutlawBtn_selected;

	public GameObject furnitureEndlessBtn;

	public GameObject furnitureEndlessBtn_selected;

	public GameObject furnitureCwkBtn;

	public GameObject furnitureCwkBtn_selected;

	public GameObject furnitureDisabledBtn;

	public GameObject furnitureRedecorateBtn;

	public GameObject refurbishCostMet;

	public Text refurbishCost;

	public FurnishState pendingFurnishUpgrade;

	public string pendingSectionUpgradeText;

	public PlayerHouseSection pendingSectionUpgrade;

	// Порт (batch64): панель дома — кнопки секций, темы мебели, confirm-flow через DelusionMenu.
	public void CalculateHousePanel(PlayerHouse currentHouse)
	{
		currentPlayerHouse = currentHouse;
		gameObject.SetActive(true);
		CalculateFurnishings();
		CurrentlyRefurbishing();
		if (playerHouseButtons != null && currentHouse != null)
		{
			PlayerHouseSection[] sections = new[] { currentHouse.main, currentHouse.library, currentHouse.workshop, currentHouse.garden };
			for (int i = 0; i < playerHouseButtons.Length && i < sections.Length; i++)
			{
				ToggleUpgradeButton(sections[i], i);
			}
		}
		UnityEngine.Debug.Log($"[PlayerHousePanel] CalculateHousePanel house={(currentHouse != null ? currentHouse.houseID : "null")}");
	}

	private void CalculateFurnishings()
	{
		if (furnitureParentObj != null)
		{
			furnitureParentObj.SetActive(currentPlayerHouse != null && currentPlayerHouse.canBeFurnished);
		}
		CheckFurnishingButton(furnitureUnionBtn, furnitureUnionBtn_selected, "houseTheme_union", null, FurnishState.union);
		CheckFurnishingButton(furnitureOutlawBtn, furnitureOutlawBtn_selected, "houseTheme_outlaw", null, FurnishState.outlaw);
		CheckFurnishingButton(furnitureEndlessBtn, furnitureEndlessBtn_selected, "houseTheme_endless", null, FurnishState.endless);
		CheckFurnishingButton(furnitureCwkBtn, furnitureCwkBtn_selected, "houseTheme_clockwork", null, FurnishState.clockwork);
		if (furnitureDisabledBtn != null)
		{
			furnitureDisabledBtn.SetActive(currentPlayerHouse != null && !currentPlayerHouse.canBeFurnished);
		}
	}

	private bool CheckFurnishingButton(GameObject buttonObj, GameObject selectedObj, string factToCheck, string itemIDtoCheck, FurnishState thisState)
	{
		bool unlocked = currentPlayerHouse != null && currentPlayerHouse.bypassFurnitureUnlockFacts;
		var save = DelusionSave.Instance;
		if (!unlocked && save != null && save.Facts != null && !string.IsNullOrEmpty(factToCheck))
		{
			bool factValue;
			unlocked = save.Facts.GetFact(factToCheck, out factValue) && factValue;
		}
		if (!unlocked && !string.IsNullOrEmpty(itemIDtoCheck))
		{
			var inv = DelusionInventory.Instance;
			unlocked = inv != null && inv.CheckItemInInventory(itemIDtoCheck, ItemRarity.Poor, false);
		}
		bool selected = currentPlayerHouse != null && currentPlayerHouse.houseSaveData != null && currentPlayerHouse.houseSaveData.masterFurnishState == thisState;
		if (buttonObj != null)
		{
			buttonObj.SetActive(unlocked);
		}
		if (selectedObj != null)
		{
			selectedObj.SetActive(unlocked && selected);
		}
		return unlocked;
	}

	private void CurrentlyRefurbishing()
	{
		bool refurbishing = currentPlayerHouse != null && currentPlayerHouse.currentlyRefurnishing;
		if (refurbishCostMet != null)
		{
			refurbishCostMet.SetActive(refurbishing);
		}
		if (refurbishCost != null && currentPlayerHouse != null)
		{
			refurbishCost.text = currentPlayerHouse.refurbishCost.ToString();
		}
	}

	private void ToggleUpgradeButton(PlayerHouseSection houseSection, int arrayNum)
	{
		if (playerHouseButtons == null || arrayNum < 0 || arrayNum >= playerHouseButtons.Length)
		{
			return;
		}
		CalculateUpgradeButton(houseSection, playerHouseButtons[arrayNum]);
	}

	private void CalculateUpgradeButton(PlayerHouseSection houseSection, ButtonPlayerHouse houseButton)
	{
		if (houseButton == null)
		{
			return;
		}
		if (houseSection == null)
		{
			houseButton.gameObject.SetActive(false);
			return;
		}
		houseButton.gameObject.SetActive(true);
		houseButton.DisplayKeyInfo(houseSection.imageUI, houseSection.HeaderRef, houseSection.sectionState.ToString(), "");
		switch (houseSection.sectionState)
		{
			case PlayerHouseState.constructing:
				houseButton.DisplayButtonConstruction();
				break;
			case PlayerHouseState.furnished:
				houseButton.DisplayButtonComplete();
				break;
			default:
				var next = houseSection.GetNextUpgrade();
				if (next != null)
				{
					houseButton.DisplayButtonResources(next);
				}
				else
				{
					houseButton.DisplayButtonComplete();
				}
				break;
		}
	}

	private bool CheckFurnishCostMet()
	{
		if (currentPlayerHouse == null)
		{
			return false;
		}
		var ds = DelusionStats.Instance;
		int coin = ds != null && ds.characterStats != null ? ds.characterStats.coin : 0;
		return coin >= currentPlayerHouse.refurbishCost;
	}

	private void ConfirmFurnish(FurnishState newFurnish)
	{
		pendingFurnishUpgrade = newFurnish;
		var menu = DelusionMenu.Instance;
		if (menu != null)
		{
			menu.ActivateConfirm_NewFurnishings();
		}
		else
		{
			UpgradeFurniture();
		}
	}

	private bool CheckUpgradePossible(PlayerHouseSection sectionToUpgrade)
	{
		return sectionToUpgrade != null && sectionToUpgrade.CheckUpgradeRequirementsMet();
	}

	private void ConfirmUpgrade(PlayerHouseSection sectionToUpgrade)
	{
		pendingSectionUpgrade = sectionToUpgrade;
		var next = sectionToUpgrade != null ? sectionToUpgrade.GetNextUpgrade() : null;
		pendingSectionUpgradeText = next != null ? $"Upgrade for {next.coinsNeeded} coins?" : "";
		var menu = DelusionMenu.Instance;
		if (menu != null)
		{
			menu.ActivateConfirm_NewHouseUpgrade();
		}
		else
		{
			UpgradeHouseSection();
		}
	}

	public void UpgradeHouseSection()
	{
		if (currentPlayerHouse == null || pendingSectionUpgrade == null)
		{
			return;
		}
		currentPlayerHouse.PayForUpgrade(pendingSectionUpgrade);
		pendingSectionUpgrade = null;
		CalculateHousePanel(currentPlayerHouse);
	}

	public void UpgradeFurniture()
	{
		if (currentPlayerHouse == null)
		{
			return;
		}
		if (!CheckFurnishCostMet())
		{
			UnityEngine.Debug.LogWarning($"[PlayerHousePanel] UpgradeFurniture: refurbish cost not met ({currentPlayerHouse.refurbishCost})");
			return;
		}
		currentPlayerHouse.ChangeHouseFurnishState(pendingFurnishUpgrade);
		CalculateFurnishings();
	}

	[IteratorStateMachine(typeof(_003CDelayedRefurbish_003Ed__30))]
	private IEnumerator DelayedRefurbish()
	{
	yield return 1;
	CurrentlyRefurbishing();
	}

	public void UpgrateBtn_Main()
	{
		if (currentPlayerHouse != null) ConfirmUpgrade(currentPlayerHouse.main);
	}

	public void UpgrateBtn_Library()
	{
		if (currentPlayerHouse != null) ConfirmUpgrade(currentPlayerHouse.library);
	}

	public void UpgrateBtn_Workshop()
	{
		if (currentPlayerHouse != null) ConfirmUpgrade(currentPlayerHouse.workshop);
	}

	public void UpgrateBtn_Garden()
	{
		if (currentPlayerHouse != null) ConfirmUpgrade(currentPlayerHouse.garden);
	}

	public void FurnitureBtn_Info()
	{
		UnityEngine.Debug.Log("[PlayerHousePanel] FurnitureBtn_Info (port): info panel pending");
	}

	public void FurnitureBtn_Construction()
	{
		ConfirmFurnish(FurnishState.unfurnished);
	}

	public void FurnitureBtn_Disabled()
	{
		UnityEngine.Debug.Log("[PlayerHousePanel] FurnitureBtn_Disabled (port): house cannot be furnished yet");
	}

	public void FurnitureBtn_Union()
	{
		ConfirmFurnish(FurnishState.union);
	}

	public void FurnitureBtn_Outlaw()
	{
		ConfirmFurnish(FurnishState.outlaw);
	}

	public void FurnitureBtn_Endless()
	{
		ConfirmFurnish(FurnishState.endless);
	}

	public void FurnitureBtn_Clockwork()
	{
		ConfirmFurnish(FurnishState.clockwork);
	}

	public void Btn_Exit()
	{
		gameObject.SetActive(false);
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCharPanelCanvas(DelusionGUI.GamePanelState.inactive);
			gui.UpdateMainGameState();
		}
	}
}
