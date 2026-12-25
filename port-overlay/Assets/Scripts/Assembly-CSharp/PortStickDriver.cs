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
				sticks.Add(new Stick { joy = joy, area = area, areaGraphic = area.GetComponent<Graphic>() });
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
		}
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
