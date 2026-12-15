using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
	public float delay;

	private void Start()
	{
		Destroy(gameObject, delay > 0f ? delay : 1f);
	}
}
