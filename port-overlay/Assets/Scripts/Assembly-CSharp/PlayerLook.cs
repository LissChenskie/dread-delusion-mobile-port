using System.Collections;
using UnityEngine;

// Порт: look от SimpleInput Touchpad (оси LookX/LookY) + fallback мышь (editor).
public class PlayerLook : MonoBehaviour
{
	public Transform playerBody;

	public Transform crouchPos;

	public Transform defaultPos;

	private float xRotation;

	private bool isForcedLook;

	private bool isSnappingLook;

	private Transform forcedTarget;

	private Transform snapLookTarget;

	public float forcedLookSpeed;

	private bool isResettingLook;

	public bool isCrouchCamMoving;

	public float crouchCamMoveSpeed;

	private bool crouching;
	private Vector3 lastMousePos;

	private void Awake()
	{
		if (playerBody == null)
		{
			playerBody = transform.parent;
		}
		Debug.Log("[PlayerLook] Awake (port touch look)");
	}

	public void Crouch()
	{
		crouching = !crouching;
		if (!isCrouchCamMoving)
		{
			StartCoroutine(CrouchCamTimer());
		}
	}

	private void Update()
	{
		if (isForcedLook && forcedTarget != null)
		{
			ForcedLook();
			return;
		}
		if (isSnappingLook)
		{
			SnapLookCalculate();
			return;
		}
		LookCalculate();
	}

	private void FOVCalculate()
	{
	}

	private void CrouchCalculate()
	{
	}

	private IEnumerator CrouchCamTimer()
	{
		isCrouchCamMoving = true;
		Transform target = crouching ? crouchPos : defaultPos;
		Vector3 from = transform.position;
		Vector3 to = target != null ? target.position : from;
		float t = 0f;
		float speed = crouchCamMoveSpeed > 0f ? crouchCamMoveSpeed : 2f;
		while (t < 1f)
		{
			t += Time.deltaTime * speed;
			transform.position = Vector3.Lerp(from, to, Mathf.Clamp01(t));
			yield return null;
		}
		isCrouchCamMoving = false;
	}

	public void SnapLookInstant(Transform lookPos)
	{
		if (lookPos != null)
		{
			transform.LookAt(lookPos.position);
			xRotation = transform.localEulerAngles.x;
			if (xRotation > 180f)
			{
				xRotation -= 360f;
			}
		}
	}

	private void SnapLookCalculate()
	{
		if (snapLookTarget != null)
		{
			transform.LookAt(snapLookTarget.position);
		}
	}

	public void ResetLook()
	{
		xRotation = 0f;
		transform.localRotation = Quaternion.identity;
	}

	private void RestLookCalc()
	{
	}

	private void ForcedLook()
	{
		if (forcedTarget != null)
		{
			transform.LookAt(forcedTarget.position);
		}
	}

	public void EnterForcedLook(Transform target)
	{
		forcedTarget = target;
		isForcedLook = true;
	}

	private void ForceLookInstant()
	{
		if (forcedTarget != null)
		{
			transform.LookAt(forcedTarget.position);
		}
	}

	private void TurnBodyHorizontal()
	{
		float dx = ReadLookX();
		if (Mathf.Abs(dx) > 0.0001f)
		{
			float yaw = dx * 2.2f;
			if (playerBody != null)
			{
				playerBody.Rotate(Vector3.up, yaw);
			}
			else
			{
				transform.Rotate(Vector3.up, yaw);
			}
		}
	}

	private void TiltCameraVertical()
	{
		float dy = ReadLookY();
		xRotation = Mathf.Clamp(xRotation - dy * 2.2f, -85f, 85f);
		transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
	}

	public void ExitForcedLook()
	{
		isForcedLook = false;
		forcedTarget = null;
	}

	private void LookCalculate()
	{
		TurnBodyHorizontal();
		TiltCameraVertical();
	}

	public void LookSetValues(float hRot, float vRot)
	{
		xRotation = Mathf.Clamp(vRot, -85f, 85f);
		if (playerBody != null)
		{
			playerBody.rotation = Quaternion.Euler(0f, hRot, 0f);
		}
		transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
	}

	public void LookReenable()
	{
		Debug.Log("[PlayerLook] LookReenable");
	}

	private float ReadLookX()
	{
		float dx = SimpleInputNamespace.SimpleInput.GetAxis("LookX");
		if (Mathf.Abs(dx) < 0.001f && Input.GetMouseButton(0))
		{
			dx = Input.GetAxis("Mouse X");
		}
		return dx;
	}

	private float ReadLookY()
	{
		float dy = SimpleInputNamespace.SimpleInput.GetAxis("LookY");
		if (Mathf.Abs(dy) < 0.001f && Input.GetMouseButton(0))
		{
			dy = Input.GetAxis("Mouse Y");
		}
		return dy;
	}
}
