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
	headerImage.sprite = newSprite;
	}

	public void UpdateText(string title, string story, string stat, string desc)
	{
	storyTitle.text = title;
	storyText.text = story;
	statTitle.text = stat;
	statText.text = desc;
	}
}
