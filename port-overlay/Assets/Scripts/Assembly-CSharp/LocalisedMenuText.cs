using UnityEngine;

public class LocalisedMenuText : MonoBehaviour
{
	public string key;

	public bool useBrackets;

	public bool forceUpperCase;

	private void Start()
	{
	if (DelusionTextFiles.Instance != null)
	{
		DelusionTextFiles.Instance.RefreshMenuText += RefreshText;
	}
	}

	private void OnEnable()
	{
		RefreshText();
	}

	private void OnDestroy()
	{
	if (DelusionTextFiles.Instance != null)
	{
		DelusionTextFiles.Instance.RefreshMenuText -= RefreshText;
	}
	}

	private void RefreshText()
	{
	var txt = GetComponent<UnityEngine.UI.Text>();
	string text = DelusionTextFiles.Instance.GetText(key);
	if (text == null) return;
	if (forceUpperCase) text = text.ToUpperInvariant();
	if (useBrackets) text = "[" + text + "]";
	txt.text = text;
	}
}
