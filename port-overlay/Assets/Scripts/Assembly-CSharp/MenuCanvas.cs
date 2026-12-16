using UnityEngine;

public class MenuCanvas : MonoBehaviour
{
	private void Start()
	{
	DelusionTextFiles.Instance.InvokeRefreshMenuText();
	}

	public void ReturnTitle()
	{
		var dm = DelusionManager.Instance;
				if (dm != null)
				{
					dm.ReturnToTitle();
				}
	}

	public void ResetControls()
	{
		var settings = DelusionSettings.Instance;
				if (settings != null)
				{
					settings.DefaultSettings();
					settings.SaveSettings();
					settings.RefreshSettings();
				}
				UnityEngine.Debug.Log("[MenuCanvas] controls reset to defaults");
	}

	public void Quit()
	{
		UnityEngine.Debug.Log("[MenuCanvas] quit requested");
				Application.Quit();
	}
}
