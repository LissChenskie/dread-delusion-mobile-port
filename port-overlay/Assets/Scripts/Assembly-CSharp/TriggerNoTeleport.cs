using UnityEngine;

public class TriggerNoTeleport : MonoBehaviour
{
	private bool insideMe;

	private void OnDisable()
	{
		SetTeleportBlocked(false);
	}

	private void OnTriggerStay(Collider other)
	{
		if (IsPlayerCollider(other))
				{
					insideMe = true;
					SetTeleportBlocked(true);
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (IsPlayerCollider(other))
				{
					insideMe = false;
					SetTeleportBlocked(false);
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

	private void SetTeleportBlocked(bool blocked)
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys != null)
		{
			spellSys.teleportBlocked = blocked;
		}
	}
}
