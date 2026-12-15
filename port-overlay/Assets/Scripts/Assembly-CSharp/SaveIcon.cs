using UnityEngine;

public class SaveIcon : MonoBehaviour
{
	public CanvasGroup canvasGroup;

	private float activeTimer;

	public float timeBeforeFade;

	private GameObject gameObj;

	private void Start()
	{
		SetupObjects();
	}

	public void DisplayIcon()
	{
		SetupObjects();
				activeTimer = timeBeforeFade > 0f ? timeBeforeFade : 2f;
				if (gameObj != null)
				{
					gameObj.SetActive(true);
				}
				if (canvasGroup != null)
				{
					canvasGroup.alpha = 1f;
				}
	}

	private void SetupObjects()
	{
		if (canvasGroup == null)
				{
					canvasGroup = GetComponent<CanvasGroup>();
					if (canvasGroup == null)
					{
						canvasGroup = GetComponentInChildren<CanvasGroup>(true);
					}
				}
				gameObj = gameObject;
				if (timeBeforeFade <= 0f)
				{
					timeBeforeFade = 2f;
				}
	}

	private void Update()
	{
		if (activeTimer <= 0f)
				{
					return;
				}
				activeTimer -= Time.unscaledDeltaTime;
				if (canvasGroup != null)
				{
					float fadeStart = timeBeforeFade * 0.5f;
					canvasGroup.alpha = activeTimer < fadeStart ? Mathf.Clamp01(activeTimer / Mathf.Max(0.01f, fadeStart)) : 1f;
				}
				if (activeTimer <= 0f && gameObj != null)
				{
					gameObj.SetActive(false);
				}
	}
}
