using UnityEngine;
using UnityEngine.UI;

public class IconResourceNeeded : MonoBehaviour
{
	public CanvasGroup containerGroup;

	public CanvasGroup selectedImage;

	public Image itemImage;

	public Text itemText;

	// Порт (batch64): иконка требуемого ресурса с количеством и подсветкой нехватки.
	public void DisableIcon()
	{
		if (containerGroup != null)
		{
			containerGroup.alpha = 0f;
		}
		gameObject.SetActive(false);
	}

	public void EnableIcon(Sprite newSprite, int newValue, int currentValue, bool requirementsMet)
	{
		gameObject.SetActive(true);
		if (itemImage != null)
		{
			itemImage.sprite = newSprite;
			itemImage.enabled = newSprite != null;
		}
		if (itemText != null)
		{
			itemText.text = $"{currentValue}/{newValue}";
			itemText.color = requirementsMet ? Color.white : Color.red;
		}
		if (containerGroup != null)
		{
			containerGroup.alpha = 1f;
		}
		if (selectedImage != null)
		{
			selectedImage.alpha = requirementsMet ? 0f : 1f;
		}
	}
}
