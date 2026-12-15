using UnityEngine;

public class Ps4SubmitButtonSetting : MonoBehaviour
{
	public enum Button
	{
		Cross = 0,
		Circle = 1
	}

	[SerializeField]
	private bool simulateInvertedAssignmentInEditor;

	public static bool Inverted;

	public static Button SubmitButton;

	private void Awake()
	{
		int assignment = GetPs4SubmitButtonAssignment();
				Inverted = assignment == 1;
				SubmitButton = Inverted ? Button.Circle : Button.Cross;
				UnityEngine.Debug.Log($"[Ps4SubmitButtonSetting] submit={(SubmitButton == Button.Cross ? "Cross" : "Circle")} inverted={Inverted}");
	}

	private int GetPs4SubmitButtonAssignment()
	{
		if (simulateInvertedAssignmentInEditor && UnityEngine.Application.isEditor)
				{
					return 1;
				}
				return UnityEngine.PlayerPrefs.GetInt("PortPs4SubmitInverted", 0);
	}
}
