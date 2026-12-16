using System;
using UnityEngine;

public class AirshipController : MonoBehaviour, ISaveable
{
	[Serializable]
	public class PartModel
	{
		public string partName;

		public GameObject partObject;

		public GameObject[] masked;
	}

	[Serializable]
	[HideInInspector]
	public class SaveData
	{
		public string dockId;

		public string currentHull;

		public string currentSails;

		public string currentCabin;

		public bool hasEverAppeared;
	}

	public enum AirshipState
	{
		Docked = 0,
		Flying = 1,
		Docking = 2,
		Stabilizing = 3
	}

	public Camera airshipCam;

	[SerializeField]
	private SkyboxOffset skybox;

	public AirshipAnchor anchor;

	public Transform modelRoot;

	public Vector3 defaultCamOffset;

	private Transform firstPersonCameraAnchor;

	private Quaternion defaultCamRotation;

	public float constantMass;

	public float accelerationPower;

	public float ascendPower;

	public float rotationSpeed;

	public float velocityDecay;

	public float noseCorrection;

	public float turningTilt;

	public float rollSpeed;

	public float maxStabilizationTime;

	public float dockingSpringConstant;

	public float dockRememberDistance;

	public float cameraSpeed;

	public bool ignoreRegions;

	private float finalAccelerationPower;

	private float finalRotationSpeed;

	private float finalAscendPower;

	private float acceleration;

	private float angularVelocity;

	private Vector3 camPositionTarget;

	private Vector3 camLookTarget;

	private float cameraZoom;

	private float minCameraOffsetMult;

	private float maxCameraOffsetMult;

	private bool firstPerson;

	private float manualRotationVelocity;

	private float manualRotationInfluence;

	private float tilt;

	private float ascend;

	private float stabilizationTimer;

	private Rigidbody body;

	private Transform dockingPoint;

	private Transform dockingTarget;

	private Transform oldCameraParent;

	private Quaternion baseModelRot;

	public Transform forceSphereCenter;

	public float forceSphereRadius;

	public float forceSphereSpring;

	public float speedStat;

	public float handlingStat;

	public Transform wheelTrigger;

	public Transform savePoint;

	private Vector3 dockingStartingPos;

	private Quaternion dockingRotationOffset;

	private UseIconDisplay useIconScript;

	private Quaternion previousCameraRot;

	private float previousModelRoll;

	public PartModel[] parts;

	public PartModel defaultHull;

	public PartModel defaultSails;

	public PartModel defaultCabin;

	public AirshipDockingPoint[] dockingPoints;

	public SaveData data;

	public AirshipState state;

	private float dockingInterpolator;

	public GameObject flyingHull;

	public Collider[] walkableColliders;

	public GameObject walkableCollidersParent;

	public GameObject[] furniture;

	private bool hasBeenWarped;

	private Vector3 inertia;

	private GameObject playerCam;

	public static string preLoadedDock;

	// Порт (batch60): минимальный полёт дирижабля — ввод Airship-карты DelusionInput,
	// докинг пружиной к точке дока, варп по id дока, сборка модели по частям.
	private float m_camYaw;
	private float m_camPitch = 18f;
	private bool m_usingShip;
	private Transform m_playerShipParent;

	private void EnsureNumbers()
	{
		if (finalAccelerationPower <= 0f) finalAccelerationPower = accelerationPower > 0f ? accelerationPower : 8f;
		if (finalRotationSpeed <= 0f) finalRotationSpeed = rotationSpeed > 0f ? rotationSpeed : 25f;
		if (finalAscendPower <= 0f) finalAscendPower = ascendPower > 0f ? ascendPower : 5f;
		if (minCameraOffsetMult <= 0f) minCameraOffsetMult = 0.6f;
		if (maxCameraOffsetMult <= 0f) maxCameraOffsetMult = 2.2f;
		if (cameraZoom <= 0f) cameraZoom = 1f;
		if (velocityDecay <= 0f) velocityDecay = 0.5f;
		if (dockingSpringConstant <= 0f) dockingSpringConstant = 2f;
		if (maxStabilizationTime <= 0f) maxStabilizationTime = 3f;
	}

	private void SetBodyFlying(bool flying)
	{
		if (body == null)
		{
			return;
		}
		body.isKinematic = !flying;
		body.useGravity = false;
		if (!flying)
		{
			body.velocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
		}
	}

	public void ToggleFlying(bool isFlying)
	{
		state = isFlying ? AirshipState.Flying : AirshipState.Docked;
		SetBodyFlying(isFlying);
		UnityEngine.Debug.Log($"[Airship] ToggleFlying={isFlying} state={state}");
	}

	public void Use()
	{
		if (m_usingShip)
		{
			StopUsing(true);
			return;
		}
		m_usingShip = true;
		ToggleFlying(true);
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.SetFreezeAllMovement(true);
			// Игрок стоит на палубе: парентим к корпусу, сохраняя мировую позицию.
			m_playerShipParent = pm.transform.parent;
			pm.transform.SetParent(transform, true);
		}
		if (PortBootstrap.PlayerCam != null)
		{
			playerCam = PortBootstrap.PlayerCam.gameObject;
			PortBootstrap.PlayerCam.enabled = false;
		}
		if (airshipCam != null)
		{
			airshipCam.gameObject.SetActive(true);
			airshipCam.enabled = true;
		}
		var input = DelusionInput.Instance;
		if (input != null)
		{
			input.ToggleAirshipInput(true);
		}
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.EnterAirship();
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ShowHUDWhileOnAirship(false);
		}
		defaultCamRotation = airshipCam != null ? airshipCam.transform.rotation : Quaternion.identity;
		UnityEngine.Debug.Log("[Airship] Use: controls taken, flying");
	}

	public void ToggleFirstPerson()
	{
		firstPerson = !firstPerson;
		if (firstPerson && firstPersonCameraAnchor != null && airshipCam != null)
		{
			airshipCam.transform.position = firstPersonCameraAnchor.position;
			airshipCam.transform.rotation = firstPersonCameraAnchor.rotation;
		}
		UnityEngine.Debug.Log($"[Airship] firstPerson={firstPerson}");
	}

	public void AttemptDock()
	{
		RememberClosestDock();
		if (dockingTarget != null)
		{
			var dock = dockingTarget.GetComponentInParent<AirshipDock>();
			GoToDock(dock);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[Airship] AttemptDock: no dock in range");
		}
	}

	public void StopUsingWithAnchor()
	{
		StopUsing(true);
	}

	public void DiscreteZoomIn()
	{
		EnsureNumbers();
		cameraZoom = Mathf.Clamp(cameraZoom * 1.25f, minCameraOffsetMult, maxCameraOffsetMult);
	}

	public void DiscreteZoomOut()
	{
		EnsureNumbers();
		cameraZoom = Mathf.Clamp(cameraZoom / 1.25f, minCameraOffsetMult, maxCameraOffsetMult);
	}

	public void StopUsing(bool setAnchor = true)
	{
		if (!m_usingShip)
		{
			return;
		}
		m_usingShip = false;
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.transform.SetParent(m_playerShipParent, true);
			pm.SetFreezeAllMovement(false);
		}
		if (PortBootstrap.PlayerCam != null)
		{
			PortBootstrap.PlayerCam.enabled = true;
		}
		if (airshipCam != null)
		{
			airshipCam.enabled = false;
			airshipCam.gameObject.SetActive(false);
		}
		var input = DelusionInput.Instance;
		if (input != null)
		{
			input.ToggleAirshipInput(false);
		}
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.ExitAirship();
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ShowHUDWhileOnAirship(true);
		}
		if (setAnchor && anchor != null)
		{
			anchor.DropAnchor();
		}
		ToggleFlying(false);
		UnityEngine.Debug.Log("[Airship] StopUsing");
	}

	private void RememberClosestDock()
	{
		float rememberDist = dockRememberDistance > 0f ? dockRememberDistance : 30f;
		var dock = AirshipDock.GetClosestDock(transform.position);
		if (dock != null && Vector3.Distance(dock.transform.position, transform.position) <= rememberDist)
		{
			var point = dock.GetComponentInChildren<AirshipDockingPoint>();
			dockingTarget = point != null ? point.transform : dock.transform;
			UnityEngine.Debug.Log($"[Airship] remembered dock '{dock.id}' dist={Vector3.Distance(dock.transform.position, transform.position):F1}");
		}
	}

	private void Awake()
	{
		body = GetComponent<Rigidbody>();
		if (body == null)
		{
			body = gameObject.AddComponent<Rigidbody>();
		}
		body.useGravity = false;
		body.isKinematic = true;
		if (data == null)
		{
			data = new SaveData();
		}
		EnsureNumbers();
		CalculateAirshipNumbers();
		AssembleShipModel();
		if (savePoint == null)
		{
			savePoint = transform;
		}
	}

	private void ResetInertiaTensor()
	{
		if (body != null)
		{
			body.ResetInertiaTensor();
		}
	}

	private void OnEnable()
	{
	ResetInertiaTensor();
	}

	public void Start()
	{
		// Оригинал (batch291, ISIL Start): подписки на смерть/телепорт игрока и выход с корабля (отписки — в OnDestroy).
		DelusionPlayerActions.Instance.OnPlayerDeath += StopUsingWithAnchor;
		DelusionPlayerActions.Instance.OnTeleport += OnTeleport;
		DelusionInput.Instance.Ship_Exit += StopUsingWithAnchor;
		if (!string.IsNullOrEmpty(preLoadedDock))
		{
			var dock = AirshipDock.GetDock(preLoadedDock);
			if (dock != null)
			{
				GoToDock(dock);
				WarpToDock();
				preLoadedDock = null;
			}
		}
		else if (data != null && !string.IsNullOrEmpty(data.dockId))
		{
			WarpToClosestDock();
		}
		UnityEngine.Debug.Log($"[Airship] Start state={state} dock={(data != null ? data.dockId : "null")}");
	}

	private void OnDestroy()
	{
	if (UnityEngine.Application.isPlaying && DelusionPlayerActions.Instance != null)
	{
		DelusionPlayerActions.Instance.OnPlayerDeath -= StopUsingWithAnchor;
		DelusionPlayerActions.Instance.OnTeleport -= OnTeleport;
		DelusionInput.Instance.Ship_Exit -= StopUsingWithAnchor;
	}
	}

	private void Update()
	{
		if (airshipCam != null && airshipCam.enabled)
		{
			SnapCamera();
		}
		if (state == AirshipState.Docking)
		{
			UpdateDocking();
		}
	}

	private void UpdateDocking()
	{
		if (dockingTarget == null || body == null)
		{
			state = AirshipState.Stabilizing;
			StopUsing(false);
			return;
		}
		dockingInterpolator += Time.unscaledDeltaTime;
		Vector3 toTarget = dockingTarget.position - transform.position;
		float dist = toTarget.magnitude;
		if (dist < 1.2f)
		{
			WarpToDock();
			return;
		}
		body.isKinematic = false;
		body.velocity = Vector3.ClampMagnitude(toTarget * dockingSpringConstant, 12f);
		stabilizationTimer += Time.unscaledDeltaTime;
		if (stabilizationTimer > maxStabilizationTime + 6f)
		{
			WarpToDock();
		}
	}

	private void SnapCamera()
	{
		if (airshipCam == null)
		{
			return;
		}
		if (firstPerson && firstPersonCameraAnchor != null)
		{
			airshipCam.transform.position = firstPersonCameraAnchor.position;
			airshipCam.transform.rotation = firstPersonCameraAnchor.rotation;
			return;
		}
		var input = DelusionInput.Instance;
		if (input != null)
		{
			m_camYaw += input.shipLookValue.x * 120f * Time.unscaledDeltaTime;
			m_camPitch = Mathf.Clamp(m_camPitch - input.shipLookValue.y * 60f * Time.unscaledDeltaTime, 2f, 60f);
			DiscreteZoomFromInput(input);
		}
		EnsureNumbers();
		Vector3 offsetDir = Quaternion.Euler(m_camPitch, m_camYaw, 0f) * Vector3.back;
		Vector3 baseOffset = defaultCamOffset == Vector3.zero ? new Vector3(0f, 6f, -18f) : defaultCamOffset;
		Vector3 targetPos = transform.position + offsetDir.normalized * baseOffset.magnitude * cameraZoom;
		camPositionTarget = targetPos;
		camLookTarget = transform.position + transform.forward * 10f;
		float speed = cameraSpeed > 0f ? cameraSpeed : 6f;
		airshipCam.transform.position = Vector3.Lerp(airshipCam.transform.position, targetPos, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
		airshipCam.transform.LookAt(camLookTarget);
	}

	private void DiscreteZoomFromInput(DelusionInput input)
	{
		if (input.shipZoomValue > 0.1f)
		{
			DiscreteZoomIn();
		}
		else if (input.shipZoomValue < -0.1f)
		{
			DiscreteZoomOut();
		}
	}

	private void FixedUpdate()
	{
		if (body == null || state != AirshipState.Flying || !m_usingShip)
		{
			return;
		}
		var input = DelusionInput.Instance;
		Vector2 move = input != null ? input.shipMoveInput : Vector2.zero;
		EnsureNumbers();
		acceleration = move.y;
		ascend = (input != null ? input.isPressingAscend : 0f) - (input != null ? input.isPressingDescend : 0f);
		manualRotationInfluence = move.x;
		manualRotationVelocity = Mathf.Lerp(manualRotationVelocity, move.x * finalRotationSpeed, 0.1f);
		// Тяга вперёд + подъём.
		body.AddForce(transform.forward * (acceleration * finalAccelerationPower), ForceMode.Acceleration);
		body.AddForce(Vector3.up * (ascend * finalAscendPower), ForceMode.Acceleration);
		// Поворот корпуса по курсу.
		body.angularVelocity = Vector3.Lerp(body.angularVelocity, new Vector3(0f, manualRotationVelocity * Mathf.Deg2Rad, 0f), 0.2f);
		// Наклон при повороте и коррекция носа к горизонту.
		tilt = Mathf.Lerp(tilt, -manualRotationVelocity * (turningTilt > 0f ? turningTilt : 0.5f), 0.08f);
		previousModelRoll = tilt;
		if (modelRoot != null)
		{
			var e = modelRoot.localEulerAngles;
			modelRoot.localEulerAngles = new Vector3(e.x, e.y, tilt);
		}
		// Затухание скорости без тяги.
		if (Mathf.Abs(acceleration) < 0.01f && Mathf.Abs(ascend) < 0.01f)
		{
			body.velocity = Vector3.Lerp(body.velocity, Vector3.zero, velocityDecay * Time.fixedDeltaTime);
		}
		inertia = body.velocity;
	}

	public void SetDockingTarget(Transform point, AirshipDock dock)
	{
		dockingPoint = point;
		dockingTarget = point;
		if (dock != null && data != null)
		{
			data.dockId = dock.id;
		}
		UnityEngine.Debug.Log($"[Airship] docking target set dock={(dock != null ? dock.id : "null")}");
	}

	public void GoToDock(AirshipDock dock)
	{
		if (dock == null)
		{
			UnityEngine.Debug.LogWarning("[Airship] GoToDock: null dock");
			return;
		}
		var point = dock.GetComponentInChildren<AirshipDockingPoint>();
		dockingTarget = point != null ? point.transform : dock.transform;
		dockingPoint = dockingTarget;
		dockingStartingPos = transform.position;
		if (data != null)
		{
			data.dockId = dock.id;
		}
		state = AirshipState.Docking;
		stabilizationTimer = 0f;
		SetBodyFlying(true);
		UnityEngine.Debug.Log($"[Airship] GoToDock '{dock.id}'");
	}

	private void OnTeleport(bool isAirshipReturn)
	{
		hasBeenWarped = true;
		if (isAirshipReturn)
		{
			WarpToClosestDockToPlayer();
		}
	}

	private void WarpToDock()
	{
		if (dockingTarget == null)
		{
			var dock = data != null ? AirshipDock.GetDock(data.dockId) : null;
			if (dock != null)
			{
				var point = dock.GetComponentInChildren<AirshipDockingPoint>();
				dockingTarget = point != null ? point.transform : dock.transform;
			}
		}
		if (dockingTarget == null)
		{
			UnityEngine.Debug.LogWarning("[Airship] WarpToDock: no target");
			return;
		}
		transform.position = dockingTarget.position;
		transform.rotation = dockingTarget.rotation * dockingRotationOffset;
		if (body != null)
		{
			body.velocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
		}
		state = AirshipState.Docked;
		WarpToDockFinish();
	}

	private void WarpToDockFinish()
	{
		hasBeenWarped = true;
		ToggleFlying(false);
		if (m_usingShip)
		{
			StopUsing(true);
		}
		var pm = PlayerMove.instance;
		if (pm != null && savePoint != null)
		{
			PortPositionStore.Teleport(pm, savePoint.position);
		}
		UnityEngine.Debug.Log("[Airship] warped to dock");
	}

	private void WarpToClosestDock()
	{
		var dock = AirshipDock.GetClosestDock(transform.position);
		if (dock != null)
		{
			GoToDock(dock);
			WarpToDock();
		}
	}

	public void WarpToClosestDockToPlayer()
	{
		var pm = PlayerMove.instance;
		Vector3 origin = pm != null ? pm.transform.position : transform.position;
		var dock = AirshipDock.GetClosestDock(origin);
		if (dock != null)
		{
			GoToDock(dock);
			WarpToDock();
		}
		else
		{
			UnityEngine.Debug.LogWarning("[Airship] WarpToClosestDockToPlayer: no docks registered");
		}
	}

	public void CalculateAirshipNumbers()
	{
		EnsureNumbers();
		float speedBonus = speedStat > 0f ? speedStat / 100f : 0f;
		float handlingBonus = handlingStat > 0f ? handlingStat / 100f : 0f;
		finalAccelerationPower = (accelerationPower > 0f ? accelerationPower : 8f) * (1f + speedBonus);
		finalAscendPower = (ascendPower > 0f ? ascendPower : 5f) * (1f + speedBonus * 0.5f);
		finalRotationSpeed = (rotationSpeed > 0f ? rotationSpeed : 25f) * (1f + handlingBonus);
		UnityEngine.Debug.Log($"[Airship] numbers accel={finalAccelerationPower:F1} ascend={finalAscendPower:F1} rot={finalRotationSpeed:F1}");
	}

	public void AssembleShipModel()
	{
		if (data == null)
		{
			data = new SaveData();
		}
		ApplyPart(defaultHull, data.currentHull);
		ApplyPart(defaultSails, data.currentSails);
		ApplyPart(defaultCabin, data.currentCabin);
		if (parts != null)
		{
			foreach (var part in parts)
			{
				if (part == null || part.partObject == null)
				{
					continue;
				}
				bool isHullPart = data.currentHull == part.partName;
				bool isSailsPart = data.currentSails == part.partName;
				bool isCabinPart = data.currentCabin == part.partName;
				if (isHullPart || isSailsPart || isCabinPart)
				{
					part.partObject.SetActive(true);
					if (part.masked != null)
					{
						foreach (var m in part.masked)
						{
							if (m != null) m.SetActive(false);
						}
					}
				}
			}
		}
		UnityEngine.Debug.Log($"[Airship] model assembled hull={data.currentHull} sails={data.currentSails} cabin={data.currentCabin}");
	}

	private void ApplyPart(PartModel defaultPart, string currentName)
	{
		if (defaultPart == null || defaultPart.partObject == null)
		{
			return;
		}
		bool matches = string.IsNullOrEmpty(currentName) || currentName == defaultPart.partName;
		defaultPart.partObject.SetActive(matches);
	}

	public object CaptureState()
	{
		return data;
	}

	public void RestoreState(object state)
	{
		if (state is SaveData restored)
		{
			data = restored;
			AssembleShipModel();
			if (!string.IsNullOrEmpty(data.dockId))
			{
				var dock = AirshipDock.GetDock(data.dockId);
				if (dock != null)
				{
					GoToDock(dock);
					WarpToDock();
				}
			}
		}
	}
}
