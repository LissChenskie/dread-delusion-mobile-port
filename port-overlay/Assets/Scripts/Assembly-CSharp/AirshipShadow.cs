using UnityEngine;

public class AirshipShadow : MonoBehaviour
{
	private Vector3 offset;
	private AirshipController m_ship;

	private void Start()
	{
		var ship = FindObjectOfType<AirshipController>();
		m_ship = ship;
				if (ship != null)
				{
					offset = transform.position - ship.transform.position;
				}
				else
				{
					offset = Vector3.zero;
				}
	}

	private void FixedUpdate()
	{
		// Batch103 (perf): FindObjectOfType каждый FixedUpdate — кэшируем корабль.
		var ship = m_ship;
		if (ship == null)
		{
			ship = FindObjectOfType<AirshipController>();
			m_ship = ship;
		}
				if (ship == null)
				{
					return;
				}
				Vector3 target = ship.transform.position + offset;
				if (Physics.Raycast(target + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 100f, ~0, QueryTriggerInteraction.Ignore))
				{
					target.y = hit.point.y + 0.05f;
				}
				transform.position = target;
	}
}
