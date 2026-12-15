using UnityEngine;

public class PlayerColliderTrigger : MonoBehaviour
{
	public bool playerIsInTrigger;

	private void OnTriggerEnter(Collider other)
	{
		if (IsPlayer(other))
				{
					playerIsInTrigger = true;
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (IsPlayer(other))
				{
					playerIsInTrigger = false;
				}
	}

	private void OnDisable()
	{
		playerIsInTrigger = false;
	}
	private bool IsPlayer(Collider other)
	{
		if (other == null)
		{
			return false;
		}
		if (PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null))
		{
			return true;
		}
		return other.CompareTag("Player");
	}
}
