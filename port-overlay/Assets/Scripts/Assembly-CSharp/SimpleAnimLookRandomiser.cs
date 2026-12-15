using UnityEngine;

public class SimpleAnimLookRandomiser : MonoBehaviour
{
	[Header("How many seconds delay between calculations:")]
	public float secondsBetween;

	[Header("higher num is LESS chance:")]
	[Range(0f, 1f)]
	public float randomThreshold;

	public Animator charAnim;

	private void Start()
	{
		if (charAnim == null)
				{
					charAnim = GetComponent<Animator>();
				}
				CalculateLook();
	}

	private void CalculateLook()
	{
		if (charAnim != null)
				{
					charAnim.speed = Random.Range(0.85f, 1.15f);
				}
				float delay = secondsBetween > 0f ? secondsBetween : 3f;
				if (randomThreshold <= 0f || Random.value < randomThreshold)
				{
					Invoke(nameof(CalculateLook), delay);
				}
	}
}
