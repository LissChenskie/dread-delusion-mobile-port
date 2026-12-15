using UnityEngine;

public class TriggerNoSlowMo : MonoBehaviour
{
	private float gameSpeedCharPanels;

	private bool insideMe;

	private void Awake()
	{
		gameSpeedCharPanels = 1f;
	}

	private void OnDisable()
	{
		insideMe = false;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (!isPlayer && !other.CompareTag("Player"))
				{
					return;
				}
				insideMe = true;
				if (UnityEngine.Time.timeScale > 0.01f && UnityEngine.Time.timeScale < 1f)
				{
					UnityEngine.Time.timeScale = 1f;
				}
	}

	private void OnTriggerExit(Collider other)
	{
		insideMe = false;
	}
}
