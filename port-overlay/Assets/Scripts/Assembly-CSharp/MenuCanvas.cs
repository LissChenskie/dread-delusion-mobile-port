using UnityEngine;

public class MenuCanvas : MonoBehaviour
{
	private void Start()
	{
	DelusionTextFiles.Instance.InvokeRefreshMenuText();
	}

	// ISIL: все три кнопки только открывают подтверждение, действие выполняет ConfirmPanel_*.OnAccept.
	public void ReturnTitle()
	{
		DelusionMenu.Instance.ActivateConfirm_ReturnTitle();
	}

	public void ResetControls()
	{
		DelusionMenu.Instance.ActivateConfirm_ResetControls();
	}

	public void Quit()
	{
		DelusionMenu.Instance.ActivateConfirm_Quit();
	}
}
