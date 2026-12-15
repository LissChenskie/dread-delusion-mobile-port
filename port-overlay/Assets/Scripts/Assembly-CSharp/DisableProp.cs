using UnityEngine;

public class DisableProp : MonoBehaviour
{
	public GameObject[] propsToDisable;

	// Порт (batch81): near-LOD пропы включены, distant — выключены.
	public void ActivateNear()
	{
		SetArray(propsToDisable, true);
	}

	public void ActivateDistant()
	{
		SetArray(propsToDisable, false);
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
