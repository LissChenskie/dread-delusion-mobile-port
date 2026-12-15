using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonCharCreation : MonoBehaviour
{
	public Image headerImage;

	public TextMeshProUGUI storyTitle;

	public TextMeshProUGUI storyText;

	public TextMeshProUGUI statTitle;

	public TextMeshProUGUI statText;

	// Порт (batch68): кнопка выбора бэкстори при создании персонажа.
	public void UpdateImage(Sprite newSprite)
	{
		if (headerImage != null)
		{
			headerImage.sprite = newSprite;
			headerImage.enabled = newSprite != null;
		}
	}

	public void UpdateText(string title, string story, string stat, string desc)
	{
		if (storyTitle != null) storyTitle.text = title ?? "";
		if (storyText != null) storyText.text = story ?? "";
		if (statTitle != null) statTitle.text = stat ?? "";
		if (statText != null) statText.text = desc ?? "";
	}
}
