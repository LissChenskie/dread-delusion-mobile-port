using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonInventoryScroll : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public enum CanScrollPage
	{
		CanScrollUp = 0,
		CanScrollDown = 1,
		CanScrollBoth = 2
	}

	private Button thisButton;

	public bool buttonIsSelected;

	private Navigation defaultNav;

	private Navigation disabledNav;

	public float buttonTimer;

	public CanScrollPage canScrollPage;

	// Порт (batch82): кнопка скролла инвентаря — удержание листает список, навигация отключается на краях.
	private bool m_subscribed;

	private void Start()
	{
		thisButton = GetComponent<Button>();
		if (thisButton != null)
		{
			defaultNav = thisButton.navigation;
			disabledNav = new Navigation { mode = Navigation.Mode.None };
		}
		Subscribe();
		RefreshButtonState();
	}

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
			if (canScrollPage == CanScrollPage.CanScrollDown || canScrollPage == CanScrollPage.CanScrollBoth)
			{
				OnMoveDown();
			}
			else if (canScrollPage == CanScrollPage.CanScrollUp)
			{
				OnMoveUp();
			}
		}
	}

	private void OnEnable()
	{
		Subscribe();
		RefreshButtonState();
	}

	private void OnDestroy()
	{
		UnSubscribe();
	}

	private void RefreshButtonState()
	{
		var inv = DelusionInventory.Instance;
		if (thisButton == null || inv == null)
		{
			return;
		}
		bool canUp = inv.scrollUpPossible;
		bool canDown = inv.scrollDownPossible;
		canScrollPage = canUp && canDown ? CanScrollPage.CanScrollBoth : canUp ? CanScrollPage.CanScrollUp : CanScrollPage.CanScrollDown;
		bool any = canUp || canDown;
		thisButton.interactable = any;
		thisButton.navigation = any ? defaultNav : disabledNav;
	}

	public void OnSelect(BaseEventData eventData)
	{
		buttonIsSelected = true;
		buttonTimer = 0.3f;
		if (canScrollPage == CanScrollPage.CanScrollDown || canScrollPage == CanScrollPage.CanScrollBoth)
		{
			OnMoveDown();
		}
	}

	public void OnDeselect(BaseEventData data)
	{
		buttonIsSelected = false;
		buttonTimer = 0f;
	}

	public void OnMoveUp()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.ScrollUpList();
			RefreshButtonState();
		}
	}

	public void OnMoveDown()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.ScrollDownList();
			RefreshButtonState();
		}
	}

	private void Subscribe()
	{
		var save = DelusionSave.Instance;
		if (save != null && !m_subscribed)
		{
			save.OnFactChange += RefreshButtonState;
			m_subscribed = true;
		}
	}

	private void UnSubscribe()
	{
		var save = DelusionSave.Instance;
		if (save != null && m_subscribed)
		{
			save.OnFactChange -= RefreshButtonState;
			m_subscribed = false;
		}
	}
}
