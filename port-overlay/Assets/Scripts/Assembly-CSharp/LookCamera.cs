using UnityEngine;

public class LookCamera : MonoBehaviour
{
	public float speedNormal;

	public float speedFast;

	public float mouseSensitivityX;

	public float mouseSensitivityY;

	private float rotY;

	private void Start()
	{
		rotY = transform.eulerAngles.y;
	}

	private void Update()
	{
		float sensX = mouseSensitivityX > 0f ? mouseSensitivityX : 2f;
				float sensY = mouseSensitivityY > 0f ? mouseSensitivityY : 2f;
				float speed = UnityEngine.Input.GetKey(UnityEngine.KeyCode.LeftShift) && speedFast > 0f ? speedFast : (speedNormal > 0f ? speedNormal : 1f);
				float mouseX = UnityEngine.Input.GetAxis("Mouse X") * sensX * speed;
				float mouseY = UnityEngine.Input.GetAxis("Mouse Y") * sensY * speed;
				rotY += mouseX;
				float pitch = transform.eulerAngles.x - mouseY;
				if (pitch > 180f) pitch -= 360f;
				pitch = Mathf.Clamp(pitch, -85f, 85f);
				transform.rotation = Quaternion.Euler(pitch, rotY, 0f);
	}
}
