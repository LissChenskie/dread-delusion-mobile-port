using UnityEngine;
using UnityEngine.UI;

public class ButtonResolution : MonoBehaviour
{
	public enum ResolutionButtonType
	{
		ResolutionSelector = 0,
		RootMenuButton = 1
	}

	public ResolutionButtonType resButtonType;

	public Text textField;

	public Resolution resolution;

	private void OnEnable()
	{
		GenerateText();
	}

	public void GenerateText()
	{
		if (textField == null)
				{
					return;
				}
				if (resButtonType == ResolutionButtonType.ResolutionSelector)
				{
					textField.text = $"{resolution.width} x {resolution.height} @ {resolution.refreshRate}Hz";
				}
				else
				{
					textField.text = "RESOLUTION";
				}
	}

	public void ChooseResolution()
	{
		var settings = DelusionSettings.Instance;
				if (settings != null)
				{
					settings.SetResolution(resolution);
					UnityEngine.Debug.Log($"[ButtonResolution] chosen {resolution.width}x{resolution.height}@{resolution.refreshRate}Hz");
				}
				GenerateText();
	}
}
