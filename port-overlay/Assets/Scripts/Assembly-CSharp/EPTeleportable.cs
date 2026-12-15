using UnityEngine;

public class EPTeleportable : MonoBehaviour
{
	[Tooltip("an instance of this gameObject pre-activates the area you will teleport to. The default object should work in all cases. The object must (1) be on the same layer as the player, and (2) have a collider attached, marked as a trigger")]
	public GameObject triggerPrefab;

	private GameObject trig;

	private bool teleporting;

	private bool frameDelay;

	private Vector3 pos;

	public void Teleport(Vector3 worldPos)
	{
		pos = worldPos;
				teleporting = true;
				frameDelay = true;
				UnityEngine.Debug.Log($"[EPTeleportable] '{name}': teleport queued to {worldPos}");
	}

	public void Awake()
	{
		if (triggerPrefab != null && trig == null)
				{
					trig = Instantiate(triggerPrefab, transform);
					trig.SetActive(true);
				}
	}

	public void FixedUpdate()
	{
		if (!frameDelay)
				{
					return;
				}
				frameDelay = false;
				if (teleporting)
				{
					teleporting = false;
					transform.position = pos;
					UnityEngine.Debug.Log($"[EPTeleportable] '{name}': teleported to {pos}");
				}
	}
}
