using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveScrollRect : ScrollRect, IMoveHandler, IEventSystemHandler, IPointerClickHandler
{
	private const float speedMultiplier = 0.1f;

	public float xSpeed;

	public float ySpeed;

	private float hPos;

	private float vPos;

	protected override void OnEnable()
	{
		base.OnEnable();
				hPos = horizontalScrollbar != null ? horizontalScrollbar.value : 1f;
				vPos = verticalScrollbar != null ? verticalScrollbar.value : 1f;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void UpdateGamepadMoveData()
	{
		float dt = Time.unscaledDeltaTime * speedMultiplier * 10f;
				if (horizontalScrollbar != null && xSpeed != 0f)
				{
					horizontalScrollbar.value = Mathf.Clamp01(horizontalScrollbar.value + xSpeed * dt);
				}
				if (verticalScrollbar != null && ySpeed != 0f)
				{
					verticalScrollbar.value = Mathf.Clamp01(verticalScrollbar.value + ySpeed * dt);
				}
	}

	void IMoveHandler.OnMove(AxisEventData e)
	{
		if (e == null)
				{
					return;
				}
				if (e.moveVector.y > 0.1f)
				{
					verticalScrollbarValueUp();
				}
				else if (e.moveVector.y < -0.1f)
				{
					verticalScrollbarValueDown();
				}
				if (e.moveVector.x > 0.1f)
				{
					horizontalScrollbarValueRight();
				}
				else if (e.moveVector.x < -0.1f)
				{
					horizontalScrollbarValueLeft();
				}
	}

	private void Update()
	{
		UpdateGamepadMoveData();
	}

	public void OnPointerClick(PointerEventData e)
	{
		if (e != null)
				{
					hPos = horizontalScrollbar != null ? horizontalScrollbar.value : hPos;
					vPos = verticalScrollbar != null ? verticalScrollbar.value : vPos;
				}
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
	}
	private void verticalScrollbarValueUp()
	{
		if (verticalScrollbar != null) verticalScrollbar.value = Mathf.Clamp01(verticalScrollbar.value + 0.1f);
	}

	private void verticalScrollbarValueDown()
	{
		if (verticalScrollbar != null) verticalScrollbar.value = Mathf.Clamp01(verticalScrollbar.value - 0.1f);
	}

	private void horizontalScrollbarValueRight()
	{
		if (horizontalScrollbar != null) horizontalScrollbar.value = Mathf.Clamp01(horizontalScrollbar.value + 0.1f);
	}

	private void horizontalScrollbarValueLeft()
	{
		if (horizontalScrollbar != null) horizontalScrollbar.value = Mathf.Clamp01(horizontalScrollbar.value - 0.1f);
	}
}
