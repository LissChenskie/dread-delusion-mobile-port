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

	private Coroutine crouchCamRoutine;

	private void Awake()
	{
		if (playerBody == null)
		{
			playerBody = transform.parent;
		}
		// Сохраняем сериализованный питч спауна, иначе TiltCameraVertical сбросит его в 0.
		xRotation = transform.localEulerAngles.x;
		if (xRotation > 180f)
		{
			xRotation -= 360f;
		}
		xRotation = Mathf.Clamp(xRotation, -85f, 85f);
		Debug.Log($"[PlayerLook] Awake (port touch look) init pitch={xRotation:F1}");
	}

	public void Crouch()
	{
		crouching = !crouching;
		// AUDIT-015: повторное переключение перезапускает анимацию от текущей позиции (раньше камера
		// доезжала к устаревшей цели и расходилась с состоянием приседа).
		if (crouchCamRoutine != null)
		{
			StopCoroutine(crouchCamRoutine);
		}
		crouchCamRoutine = StartCoroutine(CrouchCamTimer());
	}

	private void OnDisable()
	{
		isCrouchCamMoving = false;
		crouchCamRoutine = null;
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
	if (isCrouchCamMoving)
	{
		float t = Mathf.Clamp01(Time.deltaTime * crouchCamMoveSpeed);
		if (DelusionPlayerActions.Instance.isCrouched)
		{
			transform.position = Vector3.Lerp(transform.position, crouchPos.position, t);
		}
		else
		{
			transform.position = Vector3.Lerp(transform.position, defaultPos.position, t);
		}
	}
	}

	private IEnumerator CrouchCamTimer()
	{
		isCrouchCamMoving = true;
		Transform target = crouching ? crouchPos : defaultPos;
		Transform parent = transform.parent;
		// Работаем в локальных координатах родителя: цель едет вместе с игроком, мировой lerp от
		// зафиксированных точек отрывал камеру от тела при ходьбе во время приседа.
		Vector3 from = transform.localPosition;
		float t = 0f;
		float speed = crouchCamMoveSpeed > 0f ? crouchCamMoveSpeed : 2f;
		while (t < 1f)
		{
			t += Time.deltaTime * speed;
			Vector3 to = from;
			if (target != null)
			{
				to = parent != null ? parent.InverseTransformPoint(target.position) : target.position;
			}
			transform.localPosition = Vector3.Lerp(from, to, Mathf.Clamp01(t));
			yield return null;
		}
		isCrouchCamMoving = false;
		crouchCamRoutine = null;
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
		xRotation = 0f;
		if (playerBody != null) playerBody.rotation = Quaternion.identity;
		isResettingLook = false;
	}

	private void ForcedLook()
	{
		if (forcedTarget == null)
		{
			return;
		}
		// AUDIT-016: forcedLookSpeed раньше игнорировался (мгновенный поворот). Единицы скорости в дампе
		// неизвестны — трактуем как коэффициент сглаживания в секунду; 0 = мгновенно (прежнее поведение).
		Vector3 toTarget = forcedTarget.position - transform.position;
		if (forcedLookSpeed > 0f && toTarget.sqrMagnitude > 0.0001f)
		{
			Quaternion want = Quaternion.LookRotation(toTarget);
			transform.rotation = Quaternion.Slerp(transform.rotation, want, Mathf.Clamp01(forcedLookSpeed * Time.deltaTime));
		}
		else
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
			// AUDIT-004: скорость обзора не должна зависеть от FPS — нормируем на deltaTime.
			float yaw = dx * 2.2f * (Time.deltaTime * 60f);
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
		xRotation = Mathf.Clamp(xRotation - dy * 2.2f * (Time.deltaTime * 60f), -85f, 85f);
		transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
	}

	public void ExitForcedLook()
	{
		bool wasForced = isForcedLook;
		isForcedLook = false;
		forcedTarget = null;
		if (wasForced)
		{
			// Переносим текущий взгляд в yaw тела и pitch камеры, иначе LookCalculate вернёт камеру на старый питч.
			Vector3 e = transform.eulerAngles;
			float pitch = e.x > 180f ? e.x - 360f : e.x;
			if (playerBody != null && playerBody != transform)
			{
				playerBody.rotation = Quaternion.Euler(0f, e.y, 0f);
			}
			xRotation = Mathf.Clamp(pitch, -85f, 85f);
			transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
		}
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
		float dx = SimpleInput.GetAxis("LookX");
		if (Mathf.Abs(dx) < 0.001f && UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed)
		{
			dx = UnityEngine.InputSystem.Mouse.current.delta.ReadValue().x;
		}
		return dx;
	}

	private float ReadLookY()
	{
		float dy = SimpleInput.GetAxis("LookY");
		if (Mathf.Abs(dy) < 0.001f && UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed)
		{
			dy = UnityEngine.InputSystem.Mouse.current.delta.ReadValue().y;
		}
		return dy;
	}
}
