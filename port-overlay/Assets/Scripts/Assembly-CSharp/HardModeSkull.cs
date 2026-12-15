using UnityEngine;
using UnityEngine.UI;

public class HardModeSkull : MonoBehaviour
{
	public Image image;

	private void OnEnable()
	{
		bool hardMode = false;
				var ds = DelusionStats.Instance;
				if (ds != null && ds.characterStats != null)
				{
					hardMode = ds.characterStats.charHardMode;
				}
				if (image != null)
				{
					image.gameObject.SetActive(hardMode);
					image.enabled = hardMode;
				}
	}
}
