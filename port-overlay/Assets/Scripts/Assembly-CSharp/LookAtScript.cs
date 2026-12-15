using UnityEngine;

public class LookAtScript : MonoBehaviour
{
	public Transform target;

	private void Update()
	{
		if (target == null)
				{
					return;
				}
				Vector3 dir = target.position - transform.position;
				if (dir.sqrMagnitude < 0.0001f)
				{
					return;
				}
				Quaternion wanted = Quaternion.LookRotation(dir.normalized);
				transform.rotation = wanted;
	}
}
