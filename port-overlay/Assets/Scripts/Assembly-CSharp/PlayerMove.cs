using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Порт: минимальное движение от SimpleInput (оси Horizontal/Vertical, кнопки
// Jump/Crouch/Sprint от UI) + fallback клавиатура/мышь (editor).
// Все поля и сигнатуры сохранены как в дампе; логика-пустышки остались пустыми.
public class PlayerMove : MonoBehaviour
{
	public CharacterController controller;

	[Header("Player Move Stats")]
	public float speed;

	public float acceleration;

	public float sprintMultiplier;

	public float gravity;

	public float maxGravity;

	public float fallingAirControlLossFactor;

	public float maxJump;

	public float jumpHeight;

	public float dodgeForce;

	public float dodgeDecay;

	public float slideSmoothTime;

	public float maxSlideSpeed;

	public float distanceUntilFallDamage;

	public float enemyRepelSpeed;

	public int dodgeStaminaCost;

	public float timeBeforeStaminaCost;

	private float staminaCostCounter;

	private float finalSpeed;

	private float accelerationModifier;

	private float slideSmoothTimer;

	[Header("Crouch")]
	public bool isCrouched;

	private float controllerHeight;

	private Vector3 controllerCentre;

	public PlayerLook playerLook;

	private static Vector3 uncrouchTestOrigin;

	private static float uncrouchTestDist;

	private static float uncrouchTestRadius;

	private float crouchLerp;

	private float crouchLerpVel;

	private const float crouchLerpTime = 0.25f;

	private int playerLayerMask;

	// AUDIT-014: кувырок растягивается на несколько кадров и имеет перезарядку.
	private const float dodgeDuration = 0.15f;

	private const float dodgeCooldown = 0.6f;

	private float dodgeTimer;

	private float dodgeCooldownTimer;

	private Vector3 dodgeDirection;

	private static readonly Collider[] headroomBuffer = new Collider[8];

	private float vertInput;

	private float horizInput;

	private float debugFlyInput;

	private Vector3 velocity;

	public bool isGrounded;

	public Vector3 moveDirection;

	private Vector3 lastPosition;

	public bool isMoving;

	public float moveSpeed;

	public float fallDragFactor;

	public bool isSprinting;

	private bool previouslyWasGrounded;

	private float timeSpentFalling;

	public Vector3 startFallPosition;

	private Vector3 dodgeVector;

	private Vector2 moveVector;

	private Vector2 moveVectorConstant;

	private DelusionInputAsset delusionControls;

	private Vector3 groundSlope;

	public static PlayerMove instance;

	private RaycastHit[] raycastResults;

	private Collider[] enemyUnderCheckResults;

	private Transform tr;

	private bool hasBeenInitialized;

	private bool HolsteredWpn;

	private float DrainTime;

	private bool isOnEnemy;

	[Tooltip("Enemies 'detect' the player through the Damage trigger obj. we turn it off briefly when the player dies.")]
	[Header("Enemy Detection / Damage")]
	public GameObject playerDamageObj;

	public RegionDetector regionTrigger;

	private Vector3 lastMandateOfGod;

	private bool freezeMovement;

	private void Awake()
	{
		instance = this;
		tr = transform;
		if (controller == null)
		{
			controller = GetComponent<CharacterController>();
		}
		if (playerLook == null)
		{
			playerLook = GetComponentInChildren<PlayerLook>();
		}
		if (controller != null)
		{
			controllerHeight = controller.height;
			controllerCentre = controller.center;
		}
		playerLayerMask = GetLayerMask();
		Debug.Log("[PlayerMove] Awake (port minimal movement)");
	}

	private void Start()
	{
		PlayerPositionAtStart();
		SetControls();
		hasBeenInitialized = true;
	}

	private IEnumerator DelayedSpawn()
	{
		yield break;
	}

	private void PlayerPositionAtStart()
	{
	controller.enabled = false;
	var startPos = DelusionPlayerActions.Instance.GetPlayerStartingPos();
	tr.position = startPos.position;
	tr.rotation = startPos.rotation;
	StartCoroutine(DelayedMove());
	}

	private IEnumerator DelayedMove()
	{
	yield return new UnityEngine.WaitWhile(RegionSceneManager.Instance.IsLoadingOrUnloading);
	UnityEngine.Debug.Log("[MOVEMENT ENABLED]");
	yield return new UnityEngine.WaitForSeconds(0.1f);
	dodgeVector = Vector3.zero;
	controller.Move(Vector3.zero);
	isGrounded = true;
	timeSpentFalling = 0f;
	controller.enabled = true;
	}

	private void OnEnable()
	{
	if (!hasBeenInitialized) SetControls();
	}

	private void SetControls()
	{
		// Порт: delusionControls (InputSystem asset) не используем на срезе —
		// ввод идёт через SimpleInput + legacy fallback.
		delusionControls = null;
	}

	private void OnDisable()
	{
	delusionControls.Disable();
	CancelInvoke("VerySlowUpdate");
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
	}

	private void Update()
	{
		if (Time.timeScale > 0f && DelusionStats.Instance != null) DelusionStats.Instance.CalulateRegen();
		if (freezeMovement)
		{
			horizInput = 0f;
			vertInput = 0f;
		}
		else
		{
			horizInput = SimpleInput.GetAxis("Horizontal");
			vertInput = SimpleInput.GetAxis("Vertical");
			if (Mathf.Abs(horizInput) < 0.01f || Mathf.Abs(vertInput) < 0.01f)
			{
				Vector2 kb = Keyboard.current != null
					? new Vector2(
						(Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f),
						(Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f))
					: Vector2.zero;
				if (Mathf.Abs(horizInput) < 0.01f) horizInput = kb.x;
				if (Mathf.Abs(vertInput) < 0.01f) vertInput = kb.y;
			}
		}
		MovePlayer();
	}

	private void VerySlowUpdate()
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.ChangeStaminaThreshold(-2);
	}

	private void ReduceStaminaThreshold()
	{
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null) return;
		ds.ChangeStaminaThreshold(-2);
	}

	public void NullifyPlayerMovement()
	{
		horizInput = 0f;
		vertInput = 0f;
	}

	public void TogglePlayerDamageTrig(bool isActive)
	{
		if (playerDamageObj != null)
		{
			playerDamageObj.SetActive(isActive);
		}
	}

	private void CheckIsMoving()
	{
		isMoving = Mathf.Abs(horizInput) > 0.01f || Mathf.Abs(vertInput) > 0.01f;
		moveSpeed = isMoving ? SpeedCalculation() : 0f;
	}

	private void MovePlayer()
	{
		CheckIsMoving();
		Sprint();
		MoveCalculation();
		UpdateDodge();
		// AUDIT-012: freezeMovement раньше обнулял только оси — прыжок/присед/додж работали.
		if (freezeMovement)
		{
			return;
		}
		bool jumpPressed = SimpleInput.GetButtonDown("Jump")
			|| (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);
		if (jumpPressed)
		{
			Debug.Log($"[PlayerMove] Jump pressed, grounded={isGrounded}");
		}
		if (jumpPressed && isGrounded)
		{
			Jump();
		}
		if (SimpleInput.GetButtonDown("Crouch") || (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame))
		{
			Crouch();
		}
		if (SimpleInput.GetButtonDown("Dodge"))
		{
			Dodge();
		}
	}

	public void Crouch()
	{
		// Встать можно только если над головой свободно (иначе капсула окажется в геометрии).
		if (isCrouched && !HeadroomIsClear())
		{
			return;
		}
		isCrouched = !isCrouched;
		if (controller != null && controllerHeight > 0f)
		{
			float newHeight = isCrouched ? controllerHeight * 0.6f : controllerHeight;
			// Ноги остаются на месте: центр смещается вместе с изменением высоты.
			controller.height = newHeight;
			controller.center = new Vector3(controllerCentre.x, controllerCentre.y - (controllerHeight - newHeight) * 0.5f, controllerCentre.z);
		}
		if (playerLook != null)
		{
			playerLook.Crouch();
		}
	}

	private void CrouchDown()
	{
		if (controller == null) return;
		controllerHeight = controller.height;
		controllerCentre = controller.center;
		controller.height = 1f;
		controller.center = new Vector3(0f, -0.5f, 0f);
		if (playerLook != null) playerLook.Crouch();
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.isCrouched = true;
	}

	private void CrouchReturn()
	{
		if (controller == null) return;
		controller.height = controllerHeight;
		controller.center = controllerCentre;
		if (playerLook != null) playerLook.Crouch();
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.isCrouched = false;
	}

	private float CalculateCrouchMultiplier()
	{
		return isCrouched ? 0.5f : 1f;
	}

	private bool HeadroomIsClear()
	{
		if (controller == null || controllerHeight <= 0f)
		{
			return true;
		}
		float radius = Mathf.Max(0.05f, controller.radius * 0.95f);
		Vector3 feet = transform.position + controllerCentre - Vector3.up * (controllerHeight * 0.5f);
		// Проверяем только добавочный объём над текущей (присевшей) капсулой, чтобы не цеплять пол и склоны.
		Vector3 bottom = feet + Vector3.up * controller.height;
		Vector3 top = feet + Vector3.up * Mathf.Max(controller.height, controllerHeight - radius);
		int n = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, headroomBuffer, ~0, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < n; i++)
		{
			Collider c = headroomBuffer[i];
			if (c != null && c != controller && !c.transform.IsChildOf(transform))
			{
				return false;
			}
		}
		return true;
	}

	private void Jump()
	{
		float g = gravity != 0f ? Mathf.Abs(gravity) : 20f;
		// ISIL: высота прыжка растёт с ловкостью ступенями по 50.
		var ds = DelusionStats.Instance;
		int agility = ds != null && ds.characterStats != null && ds.characterStats.agility != null ? (int)ds.characterStats.agility.GetValue() : 0;
		float height = (jumpHeight > 0f ? jumpHeight : 1.2f) * (agility / 50 + 1);
		velocity.y = Mathf.Sqrt(2f * g * height);
		if (maxJump > 0f) velocity.y = Mathf.Min(velocity.y, maxJump);
		isGrounded = false;
		if (DelusionStats.Instance != null) DelusionStats.Instance.DelayStaminaRegen();
	}

	private void Sprint()
	{
		isSprinting = !freezeMovement && (SimpleInput.GetButton("Sprint") || (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed));
	}

	private void Dodge()
	{
		if (controller == null || dodgeCooldownTimer > 0f || dodgeTimer > 0f)
		{
			return;
		}
		// Направление по вводу; без ввода — вперёд. Дальность прежняя (dodgeForce * 0.2), но не за один кадр.
		Vector3 dir = transform.right * horizInput + transform.forward * vertInput;
		dir.y = 0f;
		dodgeDirection = dir.sqrMagnitude > 0.0001f ? dir.normalized : transform.forward;
		dodgeTimer = dodgeDuration;
		dodgeCooldownTimer = dodgeCooldown;
	}

	private void UpdateDodge()
	{
		if (dodgeCooldownTimer > 0f)
		{
			dodgeCooldownTimer -= Time.deltaTime;
		}
		if (dodgeTimer <= 0f || controller == null)
		{
			return;
		}
		float total = (dodgeForce > 0f ? dodgeForce : 4f) * 0.2f;
		float step = Mathf.Min(Time.deltaTime, dodgeTimer);
		controller.Move(dodgeDirection * (total * step / dodgeDuration));
		dodgeTimer -= step;
	}

	public float SpeedCalculation()
	{
		float s = speed > 0f ? speed : 5f;
		if (isSprinting)
		{
			s *= sprintMultiplier > 0f ? sprintMultiplier : 1.5f;
		}
		return s * CalculateCrouchMultiplier();
	}

	private bool CheckBlock()
	{
	if (DelusionPlayerSpell.Instance.spellShieldActive) return true;
	return DelusionPlayerWeapons.Instance.CheckIsBlocking();
	}

	public Vector3 DirectionCalculation(float multiplier)
	{
		Vector3 dir = transform.TransformDirection(new Vector3(horizInput, 0f, vertInput));
		dir.y = 0f;
		if (dir.sqrMagnitude > 1f)
		{
			dir.Normalize();
		}
		return dir * (SpeedCalculation() * multiplier);
	}

	private void MoveCalculation()
	{
		Vector3 dir = DirectionCalculation(1f);
		CheckGravity();
		if (controller == null)
		{
			return;
		}
		Vector3 motion = dir + Vector3.up * velocity.y;
		controller.Move(motion * Time.deltaTime);
		moveDirection = dir;
		lastPosition = transform.position;
	}

	private void DrainStam()
	{
		if (Time.time <= DrainTime) return;
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.agility == null) return;
		int agility = ds.characterStats.agility.GetValue();
		if (agility >= 50) return;
		ds.ChangeStamina(-1, false, 1f);
		// Константы [0x181DAFCB0]/[0x181DAFC18]/[0x181DAFC6C] не разрешены; приняты 100/1/0.5.
		float interval = Mathf.Clamp01(agility / 50f) * 0.4f + 0.1f;
		DrainTime = Time.time + interval;
	}

	public void ChangeHolster(bool state)
	{
		HolsteredWpn = state;
	}

	private void CheckStaminaCounter()
	{
		var input = DelusionInput.Instance;
		staminaCostCounter += Time.deltaTime * (input != null && input.sprintHeld ? 2f : 1f);
		if (staminaCostCounter >= timeBeforeStaminaCost)
	{
			var ds = DelusionStats.Instance;
			if (ds != null) ds.ChangeStaminaThreshold(-1);
			staminaCostCounter = 0f;
		}
	}

	private void GroundedCheck()
	{
		isGrounded = controller != null && controller.isGrounded && velocity.y <= 0f; // вверх = ещё не приземлились
	}

	public bool IsOnSolidGround()
	{
		return isGrounded;
	}

	private void JustLanded()
	{
		if (tr == null) return;
		float fallDistance = Vector3.Distance(tr.position, startFallPosition);
		if (Time.timeSinceLevelLoad > 0f)
	{
			var anims = GetComponent<PlayerAnimations>();
			if (anims != null)
	{
				anims.ImpactEffects(true);
				if (anims.camShakeScript != null) anims.camShakeScript.GiveFeedback(new Vector3(0f, fallDistance, 0f), 1, false);
			}
		}
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.agility == null) return;
		// Константы [0x181DAFB78]/[0x181DAFC40]/[0x181DAFCE4] не разрешены; приняты 100/0.5/0.5.
		float threshold = ds.characterStats.agility.GetValue() / 100f + 1f;
		var buffs = DelusionBuffs.Instance;
		bool feather = buffs != null && buffs.CheckItemBuffs("ringFeather");
		if (feather) threshold *= distanceUntilFallDamage;
		if (fallDistance > threshold && timeSpentFalling > 1.5f)
	{
			int dmg = 5 - (int)(fallDistance * -1.5f);
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(audio.boneCrunch);
			if (!feather)
	{
				bool speedSpell = buffs != null && buffs.CheckIfBuffPresent("Speed Spell");
				ds.TakeDamage(dmg, !speedSpell, false, false);
			}
		}
		timeSpentFalling = 0f;
	}

	private bool CheckGravity()
	{
		previouslyWasGrounded = isGrounded;
		GroundedCheck();
		float g = gravity != 0f ? Mathf.Abs(gravity) : 20f;
		if (isGrounded)
		{
			if (velocity.y < 0f)
			{
				velocity.y = -2f;
			}
			if (!previouslyWasGrounded)
			{
				JustLanded();
			}
			timeSpentFalling = 0f;
			startFallPosition = transform.position;
		}
		else
		{
			timeSpentFalling += Time.deltaTime;
			velocity.y -= g * Time.deltaTime;
			float mg = maxGravity != 0f ? Mathf.Abs(maxGravity) : 30f;
			if (velocity.y < -mg)
			{
				velocity.y = -mg;
			}
		}
		return isGrounded;
	}

	private void GravityCalculation()
	{
		CheckGravity();
	}

	private int GetLayerMask()
	{
	int mask = 0;
	int layer = gameObject.layer;
	for (int i = 0; i < 32; i++)
	{
		if (!UnityEngine.Physics.GetIgnoreLayerCollision(layer, i)) mask |= 1 << i;
	}
	return mask;
	}

	private bool CheckSlopeLimit(Vector3 normal)
	{
		return true;
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	private void Slide(bool sliding)
	{
		if (!sliding)
	{
			velocity.x = 0f;
			velocity.z = 0f;
			slideSmoothTimer = 0f;
			return;
		}
		if (slideSmoothTime > slideSmoothTimer) slideSmoothTimer += Time.deltaTime;
		if (maxSlideSpeed <= velocity.x + velocity.z) return;
		float t = slideSmoothTimer / slideSmoothTime;
		velocity.x += (1f - groundSlope.y) * groundSlope.x * t;
		velocity.z += (1f - groundSlope.y) * groundSlope.z * t;
	}

	// Порт: пока игрока держат на экране загрузки, гравитация и «время в падении» копились минутами,
	// и при отпускании его продавливало сквозь пол / засчитывался смертельный урон.
	public void PortResetFall()
	{
		velocity = Vector3.zero;
		timeSpentFalling = 0f;
		startFallPosition = transform.position;
		isGrounded = true;
		previouslyWasGrounded = true;
	}

	public void SetFreezeAllMovement(bool setFreezeTo)
	{
		freezeMovement = setFreezeTo;
	}
}
