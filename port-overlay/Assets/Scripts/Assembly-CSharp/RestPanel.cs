using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RestPanel : MonoBehaviour
{
	[SerializeField]
	private List<Button> typeOfDayButtons;

	[SerializeField]
	private List<Image> typeOfDayImages;

	[SerializeField]
	private Button cancelButton;

	[SerializeField]
	private GameObject crosshair;

	private const float AlphaEnabled = 1f;

	private const float AlphaDisabled = 0.5f;

	private bool crosshairWasActive;

	private void OnEnable()
	{
		UpdateButtons();
				if (crosshair != null)
				{
					crosshairWasActive = crosshair.activeInHierarchy;
					crosshair.SetActive(false);
				}
	}

	private void OnDisable()
	{
		if (crosshair != null && crosshairWasActive)
				{
					crosshair.SetActive(true);
				}
	}

	private void UpdateButtons()
	{
		var dn = DelusionDayNight.Instance;
				TypeOfDay current = dn != null ? dn.typeOfDay : TypeOfDay.Dawn;
				if (typeOfDayButtons != null)
				{
					for (int i = 0; i < typeOfDayButtons.Count; i++)
					{
						var btn = typeOfDayButtons[i];
						if (btn == null)
						{
							continue;
						}
						int index = i;
						btn.onClick.RemoveAllListeners();
						btn.onClick.AddListener(() => RestToTime(index));
						btn.interactable = true;
					}
				}
				if (typeOfDayImages != null)
				{
					for (int i = 0; i < typeOfDayImages.Count; i++)
					{
						var img = typeOfDayImages[i];
						if (img != null)
						{
							SetAlpha(img, (TypeOfDay)i == current ? AlphaEnabled : AlphaDisabled);
						}
					}
				}
				if (cancelButton != null)
				{
					cancelButton.onClick.RemoveAllListeners();
					cancelButton.onClick.AddListener(ClosePanel);
				}
	}

	private void SetAlpha(Image image, float alpha)
	{
		if (image == null)
				{
					return;
				}
				Color col = image.color;
				col.a = alpha;
				image.color = col;
	}
	private void RestToTime(int index)
	{
		int hour = 6;
		switch ((TypeOfDay)index)
		{
			case TypeOfDay.Dawn: hour = 6; break;
			case TypeOfDay.Noon: hour = 12; break;
			case TypeOfDay.Dusk: hour = 18; break;
			case TypeOfDay.Night: hour = 22; break;
		}
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.SetHour(hour, true);
			UnityEngine.Debug.Log($"[RestPanel] resting to {(TypeOfDay)index} ({hour}h)");
		}
		ClosePanel();
	}

	private void ClosePanel()
	{
		gameObject.SetActive(false);
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.UpdateMainGameState();
		}
	}
}
