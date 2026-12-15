using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DelusionPromptArt : MonoBehaviour
{
	[Serializable]
	public class GpPromptArt
	{
		public Sprite buttonSouth;

		public Sprite buttonNorth;

		public Sprite buttonEast;

		public Sprite buttonWest;

		public Sprite startButton;

		public Sprite selectButton;

		public Sprite leftTrigger;

		public Sprite rightTrigger;

		public Sprite leftShoulder;

		public Sprite rightShoulder;

		public Sprite dpad;

		public Sprite dpadUp;

		public Sprite dpadDown;

		public Sprite dpadLeft;

		public Sprite dpadRight;

		public Sprite leftStick;

		public Sprite rightStick;

		public Sprite leftStickPress;

		public Sprite rightStickPress;

		public Sprite touchpadButton;

		public Sprite GetSprite(string controlPath)
				{
			string path = (controlPath ?? "").ToLowerInvariant();
			if (path.Contains("south")) return buttonSouth;
			if (path.Contains("north")) return buttonNorth;
			if (path.Contains("west")) return buttonWest;
			if (path.Contains("east")) return buttonEast;
			if (path.Contains("start")) return startButton;
			if (path.Contains("select") || path.Contains("touchpad") || path.Contains("share")) return selectButton;
			if (path.Contains("lefttrigger")) return leftTrigger;
			if (path.Contains("righttrigger")) return rightTrigger;
			if (path.Contains("leftshoulder")) return leftShoulder;
			if (path.Contains("rightshoulder")) return rightShoulder;
			if (path.Contains("dpadup")) return dpadUp;
			if (path.Contains("dpaddown")) return dpadDown;
			if (path.Contains("dpadleft")) return dpadLeft;
			if (path.Contains("dpadright")) return dpadRight;
			if (path.Contains("dpad")) return dpad;
			if (path.Contains("leftstickpress")) return leftStickPress;
			if (path.Contains("rightstickpress")) return rightStickPress;
			if (path.Contains("leftstick")) return leftStick;
			if (path.Contains("rightstick")) return rightStick;
			return buttonSouth;
		}
	}

	public GpPromptArt promptsXbox;

	public GpPromptArt promptsPS4;

	public GpPromptArt promptsPS5;

	public GpPromptArt promptsSwitchPro;

	public GpPromptArt promptsSwitchJoyconDual;

	public GpPromptArt promptsSteamDeck;

	private PlayerInput playerInput;

	private static DelusionPromptArt _instance;

	public static DelusionPromptArt instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = FindObjectOfType<DelusionPromptArt>();
			}
			return _instance;
		}
		set
		{
			_instance = value;
		}
	}

	public Sprite GetSpriteForDeviceControl(string deviceLayoutName, string controlPath)
	{
		var art = GetArtForDevice(deviceLayoutName);
				if (art != null)
				{
					var sprite = art.GetSprite(controlPath);
					if (sprite != null)
					{
						return sprite;
					}
				}
				return LookupSprite(controlPath);
	}

	public GpPromptArt GetArtForDevice(string deviceLayoutName)
	{
		string layout = (deviceLayoutName ?? "").ToLowerInvariant();
				if (layout.Contains("ps5") || layout.Contains("dualsense")) return promptsPS5;
				if (layout.Contains("ps4") || layout.Contains("dualshock")) return promptsPS4;
				if (layout.Contains("switchpro") || layout.Contains("switch pro")) return promptsSwitchPro;
				if (layout.Contains("joycon")) return promptsSwitchJoyconDual;
				if (layout.Contains("steamdeck") || layout.Contains("steam deck")) return promptsSteamDeck;
				if (layout.Contains("xbox")) return promptsXbox;
				return promptsXbox;
	}

	private void Awake()
	{
		_instance = this;
				playerInput = GetComponent<PlayerInput>();
				if (playerInput == null)
				{
					playerInput = FindObjectOfType<PlayerInput>();
				}
	}
	private Sprite LookupSprite(string controlPath)
	{
		string path = (controlPath ?? "").ToLowerInvariant();
		if (path.Contains("south") || path.Contains("button0") || path.EndsWith("/a") || path.Contains("cross")) return buttonSouth;
		if (path.Contains("north") || path.Contains("button3") || path.EndsWith("/y") || path.Contains("triangle")) return buttonNorth;
		if (path.Contains("west") || path.Contains("button2") || path.EndsWith("/x") || path.Contains("square")) return buttonWest;
		if (path.Contains("east") || path.Contains("button1") || path.EndsWith("/b") || path.Contains("circle")) return buttonEast;
		if (path.Contains("start") || path.Contains("button7")) return startButton;
		if (path.Contains("select") || path.Contains("button6") || path.Contains("touchpad") || path.Contains("share")) return selectButton;
		if (path.Contains("lefttrigger") || path.Contains("button4") || path.Contains("l2")) return leftTrigger;
		if (path.Contains("righttrigger") || path.Contains("button5") || path.Contains("r2")) return rightTrigger;
		if (path.Contains("leftshoulder") || path.Contains("l1")) return leftShoulder;
		if (path.Contains("rightshoulder") || path.Contains("r1")) return rightShoulder;
		if (path.Contains("dpadup")) return dpadUp;
		if (path.Contains("dpaddown")) return dpadDown;
		if (path.Contains("dpadleft")) return dpadLeft;
		if (path.Contains("dpadright")) return dpadRight;
		if (path.Contains("dpad")) return dpad;
		if (path.Contains("leftstickpress") || path.Contains("leftstickbutton")) return leftStickPress;
		if (path.Contains("rightstickpress") || path.Contains("rightstickbutton")) return rightStickPress;
		if (path.Contains("leftstick")) return leftStick;
		if (path.Contains("rightstick")) return rightStick;
		if (path.Contains("touchpad")) return touchpadButton;
		return buttonSouth;
	}
}
