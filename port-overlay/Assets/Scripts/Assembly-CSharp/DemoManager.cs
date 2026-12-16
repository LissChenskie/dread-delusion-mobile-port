using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DemoManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedEndDemo_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CDelayedEndDemo_003Ed__11(int _003C_003E1__state)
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

	[Header("Demo Timer. 15 mins = 900f")]
	public float demoTimer;

	private bool countdownFinished;

	[Header("These objects will be enabled ONLY on demo. ")]
	public GameObject[] demoActiveObjects;

	public GameObject[] demoOFF;

	private void Start()
	{
		if (demoTimer <= 0f)
				{
					demoTimer = 900f;
				}
				ToggleDemoObjects();
				UnityEngine.Debug.Log($"[DemoManager] demo started timer={demoTimer:F0}s");
	}

	private void OnDestroy()
	{
		CancelInvoke();
	}

	private void ToggleDemoObjects()
	{
		SetObjects(demoActiveObjects, true);
				SetObjects(demoOFF, false);
	}

	private void SetObjects(GameObject[] array, bool isActive)
	{
		if (array == null)
				{
					return;
				}
				foreach (var go in array)
				{
					if (go != null)
					{
						go.SetActive(isActive);
					}
				}
	}

	private void DisableDemoTimerCheat()
	{
		countdownFinished = true;
				UnityEngine.Debug.Log("[DemoManager] demo timer cheat disabled (timer frozen)");
	}

	private void Update()
	{
		if (countdownFinished)
				{
					return;
				}
				demoTimer -= Time.unscaledDeltaTime;
				if (demoTimer <= 0f)
				{
					EndDemo();
				}
	}

	private void EndDemo()
	{
		if (countdownFinished)
				{
					return;
				}
				countdownFinished = true;
				SetObjects(demoActiveObjects, false);
				SetObjects(demoOFF, true);
				UnityEngine.Debug.Log("[DemoManager] demo time up - returning to menu");
				var sc = DelusionSceneControl.Instance;
				if (sc != null)
				{
					sc.FadeAndLoadScene("DelusionMenu");
				}
				else
				{
					UnityEngine.SceneManagement.SceneManager.LoadScene("DelusionMenu");
				}
	}

	[IteratorStateMachine(typeof(_003CDelayedEndDemo_003Ed__11))]
	private IEnumerator DelayedEndDemo()
	{
	yield return new UnityEngine.WaitForSeconds(0.5f);
	DelusionGUI.Instance.DeactivateGUI();
	DelusionBooks.Instance.demoFinalNoteActive = true;
	var title = DelusionTextFiles.Instance.GetText("DEMO_END_TITLE");
	var body = DelusionTextFiles.Instance.GetText("DEMO_END");
	DelusionBooks.Instance.StartQuestNote(title, body, false, null);
	}
}
