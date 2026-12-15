using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingCycleOptions : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	[SerializeField]
	private Selectable thisSelectable;

	[SerializeField]
	private Button cyclePrev;

	[SerializeField]
	private Button cycleNext;

	[SerializeField]
	private bool upDown;

	public bool buttonIsSelected;

	public float buttonTimer;

	// Порт (batch83): циклическая опция настроек — prev/next при удержании выбора.
	private bool m_subscribed;

	private void Update()
	{
		if (!buttonIsSelected)
		{
			return;
		}
		buttonTimer += Time.unscaledDeltaTime;
		if (buttonTimer >= 0.35f)
		{
			buttonTimer = 0f;
			var input = DelusionInput.Instance;
			if (input != null && input.CheckGamepadActive())
			{
				Controller_SelectNext();
			}
			else
			{
				Instance_SelectNext();
			}
		}
	}

	private void OnEnable()
	{
		if (thisSelectable == null)
		{
			thisSelectable = GetComponent<Selectable>();
		}
		Subscribe();
	}

	private void OnDestroy()
	{
		UnSubscribe();
	}

	public void OnSelect(BaseEventData eventData)
	{
		buttonIsSelected = true;
		buttonTimer = 0.3f;
		var input = DelusionInput.Instance;
		if (input != null && input.CheckGamepadActive())
		{
			Controller_SelectNext();
		}
		else
		{
			Instance_SelectNext();
		}
	}

	public void OnDeselect(BaseEventData data)
	{
		buttonIsSelected = false;
		buttonTimer = 0f;
	}

	private void Instance_SelectPrev()
	{
		if (cyclePrev != null)
		{
			cyclePrev.onClick.Invoke();
		}
	}

	private void Instance_SelectNext()
	{
		if (cycleNext != null)
		{
			cycleNext.onClick.Invoke();
		}
	}

	private void Controller_SelectPrev()
	{
		Instance_SelectPrev();
	}

	private void Controller_SelectNext()
	{
		Instance_SelectNext();
	}

	private void Subscribe()
	{
		var input = DelusionInput.Instance;
		if (input == null || m_subscribed)
		{
			return;
		}
		input.PanelLeft += OnPanelLeft;
		input.PanelRight += OnPanelRight;
		m_subscribed = true;
	}

	private void UnSubscribe()
	{
		var input = DelusionInput.Instance;
		if (input == null || !m_subscribed)
		{
			return;
		}
		input.PanelLeft -= OnPanelLeft;
		input.PanelRight -= OnPanelRight;
		m_subscribed = false;
	}

	private void OnPanelLeft()
	{
		if (buttonIsSelected)
		{
			Instance_SelectPrev();
		}
	}

	private void OnPanelRight()
	{
		if (buttonIsSelected)
		{
			Instance_SelectNext();
		}
	}
}
