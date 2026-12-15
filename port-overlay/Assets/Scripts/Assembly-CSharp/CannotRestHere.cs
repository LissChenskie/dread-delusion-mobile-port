using UnityEngine;

public class CannotRestHere : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (IsPlayerCollider(other))
				{
					SetCannotRest(true);
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (IsPlayerCollider(other))
				{
					SetCannotRest(false);
				}
	}
	private bool IsPlayerCollider(Collider other)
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

	private void SetCannotRest(bool blocked)
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.playerCannotRest = blocked;
		}
	}
}
