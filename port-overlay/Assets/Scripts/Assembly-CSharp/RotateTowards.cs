using UnityEngine;

public class RotateTowards : MonoBehaviour
{
	public Transform target;

	public float speed;

	private float step;

	[Header("Will override target on enable:")]
	public bool getPlayer;

	public bool towardsNorth;

	private static Vector3 northCache;

	private void Start()
	{
		northCache = Vector3.forward;
				step = speed > 0f ? speed : 2f;
				if (getPlayer && PlayerMove.instance != null)
				{
					target = PlayerMove.instance.transform;
				}
	}

	private void Update()
	{
		Vector3 desiredDir;
				if (towardsNorth)
				{
					desiredDir = northCache;
				}
				else if (target != null)
				{
					desiredDir = target.position - transform.position;
					desiredDir.y = 0f;
				}
				else
				{
					return;
				}
				if (desiredDir.sqrMagnitude < 0.0001f)
				{
					return;
				}
				Quaternion wanted = Quaternion.LookRotation(desiredDir.normalized);
				float rate = step > 0f ? step : 2f;
				transform.rotation = Quaternion.Slerp(transform.rotation, wanted, Time.unscaledDeltaTime * rate);
	}
}
