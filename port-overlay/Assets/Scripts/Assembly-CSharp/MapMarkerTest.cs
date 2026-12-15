using UnityEngine;

public class MapMarkerTest : MonoBehaviour
{
	public string mapMarker;

	public void PlayerUse()
	{
		var ds = DelusionStats.Instance;
				if (ds != null && !string.IsNullOrEmpty(mapMarker))
				{
					ds.AddToMapList(mapMarker);
					UnityEngine.Debug.Log($"[MapMarkerTest] '{name}': added map marker '{mapMarker}'");
				}
	}
}
