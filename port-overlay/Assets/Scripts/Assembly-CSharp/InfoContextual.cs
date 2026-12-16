using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoContextual : MonoBehaviour
{
	public enum InfoContextType
	{
		inventoryItem = 0,
		statsAndNotes = 1,
		questContent = 2
	}

	public bool isAlwaysActive;

	public InfoContextType infoContextType;

	public ItemInstance itemInstance;

	public GameObject itemParent;

	public Image itemImage;

	public Text ItemNameText;

	public Text ItemStatsText;

	public TextMeshProUGUI ItemDescriptionText;

	public GameObject itemUseButton;

	public GameObject questParent;

	public TextMeshProUGUI questDescriptionText;

	protected Color normalColour;

	protected Color disabledColour;

	private readonly StringBuilder sb;

	// Порт (batch53): тултип предмета/квеста поверх инвентаря.
	private void Awake()
	{
		if (itemImage != null)
		{
			normalColour = itemImage.color;
		}
		if (!isAlwaysActive)
		{
			gameObject.SetActive(false);
		}
	}

	private void OnEnable()
	{
	HideTooltip();
	}

	public void ShowTooltip(ItemInstance itemInst)
	{
		itemInstance = itemInst;
		if (itemInst == null)
		{
			HideTooltip();
			return;
		}
		gameObject.SetActive(true);
		if (itemParent != null)
		{
			itemParent.SetActive(true);
		}
		if (questParent != null)
		{
			questParent.SetActive(false);
		}
		if (itemImage != null)
		{
			itemImage.sprite = itemInst.ReturnItemSprite();
			itemImage.enabled = itemImage.sprite != null;
		}
		if (ItemNameText != null)
		{
			ItemNameText.text = itemInst.ReturnItemName();
		}
		if (ItemStatsText != null)
		{
			ItemStatsText.text = BuildItemStats(itemInst);
		}
		if (ItemDescriptionText != null)
		{
			ItemDescriptionText.text = BuildItemDescription(itemInst);
		}
		if (itemUseButton != null)
		{
			itemUseButton.SetActive(itemInst.item != null && (itemInst.item.usableEquip || itemInst.item.itemCategory == ItemCategory.USEABLE || itemInst.item.itemCategory == ItemCategory.SPELL));
		}
	}

	public void ShowQuestTooltip(Task task)
	{
		if (task == null)
		{
			HideTooltip();
			return;
		}
		gameObject.SetActive(true);
		if (itemParent != null)
		{
			itemParent.SetActive(false);
		}
		if (questParent != null)
		{
			questParent.SetActive(true);
		}
		string desc = task.activeStage != null ? task.activeStage.stageDescription : "";
		if (questDescriptionText != null)
		{
			questDescriptionText.text = !string.IsNullOrEmpty(task.taskTitle) ? task.taskTitle + "\n" + desc : desc;
		}
	}

	public void ShowGeneralTooltip(string title, string description)
	{
		gameObject.SetActive(true);
		if (ItemNameText != null)
		{
			ItemNameText.text = title ?? "";
		}
		if (ItemDescriptionText != null)
		{
			ItemDescriptionText.text = description ?? "";
		}
	}

	private string BuildItemDescription(ItemInstance itemInst)
	{
		if (itemInst == null)
		{
			return "";
		}
		return itemInst.ReturnItemDescription() ?? "";
	}

	private string GetText(string key)
	{
		var tf = DelusionTextFiles.Instance;
		return tf != null ? tf.GetText(key) : (key ?? "");
	}

	public void UseItemButton()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null && itemInstance != null)
		{
			inv.UseItemFromJournal(itemInstance);
		}
	}

	private string BuildItemStats(ItemInstance itemInst)
	{
		if (itemInst == null)
		{
			return "";
		}
		var sbLocal = new StringBuilder();
		int buy = itemInst.ReturnItemBuyValue();
		if (buy > 0)
		{
			sbLocal.Append("Value: ").Append(buy).Append('\n');
		}
		int stat = itemInst.ReturnStatValue();
		if (stat != 0)
		{
			sbLocal.Append("Stat: ").Append(stat).Append('\n');
		}
		if (itemInst.amount > 1)
		{
			sbLocal.Append("Amount: x").Append(itemInst.amount);
		}
		return sbLocal.ToString();
	}

	public void HideTooltip()
	{
		if (!isAlwaysActive)
		{
			gameObject.SetActive(false);
		}
		else
		{
			if (ItemNameText != null) ItemNameText.text = "";
			if (ItemStatsText != null) ItemStatsText.text = "";
			if (ItemDescriptionText != null) ItemDescriptionText.text = "";
		}
	}
}
