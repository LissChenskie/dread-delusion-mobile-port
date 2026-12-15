using UnityEngine;
using UnityEngine.UI;

public class ButtonPlayerHouse : MonoBehaviour
{
	public Image headerImage;

	public Text titleText;

	public Text statusText;

	public Text furnishText;

	public IconResourceNeeded[] resourceButtons;

	public IconResourceNeeded resourceCoin;

	[Header("Category Objects")]
	public GameObject resourcePanel;

	public GameObject contructionPanel;

	public GameObject completePanel;

	// Порт (batch64): кнопка секции дома — статус-панели construction/complete/resource, иконки ресурсов.
	private bool CheckItemInInv(ItemInstance itemToFind)
	{
		if (itemToFind == null)
		{
			return false;
		}
		var inv = DelusionInventory.Instance;
		return inv != null && inv.CheckItemInInventory(itemToFind.itemInstanceID, itemToFind.rarity, true);
	}

	private void DisableAllStatusPanels()
	{
		if (resourcePanel != null) resourcePanel.SetActive(false);
		if (contructionPanel != null) contructionPanel.SetActive(false);
		if (completePanel != null) completePanel.SetActive(false);
	}

	private void ToggleStatusPanel(GameObject panelOn)
	{
		DisableAllStatusPanels();
		if (panelOn != null)
		{
			panelOn.SetActive(true);
		}
	}

	public bool DisplayButtonResources(PlayerHouseUpgradeMats requiredItems)
	{
		ToggleStatusPanel(resourcePanel);
		return DisplayResources(requiredItems);
	}

	public void DisplayButtonConstruction()
	{
		ToggleStatusPanel(contructionPanel);
	}

	public void DisplayButtonComplete()
	{
		ToggleStatusPanel(completePanel);
	}

	public void DisplayKeyInfo(Sprite headerImg, string titleRef, string statusRef, string furnishRef)
	{
		if (headerImage != null)
		{
			headerImage.sprite = headerImg;
			headerImage.enabled = headerImg != null;
		}
		if (titleText != null) titleText.text = titleRef ?? "";
		if (statusText != null) statusText.text = statusRef ?? "";
		if (furnishText != null) furnishText.text = furnishRef ?? "";
	}

	private bool DisplayResources(PlayerHouseUpgradeMats requiredItems)
	{
		bool allMet = true;
		if (resourceButtons != null)
		{
			foreach (var icon in resourceButtons)
			{
				if (icon != null) icon.DisableIcon();
			}
		}
		if (requiredItems == null)
		{
			return false;
		}
		// Монеты.
		if (resourceCoin != null)
		{
			int coin = 0;
			var ds = DelusionStats.Instance;
			if (ds != null && ds.characterStats != null)
			{
				coin = ds.characterStats.coin;
			}
			bool coinMet = coin >= requiredItems.coinsNeeded;
			if (!coinMet) allMet = false;
			resourceCoin.EnableIcon(null, requiredItems.coinsNeeded, coin, coinMet);
		}
		if (requiredItems.itemsNeeded != null && resourceButtons != null)
		{
			for (int i = 0; i < requiredItems.itemsNeeded.Length && i < resourceButtons.Length; i++)
			{
				var mats = requiredItems.itemsNeeded[i];
				if (mats == null || mats.noItem)
				{
					continue;
				}
				EnableResourceIcon(mats, resourceButtons[i]);
				var inv = DelusionInventory.Instance;
				var owned = inv != null ? inv.GetItemFromInventory(mats.itemID, mats.rarity) : null;
				if (owned == null || owned.amount < mats.amount)
				{
					allMet = false;
				}
			}
		}
		return allMet;
	}

	private void EnableResourceIcon(ItemUpgradeMats itemUpgradeMats, IconResourceNeeded iconResourceNeeded)
	{
		if (itemUpgradeMats == null || iconResourceNeeded == null)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		var owned = inv != null ? inv.GetItemFromInventory(itemUpgradeMats.itemID, itemUpgradeMats.rarity) : null;
		int have = owned != null ? owned.amount : 0;
		Sprite sprite = owned != null ? owned.ReturnItemSprite() : null;
		iconResourceNeeded.EnableIcon(sprite, itemUpgradeMats.amount, have, have >= itemUpgradeMats.amount);
	}
}
