using UnityEngine;

public class StaminaUI_FlashRed : MonoBehaviour
{
	public CanvasGroup redFlash1;

	public CanvasGroup redFlash2;

	// Порт (batch46): красные вспышки стамины при низком запасе.
	private void Update()
	{
		ReduceAlpha(redFlash1);
		ReduceAlpha(redFlash2);
	}

	private void ReduceAlpha(CanvasGroup alphaGroup)
	{
		if (alphaGroup != null && alphaGroup.alpha > 0f)
		{
			alphaGroup.alpha = Mathf.Max(0f, alphaGroup.alpha - Time.unscaledDeltaTime * 1.5f);
		}
	}

	public void EnableFlashes()
	{
		if (redFlash1 != null)
		{
			redFlash1.alpha = 1f;
		}
		if (redFlash2 != null)
		{
			redFlash2.alpha = 1f;
		}
	}
}
