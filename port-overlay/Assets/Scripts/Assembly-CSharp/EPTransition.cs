using UnityEngine;

public class EPTransition : MonoBehaviour
{
	[Tooltip("time to open the barrier in seconds")]
	public float fadeInTime;

	[Tooltip("time to close the barrier in seconds")]
	public float fadeOutTime;

	protected float currentProgress = 1f;

	public virtual void Init()
	{
		UnityEngine.Debug.Log($"[EPTransition] '{name}' init fadeIn={fadeInTime}s fadeOut={fadeOutTime}s");
	}

	public virtual void UpdateValue(float progress)
	{
		currentProgress = Mathf.Clamp01(progress);
	}

	public virtual void StartTransition()
	{
		UnityEngine.Debug.Log($"[EPTransition] '{name}' transition started");
	}

	public virtual void CompleteFadeIn()
	{
		currentProgress = 1f;
	}

	public virtual void CompleteFadeOut()
	{
		currentProgress = 0f;
	}
}
