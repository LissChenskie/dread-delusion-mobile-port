using UnityEngine;

public class ButtonInvScrollDown : MonoBehaviour
{
	private float buttonTimer;

	public bool isDialogueBtn;

	private bool selectedLastFrame;

	private void Start()
	{
		var input = DelusionInput.Instance;
				if (input != null)
				{
					input.ScrollDown += OnInputScroll;
				}
	}

	private void OnDestroy()
	{
		var input = DelusionInput.Instance;
				if (input != null)
				{
					input.ScrollDown -= OnInputScroll;
				}
	}

	private void Update()
	{
		bool selected = IsSelected();
				if (selected && !selectedLastFrame)
				{
					buttonTimer = 0f;
					MoveInstant();
				}
				selectedLastFrame = selected;
				if (!selected)
				{
					buttonTimer = 0f;
					return;
				}
				buttonTimer += Time.unscaledDeltaTime;
				if (buttonTimer >= 0.35f)
				{
					buttonTimer = 0.15f;
					ScrollLogic();
				}
	}

	private void MoveInstant()
	{
		ScrollLogic();
	}

	public void OnMove()
	{
		MoveInstant();
	}

	private void ScrollLogic()
	{
		var inv = DelusionInventory.Instance;
				if (inv != null)
				{
					inv.ScrollDownList();
				}
				else
				{
					var gui = DelusionGUI.instance;
					if (gui != null)
					{
						UnityEngine.Debug.Log($"[ButtonInvScrollDown] '{name}': scroll requested (no inventory)");
					}
				}
	}
	private bool IsSelected()
	{
		var es = UnityEngine.EventSystems.EventSystem.current;
		if (es == null || es.currentSelectedGameObject == null)
		{
			return false;
		}
		return es.currentSelectedGameObject == gameObject || es.currentSelectedGameObject.transform.IsChildOf(transform);
	}

	private void OnInputScroll()
	{
		if (isDialogueBtn)
		{
			return;
		}
		MoveInstant();
	}
}
