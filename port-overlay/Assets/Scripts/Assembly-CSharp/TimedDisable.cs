using UnityEngine;

public class TimedDisable : MonoBehaviour
{
	public float timeToDisable;

	public bool useUnscaledTime;

	private float t;

	private void OnEnable()
	{
		t = 0f;
				gameObject.SetActive(true);
	}

	private void Update()
	{
		if (timeToDisable <= 0f)
				{
					return;
				}
				t += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
				if (t >= timeToDisable)
				{
					gameObject.SetActive(false);
				}
	}
}
