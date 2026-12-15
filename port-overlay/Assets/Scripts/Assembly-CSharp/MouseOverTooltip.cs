using UnityEngine;
using UnityEngine.EventSystems;

public class MouseOverTooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler
{
	public InfoContextual infoContextual;

	public string titleKey;

	public string descriptionKey;

	private string titleStr;

	private string descriptionStr;

	[Header("Warning: assigning these will override other values.")]
	public CharStatSlot charStatSlot;

	public BuffCooldownIcon buffIcon;

	// Порт (batch71): тултип по ключам локализации (InfoContextual.ShowGeneralTooltip).
	private void Start()
	{
		RefreshText();
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
		RefreshText();
	}

	private void RefreshText()
	{
		titleStr = GetString(titleKey);
		descriptionStr = GetString(descriptionKey);
	}

	public void CalculateBuffSlot()
	{
		if (buffIcon != null)
		{
			titleStr = buffIcon.gameObject.name;
			var buffs = DelusionBuffs.Instance;
			descriptionStr = buffs != null ? buffs.GetBuffContextText(buffIcon.gameObject.name, false) : titleStr;
		}
	}

	private void CalculateCharStatSlot()
	{
		if (charStatSlot != null)
		{
			titleStr = charStatSlot.gameObject.name;
			descriptionStr = titleStr;
		}
	}

	private string GetString(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return "";
		}
		var tf = DelusionTextFiles.Instance;
		return tf != null ? tf.GetText(key) : key;
	}

	private void ShowTooltipData()
	{
		if (infoContextual != null)
		{
			infoContextual.ShowGeneralTooltip(titleStr, descriptionStr);
		}
	}

	private void HideTooltipData()
	{
		if (infoContextual != null)
		{
			infoContextual.HideTooltip();
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		ShowTooltipData();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		HideTooltipData();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		ShowTooltipData();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		ShowTooltipData();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		HideTooltipData();
	}

	public void OnPointerExitMapLandmark(PointerEventData eventData)
	{
		HideTooltipData();
	}
}
