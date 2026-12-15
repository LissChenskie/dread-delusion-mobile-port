using UnityEngine;

public class RegionMapLandmark : MonoBehaviour
{
	public string mapLandmarkTag;

	public bool isLandmark;

	// Порт (batch71): вход игрока в радиус лендмарка — запись в карту (DelusionStats.mapMarkersList).
	private void OnTriggerEnter(Collider other)
	{
		if (other == null || string.IsNullOrEmpty(mapLandmarkTag))
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null && !ds.CheckMapList(mapLandmarkTag))
		{
			ds.AddToMapList(mapLandmarkTag);
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				if (isLandmark)
				{
					int landmarks;
					save.Facts.GetFact("landmarksCollected", out landmarks);
					save.Facts.SetFact("landmarksCollected", landmarks + 1);
				}
				int charts;
				save.Facts.GetFact("chartsCollected", out charts);
				save.Facts.SetFact("chartsCollected", charts + 1);
				save.TriggerFactEvent();
			}
			UnityEngine.Debug.Log($"[RegionMapLandmark] discovered '{mapLandmarkTag}' landmark={isLandmark}");
		}
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
