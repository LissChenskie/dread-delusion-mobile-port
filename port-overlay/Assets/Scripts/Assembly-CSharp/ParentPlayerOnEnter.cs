using UnityEngine;

public class ParentPlayerOnEnter : MonoBehaviour
{
	public GameObject parentObject;

	[Header("If scripts overlap, highest is picked:")]
	public DelusionPlayerActions.ParentPriority thisParentPriority;

	private GameObject attachedPlayer;

	private void Update()
	{
		if (attachedPlayer != null && parentObject != null)
				{
					if (attachedPlayer.transform.parent != parentObject.transform)
					{
						attachedPlayer.transform.SetParent(parentObject.transform, true);
					}
				}
	}

	private void OnDisable()
	{
		DetachPlayer();
	}

	private void OnTriggerStay(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					attachedPlayer = PlayerMove.instance != null ? PlayerMove.instance.gameObject : other.gameObject;
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || attachedPlayer == null)
				{
					return;
				}
				if (other.gameObject == attachedPlayer || other.transform.IsChildOf(attachedPlayer.transform))
				{
					DetachPlayer();
				}
	}
	private void DetachPlayer()
	{
		if (attachedPlayer != null && attachedPlayer.transform.parent != null)
		{
			attachedPlayer.transform.SetParent(null, true);
		}
		attachedPlayer = null;
	}
}
