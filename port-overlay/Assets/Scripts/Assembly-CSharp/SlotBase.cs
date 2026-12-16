using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class SlotBase : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler
{
	[CompilerGenerated]
	private sealed class _003CDelayedSetQuest_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SlotBase _003C_003E4__this;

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
		public _003CDelayedSetQuest_003Ed__31(int _003C_003E1__state)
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

	[SerializeField]
	protected Image image;

	[SerializeField]
	protected Text amountText;

	[SerializeField]
	protected Button button;

	[SerializeField]
	protected InfoContextual infoContextual;

	[SerializeField]
	protected GameObject coinAmtParent;

	[SerializeField]
	protected Text itemCost;

	[SerializeField]
	protected GameObject itemNameParent;

	[SerializeField]
	protected Text itemName;

	[SerializeField]
	protected GameObject upgradeMatParent;

	[SerializeField]
	protected Image upgradeMatImage;

	[SerializeField]
	protected Text upgradeMatAmt;

	[SerializeField]
	protected GameObject questNameParent;

	[SerializeField]
	protected Text questName;

	[SerializeField]
	protected CanvasGroup canvasGroup;

	[HideInInspector]
	public bool canClick;

	protected bool isPointerOver;

	protected Color normalColour;

	protected Color disabledColour;

	protected Color depletedColour;

	protected ItemInstance _itemInst;

	protected Task _task;

	// Порт (batch53): слот инвентаря/квестов — иконка, количество, цена, тултип по наведению/выбору.
	public ItemInstance itemInst
	{
		get
		{
			return _itemInst;
		}
		set
		{
			_itemInst = value;
			SetItem();
		}
	}

	public bool ItemNull(ItemInstance itemInst)
	{
		return itemInst == null || itemInst.item == null;
	}

	private void Awake()
	{
		if (image == null)
		{
			image = GetComponentInChildren<Image>(true);
		}
		if (button == null)
		{
			button = GetComponent<Button>();
		}
		if (canvasGroup == null)
		{
			canvasGroup = GetComponent<CanvasGroup>();
		}
		if (image != null)
		{
			normalColour = image.color;
		}
		disabledColour = new Color(0.6f, 0.6f, 0.6f, 1f);
		depletedColour = new Color(0.4f, 0.4f, 0.4f, 1f);
		canClick = true;
	}

	private void Start()
	{
		SetNull();
	}

	private void SetNull()
	{
		_itemInst = null;
		_task = null;
		if (image != null)
		{
			image.sprite = null;
			image.enabled = false;
		}
		if (amountText != null) amountText.text = "";
		if (itemName != null) itemName.text = "";
		if (itemCost != null) itemCost.text = "";
		if (coinAmtParent != null) coinAmtParent.SetActive(false);
		if (itemNameParent != null) itemNameParent.SetActive(false);
		if (upgradeMatParent != null) upgradeMatParent.SetActive(false);
		if (questNameParent != null) questNameParent.SetActive(false);
		if (questName != null) questName.text = "";
	}

	private void SetItem()
	{
		if (ItemNull(_itemInst))
		{
			SetNull();
			return;
		}
		if (image != null)
		{
			image.sprite = _itemInst.ReturnItemSprite();
			image.enabled = image.sprite != null;
			image.color = normalColour == default(Color) ? Color.white : normalColour;
		}
		if (amountText != null)
		{
			amountText.text = _itemInst.amount > 1 ? "x" + _itemInst.amount : "";
		}
		if (itemName != null)
		{
			itemName.text = _itemInst.ReturnItemName();
			if (itemNameParent != null)
			{
				itemNameParent.SetActive(true);
			}
		}
		if (itemCost != null)
		{
			string value = CalculateValue();
			itemCost.text = value;
			if (coinAmtParent != null)
			{
				coinAmtParent.SetActive(!string.IsNullOrEmpty(value));
			}
		}
		var upgradeSprite = CalculateUpgradeSprite();
		if (upgradeMatParent != null)
		{
			upgradeMatParent.SetActive(upgradeSprite != null);
		}
		if (upgradeMatImage != null)
		{
			upgradeMatImage.sprite = upgradeSprite;
			upgradeMatImage.enabled = upgradeSprite != null;
		}
		OnItemChange();
	}

	public void ItemSlotInteractible(bool isActive)
	{
		canClick = isActive;
		if (button != null)
		{
			button.interactable = isActive;
		}
		if (canvasGroup != null)
		{
			canvasGroup.alpha = isActive ? 1f : 0.55f;
		}
	}

	public void SetQuest(Task newTask)
	{
		_task = newTask;
		_itemInst = null;
		SetQuestData();
	}

	[IteratorStateMachine(typeof(_003CDelayedSetQuest_003Ed__31))]
	private IEnumerator DelayedSetQuest()
	{
	yield return 1;
	SetQuestData();
	UnityEngine.Debug.Log("DELAYED SET");
	}

	private void SetQuestData()
	{
		if (_task == null)
		{
			SetNull();
			return;
		}
		if (questNameParent != null)
		{
			questNameParent.SetActive(true);
		}
		if (questName != null)
		{
			questName.text = !string.IsNullOrEmpty(_task.taskTitle) ? _task.taskTitle : _task.taskID;
		}
		if (image != null)
		{
			var db = DelusionItemDatabase.Instance;
			image.sprite = db != null ? db.ReturnSprite(_task.taskSpriteID) : null;
			image.enabled = image.sprite != null;
		}
		if (amountText != null)
		{
			amountText.text = "";
		}
	}

	private Sprite CalculateUpgradeSprite()
	{
		// Иконка нужных материалов апгрейда — крафтовая подсистема позже.
		return null;
	}

	private string CalculateValue()
	{
		if (_itemInst == null)
		{
			return "";
		}
		int value = _itemInst.ReturnItemBuyValue();
		return value > 0 ? value.ToString() : "";
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!canClick)
		{
			return;
		}
		OnUse();
	}

	protected virtual void OnValidate()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void OnItemChange()
	{
	}

	public virtual void OnUse()
	{
	}

	public virtual void OnAlternate()
	{
	}

	public void ShowTooltip()
	{
		if (infoContextual == null)
		{
			return;
		}
		if (_task != null)
		{
			infoContextual.ShowQuestTooltip(_task);
		}
		else if (_itemInst != null)
		{
			infoContextual.ShowTooltip(_itemInst);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isPointerOver = true;
		ShowTooltip();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isPointerOver = false;
		if (infoContextual != null)
		{
			infoContextual.HideTooltip();
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (image != null)
		{
			image.color = Color.white;
		}
		ShowTooltip();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (image != null)
		{
			image.color = normalColour == default(Color) ? Color.white : normalColour;
		}
		if (infoContextual != null)
		{
			infoContextual.HideTooltip();
		}
	}
}
