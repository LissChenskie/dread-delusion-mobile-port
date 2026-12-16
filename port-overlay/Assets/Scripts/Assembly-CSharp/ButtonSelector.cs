using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ButtonSelector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CItemDialogWorkaround_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ButtonSelector _003C_003E4__this;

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
		public _003CItemDialogWorkaround_003Ed__10(int _003C_003E1__state)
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

	public bool isMenuButton;

	public bool isConfirmButton;

	[SerializeField]
	[Header("Item Dialog Workaround")]
	private bool useItemDialogWorkaround;

	private bool itemDialogWorkaroundCancel;

	private void Start()
	{
	DelusionInput.Instance.GamepadDirectionsMoved += SelectMe;
	}

	private void OnEnable()
	{
	DelusionInput.Instance.GamepadDirectionsMoved += SelectMe;
	DelusionGUI.Instance.OnGUIChange += GUIChanged;
	if (useItemDialogWorkaround)
	{
		itemDialogWorkaroundCancel = false;
		StartCoroutine(ItemDialogWorkaround());
	}
	}

	private void OnDisable()
	{
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.GamepadDirectionsMoved -= SelectMe;
	}
	if (DelusionGUI.Instance != null)
	{
		DelusionGUI.Instance.OnGUIChange -= GUIChanged;
	}
	itemDialogWorkaroundCancel = true;
	}

	private bool CheckIfApplicable()
	{
		if (isConfirmButton)
				{
					var gui = DelusionGUI.instance;
					return gui != null && gameObject.activeInHierarchy;
				}
				return true;
	}

	private void GUIChanged()
	{
		if (!CheckIfApplicable())
				{
					return;
				}
				if (useItemDialogWorkaround && !itemDialogWorkaroundCancel)
				{
					Invoke(nameof(SelectMe), 0.05f);
					return;
				}
				SelectMe();
	}

	private void SelectMe()
	{
		if (!gameObject.activeInHierarchy)
				{
					return;
				}
				var es = UnityEngine.EventSystems.EventSystem.current;
				if (es == null)
				{
					return;
				}
				if (es.currentSelectedGameObject != gameObject)
				{
					es.SetSelectedGameObject(gameObject);
				}
	}

	[IteratorStateMachine(typeof(_003CItemDialogWorkaround_003Ed__10))]
	private IEnumerator ItemDialogWorkaround()
	{
	yield return new UnityEngine.WaitForSecondsRealtime(0.05f);
	if (!itemDialogWorkaroundCancel && DelusionInput.Instance.CheckGamepadActive())
	{
		SelectMe();
	}
	}
}
