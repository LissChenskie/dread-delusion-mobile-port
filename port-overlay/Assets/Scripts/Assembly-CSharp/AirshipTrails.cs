using UnityEngine;

public class AirshipTrails : MonoBehaviour
{
	public Rigidbody body;

	public AirshipController ship;

	public ParticleSystem[] trails;

	public float velocityThreshold;

	private bool isPaused;

	private void StopNow()
	{
		isPaused = true;
				SetTrails(false);
	}

	private void FixedUpdate()
	{
		if (body == null && ship != null)
				{
					body = ship.GetComponent<Rigidbody>();
				}
				float speed = body != null ? body.velocity.magnitude : 0f;
				float threshold = velocityThreshold > 0f ? velocityThreshold : 2f;
				bool shouldPlay = speed >= threshold;
				if (shouldPlay == isPaused)
				{
					isPaused = !shouldPlay;
					SetTrails(shouldPlay);
				}
	}
	private void SetTrails(bool emitting)
	{
		if (trails == null)
		{
			return;
		}
		foreach (var trail in trails)
		{
			if (trail == null)
			{
				continue;
			}
			var emission = trail.emission;
			emission.enabled = emitting;
			if (emitting)
			{
				trail.Play(true);
			}
			else
			{
				trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
			}
		}
	}
}
