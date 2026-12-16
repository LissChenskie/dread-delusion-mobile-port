using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class PlayerHouseUpgradeTrigger : UsableBase
{
	[CompilerGenerated]
	private sealed class _003CDelayedHouseUI_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerHouseUpgradeTrigger _003C_003E4__this;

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
		public _003CDelayedHouseUI_003Ed__5(int _003C_003E1__state)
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

	public PlayerHouse playerHouse;

	private bool resourcesGained;

	// Порт (batch64): триггер открытия панели дома; демо-ресурсы — тестовый путь.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (playerHouse == null)
		{
			playerHouse = GetComponentInParent<PlayerHouse>();
		}
	}

	public override void PlayerUse()
	{
		if (playerHouse == null)
		{
			playerHouse = GetComponentInParent<PlayerHouse>();
		}
		if (playerHouse == null)
		{
			UnityEngine.Debug.LogWarning("[PlayerHouseUpgradeTrigger] PlayerUse: no PlayerHouse assigned");
			return;
		}
		GiveDemoResources();
		playerHouse.ActivateHouseUI();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	[IteratorStateMachine(typeof(_003CDelayedHouseUI_003Ed__5))]
	private IEnumerator DelayedHouseUI()
	{
	yield return 1;
	playerHouse.ActivateHouseUI();
	}

	private void GiveDemoResources()
	{
		// Демо-цепочка: если дом ещё не куплен, выдаём deed+монеты один раз (факт-флаг).
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null || playerHouse == null)
		{
			return;
		}
		bool given;
		if (save.Facts.GetFact("houseDemoResources_" + playerHouse.houseID, out given) && given)
		{
			return;
		}
		save.Facts.SetFact("houseDemoResources_" + playerHouse.houseID, true);
		save.TriggerFactEvent();
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.ChangeCoin(200, false, false);
		}
		var inv = DelusionInventory.Instance;
		if (inv != null && !string.IsNullOrEmpty(playerHouse.houseDeedID))
		{
			var deed = inv.CreateItem(playerHouse.houseDeedID, ItemRarity.Poor, 1);
			if (deed != null)
			{
				inv.StoreItem(deed, ItemPopupMode.NoNote, 1, true);
			}
		}
		UnityEngine.Debug.Log("[PlayerHouseUpgradeTrigger] demo resources granted (200 coin + deed)");
	}
}
