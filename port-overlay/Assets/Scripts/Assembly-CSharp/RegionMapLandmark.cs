using UnityEngine;

public class RegionMapLandmark : MonoBehaviour
{
	public string mapLandmarkTag;

	public bool isLandmark;

	// Порт (batch71): вход игрока в радиус лендмарка — запись в карту (DelusionStats.mapMarkersList).
	private void OnTriggerEnter(Collider other)
	{
	if (other.CompareTag("RegionTrigger"))
	{
		DelusionRegions.Instance.EnterMapLandmark(mapLandmarkTag, isLandmark);
		if (!DelusionStats.Instance.CheckMapList(mapLandmarkTag))
		{
			DelusionNote.Instance.StartSimpleNote("IconMap", "NOTE_LANDMARK_NEAR", false);
		}
	}
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
