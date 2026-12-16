using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TitleScreenScene : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedRefresh_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDelayedRefresh_003Ed__2(int _003C_003E1__state)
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

	private static bool firstLoad;

	private void Start()
	{
	if (firstLoad)
	{
		firstLoad = false;
		return;
	}
	UnityEngine.Debug.Log("[CINEMATICS] TitleScreenScene.Start: currentSceneName: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
	DelusionGUI.Instance.Restart();
	DelusionManager.Instance.GameReset();
	DelusionSettings.Instance.LoadSettings();
	StartCoroutine(DelayedRefresh());
	}

	[IteratorStateMachine(typeof(_003CDelayedRefresh_003Ed__2))]
	private IEnumerator DelayedRefresh()
	{
	yield return 1;
	DelusionTextFiles.Instance.InvokeRefreshMenuText();
	}
}
