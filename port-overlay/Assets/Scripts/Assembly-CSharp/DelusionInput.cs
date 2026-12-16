using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class DelusionInput : MonoSingleton<DelusionInput>
{
	public enum ActionMapState
	{
		Player = 0,
		UI = 1,
		Airship = 2
	}

	[Serializable]
	private class BindingWrapperClass
	{
		public List<BindingSerializable> bindingList;
	}

	[Serializable]
	private struct BindingSerializable
	{
		public string id;

		public string path;

		public BindingSerializable(string bindingId, string bindingPath)
		{
			id = null;
			path = null;
		}
	}

	[Serializable]
	public class ConsoleBindingOverride
	{
		public InputActionReference inputAction;

		public string controlPath;
	}

	[CompilerGenerated]
	private sealed class _003CDelayedInteract_003Ed__276 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionInput _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedInteract_003Ed__276(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	private DelusionInputAsset delusionControls;

	public InputActionAsset controls;

	public InputActionAsset defaultNavControls;

	public PlayerInput playerInput;

	[CompilerGenerated]
	private Action m_Move;

	[CompilerGenerated]
	private Action m_Jump;

	[CompilerGenerated]
	private Action m_Sprint;

	[CompilerGenerated]
	private Action m_Crouch;

	[CompilerGenerated]
	private Action m_Inventory;

	[CompilerGenerated]
	private Action m_Interact;

	[CompilerGenerated]
	private Action m_Attack;

	[CompilerGenerated]
	private Action m_AttackPress;

	[CompilerGenerated]
	private Action m_PowerAttack;

	[CompilerGenerated]
	private Action m_AttackCancelled;

	[CompilerGenerated]
	private Action m_Spell;

	[CompilerGenerated]
	private Action m_SpellCancelled;

	[CompilerGenerated]
	private Action m_Menu;

	[CompilerGenerated]
	private Action m_Item;

	[CompilerGenerated]
	private Action m_Block;

	[CompilerGenerated]
	private Action m_BlockCancelled;

	[CompilerGenerated]
	private Action m_SwitchWeapon;

	[CompilerGenerated]
	private Action m_HolsterWeapon;

	[CompilerGenerated]
	private Action m_SwitchSpell;

	[CompilerGenerated]
	private Action m_SwitchItem;

	[CompilerGenerated]
	private Action m_PanelLeft;

	[CompilerGenerated]
	private Action m_PanelRight;

	[CompilerGenerated]
	private Action m_PageLeft;

	[CompilerGenerated]
	private Action m_PageRight;

	[CompilerGenerated]
	private Action m_Confirm;

	[CompilerGenerated]
	private Action m_ScrollUp;

	[CompilerGenerated]
	private Action m_ScrollDown;

	[CompilerGenerated]
	private Action m_Map;

	[CompilerGenerated]
	private Action m_MapToggleLandmarks;

	[CompilerGenerated]
	private Action m_GamepadDirectionsMoved;

	[CompilerGenerated]
	private Action m_DirectionMovedUp;

	[CompilerGenerated]
	private Action m_DirectionMovedDown;

	[CompilerGenerated]
	private Action m_DirectionMovedLeft;

	[CompilerGenerated]
	private Action m_DirectionMovedRight;

	[CompilerGenerated]
	private Action m_UIUpInstant;

	[CompilerGenerated]
	private Action m_UIDownInstant;

	[CompilerGenerated]
	private Action m_UILeftInstant;

	[CompilerGenerated]
	private Action m_UIRightInstant;

	[CompilerGenerated]
	private Action m_GamepadUIStick;

	public Vector2 gamepadStickValues;

	[CompilerGenerated]
	private Action m_Ship_Menu;

	[CompilerGenerated]
	private Action m_Ship_Move;

	[CompilerGenerated]
	private Action m_Ship_Look;

	[CompilerGenerated]
	private Action m_Ship_Boost;

	[CompilerGenerated]
	private Action m_Ship_Exit;

	[CompilerGenerated]
	private Action m_Ship_Ascend;

	[CompilerGenerated]
	private Action m_Ship_Descend;

	[CompilerGenerated]
	private Action m_Ship_TiltUp;

	[CompilerGenerated]
	private Action m_Ship_TiltDown;

	[CompilerGenerated]
	private Action m_Ship_Interact;

	[CompilerGenerated]
	private Action m_Ship_Reverse;

	[CompilerGenerated]
	private Action m_Ship_RecenterCamera;

	[CompilerGenerated]
	private Action m_Ship_KeyPresses;

	[CompilerGenerated]
	private Action m_Ship_Map;

	[CompilerGenerated]
	private Action m_Ship_Debug;

	[CompilerGenerated]
	private Action m_Ship_ScrollZoomIn;

	[CompilerGenerated]
	private Action m_Ship_ScrollZoomOut;

	[CompilerGenerated]
	private Action m_DebugPublic;

	[CompilerGenerated]
	private Action m_Debug1;

	[CompilerGenerated]
	private Action m_Debug2;

	[CompilerGenerated]
	private Action m_Debug3;

	[CompilerGenerated]
	private Action m_Debug4;

	[CompilerGenerated]
	private Action m_Debug5;

	[CompilerGenerated]
	private Action m_Debug6;

	[CompilerGenerated]
	private Action m_Debug7;

	[CompilerGenerated]
	private Action m_Debug8;

	[CompilerGenerated]
	private Action m_Debug9;

	[CompilerGenerated]
	private Action m_Debug10;

	[CompilerGenerated]
	private Action m_DebugSave;

	[CompilerGenerated]
	private static Action m_TestF5;

	[CompilerGenerated]
	private static Action m_TestF9;

	private bool useInput;

	private bool clickDelay;

	[HideInInspector]
	public Vector2 moveInput;

	[HideInInspector]
	public Vector2 shipMoveInput;

	[HideInInspector]
	public Vector2 shipLookValue;

	[HideInInspector]
	public float shipZoomValue;

	[HideInInspector]
	public Vector2 lookValue;

	[HideInInspector]
	public Vector2 gamepadUIStickInput;

	[HideInInspector]
	public float debugFlyValue;

	[HideInInspector]
	public bool sprintHeld;

	private float stickDeadZoneForUI;

	private int cheatCodeCounter;

	private int debugModeCounter;

	private int altStartModeCounter;

	private int demoDisableCounter;

	private float _isPressingSpell;

	private float _isPressingBlock;

	private bool isControllerOn;

	private InputAction defaultNavAction;

	private InputAction anyGamepadButton;

	private Dictionary<string, (string kbmText, string gpText, string controlPath)> inputStrings;

	private const string ControlOverridesKey = "ControlOverrides";

	internal float _isPressingAttack;

	public float isPressingShipTiltUp;

	public float isPressingShipTiltDown;

	public float isPressingAscend;

	public float isPressingDescend;

	public ActionMapState actionMapState;

	[SerializeField]
	[Header("Console Settings")]
	private List<ConsoleBindingOverride> ps4ActionOverrides;

	[SerializeField]
	private List<ConsoleBindingOverride> ps4SubmitButtonOverrides;

	private bool delayedInteract;

	public bool isPressingSpell => _isPressingSpell > 0.5f;

	public bool isPressingBlock => _isPressingBlock > 0.5f;

	public bool isPressingAttack => _isPressingAttack > 0.5f;

	public event Action Move
	{
		[CompilerGenerated]
		add { m_Move += value; }
		[CompilerGenerated]
		remove { m_Move -= value; }
	}

	public event Action Jump
	{
		[CompilerGenerated]
		add { m_Jump += value; }
		[CompilerGenerated]
		remove { m_Jump -= value; }
	}

	public event Action Sprint
	{
		[CompilerGenerated]
		add { m_Sprint += value; }
		[CompilerGenerated]
		remove { m_Sprint -= value; }
	}

	public event Action Crouch
	{
		[CompilerGenerated]
		add { m_Crouch += value; }
		[CompilerGenerated]
		remove { m_Crouch -= value; }
	}

	public event Action Inventory
	{
		[CompilerGenerated]
		add { m_Inventory += value; }
		[CompilerGenerated]
		remove { m_Inventory -= value; }
	}

	public event Action Interact
	{
		[CompilerGenerated]
		add { m_Interact += value; }
		[CompilerGenerated]
		remove { m_Interact -= value; }
	}

	public event Action Attack
	{
		[CompilerGenerated]
		add { m_Attack += value; }
		[CompilerGenerated]
		remove { m_Attack -= value; }
	}

	public event Action AttackPress
	{
		[CompilerGenerated]
		add { m_AttackPress += value; }
		[CompilerGenerated]
		remove { m_AttackPress -= value; }
	}

	public event Action PowerAttack
	{
		[CompilerGenerated]
		add { m_PowerAttack += value; }
		[CompilerGenerated]
		remove { m_PowerAttack -= value; }
	}

	public event Action AttackCancelled
	{
		[CompilerGenerated]
		add { m_AttackCancelled += value; }
		[CompilerGenerated]
		remove { m_AttackCancelled -= value; }
	}

	public event Action Spell
	{
		[CompilerGenerated]
		add { m_Spell += value; }
		[CompilerGenerated]
		remove { m_Spell -= value; }
	}

	public event Action SpellCancelled
	{
		[CompilerGenerated]
		add { m_SpellCancelled += value; }
		[CompilerGenerated]
		remove { m_SpellCancelled -= value; }
	}

	public event Action Menu
	{
		[CompilerGenerated]
		add { m_Menu += value; }
		[CompilerGenerated]
		remove { m_Menu -= value; }
	}

	public event Action Item
	{
		[CompilerGenerated]
		add { m_Item += value; }
		[CompilerGenerated]
		remove { m_Item -= value; }
	}

	public event Action Block
	{
		[CompilerGenerated]
		add { m_Block += value; }
		[CompilerGenerated]
		remove { m_Block -= value; }
	}

	public event Action BlockCancelled
	{
		[CompilerGenerated]
		add { m_BlockCancelled += value; }
		[CompilerGenerated]
		remove { m_BlockCancelled -= value; }
	}

	public event Action SwitchWeapon
	{
		[CompilerGenerated]
		add { m_SwitchWeapon += value; }
		[CompilerGenerated]
		remove { m_SwitchWeapon -= value; }
	}

	public event Action HolsterWeapon
	{
		[CompilerGenerated]
		add { m_HolsterWeapon += value; }
		[CompilerGenerated]
		remove { m_HolsterWeapon -= value; }
	}

	public event Action SwitchSpell
	{
		[CompilerGenerated]
		add { m_SwitchSpell += value; }
		[CompilerGenerated]
		remove { m_SwitchSpell -= value; }
	}

	public event Action SwitchItem
	{
		[CompilerGenerated]
		add { m_SwitchItem += value; }
		[CompilerGenerated]
		remove { m_SwitchItem -= value; }
	}

	public event Action PanelLeft
	{
		[CompilerGenerated]
		add { m_PanelLeft += value; }
		[CompilerGenerated]
		remove { m_PanelLeft -= value; }
	}

	public event Action PanelRight
	{
		[CompilerGenerated]
		add { m_PanelRight += value; }
		[CompilerGenerated]
		remove { m_PanelRight -= value; }
	}

	public event Action PageLeft
	{
		[CompilerGenerated]
		add { m_PageLeft += value; }
		[CompilerGenerated]
		remove { m_PageLeft -= value; }
	}

	public event Action PageRight
	{
		[CompilerGenerated]
		add { m_PageRight += value; }
		[CompilerGenerated]
		remove { m_PageRight -= value; }
	}

	public event Action Confirm
	{
		[CompilerGenerated]
		add { m_Confirm += value; }
		[CompilerGenerated]
		remove { m_Confirm -= value; }
	}

	public event Action ScrollUp
	{
		[CompilerGenerated]
		add { m_ScrollUp += value; }
		[CompilerGenerated]
		remove { m_ScrollUp -= value; }
	}

	public event Action ScrollDown
	{
		[CompilerGenerated]
		add { m_ScrollDown += value; }
		[CompilerGenerated]
		remove { m_ScrollDown -= value; }
	}

	public event Action Map
	{
		[CompilerGenerated]
		add { m_Map += value; }
		[CompilerGenerated]
		remove { m_Map -= value; }
	}

	public event Action MapToggleLandmarks
	{
		[CompilerGenerated]
		add { m_MapToggleLandmarks += value; }
		[CompilerGenerated]
		remove { m_MapToggleLandmarks -= value; }
	}

	public event Action GamepadDirectionsMoved
	{
		[CompilerGenerated]
		add { m_GamepadDirectionsMoved += value; }
		[CompilerGenerated]
		remove { m_GamepadDirectionsMoved -= value; }
	}

	public event Action DirectionMovedUp
	{
		[CompilerGenerated]
		add { m_DirectionMovedUp += value; }
		[CompilerGenerated]
		remove { m_DirectionMovedUp -= value; }
	}

	public event Action DirectionMovedDown
	{
		[CompilerGenerated]
		add { m_DirectionMovedDown += value; }
		[CompilerGenerated]
		remove { m_DirectionMovedDown -= value; }
	}

	public event Action DirectionMovedLeft
	{
		[CompilerGenerated]
		add { m_DirectionMovedLeft += value; }
		[CompilerGenerated]
		remove { m_DirectionMovedLeft -= value; }
	}

	public event Action DirectionMovedRight
	{
		[CompilerGenerated]
		add { m_DirectionMovedRight += value; }
		[CompilerGenerated]
		remove { m_DirectionMovedRight -= value; }
	}

	public event Action UIUpInstant
	{
		[CompilerGenerated]
		add { m_UIUpInstant += value; }
		[CompilerGenerated]
		remove { m_UIUpInstant -= value; }
	}

	public event Action UIDownInstant
	{
		[CompilerGenerated]
		add { m_UIDownInstant += value; }
		[CompilerGenerated]
		remove { m_UIDownInstant -= value; }
	}

	public event Action UILeftInstant
	{
		[CompilerGenerated]
		add { m_UILeftInstant += value; }
		[CompilerGenerated]
		remove { m_UILeftInstant -= value; }
	}

	public event Action UIRightInstant
	{
		[CompilerGenerated]
		add { m_UIRightInstant += value; }
		[CompilerGenerated]
		remove { m_UIRightInstant -= value; }
	}

	public event Action GamepadUIStick
	{
		[CompilerGenerated]
		add { m_GamepadUIStick += value; }
		[CompilerGenerated]
		remove { m_GamepadUIStick -= value; }
	}

	public event Action Ship_Menu
	{
		[CompilerGenerated]
		add { m_Ship_Menu += value; }
		[CompilerGenerated]
		remove { m_Ship_Menu -= value; }
	}

	public event Action Ship_Move
	{
		[CompilerGenerated]
		add { m_Ship_Move += value; }
		[CompilerGenerated]
		remove { m_Ship_Move -= value; }
	}

	public event Action Ship_Look
	{
		[CompilerGenerated]
		add { m_Ship_Look += value; }
		[CompilerGenerated]
		remove { m_Ship_Look -= value; }
	}

	public event Action Ship_Boost
	{
		[CompilerGenerated]
		add { m_Ship_Boost += value; }
		[CompilerGenerated]
		remove { m_Ship_Boost -= value; }
	}

	public event Action Ship_Exit
	{
		[CompilerGenerated]
		add { m_Ship_Exit += value; }
		[CompilerGenerated]
		remove { m_Ship_Exit -= value; }
	}

	public event Action Ship_Ascend
	{
		[CompilerGenerated]
		add { m_Ship_Ascend += value; }
		[CompilerGenerated]
		remove { m_Ship_Ascend -= value; }
	}

	public event Action Ship_Descend
	{
		[CompilerGenerated]
		add { m_Ship_Descend += value; }
		[CompilerGenerated]
		remove { m_Ship_Descend -= value; }
	}

	public event Action Ship_TiltUp
	{
		[CompilerGenerated]
		add { m_Ship_TiltUp += value; }
		[CompilerGenerated]
		remove { m_Ship_TiltUp -= value; }
	}

	public event Action Ship_TiltDown
	{
		[CompilerGenerated]
		add { m_Ship_TiltDown += value; }
		[CompilerGenerated]
		remove { m_Ship_TiltDown -= value; }
	}

	public event Action Ship_Interact
	{
		[CompilerGenerated]
		add { m_Ship_Interact += value; }
		[CompilerGenerated]
		remove { m_Ship_Interact -= value; }
	}

	public event Action Ship_Reverse
	{
		[CompilerGenerated]
		add { m_Ship_Reverse += value; }
		[CompilerGenerated]
		remove { m_Ship_Reverse -= value; }
	}

	public event Action Ship_RecenterCamera
	{
		[CompilerGenerated]
		add { m_Ship_RecenterCamera += value; }
		[CompilerGenerated]
		remove { m_Ship_RecenterCamera -= value; }
	}

	public event Action Ship_KeyPresses
	{
		[CompilerGenerated]
		add { m_Ship_KeyPresses += value; }
		[CompilerGenerated]
		remove { m_Ship_KeyPresses -= value; }
	}

	public event Action Ship_Map
	{
		[CompilerGenerated]
		add { m_Ship_Map += value; }
		[CompilerGenerated]
		remove { m_Ship_Map -= value; }
	}

	public event Action Ship_Debug
	{
		[CompilerGenerated]
		add { m_Ship_Debug += value; }
		[CompilerGenerated]
		remove { m_Ship_Debug -= value; }
	}

	public event Action Ship_ScrollZoomIn
	{
		[CompilerGenerated]
		add { m_Ship_ScrollZoomIn += value; }
		[CompilerGenerated]
		remove { m_Ship_ScrollZoomIn -= value; }
	}

	public event Action Ship_ScrollZoomOut
	{
		[CompilerGenerated]
		add { m_Ship_ScrollZoomOut += value; }
		[CompilerGenerated]
		remove { m_Ship_ScrollZoomOut -= value; }
	}

	public event Action DebugPublic
	{
		[CompilerGenerated]
		add { m_DebugPublic += value; }
		[CompilerGenerated]
		remove { m_DebugPublic -= value; }
	}

	public event Action Debug1
	{
		[CompilerGenerated]
		add { m_Debug1 += value; }
		[CompilerGenerated]
		remove { m_Debug1 -= value; }
	}

	public event Action Debug2
	{
		[CompilerGenerated]
		add { m_Debug2 += value; }
		[CompilerGenerated]
		remove { m_Debug2 -= value; }
	}

	public event Action Debug3
	{
		[CompilerGenerated]
		add { m_Debug3 += value; }
		[CompilerGenerated]
		remove { m_Debug3 -= value; }
	}

	public event Action Debug4
	{
		[CompilerGenerated]
		add { m_Debug4 += value; }
		[CompilerGenerated]
		remove { m_Debug4 -= value; }
	}

	public event Action Debug5
	{
		[CompilerGenerated]
		add { m_Debug5 += value; }
		[CompilerGenerated]
		remove { m_Debug5 -= value; }
	}

	public event Action Debug6
	{
		[CompilerGenerated]
		add { m_Debug6 += value; }
		[CompilerGenerated]
		remove { m_Debug6 -= value; }
	}

	public event Action Debug7
	{
		[CompilerGenerated]
		add { m_Debug7 += value; }
		[CompilerGenerated]
		remove { m_Debug7 -= value; }
	}

	public event Action Debug8
	{
		[CompilerGenerated]
		add { m_Debug8 += value; }
		[CompilerGenerated]
		remove { m_Debug8 -= value; }
	}

	public event Action Debug9
	{
		[CompilerGenerated]
		add { m_Debug9 += value; }
		[CompilerGenerated]
		remove { m_Debug9 -= value; }
	}

	public event Action Debug10
	{
		[CompilerGenerated]
		add { m_Debug10 += value; }
		[CompilerGenerated]
		remove { m_Debug10 -= value; }
	}

	public event Action DebugSave
	{
		[CompilerGenerated]
		add { m_DebugSave += value; }
		[CompilerGenerated]
		remove { m_DebugSave -= value; }
	}

	public static event Action TestF5
	{
		[CompilerGenerated]
		add { m_TestF5 += value; }
		[CompilerGenerated]
		remove { m_TestF5 -= value; }
	}

	public static event Action TestF9
	{
		[CompilerGenerated]
		add { m_TestF9 += value; }
		[CompilerGenerated]
		remove { m_TestF9 -= value; }
	}

		// Порт (batch57): тонкий мост. На Android ввод идёт SimpleInput (тач-стики/кнопки PortBootstrap),
	// Update опрашивает его и поднимает те же Action-события, что оригинальные InputSystem-колбэки.
	// Если в сцене назначен InputActionAsset (controls/delusionControls), колбэки On* ниже также работают.
	private float m_pressingAttackOverride;
	private Vector2 m_lastUiStick;

	private static void InvokeAction(Action action, string label)
	{
		if (action == null)
		{
			return;
		}
		try
		{
			action.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] event {label} failed: {ex.Message}");
		}
	}

	public override void Init()
	{
		useInput = true;
		actionMapState = ActionMapState.Player;
		PopulateInputStrings();
		UnityEngine.Debug.Log($"[DelusionInput] Init (port): controls={(controls != null ? "assigned" : "none (SimpleInput bridge)")} strings={(inputStrings != null ? inputStrings.Count : 0)}");
	}

	public void OnEnable()
	{
		try
		{
			if (controls != null)
			{
				var map = controls.FindActionMap("Player");
				if (map != null)
				{
					map.Enable();
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] OnEnable (port): {ex.Message}");
		}
	}

	public void OnDisable()
	{
		try
		{
			if (controls != null)
			{
				controls.Disable();
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] OnDisable (port): {ex.Message}");
		}
	}

	private void Update()
	{
		if (!useInput)
		{
			return;
		}
		UpdateConstantActionValues();
		CheckGamepadInput();
	}

	private void UpdateConstantActionValues()
	{
		// Постоянные значения: сначала InputSystem-ассет (если назначен), иначе SimpleInput-тач.
		bool fromAsset = false;
		try
		{
			if (delusionControls != null && delusionControls.asset != null)
			{
				moveInput = delusionControls.Player.Move.ReadValue<Vector2>();
				lookValue = delusionControls.Player.Look.ReadValue<Vector2>();
				sprintHeld = delusionControls.Player.Sprint.IsPressed();
				_isPressingAttack = delusionControls.Player.Attack.IsPressed() ? 1f : 0f;
				_isPressingSpell = delusionControls.Player.Spell.IsPressed() ? 1f : 0f;
				_isPressingBlock = delusionControls.Player.Block.IsPressed() ? 1f : 0f;
				fromAsset = true;
			}
		}
		catch (Exception)
		{
			fromAsset = false;
		}
		if (fromAsset)
		{
			return;
		}
		// SimpleInput bridge (Android touch + редактор-клавиатура через TrackUnityInput в PortBootstrap).
		if (actionMapState == ActionMapState.Airship)
		{
			shipMoveInput = new Vector2(SimpleInput.GetAxis("Horizontal"), SimpleInput.GetAxis("Vertical"));
			shipLookValue = new Vector2(SimpleInput.GetAxis("LookX"), SimpleInput.GetAxis("LookY"));
			isPressingAscend = SimpleInput.GetButton("Ascend") ? 1f : 0f;
			isPressingDescend = SimpleInput.GetButton("Descend") ? 1f : 0f;
			isPressingShipTiltUp = SimpleInput.GetButton("TiltUp") ? 1f : 0f;
			isPressingShipTiltDown = SimpleInput.GetButton("TiltDown") ? 1f : 0f;
			if (SimpleInput.GetButtonDown("ShipBoost")) InvokeAction(m_Ship_Boost, "Ship_Boost");
			if (SimpleInput.GetButtonDown("ShipExit") || SimpleInput.GetButtonDown("Cancel")) InvokeAction(m_Ship_Exit, "Ship_Exit");
			if (SimpleInput.GetButtonDown("Interact")) InvokeAction(m_Ship_Interact, "Ship_Interact");
			if (SimpleInput.GetButtonDown("ShipReverse")) InvokeAction(m_Ship_Reverse, "Ship_Reverse");
			if (SimpleInput.GetButtonDown("ShipRecenterCamera")) InvokeAction(m_Ship_RecenterCamera, "Ship_RecenterCamera");
			if (SimpleInput.GetButtonDown("Map")) InvokeAction(m_Ship_Map, "Ship_Map");
			return;
		}
		moveInput = new Vector2(SimpleInput.GetAxis("Horizontal"), SimpleInput.GetAxis("Vertical"));
		lookValue = new Vector2(SimpleInput.GetAxis("LookX"), SimpleInput.GetAxis("LookY"));
		sprintHeld = SimpleInput.GetButton("Sprint");
		bool attackHeld = SimpleInput.GetButton("Attack") || m_pressingAttackOverride > 0.5f;
		_isPressingAttack = attackHeld ? 1f : 0f;
		_isPressingSpell = SimpleInput.GetButton("CastSpell") || SimpleInput.GetButton("Spell") ? 1f : 0f;
		_isPressingBlock = SimpleInput.GetButton("Block") ? 1f : 0f;
		if (actionMapState == ActionMapState.UI)
		{
			gamepadUIStickInput = moveInput;
			DirectionMovedForUI();
			if (SimpleInput.GetButtonDown("Confirm") || SimpleInput.GetButtonDown("Interact")) InvokeAction(m_Confirm, "Confirm");
			if (SimpleInput.GetButtonDown("Cancel")) InvokeAction(m_Menu, "Menu");
			if (SimpleInput.GetButtonDown("Inventory")) InvokeAction(m_Inventory, "Inventory");
			if (SimpleInput.GetButtonDown("PanelLeft")) InvokeAction(m_PanelLeft, "PanelLeft");
			if (SimpleInput.GetButtonDown("PanelRight")) InvokeAction(m_PanelRight, "PanelRight");
			if (SimpleInput.GetButtonDown("PageLeft")) InvokeAction(m_PageLeft, "PageLeft");
			if (SimpleInput.GetButtonDown("PageRight")) InvokeAction(m_PageRight, "PageRight");
			if (SimpleInput.GetButtonDown("ToggleLandmarks")) InvokeAction(m_MapToggleLandmarks, "MapToggleLandmarks");
			return;
		}
		// Player map polls (down-edges only).
		if (SimpleInput.GetButtonDown("Jump")) InvokeAction(m_Jump, "Jump");
		if (SimpleInput.GetButtonDown("Crouch")) InvokeAction(m_Crouch, "Crouch");
		if (SimpleInput.GetButtonDown("Interact")) InvokeAction(m_Interact, "Interact");
		if (SimpleInput.GetButtonDown("Inventory")) InvokeAction(m_Inventory, "Inventory");
		if (SimpleInput.GetButtonDown("Pause") || SimpleInput.GetButtonDown("Menu")) InvokeAction(m_Menu, "Menu");
		if (SimpleInput.GetButtonDown("Map")) InvokeAction(m_Map, "Map");
		if (SimpleInput.GetButtonDown("Item")) InvokeAction(m_Item, "Item");
		if (SimpleInput.GetButtonDown("SwitchWeapon")) InvokeAction(m_SwitchWeapon, "SwitchWeapon");
		if (SimpleInput.GetButtonDown("HolsterWeapon")) InvokeAction(m_HolsterWeapon, "HolsterWeapon");
		if (SimpleInput.GetButtonDown("SwitchSpell")) InvokeAction(m_SwitchSpell, "SwitchSpell");
		if (SimpleInput.GetButtonDown("SwitchItem")) InvokeAction(m_SwitchItem, "SwitchItem");
		if (SimpleInput.GetButtonDown("Attack") || m_pressingAttackOverride > 0.5f)
		{
			InvokeAction(m_Attack, "Attack");
			InvokeAction(m_AttackPress, "AttackPress");
		}
		if (SimpleInput.GetButtonUp("Attack") && m_pressingAttackOverride <= 0.5f)
		{
			InvokeAction(m_AttackCancelled, "AttackCancelled");
		}
		if (SimpleInput.GetButtonDown("CastSpell") || SimpleInput.GetButtonDown("Spell")) InvokeAction(m_Spell, "Spell");
		if (SimpleInput.GetButtonUp("CastSpell") || SimpleInput.GetButtonUp("Spell")) InvokeAction(m_SpellCancelled, "SpellCancelled");
		if (SimpleInput.GetButtonDown("Block")) InvokeAction(m_Block, "Block");
		if (SimpleInput.GetButtonUp("Block")) InvokeAction(m_BlockCancelled, "BlockCancelled");
	}

	public bool CheckInputActive()
	{
		return useInput;
	}

	public string GetInputString(string inputName)
	{
		(string kbmText, string gpText, string controlPath) entry;
		if (inputStrings != null && inputName != null && inputStrings.TryGetValue(inputName, out entry))
		{
			return string.IsNullOrEmpty(entry.kbmText) ? inputName : entry.kbmText;
		}
		return inputName ?? "";
	}

	public Sprite GetInputSprite(string inputName)
	{
	if (!isControllerOn) return null;
	if (inputStrings == null) return null;
	if (!inputStrings.TryGetValue(inputName, out var entry)) return null;
	UnityEngine.InputSystem.InputDevice lastDevice = null;
	double lastTime = 0.0;
	var devices = playerInput.devices;
	for (int i = 0; i < devices.Count; i++)
	{
		var device = devices[i];
		if (device.lastUpdateTime > lastTime)
		{
			lastTime = device.lastUpdateTime;
			lastDevice = device;
		}
	}
	if (lastDevice == null) return null;
	if (DelusionPromptArt.instance == null) return null;
	return DelusionPromptArt.instance.GetSpriteForDeviceControl(lastDevice.layout, entry.controlPath);
	}

	public InputDevice GetMostRecentInputDevice()
	{
		if (Gamepad.current != null) return Gamepad.current;
		if (Touchscreen.current != null) return Touchscreen.current;
		return Keyboard.current;
	}

	public bool IsControllerOn()
	{
		return Gamepad.current != null;
	}

	private void PopulateInputStrings()
	{
		if (inputStrings == null)
		{
			inputStrings = new Dictionary<string, (string kbmText, string gpText, string controlPath)>();
		}
		inputStrings.Clear();
		if (controls == null)
		{
			return;
		}
		try
		{
			foreach (var map in controls.actionMaps)
			{
				foreach (var action in map.actions)
				{
					string kbm = "";
					string gp = "";
					string path = "";
					foreach (var binding in action.bindings)
					{
						string effective = binding.effectivePath ?? "";
						if (path.Length == 0)
						{
							path = effective;
						}
						if (kbm.Length == 0 && (effective.Contains("Keyboard") || effective.Contains("Mouse")))
						{
							kbm = ShortBinding(effective);
						}
						else if (gp.Length == 0 && effective.Contains("Gamepad"))
						{
							gp = ShortBinding(effective);
						}
					}
					inputStrings[action.name] = (kbm, gp, path);
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] PopulateInputStrings (port): {ex.Message}");
		}
	}

	private static string ShortBinding(string path)
	{
		int slash = path.LastIndexOf('/');
		return slash >= 0 && slash + 1 < path.Length ? path.Substring(slash + 1) : path;
	}

	public void ToggleAirshipInput(bool isActive)
	{
		SwitchActionMap(isActive ? ActionMapState.Airship : ActionMapState.Player);
	}

	public void SwitchActionMap(ActionMapState newActionMap)
	{
		actionMapState = newActionMap;
		try
		{
			if (controls != null)
			{
				string wanted = newActionMap == ActionMapState.UI ? "UI" : newActionMap == ActionMapState.Airship ? "Airship" : "Player";
				foreach (var map in controls.actionMaps)
				{
					if (map.name == wanted)
					{
						map.Enable();
					}
					else
					{
						map.Disable();
					}
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] SwitchActionMap (port): {ex.Message}");
		}
		UnityEngine.Debug.Log($"[DelusionInput] actionMap -> {newActionMap}");
	}

	public void OnMove(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
		InvokeAction(m_Move, "Move");
	}

	public void OnLook(InputAction.CallbackContext context)
	{
		lookValue = context.ReadValue<Vector2>();
	}

	public void OnGamepadUIStick(InputAction.CallbackContext context)
	{
		gamepadUIStickInput = context.ReadValue<Vector2>();
		gamepadStickValues = gamepadUIStickInput;
		InvokeAction(m_GamepadUIStick, "GamepadUIStick");
	}

	public void OnDebugPublic(InputAction.CallbackContext context)
	{
		if (!context.performed)
		{
			return;
		}
		debugModeCounter++;
		if (debugModeCounter >= 5)
		{
			debugModeCounter = 0;
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.ToggleCheatMode();
			}
		}
		InvokeAction(m_DebugPublic, "DebugPublic");
	}

	public void OnAnyGamepadButton(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			InvokeAction(m_DebugPublic, "AnyGamepadButton");
		}
	}

	public void OnJump(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Jump, "Jump");
	}

	public void OnSprint(InputAction.CallbackContext context)
	{
		sprintHeld = context.performed || context.ReadValueAsButton();
		if (context.performed) InvokeAction(m_Sprint, "Sprint");
	}

	public void OnCrouch(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Crouch, "Crouch");
	}

	public void OnInventory(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Inventory, "Inventory");
	}

	public void OnInteract(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Interact, "Interact");
	}

	[IteratorStateMachine(typeof(_003CDelayedInteract_003Ed__276))]
	private IEnumerator DelayedInteract()
	{
	delayedInteract = true;
	yield return null;
	delayedInteract = false;
	}

	public void OnAttack(InputAction.CallbackContext context)
	{
		_isPressingAttack = context.ReadValueAsButton() ? 1f : 0f;
		if (context.performed)
		{
			InvokeAction(m_Attack, "Attack");
			InvokeAction(m_AttackPress, "AttackPress");
		}
		if (context.canceled)
		{
			InvokeAction(m_AttackCancelled, "AttackCancelled");
		}
	}

	public void SetPressingAttack_BowInputOverride(float value)
	{
		m_pressingAttackOverride = value;
	}

	public void OnSpell(InputAction.CallbackContext context)
	{
		_isPressingSpell = context.ReadValueAsButton() ? 1f : 0f;
		if (context.performed) InvokeAction(m_Spell, "Spell");
		if (context.canceled) InvokeAction(m_SpellCancelled, "SpellCancelled");
	}

	public void OnMenu(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Menu, "Menu");
	}

	public void OnItem(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Item, "Item");
	}

	public void OnBlock(InputAction.CallbackContext context)
	{
		_isPressingBlock = context.ReadValueAsButton() ? 1f : 0f;
		if (context.performed) InvokeAction(m_Block, "Block");
		if (context.canceled) InvokeAction(m_BlockCancelled, "BlockCancelled");
	}

	public void OnSwitchWeapon(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_SwitchWeapon, "SwitchWeapon");
	}

	public void OnHolsterWeapon(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_HolsterWeapon, "HolsterWeapon");
	}

	public void OnMap(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Map, "Map");
	}

	public void OnToggleLandmarks(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_MapToggleLandmarks, "MapToggleLandmarks");
	}

	public void OnSwitchSpell(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_SwitchSpell, "SwitchSpell");
	}

	public void OnSwitchItem(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_SwitchItem, "SwitchItem");
	}

	public void OnPageLeft(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_PageLeft, "PageLeft");
	}

	public void OnPageRight(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_PageRight, "PageRight");
	}

	public void OnPanelLeft(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_PanelLeft, "PanelLeft");
	}

	public void OnPanelRight(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_PanelRight, "PanelRight");
	}

	public void OnConfirm(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Confirm, "Confirm");
	}

	public void OnScroll(InputAction.CallbackContext context)
	{
		Vector2 v = context.ReadValue<Vector2>();
		if (v.y > 0.1f) InvokeAction(m_ScrollUp, "ScrollUp");
		else if (v.y < -0.1f) InvokeAction(m_ScrollDown, "ScrollDown");
	}

	private void CheckForCheatsEnabledInput()
	{
		// Контр-читовые счётчики (debugMode/altStart/demoDisable) — инкременты в OnDebugPublic/OnKeyPressed.
		UnityEngine.Debug.Log($"[DelusionInput] cheat counters debug={debugModeCounter} alt={altStartModeCounter} demoOff={demoDisableCounter}");
	}

	public void OnKeyPressed(InputAction.CallbackContext context)
	{
		if (!context.performed)
		{
			return;
		}
		cheatCodeCounter++;
		CheckForCheatsEnabledInput();
	}

	public void OnShipMove(InputAction.CallbackContext context)
	{
		shipMoveInput = context.ReadValue<Vector2>();
		if (context.performed || context.canceled) InvokeAction(m_Ship_Move, "Ship_Move");
	}

	public void OnShipLook(InputAction.CallbackContext context)
	{
		shipLookValue = context.ReadValue<Vector2>();
		if (context.performed || context.canceled) InvokeAction(m_Ship_Look, "Ship_Look");
	}

	public void OnShipBoost(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_Boost, "Ship_Boost");
	}

	public void OnShipExit(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_Exit, "Ship_Exit");
	}

	public void OnShipAscend(InputAction.CallbackContext context)
	{
		isPressingAscend = context.ReadValue<float>();
		if (context.performed) InvokeAction(m_Ship_Ascend, "Ship_Ascend");
	}

	public void OnShipDescend(InputAction.CallbackContext context)
	{
		isPressingDescend = context.ReadValue<float>();
		if (context.performed) InvokeAction(m_Ship_Descend, "Ship_Descend");
	}

	public void OnShipTiltUp(InputAction.CallbackContext context)
	{
		isPressingShipTiltUp = context.ReadValue<float>();
		if (context.performed) InvokeAction(m_Ship_TiltUp, "Ship_TiltUp");
	}

	public void OnShipTiltDown(InputAction.CallbackContext context)
	{
		isPressingShipTiltDown = context.ReadValue<float>();
		if (context.performed) InvokeAction(m_Ship_TiltDown, "Ship_TiltDown");
	}

	public void OnShipInteract(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_Interact, "Ship_Interact");
	}

	public void OnShipReverse(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_Reverse, "Ship_Reverse");
	}

	public void OnShipRecenterCamera(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_RecenterCamera, "Ship_RecenterCamera");
	}

	public void OnShipMap(InputAction.CallbackContext context)
	{
		if (context.performed) InvokeAction(m_Ship_Map, "Ship_Map");
	}

	public void OnZoom(InputAction.CallbackContext context)
	{
		shipZoomValue = context.ReadValue<float>();
	}

	public void OnScrollZoom(InputAction.CallbackContext context)
	{
		float v = context.ReadValue<float>();
		if (v > 0.1f) InvokeAction(m_Ship_ScrollZoomIn, "Ship_ScrollZoomIn");
		else if (v < -0.1f) InvokeAction(m_Ship_ScrollZoomOut, "Ship_ScrollZoomOut");
	}

	private void CheckGamepadInput()
	{
		if (!IsControllerOn())
		{
			return;
		}
		GamePadStickUsed();
	}

	public bool CheckGamepadActive()
	{
		return IsControllerOn();
	}

	private void GamePadStickUsed()
	{
		try
		{
			if (Gamepad.current == null)
			{
				return;
			}
			gamepadStickValues = Gamepad.current.leftStick.ReadValue();
			if (actionMapState == ActionMapState.UI)
			{
				gamepadUIStickInput = gamepadStickValues;
				DirectionMovedForUI();
			}
		}
		catch (Exception)
		{
			// Геймпад может отключиться между проверками.
		}
	}

	private void DirectionMovedForUI()
	{
		Vector2 stick = gamepadUIStickInput;
		Vector2 prev = m_lastUiStick;
		const float threshold = 0.7f;
		if (stick.y > threshold && prev.y <= threshold)
		{
			InvokeAction(m_DirectionMovedUp, "DirectionMovedUp");
			InvokeAction(m_UIUpInstant, "UIUpInstant");
			InvokeAction(m_GamepadDirectionsMoved, "GamepadDirectionsMoved");
		}
		else if (stick.y < -threshold && prev.y >= -threshold)
		{
			InvokeAction(m_DirectionMovedDown, "DirectionMovedDown");
			InvokeAction(m_UIDownInstant, "UIDownInstant");
			InvokeAction(m_GamepadDirectionsMoved, "GamepadDirectionsMoved");
		}
		if (stick.x > threshold && prev.x <= threshold)
		{
			InvokeAction(m_DirectionMovedRight, "DirectionMovedRight");
			InvokeAction(m_UIRightInstant, "UIRightInstant");
			InvokeAction(m_GamepadDirectionsMoved, "GamepadDirectionsMoved");
		}
		else if (stick.x < -threshold && prev.x >= -threshold)
		{
			InvokeAction(m_DirectionMovedLeft, "DirectionMovedLeft");
			InvokeAction(m_UILeftInstant, "UILeftInstant");
			InvokeAction(m_GamepadDirectionsMoved, "GamepadDirectionsMoved");
		}
		m_lastUiStick = stick;
	}

	private void CheckCurrentControlType()
	{
		var device = GetMostRecentInputDevice();
		// Тип управления для UI-подсказок: Touch на Android, иначе клавиатура/геймпад.
		bool touch = Touchscreen.current != null && device == Touchscreen.current;
		UnityEngine.Debug.Log($"[DelusionInput] CheckCurrentControlType touch={touch} device={(device != null ? device.displayName : "null")}");
		isControllerOn = Gamepad.current != null;
	}

	public void StoreControlOverrides()
	{
		if (controls == null)
		{
			return;
		}
		var wrapper = new BindingWrapperClass();
		wrapper.bindingList = new List<BindingSerializable>();
		try
		{
			foreach (var map in controls.actionMaps)
			{
				foreach (var action in map.actions)
				{
					foreach (var binding in action.bindings)
					{
						if (!string.IsNullOrEmpty(binding.overridePath))
						{
							wrapper.bindingList.Add(new BindingSerializable(binding.id.ToString(), binding.overridePath));
						}
					}
				}
			}
			PlayerPrefs.SetString(ControlOverridesKey, JsonUtility.ToJson(wrapper));
			PlayerPrefs.Save();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] StoreControlOverrides (port): {ex.Message}");
		}
	}

	public void LoadControlOverrides()
	{
		string json = PlayerPrefs.GetString(ControlOverridesKey, null);
		if (string.IsNullOrEmpty(json) || controls == null)
		{
			return;
		}
		try
		{
			var wrapper = JsonUtility.FromJson<BindingWrapperClass>(json);
			if (wrapper == null || wrapper.bindingList == null)
			{
				return;
			}
			var overrides = new Dictionary<Guid, string>();
			foreach (var entry in wrapper.bindingList)
			{
				Guid id;
				if (Guid.TryParse(entry.id, out id) && !string.IsNullOrEmpty(entry.path))
				{
					overrides[id] = entry.path;
				}
			}
			ApplyBindingOverrides(overrides);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] LoadControlOverrides (port): {ex.Message}");
		}
	}

	private void ApplyBindingOverrides(Dictionary<Guid, string> bindingOverrides)
	{
		if (controls == null || bindingOverrides == null)
		{
			return;
		}
		try
		{
			foreach (var map in controls.actionMaps)
			{
				foreach (var action in map.actions)
				{
					for (int i = 0; i < action.bindings.Count; i++)
					{
						var binding = action.bindings[i];
						string path;
						if (bindingOverrides.TryGetValue(binding.id, out path))
						{
							action.ApplyBindingOverride(i, path);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] ApplyBindingOverrides (port): {ex.Message}");
		}
	}

	public void ResetAllOverrides()
	{
		try
		{
			if (controls != null)
			{
				foreach (var map in controls.actionMaps)
				{
					foreach (var action in map.actions)
					{
						action.RemoveAllBindingOverrides();
					}
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionInput] ResetAllOverrides (port): {ex.Message}");
		}
		PlayerPrefs.DeleteKey(ControlOverridesKey);
		PlayerPrefs.Save();
	}

	public void SpecialInventoryUIBind()
	{
		SwitchActionMap(ActionMapState.UI);
	}

	public void SpecialInventoryUIReset()
	{
		SwitchActionMap(ActionMapState.Player);
	}
}
