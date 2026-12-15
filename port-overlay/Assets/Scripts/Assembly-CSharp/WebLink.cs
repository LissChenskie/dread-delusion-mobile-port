using UnityEngine;

public class WebLink : MonoBehaviour
{
	public string url;

	public void OpenLink()
	{
		if (!string.IsNullOrEmpty(url))
				{
					Application.OpenURL(url);
					UnityEngine.Debug.Log($"[WebLink] opening '{url}'");
				}
	}
}
