using UnityEngine;

public class DisableSnow : MonoBehaviour
{
	public GameObject[] regularGraphics;

	public GameObject[] snowGraphics;

	// Порт (batch82): снеговая графика пропа.
	public void ActivateSnowGfx()
	{
		SetArray(snowGraphics, true);
		SetArray(regularGraphics, false);
		gameObject.SetActive(true);
	}

	public void DisableSnowGfx()
	{
		SetArray(snowGraphics, false);
		SetArray(regularGraphics, true);
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isActive);
		}
	}
}
