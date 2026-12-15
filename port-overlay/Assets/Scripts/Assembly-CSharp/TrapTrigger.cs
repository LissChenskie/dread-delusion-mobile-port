using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TrapTrigger : MonoBehaviour
{
	public BoxCollider col;

	public Trap trapScript;

	private void Start()
	{
		if (col == null)
				{
					col = GetComponent<BoxCollider>();
				}
				if (trapScript == null)
				{
					trapScript = FindObjectOfType<Trap>();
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
					TriggerTrapScript();
				}
	}

	private void TriggerTrapScript()
	{
		if (trapScript != null)
				{
					trapScript.TriggerTrap();
				}
	}
}
