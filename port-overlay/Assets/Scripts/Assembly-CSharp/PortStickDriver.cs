using System.Collections.Generic;
using SimpleInputNamespace;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Joystick = SimpleInputNamespace.Joystick;

// Порт: стики читают касания напрямую из Touchscreen, минуя EventSystem (стик появлялся, но не двигался).
public class PortStickDriver : MonoBehaviour
{
	private class Stick
	{
		public Joystick joy;

		public RectTransform area;

		public Graphic areaGraphic;

		public int touchId = -1;

		public Graphic hint;
	}

	private readonly List<Stick> sticks = new List<Stick>();

	private void Collect()
	{
		foreach (var joy in PortTouchUI.Sticks)
		{
			if (joy == null)
			{
				continue;
			}
			var area = joy.transform.parent.Find(joy.name + "Area") as RectTransform;
			if (area != null)
			{
				var hint = joy.transform.parent.Find("StickHint");
				sticks.Add(new Stick { joy = joy, area = area, areaGraphic = area.GetComponent<Graphic>(),
					hint = hint != null ? hint.GetComponent<Graphic>() : null });
			}
		}
	}

	private void Update()
	{
		var screen = Touchscreen.current;
		if (screen == null)
		{
			return;
		}
		Look(screen);
		if (sticks.Count == 0)
		{
			Collect();
		}
		foreach (var stick in sticks)
		{
			// Область больше не ловит события EventSystem: стиком управляет только этот код.
			if (stick.areaGraphic != null && stick.areaGraphic.raycastTarget)
			{
				stick.areaGraphic.raycastTarget = false;
			}
			if (!stick.joy.isActiveAndEnabled)
			{
				if (stick.touchId >= 0)
				{
					stick.joy.OnPointerUp(null);
				}
				stick.touchId = -1;
				continue;
			}
			bool held = false;
			foreach (var touch in screen.touches)
			{
				if (!touch.press.isPressed)
				{
					continue;
				}
				int id = touch.touchId.ReadValue();
				Vector2 pos = touch.position.ReadValue();
				if (stick.touchId == id)
				{
					stick.joy.OnDrag(MakeEvent(pos, id));
					held = true;
					break;
				}
				if (stick.touchId < 0 && touch.press.wasPressedThisFrame
					&& RectTransformUtility.RectangleContainsScreenPoint(stick.area, pos) && !OverButton(stick, pos))
				{
					stick.touchId = id;
					stick.joy.OnPointerDown(MakeEvent(pos, id));
					held = true;
					break;
				}
			}
			if (!held && stick.touchId >= 0)
			{
				stick.touchId = -1;
				stick.joy.OnPointerUp(null);
			}
			if (stick.hint != null) stick.hint.enabled = stick.touchId < 0;
		}
	}

	// Камера свайпом по правой части экрана. Пишем в те же оси LookX/LookY, что читают игрок и дирижабль.
	private readonly SimpleInput.AxisInput lookX = new SimpleInput.AxisInput("LookX");
	private readonly SimpleInput.AxisInput lookY = new SimpleInput.AxisInput("LookY");
	private int lookId = -1;
	private Vector2 lookLast;

	// градусы поворота на пиксель при высоте экрана 1080
	private const float LookSensitivity = 0.15f;

	private void OnEnable()
	{
		lookX.StartTracking();
		lookY.StartTracking();
	}

	private void OnDisable()
	{
		lookX.StopTracking();
		lookY.StopTracking();
		lookId = -1;
	}

	private void Look(Touchscreen screen)
	{
		Vector2 delta = Vector2.zero;
		bool held = false;
		if (PortTouchUI.LookEnabled)
		{
			foreach (var touch in screen.touches)
			{
				if (!touch.press.isPressed) continue;
				int id = touch.touchId.ReadValue();
				Vector2 pos = touch.position.ReadValue();
				if (lookId == id)
				{
					delta = pos - lookLast;
					lookLast = pos;
					held = true;
				}
				else if (lookId < 0 && touch.press.wasPressedThisFrame && CanLookFrom(pos))
				{
					lookId = id;
					lookLast = pos;
					held = true;
				}
			}
		}
		if (!held) lookId = -1;
		// PlayerLook умножает ось на 2.2 * dt * 60; делим, чтобы поворот зависел только от длины свайпа
		float frame = Mathf.Max(Time.deltaTime * 60f, 0.01f);
		float k = LookSensitivity * 1080f / Mathf.Max(1, Screen.height) / (2.2f * frame);
		lookX.value = delta.x * k;
		lookY.value = delta.y * k;
	}

	private bool CanLookFrom(Vector2 pos)
	{
		// зона стика настраивается в редакторе
		foreach (var stick in sticks)
		{
			if (stick.area != null && RectTransformUtility.RectangleContainsScreenPoint(stick.area, pos)) return false;
		}
		foreach (var button in GetComponentsInChildren<ButtonInputUI>())
		{
			if (!RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, pos)) continue;
			// этими кнопками можно одновременно целиться
			return button.name == "Attack" || button.name == "Block" || button.name == "CastSpell";
		}
		return true;
	}

	private static PointerEventData MakeEvent(Vector2 pos, int id)
	{
		return new PointerEventData(EventSystem.current) { position = pos, pointerId = id };
	}

	private static bool OverButton(Stick stick, Vector2 pos)
	{
		foreach (var image in stick.area.parent.GetComponentsInChildren<Image>())
		{
			if (image.raycastTarget && image != stick.areaGraphic && !image.name.EndsWith("Area")
				&& RectTransformUtility.RectangleContainsScreenPoint(image.rectTransform, pos))
			{
				return true;
			}
		}
		return false;
	}
}
