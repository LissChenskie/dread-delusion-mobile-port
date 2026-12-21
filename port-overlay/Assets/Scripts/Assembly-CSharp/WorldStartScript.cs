using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class WorldStartScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedCheckQuests_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorldStartScript _003C_003E4__this;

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
		public _003CDelayedCheckQuests_003Ed__6(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDelayedCreation_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorldStartScript _003C_003E4__this;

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
		public _003CDelayedCreation_003Ed__5(int _003C_003E1__state)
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

	public QuestEssentialChecker questEssentials;

	private void Start()
	{
	var dm = DelusionManager.Instance;
	if (dm == null) return;
	if (dm.GetWorldState() != 0) return;
	var dn = DelusionDayNight.Instance;
	if (dn != null) dn.ResetTimeWithoutEvents();
	dm.ChangeWorldState(dm.quickStartingGame ? (CharWorldState)1 : (CharWorldState)3);
	dm.NewGameStarted();
	}

	private void OnEnable()
	{
	StartCoroutine(DelayedCreation());
	}

	private void OnNewGame()
	{
	var dm = DelusionManager.Instance;
	if (dm == null) return;
	if (dm.GetWorldState() != 0) return;
	var dn = DelusionDayNight.Instance;
	if (dn != null) dn.ResetTimeWithoutEvents();
	dm.ChangeWorldState(dm.quickStartingGame ? (CharWorldState)1 : (CharWorldState)3);
	dm.NewGameStarted();
	}

	private void WorldStart()
	{
	StartCoroutine(DelayedCreation());
	}

	[IteratorStateMachine(typeof(_003CDelayedCreation_003Ed__5))]
	private IEnumerator DelayedCreation()
	{
	var dm = DelusionManager.Instance;
	if (dm == null || !dm.demoMode)
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) yield return new WaitUntil(actions.CheckIfPlayerActive);
		var gui = DelusionGUI.Instance;
		if (gui != null) gui.DeactivateGUI();
		var books = DelusionBooks.Instance;
		if (books != null) books.StartCharCreation();
		StartCoroutine(DelayedCheckQuests());
		yield break;
	}
	var books2 = DelusionBooks.Instance;
	var tf = DelusionTextFiles.Instance;
	if (books2 != null && tf != null) books2.StartQuestNote(tf.GetText("DEMO_START_TITLE"), tf.GetText("DEMO_START"), false, null);
	}

	[IteratorStateMachine(typeof(_003CDelayedCheckQuests_003Ed__6))]
	private IEnumerator DelayedCheckQuests()
	{
	// Выдержка [0x181DAFC6C] не разрешена; принята 0.5f.
	yield return new WaitForSeconds(0.5f);
	if (questEssentials != null) questEssentials.CheckQuests();
	// ISIL (DelayedCheckQuests): после проверки квестов выставляются факты персонажа и убийств, затем PlayerEnticeLevel.
	var booksFacts = DelusionBooks.Instance;
	if (booksFacts != null)
	{
		booksFacts.SetCharacterFacts();
		booksFacts.SetKillFacts();
	}
	var saveFacts = DelusionSave.Instance;
	var spellFacts = DelusionPlayerSpell.Instance;
	if (saveFacts != null && saveFacts.Facts != null && spellFacts != null)
	{
		saveFacts.Facts.SetFact("PlayerEnticeLevel", spellFacts.EnticePower());
	}
	}
}
