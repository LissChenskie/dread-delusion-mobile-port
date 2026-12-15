using UnityEngine;
using UnityEngine.UI;

public class VersionNumber : MonoBehaviour
{
	public Text versionText;

	private void OnEnable()
	{
		if (versionText != null)
				{
					string version = !string.IsNullOrEmpty(Application.version) ? Application.version : "1.0";
					versionText.text = version;
				}
	}
}
