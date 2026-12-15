using UnityEngine;
using UnityEngine.UI;

public class PlatformSpecificImage : MonoBehaviour
{
	[SerializeField]
	private Image targetImage;

	[SerializeField]
	private Sprite xboxSprite;

	[SerializeField]
	private Sprite playStationSprite;

	private void Awake()
	{
		if (targetImage == null)
				{
					targetImage = GetComponent<Image>();
				}
				if (targetImage == null)
				{
					return;
				}
				bool playStation = IsPlayStationPlatform();
				var sprite = playStation ? playStationSprite : xboxSprite;
				if (sprite != null)
				{
					targetImage.sprite = sprite;
				}
				UnityEngine.Debug.Log($"[PlatformSpecificImage] '{name}': platform={(playStation ? "PlayStation" : "Xbox/PC")}");
	}
	private bool IsPlayStationPlatform()
	{
		string platform = UnityEngine.SystemInfo.deviceModel ?? "";
		string lower = platform.ToLowerInvariant();
		return lower.Contains("playstation") || lower.Contains("ps4") || lower.Contains("ps5");
	}
}
