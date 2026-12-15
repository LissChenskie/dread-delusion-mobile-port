using UnityEngine;
using UnityEngine.UI;

public class RebindActionEntry : MonoBehaviour
{
	[SerializeField]
	private GameObject keyboardBinding;

	[SerializeField]
	private GameObject resetButton;

	[SerializeField]
	private Button controllerBindingButton;

	[SerializeField]
	private Image controllerBindingButtonImage;

	[SerializeField]
	private bool disableControllerBindingForPs4;

	public void SetLayout(bool console)
	{
		if (controllerBindingButton != null)
				{
					controllerBindingButton.gameObject.SetActive(console && !disableControllerBindingForPs4);
					if (controllerBindingButtonImage != null)
					{
						controllerBindingButtonImage.enabled = console && !disableControllerBindingForPs4;
					}
				}
				if (keyboardBinding != null)
				{
					keyboardBinding.SetActive(!console);
				}
				if (resetButton != null)
				{
					resetButton.SetActive(true);
				}
	}
}
