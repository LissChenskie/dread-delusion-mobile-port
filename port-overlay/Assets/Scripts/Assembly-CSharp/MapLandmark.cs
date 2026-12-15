using UnityEngine;

public class MapLandmark : MonoBehaviour
{
	[SerializeField]
	private MouseOverTooltip mouseOverTooltip;

	[SerializeField]
	private RectTransform myTransform;

	[SerializeField]
	private RectTransform mapTransform;

	[SerializeField]
	private RectTransform cursorTransform;

	private const float DistanceThreshold = 60f;

	private static MapLandmark CurrentActiveLandmark;

	// Порт (batch71): курсор карты рядом с лендмарком — тултип.
	private void OnDisable()
	{
		if (CurrentActiveLandmark == this)
		{
			HideTooltip();
			CurrentActiveLandmark = null;
		}
	}

	private void Update()
	{
		if (mouseOverTooltip == null || myTransform == null)
		{
			return;
		}
		float dist = GetDistanceToCursor();
		bool near = dist < DistanceThreshold;
		if (near && CurrentActiveLandmark != this)
		{
			ShowTooltip();
		}
		else if (!near && CurrentActiveLandmark == this)
		{
			HideTooltip();
		}
	}

	private float GetDistanceToCursor()
	{
		if (myTransform == null || cursorTransform == null)
		{
			return float.MaxValue;
		}
		return Vector2.Distance(myTransform.anchoredPosition, cursorTransform.anchoredPosition);
	}

	private void ShowTooltip()
	{
		CurrentActiveLandmark = this;
		if (mouseOverTooltip != null)
		{
			mouseOverTooltip.OnPointerEnter(null);
		}
	}

	private void HideTooltip()
	{
		if (CurrentActiveLandmark == this)
		{
			CurrentActiveLandmark = null;
		}
		if (mouseOverTooltip != null)
		{
			mouseOverTooltip.OnPointerExit(null);
		}
	}
}
