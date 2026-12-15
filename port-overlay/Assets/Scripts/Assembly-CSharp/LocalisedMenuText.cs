using UnityEngine;

public class LocalisedMenuText : MonoBehaviour
{
	public string key;

	public bool useBrackets;

	public bool forceUpperCase;

	private void Start()
	{
		RefreshText();
	}

	private void OnEnable()
	{
		RefreshText();
	}

	private void OnDestroy()
	{
		
	}

	private void RefreshText()
	{
		var txt = GetComponent<UnityEngine.UI.Text>();
				if (txt == null)
				{
					txt = GetComponentInChildren<UnityEngine.UI.Text>(true);
				}
				if (txt == null || string.IsNullOrEmpty(key))
				{
					return;
				}
				var tf = DelusionTextFiles.Instance;
				string value = tf != null ? tf.GetText(key) : key;
				if (string.IsNullOrEmpty(value))
				{
					value = key;
				}
				if (forceUpperCase)
				{
					value = value.ToUpperInvariant();
				}
				txt.text = useBrackets ? $"[{value}]" : value;
	}
}
