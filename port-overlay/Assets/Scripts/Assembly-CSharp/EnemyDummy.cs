using UnityEngine;

public class EnemyDummy : MonoBehaviour
{
	private float originalAmount;

	private float scaleAmount;

	private Vector3 scaleVector;

	public void ApplyDamage(int damage)
	{
		scaleAmount += damage * 0.01f;
				if (scaleAmount < 0.1f)
				{
					scaleAmount = 0.1f;
				}
				transform.localScale = originalAmount > 0f ? scaleVector * scaleAmount : Vector3.one * scaleAmount;
				UnityEngine.Debug.Log($"[EnemyDummy] hit {damage}, scale={transform.localScale}");
	}
	private void Awake()
	{
		originalAmount = transform.localScale.x;
		scaleVector = transform.localScale;
		if (scaleAmount <= 0f)
		{
			scaleAmount = originalAmount > 0f ? originalAmount : 1f;
		}
	}
}
