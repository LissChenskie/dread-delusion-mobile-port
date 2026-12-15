using UnityEngine;
using UnityEngine.UI;

public class RebindConfirmPanel : MonoBehaviour
{
	[SerializeField]
	private Image cancelButtonGlyph;

	private void Awake()
	{
		if (cancelButtonGlyph != null)
				{
					var art = DelusionPromptArt.instance;
					var prompts = art != null ? art.GetArtForDevice("xbox") : null;
					var sprite = prompts != null ? prompts.GetSprite("south") : null;
					if (sprite != null)
					{
						cancelButtonGlyph.sprite = sprite;
					}
				}
	}
}
