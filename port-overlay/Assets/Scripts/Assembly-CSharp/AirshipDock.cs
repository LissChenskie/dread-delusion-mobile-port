using System.Collections.Generic;
using UnityEngine;

public class AirshipDock : MonoBehaviour
{
	public string id;

	public bool canManuallyDock;

	public GameObject indicator;

	private static Dictionary<string, AirshipDock> allDocks;

	// Порт (batch60): реестр доков дирижабля по id.
	private void Register()
	{
		if (allDocks == null)
		{
			allDocks = new Dictionary<string, AirshipDock>();
		}
		if (!string.IsNullOrEmpty(id))
		{
			allDocks[id] = this;
		}
	}

	private void Unregister()
	{
		if (allDocks != null && !string.IsNullOrEmpty(id))
		{
			allDocks.Remove(id);
		}
	}

	private void OnEnable()
	{
		Register();
	}

	private void OnDisable()
	{
		Unregister();
	}

	public static void ShowIndicators(bool v)
	{
		if (allDocks == null)
		{
			return;
		}
		foreach (var dock in allDocks.Values)
		{
			if (dock != null && dock.indicator != null)
			{
				dock.indicator.SetActive(v);
			}
		}
	}

	public static AirshipDock GetDock(string id)
	{
		if (allDocks == null || string.IsNullOrEmpty(id))
		{
			return null;
		}
		AirshipDock dock;
		return allDocks.TryGetValue(id, out dock) ? dock : null;
	}

	public string DisplayName()
	{
		// Локализованное имя дока — позже (DelusionTextFiles); пока id.
		return id;
	}

	public static AirshipDock GetClosestDock(Vector3 position)
	{
		AirshipDock best = null;
		float bestDist = float.MaxValue;
		if (allDocks != null)
		{
			foreach (var dock in allDocks.Values)
			{
				if (dock == null)
				{
					continue;
				}
				float d = Vector3.Distance(dock.transform.position, position);
				if (d < bestDist)
				{
					bestDist = d;
					best = dock;
				}
			}
		}
		if (best == null)
		{
			// Реестр пуст (доки ещё не OnEnable) — поиск по сцене.
			foreach (var dock in FindObjectsOfType<AirshipDock>())
			{
				float d = Vector3.Distance(dock.transform.position, position);
				if (d < bestDist)
				{
					bestDist = d;
					best = dock;
				}
			}
		}
		return best;
	}
}
