using UnityEngine;

public class AirshipDockingPoint : MonoBehaviour
{
	private AirshipController airship;

	// Порт (batch60): точка стыковки запоминает ближайший док при входе корпуса.
	private void Awake()
	{
		airship = FindObjectOfType<AirshipController>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (airship == null)
		{
			airship = FindObjectOfType<AirshipController>();
		}
		if (airship == null || other == null)
		{
			return;
		}
		if (other.transform == airship.transform || other.transform.IsChildOf(airship.transform))
		{
			var dock = GetComponentInParent<AirshipDock>();
			airship.SetDockingTarget(transform, dock);
		}
	}

	private void OnTriggerExit(Collider other)
	{
	if (other.CompareTag("AirshipDock") && gameObject.activeInHierarchy)
	{
		airship.SetDockingTarget(null, null);
	}
	}
}
