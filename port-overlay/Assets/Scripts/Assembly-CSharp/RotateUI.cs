using UnityEngine;

public class RotateUI : MonoBehaviour
{
	private void Update()
	{
		transform.Rotate(0f, 0f, 20f * Time.unscaledDeltaTime);
	}
}
