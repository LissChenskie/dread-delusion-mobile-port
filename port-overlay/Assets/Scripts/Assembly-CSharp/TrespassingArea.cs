using UnityEngine;

public class TrespassingArea : MonoBehaviour
{
	public EnemyController[] enemies;

	public bool alertImmediately;

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (!isPlayer && !other.CompareTag("Player"))
				{
					return;
				}
				if (enemies == null)
				{
					enemies = FindObjectsOfType<EnemyController>();
				}
				foreach (var enemy in enemies)
				{
					if (enemy == null)
					{
						continue;
					}
					if (alertImmediately)
					{
						enemy.AggroFromDialogue();
					}
					UnityEngine.Debug.Log($"[TrespassingArea] '{name}': player trespassing, alerted '{enemy.name}' immediate={alertImmediately}");
				}
	}
}
