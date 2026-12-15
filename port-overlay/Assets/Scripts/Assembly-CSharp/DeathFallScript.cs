using UnityEngine;

public class DeathFallScript : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					var ds = DelusionStats.Instance;
					if (ds != null)
					{
						ds.ChangeHealth(-100000, true);
						UnityEngine.Debug.Log("[DeathFallScript] lethal fall handled");
					}
				}
	}
}
