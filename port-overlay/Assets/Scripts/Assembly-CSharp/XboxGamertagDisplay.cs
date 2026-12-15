using UnityEngine;
using UnityEngine.UI;

public class XboxGamertagDisplay : MonoBehaviour
{
	[SerializeField]
	private GameObject displayElements;

	[SerializeField]
	private Text gamertagText;

	[SerializeField]
	private GameObject gamerPictureDisplay;

	[SerializeField]
	private Image gamerPicture;

	private void Awake()
	{
		SetGamertag();
	}

	private void SetGamertag()
	{
		// Android-порт: Xbox Live недоступен — элементыuder скрыты.
				if (displayElements != null)
				{
					displayElements.SetActive(false);
				}
				if (gamerPictureDisplay != null)
				{
					gamerPictureDisplay.SetActive(false);
				}
				if (gamertagText != null)
				{
					gamertagText.text = "";
					gamertagText.gameObject.SetActive(false);
				}
				UnityEngine.Debug.Log("[XboxGamertagDisplay] hidden on Android (no Xbox Live)");
	}
}
