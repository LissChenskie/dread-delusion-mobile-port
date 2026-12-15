using UnityEngine;
using UnityEngine.UI;

public class DebugRegionDisplay : MonoBehaviour
{
	public Text text;

	private void Update()
	{
		if (text == null)
				{
					return;
				}
				var regions = DelusionRegions.Instance;
				text.text = regions != null ? $"{regions.currentMasterRegion} / {regions.currentSubRegion}" : "no regions";
	}
}
