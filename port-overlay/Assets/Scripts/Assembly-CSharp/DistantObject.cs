using UnityEngine;

public class DistantObject : MonoBehaviour
{
	public GameObject[] nearGraphics;

	public GameObject[] distantGraphics;

	public void ActivateNear()
	{
		SetArray(nearGraphics, true);
				SetArray(distantGraphics, false);
	}

	public void ActivateDistant()
	{
		SetArray(nearGraphics, false);
				SetArray(distantGraphics, true);
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
				{
					return;
				}
				foreach (var go in array)
				{
					if (go != null)
					{
						go.SetActive(isActive);
					}
				}
	}
}
