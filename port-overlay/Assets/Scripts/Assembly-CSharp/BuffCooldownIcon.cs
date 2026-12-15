using UnityEngine;
using UnityEngine.UI;

public class BuffCooldownIcon : MonoBehaviour
{
	public Slider cooldownSlider;

	public Image buffSprite;

	public string titleText;

	public string infoText;

	public MouseOverTooltip tooltip;

	// Порт (batch75): иконка кулдауна баффа со слайдером остатка.
	public void UpdateIcon(string buffID, float sliderMax, float sliderCurrent, Sprite newSprite)
	{
		if (buffSprite != null)
		{
			buffSprite.sprite = newSprite;
			buffSprite.enabled = newSprite != null;
		}
		if (cooldownSlider != null)
		{
			cooldownSlider.maxValue = sliderMax > 0f ? sliderMax : 1f;
			cooldownSlider.value = sliderCurrent;
		}
		var buffs = DelusionBuffs.Instance;
		titleText = buffs != null ? buffs.GetBuffContextText(buffID, true) : buffID;
		infoText = buffs != null ? buffs.GetBuffContextText(buffID, false) : buffID;
		if (tooltip != null)
		{
			tooltip.titleKey = titleText;
			tooltip.descriptionKey = infoText;
		}
	}
}
