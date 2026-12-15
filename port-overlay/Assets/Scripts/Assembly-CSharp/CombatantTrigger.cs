using UnityEngine;

public class CombatantTrigger : MonoBehaviour
{
	public EnemyController enemycontroller;

	public bool isPlayer;

	private void Start()
	{
		if (enemycontroller == null)
				{
					enemycontroller = GetComponentInParent<EnemyController>();
				}
				var col = GetComponent<Collider>();
				if (col != null)
				{
					col.isTrigger = true;
				}
	}
	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
		{
			return;
		}
		bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
		if (isPlayer || other.CompareTag("Player"))
		{
			isPlayer = true;
			UnityEngine.Debug.Log($"[CombatantTrigger] '{name}': combatant entered (enemy={(enemycontroller != null ? enemycontroller.name : "none")})");
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || PlayerMove.instance == null)
		{
			return;
		}
		if (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null)
		{
			isPlayer = false;
		}
	}
}
