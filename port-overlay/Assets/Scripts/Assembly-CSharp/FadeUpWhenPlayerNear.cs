using UnityEngine;

public class FadeUpWhenPlayerNear : MonoBehaviour
{
	public MaterialFadeAlpha fadeAlphaScript;

	private void Start()
	{
		if (fadeAlphaScript == null)
				{
					fadeAlphaScript = GetComponent<MaterialFadeAlpha>();
				}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if ((isPlayer || other.CompareTag("Player")) && fadeAlphaScript != null)
				{
					fadeAlphaScript.FadeUp();
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (fadeAlphaScript != null)
				{
					fadeAlphaScript.FadeDown();
				}
	}
}
