using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionPlayerActions : MonoSingleton<DelusionPlayerActions>
{
	public enum PlayerState
	{
		Idle = 0,
		UsingItem = 1,
		CastingSpell = 2,
		WeaponAction = 3,
		Dying = 4,
		ScreenFade = 5,
		UsingEquipment = 6,
		Airship = 7
	}

	public enum EquipmentItemUsed
	{
		none = 0,
		compass = 1,
		scope = 2,
		map = 3
	}

	public enum MoveState
	{
		still = 0,
		movingForwards = 1,
		movingBackwards = 2,
		airborne = 3
	}

	public enum LookState
	{
		straight = 0,
		lookingLeft = 1,
		lookingRight = 2
	}

	private delegate void Callback();

	public enum ParentPriority
	{
		Normal = 0,
		High = 1,
		Maximum = 2,
		None = 3
	}

	[CompilerGenerated]
	private sealed class _003CActionTimer_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public PlayerState newState;

		public float timeToWait;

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
		public _003CActionTimer_003Ed__47(int _003C_003E1__state)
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
	private sealed class _003CDelayedReturn_003Ed__133 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public DelusionPlayerActions _003C_003E4__this;

		public bool atAirship;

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
		public _003CDelayedReturn_003Ed__133(int _003C_003E1__state)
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
	private sealed class _003CDelayedTransit_003Ed__134 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public DelusionPlayerActions _003C_003E4__this;

		public Transform position;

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
		public _003CDelayedTransit_003Ed__134(int _003C_003E1__state)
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
	private sealed class _003CEquipmentEnd_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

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
		public _003CEquipmentEnd_003Ed__64(int _003C_003E1__state)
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
	private sealed class _003CItemEffectDuration_003Ed__90 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public Callback callback;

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
		public _003CItemEffectDuration_003Ed__90(int _003C_003E1__state)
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
	private sealed class _003CThrowWeapon_003Ed__75 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

		public int which;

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
		public _003CThrowWeapon_003Ed__75(int _003C_003E1__state)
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
	private sealed class _003CUseBeer_003Ed__71 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseBeer_003Ed__71(int _003C_003E1__state)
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
	private sealed class _003CUseElixir_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseElixir_003Ed__81(int _003C_003E1__state)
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
	private sealed class _003CUseHealthPotion_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseHealthPotion_003Ed__80(int _003C_003E1__state)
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
	private sealed class _003CUseLuckPotion_003Ed__86 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseLuckPotion_003Ed__86(int _003C_003E1__state)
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
	private sealed class _003CUseManaPotion_003Ed__83 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseManaPotion_003Ed__83(int _003C_003E1__state)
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
	private sealed class _003CUsePoisonPotion_003Ed__85 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUsePoisonPotion_003Ed__85(int _003C_003E1__state)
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
	private sealed class _003CUseRegenPotion_003Ed__87 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseRegenPotion_003Ed__87(int _003C_003E1__state)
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
	private sealed class _003CUseShieldingPotion_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseShieldingPotion_003Ed__88(int _003C_003E1__state)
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
	private sealed class _003CUseSpellcastPotion_003Ed__89 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseSpellcastPotion_003Ed__89(int _003C_003E1__state)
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
	private sealed class _003CUseStaminaPotion_003Ed__82 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseStaminaPotion_003Ed__82(int _003C_003E1__state)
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
	private sealed class _003CUseSummonItem_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public ItemInstance itemInst;

		public bool isQuickSlot;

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
		public _003CUseSummonItem_003Ed__77(int _003C_003E1__state)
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
	private sealed class _003CUseSummonSyringe_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public ItemInstance itemInst;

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
		public _003CUseSummonSyringe_003Ed__78(int _003C_003E1__state)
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
	private sealed class _003CUseTeaCwk_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseTeaCwk_003Ed__72(int _003C_003E1__state)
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
	private sealed class _003CUseTeaPwyll_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseTeaPwyll_003Ed__73(int _003C_003E1__state)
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
	private sealed class _003CUseTruthPotion_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseTruthPotion_003Ed__84(int _003C_003E1__state)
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
	private sealed class _003CUseVisionBottle_003Ed__79 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseVisionBottle_003Ed__79(int _003C_003E1__state)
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
	private sealed class _003CUseWineBottle_003Ed__70 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionPlayerActions _003C_003E4__this;

		public bool isQuickSlot;

		public ItemInstance itemInst;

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
		public _003CUseWineBottle_003Ed__70(int _003C_003E1__state)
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

	public PlayerState playerState;

	public EquipmentItemUsed equipmentItemUsed;

	public MoveState moveState;

	public LookState lookState;

	public bool isAtSavePoint;

	public bool isGrounded;

	private GameObject player;

	private PlayerAnimations playerAnims;

	private float actionTime;

	private float playerInCombat;

	private int eqpUseablesSlot;

	private int eqpSpellsSlot;

	private GameObject currentEquipmentObj;

	[Header("Movement")]
	public bool isDodging;

	public bool isCrouched;

	public bool isMoving;

	public bool isSprinting;

	[Header("Death / Spawning")]
	public float deathTime;

	public float questTransitionTime;

	public Action OnPlayerDeath;

	public Action OnPlayerDeathRespawn;

	public Action OnQuestTransition;

	public Action<bool> OnTeleport;

	public Action OnItemUsed;

	public SpawnPointManager spawnPointManager;

	public bool playerIsDying;

	public bool questTransition;

	private Quaternion ROT_HOLD;

	public string lastItemUsed;

	[Header("Vision Bottles")]
	public DialogueTree visionA;

	public DialogueTree visionB;

	public DialogueTree visionC;

	public DialogueTree visionD;

	public DialogueTree visionE;

	public DialogueTree visionF;

	public DialogueTree visionFrost;

	public ParentPriority currentPlayerParentPriority;

		// Порт (batch61): роутер действий игрока — подписки на DelusionInput-события (batch57),
	// состояния PlayerState, использование предметов/оборудования, смерть/респавн/транзишны.
	private bool m_subscribed;
	private float m_combatTimer;

	private List<ItemInstance> ItemsByCategory(ItemCategory category)
	{
		var result = new List<ItemInstance>();
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return result;
		}
		var list = inv.InvListPublicForWeapons();
		if (list == null)
		{
			return result;
		}
		foreach (var it in list)
		{
			if (it != null && it.item != null && it.item.itemCategory == category && it.amount > 0)
			{
				result.Add(it);
			}
		}
		return result;
	}

	private ItemInstance QuickItemAt(List<ItemInstance> items, int index)
	{
		if (items == null || items.Count == 0)
		{
			return null;
		}
		int i = ((index % items.Count) + items.Count) % items.Count;
		return items[i];
	}

	public override void Init()
	{
		player = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
		playerAnims = FindObjectOfType<PlayerAnimations>();
		playerState = PlayerState.Idle;
		currentPlayerParentPriority = ParentPriority.None;
		var input = DelusionInput.Instance;
		if (input != null && !m_subscribed)
		{
			input.Attack += AttackPress;
			input.AttackCancelled += AttackCancelled;
			input.PowerAttack += PowerAttackPressed;
			input.Spell += CastSpell;
			input.SpellCancelled += CancelSpell;
			input.Block += BlockPressed;
			input.BlockCancelled += BlockCancel;
			input.Item += QuickUseItem;
			input.SwitchWeapon += SwitchWeaponPressed;
			input.HolsterWeapon += HolsterWeaponPressed;
			input.SwitchSpell += SwitchSpell;
			input.SwitchItem += SwitchItem;
			m_subscribed = true;
		}
		UnityEngine.Debug.Log("[DelusionPlayerActions] Init (port)");
	}

	public override void OnDestroy()
	{
		var input = DelusionInput.Instance;
		if (input != null && m_subscribed)
		{
			input.Attack -= AttackPress;
			input.AttackCancelled -= AttackCancelled;
			input.PowerAttack -= PowerAttackPressed;
			input.Spell -= CastSpell;
			input.SpellCancelled -= CancelSpell;
			input.Block -= BlockPressed;
			input.BlockCancelled -= BlockCancel;
			input.Item -= QuickUseItem;
			input.SwitchWeapon -= SwitchWeaponPressed;
			input.HolsterWeapon -= HolsterWeaponPressed;
			input.SwitchSpell -= SwitchSpell;
			input.SwitchItem -= SwitchItem;
			m_subscribed = false;
		}
	}

	public void RestartStates(string sceneName)
	{
	StopAllCoroutines();
	playerState = PlayerState.Idle;
	if (sceneName == "DelusionMenu") return;
	player = DelusionManager.Instance.GetPlayer(false);
	isCrouched = false;
	if (player != null)
	{
		playerAnims = player.GetComponent<PlayerAnimations>();
	}
	currentPlayerParentPriority = ParentPriority.None;
	}

	internal void ParriedEnemy()
	{
		if (playerAnims != null)
		{
			playerAnims.SetWeaponTrigger("Parry");
			playerAnims.ScreenShake(0.3f);
		}
		if (DelusionGUI.Instance != null) DelusionGUI.Instance.FlashWhiteScreen();
		if (DelusionStats.Instance != null) DelusionStats.Instance.ChangeStamina(10, false, 1f);
		EnemyAlerted();
		UnityEngine.Debug.Log("[DelusionPlayerActions] enemy parried");
	}

	private void Update()
	{
		if (playerInCombat > 0f)
		{
			playerInCombat -= Time.unscaledDeltaTime;
		}
		if (m_combatTimer > 0f)
		{
			m_combatTimer = playerInCombat;
		}
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			isGrounded = pm.controller != null && pm.controller.isGrounded;
			isMoving = pm.isMoving;
			isSprinting = pm.isSprinting;
			isCrouched = pm.isCrouched;
			moveState = !isGrounded ? MoveState.airborne : isMoving ? MoveState.movingForwards : MoveState.still;
		}
		if (playerState == PlayerState.CastingSpell)
		{
			var spellSys = DelusionPlayerSpell.Instance;
			if (spellSys == null || spellSys.currentSpellState == DelusionPlayerSpell.SpellState.None)
			{
				playerState = PlayerState.Idle;
			}
		}
		if (playerIsDying)
		{
			DeathRespawnTimer();
		}
		if (questTransition)
		{
			QuestTransitionTimer();
		}
		CheckForConstantInput();
	}

	private void CheckForConstantInput()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		var input = DelusionInput.Instance;
		if (weapons != null && input != null && input.isPressingAttack)
		{
			weapons.AttackHeld();
		}
	}

	[IteratorStateMachine(typeof(_003CActionTimer_003Ed__47))]
	private IEnumerator ActionTimer(PlayerState newState, float timeToWait)
	{
	playerState = newState;
	yield return new WaitForSeconds(timeToWait);
	playerState = PlayerState.Idle;
	}

	public bool CheckIfPlayerActive()
	{
		return !playerIsDying && playerState != PlayerState.Dying && playerState != PlayerState.ScreenFade;
	}

	public void EnemyAlerted()
	{
		playerInCombat = 6f;
	}

	public bool CheckAirshipActive()
	{
		if (playerState == PlayerState.Airship)
		{
			return true;
		}
		var ship = FindObjectOfType<AirshipController>();
		return ship != null && ship.state == AirshipController.AirshipState.Flying;
	}

	public bool CheckIfPlayerInCombat()
	{
		return playerInCombat > 0f;
	}

	public bool CheckIfPlayerIdle()
	{
		return playerState == PlayerState.Idle;
	}

	public bool MustBeInState(PlayerState requiredState)
	{
		return playerState == requiredState;
	}

	public bool CantBeInThisState(PlayerState stateToCheck)
	{
		return playerState != stateToCheck;
	}

	public bool CheckIfUsingEquipmentOrItem(bool putAway)
	{
		bool usingNow = playerState == PlayerState.UsingEquipment || playerState == PlayerState.UsingItem;
		if (usingNow && putAway)
		{
			EquipmentAway();
		}
		return usingNow;
	}

	private void SwitchItem()
	{
		var useables = ItemsByCategory(ItemCategory.USEABLE);
		if (useables.Count == 0)
		{
			UnityEngine.Debug.Log("[DelusionPlayerActions] SwitchItem: no useables");
			return;
		}
		eqpUseablesSlot++;
		var item = QuickItemAt(useables, eqpUseablesSlot);
		lastItemUsed = item != null ? item.itemInstanceID : null;
		UnityEngine.Debug.Log($"[DelusionPlayerActions] SwitchItem -> '{lastItemUsed}' slot={eqpUseablesSlot} of {useables.Count}");
	}

	private void QuickUseItem()
	{
		var item = QuickItemAt(ItemsByCategory(ItemCategory.USEABLE), eqpUseablesSlot);
		if (item == null)
		{
			UnityEngine.Debug.Log("[DelusionPlayerActions] QuickUseItem: no useable selected");
			return;
		}
		UseItemFromInv(item);
	}

	public bool UseItemFromInv(ItemInstance itemInst)
	{
		if (itemInst == null || itemInst.item == null)
		{
			return false;
		}
		if (!UseItemLogic())
		{
			UnityEngine.Debug.LogWarning("[DelusionPlayerActions] UseItemFromInv: player not idle");
			return false;
		}
		UseItem(itemInst, false);
		return true;
	}

	private bool UseItemLogic()
	{
		return playerState == PlayerState.Idle || playerState == PlayerState.UsingItem;
	}

	private void UseItem(ItemInstance itemToUse, bool isQuickSlot)
	{
		if (itemToUse == null || itemToUse.item == null)
		{
			return;
		}
		lastItemUsed = itemToUse.itemInstanceID;
		string id = (itemToUse.itemInstanceID ?? "").ToLowerInvariant();
		// Оборудование (компас/скоп/карта).
		if (id.Contains("compass"))
		{
			equipmentItemUsed = EquipmentItemUsed.compass;
			EquipmentOut();
			return;
		}
		if (id.Contains("scope"))
		{
			equipmentItemUsed = EquipmentItemUsed.scope;
			EquipmentOut();
			return;
		}
		if (id.Contains("map"))
		{
			equipmentItemUsed = EquipmentItemUsed.map;
			EquipmentOut();
			return;
		}
		playerState = PlayerState.UsingItem;
		var ds = DelusionStats.Instance;
		int statValue = itemToUse.ReturnStatValue();
		var inv = DelusionInventory.Instance;
		bool consumed = true;
		if (id.Contains("wine"))
		{
			StartCoroutine(UseWineBottle(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("beer"))
		{
			StartCoroutine(UseBeer(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("teaCwk"))
		{
			StartCoroutine(UseTeaCwk(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("tea"))
		{
			StartCoroutine(UseTeaPwyll(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("health") || id.Contains("potion") && statValue > 0 && id.Contains("hp"))
		{
			StartCoroutine(UseHealthPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("mana"))
		{
			StartCoroutine(UseManaPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("stamina"))
		{
			StartCoroutine(UseStaminaPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("regen"))
		{
			StartCoroutine(UseRegenPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("luck"))
		{
			StartCoroutine(UseLuckPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("shield"))
		{
			StartCoroutine(UseShieldingPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("spellcast") || id.Contains("cast"))
		{
			StartCoroutine(UseSpellcastPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("poison"))
		{
			StartCoroutine(UsePoisonPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("throw") || id.Contains("knife") || id.Contains("bomb"))
		{
			StartCoroutine(ThrowWeapon(isQuickSlot, itemToUse, 0));
			consumed = false;
		}
		else if (id.Contains("summon") || id.Contains("syringe"))
		{
			if (id.Contains("syringe")) StartCoroutine(UseSummonSyringe(isQuickSlot, itemToUse)); else StartCoroutine(UseSummonItem(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("vision"))
		{
			StartCoroutine(UseVisionBottle(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("truth"))
		{
			StartCoroutine(UseTruthPotion(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (id.Contains("elixir"))
		{
			StartCoroutine(UseElixir(isQuickSlot, itemToUse));
			consumed = false;
		}
		else if (itemToUse.item.usableEquip)
		{
			// Экипируемое из журнального UI обрабатывает DelusionInventory; здесь — прямой экип.
			itemToUse.OnEquip();
			consumed = false;
			var weapons = DelusionPlayerWeapons.Instance;
			if (weapons != null) weapons.RestartStates("equip");
		}
		else
		{
			UnityEngine.Debug.Log($"[DelusionPlayerActions] used '{itemToUse.ReturnItemName()}' (generic effect pending)");
		}
		if (consumed && inv != null)
		{
			inv.RemoveItem(itemToUse, 1, false);
		}
		try
		{
			OnItemUsed?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerActions] OnItemUsed failed: {ex.Message}");
		}
		ItemAnimationComplete();
	}

	public void ItemAnimationComplete()
	{
		if (playerState == PlayerState.UsingItem)
		{
			playerState = PlayerState.Idle;
		}
	}

	internal void EquipmentOut()
	{
		playerState = PlayerState.UsingEquipment;
		switch (equipmentItemUsed)
		{
			case EquipmentItemUsed.compass:
				UseCompass();
				break;
			case EquipmentItemUsed.scope:
				UseScope();
				break;
			case EquipmentItemUsed.map:
				UseMap();
				break;
		}
	}

	private void EquipmentAway()
	{
		if (equipmentItemUsed == EquipmentItemUsed.scope)
		{
			ScopeEffects(false, 1f);
		}
		equipmentItemUsed = EquipmentItemUsed.none;
		currentEquipmentObj = null;
		if (playerState == PlayerState.UsingEquipment)
		{
			playerState = PlayerState.Idle;
		}
		if (playerAnims != null)
		{
			playerAnims.EnableItemCamera(true);
		}
	}

	private IEnumerator EquipmentEnd()
	{
	yield return new WaitForSeconds(1f);
	playerAnims.DisableAllItems();
	playerState = PlayerState.Idle;
	currentEquipmentObj = null;
	equipmentItemUsed = EquipmentItemUsed.none;
	}

	private void UseCompass()
	{
	equipmentItemUsed = EquipmentItemUsed.compass;
	playerState = PlayerState.UsingItem;
	playerAnims.TriggerUseAnimation(playerAnims.compass, null);
	currentEquipmentObj = playerAnims.compass;
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.inventory);
	DelusionManager.Instance.TriggerSteamAchievement_AndFact("36_COMPASS", "UsedCompass");
	}

	private void UseScope()
	{
	equipmentItemUsed = EquipmentItemUsed.scope;
	playerState = PlayerState.UsingItem;
	playerAnims.TriggerUseAnimation(playerAnims.scope, null);
	currentEquipmentObj = playerAnims.scope;
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.inventory);
	DelusionManager.Instance.TriggerSteamAchievement_AndFact("35_SCOPE", "UsedScope");
	}

	private void UseMap()
	{
	if (!DelusionBooks.Instance.AddMapMarker()) return;
	equipmentItemUsed = EquipmentItemUsed.map;
	playerState = PlayerState.UsingItem;
	playerAnims.TriggerUseAnimation(playerAnims.map, null);
	currentEquipmentObj = playerAnims.map;
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.inventory);
	}

	private void ScopeEffects(bool isActive, float multiplier)
	{
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleScopeScreen(isActive);
		}
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			if (isActive) dn.ScopeFog();
			else dn.ScopeFog_End();
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			if (isActive) dm.PlayerCameraZoom(multiplier, false, false);
			else dm.ReturnFOVToDefault();
		}
	}

	private void SharedPotionStart(bool isQuickSlot, ItemInstance itemInst)
	{
		playerState = PlayerState.UsingItem;
		if (!isQuickSlot)
		{
			var inv = DelusionInventory.Instance;
			if (inv != null && itemInst != null && itemInst.item != null) inv.RemoveItemByID(itemInst.item.itemID, itemInst.rarity, itemInst.item.hasRarity, 1, false);
		}
		else
		{
			var equip = DelusionEquipment.Instance;
			if (equip != null) equip.DepleteEquippedStackableItem(eqpUseablesSlot, 1);
		}
	}

	private IEnumerator UseWineBottle(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionBottle);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	SeperateAlcoholEffects(itemInst);
	}

	private IEnumerator UseBeer(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionBeer);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null)
	{
		save.Facts.ChangeOrCreateIntFact("beersDrunk", 1);
		int beers;
		if (save.Facts.GetFact("beersDrunk", out beers) && beers > 9) save.Facts.SetFact("drunkManyBeers", true);
	}
	SeperateAlcoholEffects(itemInst);
	}

	private IEnumerator UseTeaCwk(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.teaCwk);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null) save.Facts.ChangeOrCreateIntFact("teasDrunk", 1);
	EnableMinorSkillBuff(SkillType.Charm);
	}

	private IEnumerator UseTeaPwyll(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.teaPwyll);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null) save.Facts.ChangeOrCreateIntFact("teasDrunk", 1);
	SeperateAlcoholEffects(itemInst);
	EnableMinorSkillBuff(SkillType.Lore);
	}

	private void EnableMinorSkillBuff(SkillType skillType)
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			int current;
			save.Facts.GetFact("minorBuff_" + skillType, out current);
			save.Facts.SetFact("minorBuff_" + skillType, current + 1);
			save.TriggerFactEvent();
		}
	}

	private IEnumerator ThrowWeapon(bool isQuickSlot, ItemInstance itemInst, int which)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims == null || playerAnims.itemCamera == null) yield break;
	ROT_HOLD = playerAnims.itemCamera.transform.rotation;
	if (playerAnims.throwable != null)
	{
		var container = playerAnims.throwable.transform.GetChild(0);
		foreach (Transform child in container) child.gameObject.SetActive(false);
		int index = which;
		if (itemInst != null)
		{
			if ((int)itemInst.rarity > 0) index++;
			if ((int)itemInst.rarity > 1) index++;
		}
		playerAnims.throwable.SetActive(true);
		container.GetChild(index).gameObject.SetActive(true);
		playerAnims.TriggerUseAnimation(playerAnims.throwable, null);
		// Выдержка [0x181DAFC14] не разрешена; принята 0.5f.
		yield return new WaitForSeconds(0.2f);
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.weaponSlash_Instant);
		playerAnims.Throw(index, ROT_HOLD);
	}
	}

	private void SeperateAlcoholEffects(ItemInstance itemInst)
	{
	if (itemInst == null || itemInst.item == null) return;
	string id = itemInst.item.itemID;
	int amount = id.Contains("wine") ? 2 : 1;
	if ((int)itemInst.rarity >= 5) amount += 1;
	var buffs = DelusionBuffs.Instance;
	if (buffs != null && buffs.buffData != null)
	{
		// Длительности при наличном/отсутствующем баффе Drunk не разрешены; приняты 60/120.
		float dur = buffs.CheckIfBuffPresent("Drunk") ? 60f : 120f;
		buffs.buffData.ApplyDrunk(amount, dur);
	}
	var save = DelusionSave.Instance;
	int drunk = 0;
	if (save != null && save.Facts != null)
	{
		save.Facts.GetFact("drunkLevel", out drunk);
		drunk += amount;
		save.Facts.SetFact("drunkLevel", drunk);
		save.TriggerFactEvent();
	}
	var settings = DelusionSettings.Instance;
	if (settings != null) settings.DrunkFilters(drunk);
	}

	private IEnumerator UseSummonItem(bool isQuickSlot, ItemInstance itemInst)
	{
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionElixirOrange);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	if (itemInst == null || itemInst.item == null || !itemInst.item.itemID.Contains("summonSpider")) yield break;
	var spell = DelusionPlayerSpell.Instance;
	if (spell == null || !spell.SpellSummon(DelusionPlayerSpell.SummonType.Spider, true)) yield break;
	if (!isQuickSlot)
	{
		var inv = DelusionInventory.Instance;
		if (inv != null) inv.RemoveItemByID(itemInst.item.itemID, itemInst.rarity, itemInst.item.hasRarity, 1, false);
	}
	else
	{
		var equip = DelusionEquipment.Instance;
		if (equip != null) equip.DepleteEquippedStackableItem(eqpUseablesSlot, 1);
	}
	}

	private IEnumerator UseSummonSyringe(bool isQuickSlot, ItemInstance itemInst)
	{
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.syringeGun);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	if (itemInst == null || itemInst.item == null || !itemInst.item.itemID.Contains("summonSpider")) yield break;
	var spell = DelusionPlayerSpell.Instance;
	if (spell == null || !spell.SpellSummon(DelusionPlayerSpell.SummonType.Spider, true)) yield break;
	var ds = DelusionStats.Instance;
	if (ds != null)
	{
		var buffs = DelusionBuffs.Instance;
		bool ring = buffs != null && buffs.CheckItemBuffs("ringPotion");
		ds.ChangeHealth(ring ? -45 : -30, false);
	}
	}

	private IEnumerator UseVisionBottle(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.visionBottle);
	// Выдержки [0x181DAFC34]/[0x181DAFC20] не разрешены; приняты 0.8/0.5.
	yield return new WaitForSeconds(1.4f);
	if (playerAnims != null && playerAnims.smokePuffEffect != null)
	{
		var child = playerAnims.smokePuffEffect.transform.GetChild(0);
		if (child != null) child.gameObject.SetActive(true);
		playerAnims.smokePuffEffect.gameObject.SetActive(true);
		playerAnims.smokePuffEffect.Play();
	}
	yield return new WaitForSeconds(0.6f);
	if (itemInst == null || itemInst.item == null) yield break;
	string id = itemInst.item.itemID;
	var dn = DelusionDialogueNEW.Instance;
	if (dn == null) yield break;
	if (id.Contains("visionsFrost"))
	{
		if (visionFrost == null) yield break;
		dn.ActivateCharacterName(false, null, false);
		dn.ActivateDialogueTree(visionFrost, "VisionSpeaker");
		yield break;
	}
	DialogueTree target = null;
	if (id.Contains("visionsA")) target = visionA;
	else if (id.Contains("visionsB")) target = visionB;
	else if (id.Contains("visionsC")) target = visionC;
	else if (id.Contains("visionsD")) target = visionD;
	else if (id.Contains("visionsE")) target = visionE;
	else if (id.Contains("visionsF")) target = visionF;
	if (target == null) yield break;
	dn.ActivateDialogueTree(target, null);
	}

	private IEnumerator UseHealthPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionHealth);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	var cs = ds.characterStats;
	int heal = cs.barter.GetValue() / 10 + (cs.might.GetValue(true) + 50);
	var buffs = DelusionBuffs.Instance;
	if (buffs != null && buffs.CheckItemBuffs("ringPotion")) heal += 25;
	ds.ChangeHealth(heal, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseElixir(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionElixirRed);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	var buffs = DelusionBuffs.Instance;
	if (buffs != null && buffs.CheckItemBuffs("ringPotion")) ds.SetStamThresholdByPercentage(1f);
	var cs = ds.characterStats;
	ds.ChangeStamina(cs.maxStamina.GetValue(), false, 1f);
	ds.ChangeHealth(cs.maxHealth.GetValue(), false);
	ds.ChangeMana(cs.maxMana.GetValue());
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseStaminaPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionStamina);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	int bonus = ds.characterStats.barter.GetValue() / 10;
	var buffs = DelusionBuffs.Instance;
	bonus += buffs != null && buffs.CheckItemBuffs("ringPotion") ? 65 : 40;
	ds.ChangeStaminaThreshold(bonus);
	// Константа [0x181DAFC40] не разрешена; принята 0.5.
	ds.ChangeStamina((int)System.Math.Round(bonus * 1.5), false, 1f);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseManaPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionMana);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	var cs = ds.characterStats;
	int mana = cs.barter.GetValue() / 10 + (cs.wisdom.GetValue(true) + 40);
	var buffs = DelusionBuffs.Instance;
	if (buffs != null && buffs.CheckItemBuffs("ringPotion")) mana += 20;
	ds.ChangeMana(mana);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseTruthPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionTruth);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	var buffs = DelusionBuffs.Instance;
	int duration = (buffs != null && buffs.CheckItemBuffs("ringPotion") ? 60 : 40) + ds.characterStats.barter.GetValue() / 10;
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyTruth(duration, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	var dm = DelusionManager.Instance;
	if (dm != null) dm.TriggerSteamAchievement_AndFact("38_TRUTH", "UsedTruth");
	}

	private IEnumerator UsePoisonPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionPoison);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	int barter = ds.characterStats.barter.GetValue();
	var buffs = DelusionBuffs.Instance;
	bool ring = buffs != null && buffs.CheckItemBuffs("ringPotion");
	// Константы [0x181DAFCA0]/[0x181DAFC50] не разрешены; приняты 0.5/5.
	float playerDur = barter / 10f + 30f + (ring ? 10f : 0f);
	int enemyDur = (ring ? 15 : 10) + barter / 40;
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyPoisonedWeapons(enemyDur, playerDur);
	}

	private IEnumerator UseLuckPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionElixirTurq);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	var buffs = DelusionBuffs.Instance;
	int duration = (buffs != null && buffs.CheckItemBuffs("ringPotion") ? 45 : 30) + ds.characterStats.barter.GetValue();
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyLuck(duration, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseRegenPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionElixirOrange);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	int barter = ds.characterStats.barter.GetValue();
	var buffs = DelusionBuffs.Instance;
	bool ring = buffs != null && buffs.CheckItemBuffs("ringPotion");
	// Константы [0x181DAFC68]/[0x181DAFC94]/[0x181DAFC50] не разрешены; приняты 0.1/10/5.
	int value = (int)(barter * 0.05f + 15f + (ring ? 10f : 0f));
	int duration = (ring ? 10 : 5) + barter / 25;
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyRegenBuff(value, duration, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseShieldingPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionDef);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	int barter = ds.characterStats.barter.GetValue();
	var buffs = DelusionBuffs.Instance;
	bool ring = buffs != null && buffs.CheckItemBuffs("ringPotion");
	// Константы [0x181DAFC68]/[0x181DAFC94]/[0x181DAFC50] не разрешены; приняты 0.1/10/5.
	int value = (int)(barter * 0.05f + 15f + (ring ? 10f : 0f));
	int duration = (ring ? 10 : 5) + barter / 25;
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyDefenceBuff(value, duration, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator UseSpellcastPotion(bool isQuickSlot, ItemInstance itemInst)
	{
	SharedPotionStart(isQuickSlot, itemInst);
	if (playerAnims != null) playerAnims.TriggerPotionAnimation(playerAnims.potionElixirPurple);
	// Выдержка [0x181DAFD9C] не разрешена; принята 0.8f.
	yield return new WaitForSeconds(1.9f);
	var ds = DelusionStats.Instance;
	if (ds == null || ds.characterStats == null) yield break;
	int barter = ds.characterStats.barter.GetValue();
	var buffs = DelusionBuffs.Instance;
	bool ring = buffs != null && buffs.CheckItemBuffs("ringPotion");
	// Константы [0x181DAFC68]/[0x181DAFC94]/[0x181DAFC50] не разрешены; приняты 0.1/10/5.
	int value = (int)(barter * 0.05f + 15f + (ring ? 10f : 0f));
	int duration = (ring ? 10 : 5) + barter / 25;
	if (buffs != null && buffs.buffData != null) buffs.buffData.ApplyCastBuff(value, duration, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.potionDrink);
	}

	private IEnumerator ItemEffectDuration(Callback callback, float duration)
	{
	yield return new WaitForSeconds(duration);
	if (callback != null) callback.Invoke();
	}

	private void SwitchSpell()
	{
		var spells = ItemsByCategory(ItemCategory.SPELL);
		if (spells.Count == 0)
		{
			UnityEngine.Debug.Log("[DelusionPlayerActions] SwitchSpell: no spells");
			return;
		}
		eqpSpellsSlot++;
		var item = QuickItemAt(spells, eqpSpellsSlot);
		lastItemUsed = item != null ? item.itemInstanceID : null;
		UnityEngine.Debug.Log($"[DelusionPlayerActions] SwitchSpell -> '{lastItemUsed}' slot={eqpSpellsSlot}");
	}

	private void CancelSpell()
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys != null)
		{
			spellSys.CancelCharging();
		}
		if (playerState == PlayerState.CastingSpell)
		{
			playerState = PlayerState.Idle;
		}
	}

	private void CastSpell()
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys == null)
		{
			return;
		}
		var spell = QuickItemAt(ItemsByCategory(ItemCategory.SPELL), eqpSpellsSlot);
		if (spell == null)
		{
			UnityEngine.Debug.Log("[DelusionPlayerActions] CastSpell: no spell selected");
			return;
		}
		playerState = PlayerState.CastingSpell;
		spellSys.StartCharging(spell);
	}

	private bool CheckTeleport(ItemInstance spellToUse)
	{
		if (spellToUse == null)
		{
			return false;
		}
		string id = (spellToUse.itemInstanceID ?? "").ToLowerInvariant();
		if (!id.Contains("teleport") && !id.Contains("home"))
		{
			return false;
		}
		var spellSys = DelusionPlayerSpell.Instance;
		return spellSys != null && spellSys.teleportEquipped && spellSys.canTeleport && !spellSys.teleportBlocked;
	}

	public bool StartLore(int manaCost, LoreTrigger newTriggerScript)
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys == null)
		{
			return false;
		}
		playerState = PlayerState.CastingSpell;
		spellSys.StartChargingLore(manaCost, newTriggerScript);
		return true;
	}

	public bool StartCharm(CharmTrigger newTriggerScript)
	{
		var spellSys = DelusionPlayerSpell.Instance;
		if (spellSys == null)
		{
			return false;
		}
		playerState = PlayerState.CastingSpell;
		spellSys.StartChargingCharm(newTriggerScript);
		return true;
	}

	private void SwitchWeaponPressed()
	{
		if (!CheckIfPlayerActive() || playerState != PlayerState.Idle) return;
		var weapons = DelusionPlayerWeapons.Instance;
		var equipment = DelusionEquipment.Instance;
		if (weapons == null || equipment == null) return;
		int count = equipment.CheckEquippedWeaponsNumber();
		if (count == 0) return;
		if (weapons.currentWeaponState == DelusionPlayerWeapons.WeaponState.Holstered)
		{
			equipment.SwitchWeapon();
			equipment.RefreshAmmo();
		}
		else if (count > 1 && weapons.currentWeaponState == DelusionPlayerWeapons.WeaponState.Idle)
		{
			// смена клинка завершается в HolsterAnim
			weapons.UnholsteredWeaponSwitch();
		}
	}

	private void HolsterWeaponPressed()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons == null)
		{
			return;
		}
		if (weapons.currentWeaponState == DelusionPlayerWeapons.WeaponState.Holstered)
		{
			weapons.UnholsterWeapon();
		}
		else
		{
			weapons.HolsterWeapon();
		}
	}

	private bool BasicAttackFuncs()
	{
		if (playerState != PlayerState.Idle && playerState != PlayerState.WeaponAction && playerState != PlayerState.UsingEquipment)
		{
			return false;
		}
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.currentWeapon != null)
		{
			playerState = PlayerState.WeaponAction;
			weapons.AttackRoot();
			return true;
		}
		return false;
	}

	private void AttackPerformed()
	{
		BasicAttackFuncs();
	}

	private void AttackPress()
	{
		if (playerState == PlayerState.Idle)
		{
			BasicAttackFuncs();
		}
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.AttackHeld();
		}
	}

	private void AttackCancelled()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.AttackReleased();
		}
		if (playerState == PlayerState.WeaponAction)
		{
			playerState = PlayerState.Idle;
		}
	}

	private void PowerAttackPressed()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons == null || weapons.currentWeapon == null)
		{
			return;
		}
		playerState = PlayerState.WeaponAction;
		weapons.PowerAttackRoot();
		playerState = PlayerState.Idle;
	}

	private void BlockPressed()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.BlockRoot();
		}
	}

	private void BlockCancel()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			weapons.BlockCancel();
		}
	}

	public void PlayerDamagedAnims(bool flashRed)
	{
		if (flashRed)
		{
			var gui = DelusionGUI.instance;
			if (gui != null)
			{
				gui.FlashRedScreen();
			}
		}
	}

	public void PlayerParryAnim()
	{
		if (playerAnims != null)
		{
			playerAnims.SetWeaponTrigger("Parry");
		}
	}

	public void EarthquakeScreenShake()
	{
		if (playerAnims != null)
		{
			playerAnims.ScreenShake(0.6f);
		}
	}

	public Transform GetPlayerStartingPos()
	{
		Vector3 saved;
		if (PortPositionStore.TryLoad(out saved))
		{
			if (player == null && PlayerMove.instance != null)
			{
				player = PlayerMove.instance.gameObject;
			}
			if (player != null)
			{
				var go = new GameObject("PortStartPos");
				go.transform.position = saved;
				return go.transform;
			}
		}
		if (spawnPointManager != null && spawnPointManager.gameStartSpawn != null)
		{
			return spawnPointManager.gameStartSpawn;
		}
		return player != null ? player.transform : null;
	}

	public bool StartPlayerDeath()
	{
		if (playerIsDying)
		{
			return false;
		}
		playerIsDying = true;
		playerState = PlayerState.Dying;
		deathTime = Time.time;
		try
		{
			OnPlayerDeath?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerActions] OnPlayerDeath failed: {ex.Message}");
		}
		UnityEngine.Debug.Log("[DelusionPlayerActions] player death started (port)");
		return true;
	}

	private void DeathRespawnTimer()
	{
		if (playerIsDying && Time.time - deathTime > 2f)
		{
			PlayerDeathRespawn();
		}
	}

	public void StartQuestTransition()
	{
		if (questTransition)
		{
			return;
		}
		questTransition = true;
		playerState = PlayerState.ScreenFade;
		questTransitionTime = Time.time;
		try
		{
			OnQuestTransition?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerActions] OnQuestTransition failed: {ex.Message}");
		}
	}

	private void QuestTransitionTimer()
	{
		if (questTransition && Time.time - questTransitionTime > 1.5f)
		{
			QuestTransitionComplete();
		}
	}

	public void ForceRespawnAtDeathGod()
	{
		PlayerDeathRespawn();
	}

	public void PlayerDeathRespawn()
	{
		playerIsDying = false;
		playerState = PlayerState.Idle;
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.ResetHealthOnDeath();
		}
		int totalDeaths;
		DelusionSave.Instance.Facts.GetFact("totalPlayerDeaths", out totalDeaths);
		totalDeaths++;
		DelusionSave.Instance.Facts.SetFact("totalPlayerDeaths", totalDeaths);
		var spawn = CalculateNearestDeathRespawn();
		if (spawn != null)
		{
			PortPositionStore.Teleport(PlayerMove.instance, spawn.position);
		}
		OnPlayerDeathRespawn?.Invoke();
		DelusionManager.Instance.UpdateState(DelusionManager.GameState.RUNNING);
	}

	public void QuestTransitionComplete()
	{
		questTransition = false;
		if (playerState == PlayerState.ScreenFade)
		{
			playerState = PlayerState.Idle;
		}
	}

	public void UnderlandsTravel()
	{
		StartQuestTransition();
		var dm = DelusionManager.Instance;
		if (dm != null && spawnPointManager != null)
		{
			var target = ChangeSpawnBasedOnWorldState();
			if (target != null)
			{
				dm.RepositionPlayer(target, false);
			}
		}
		UnityEngine.Debug.Log("[DelusionPlayerActions] UnderlandsTravel (port)");
	}

	public void CradleTravel()
	{
		StartQuestTransition();
		if (spawnPointManager != null && spawnPointManager.cradleSpawn != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.RepositionPlayer(spawnPointManager.cradleSpawn, false);
			}
		}
		UnityEngine.Debug.Log("[DelusionPlayerActions] CradleTravel (port)");
	}

	public void ReturnFromCradle()
	{
		StartQuestTransition();
		if (spawnPointManager != null && spawnPointManager.returnFromCradle != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.RepositionPlayer(spawnPointManager.returnFromCradle, false);
			}
		}
	}

	private bool ShouldSpawnAtChainedGod()
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		bool chained;
		return save.Facts.GetFact("chainedGod", out chained) && chained;
	}

	private Transform ChangeSpawnBasedOnWorldState()
	{
		if (spawnPointManager == null)
		{
			return CalculateNearestDeathRespawn();
		}
		if (CheckUnderlandsCradle() && spawnPointManager.underlandsCradle != null)
		{
			return spawnPointManager.underlandsCradle;
		}
		if (CheckUnderlandsCity() && spawnPointManager.underlandsCity != null)
		{
			return spawnPointManager.underlandsCity;
		}
		if (CheckUnderlandsRural() && spawnPointManager.underlandsSpawn != null)
		{
			return spawnPointManager.underlandsSpawn;
		}
		if (CheckCradleOne() || CheckCradleTwo())
		{
			if (spawnPointManager.cradleSpawn2 != null && CheckCradleTwo()) return spawnPointManager.cradleSpawn2;
			if (spawnPointManager.cradleSpawn != null) return spawnPointManager.cradleSpawn;
		}
		if (ShouldSpawnAtChainedGod() && spawnPointManager.chainedGodRespawn != null)
		{
			return spawnPointManager.chainedGodRespawn.spawnPointTransform != null ? spawnPointManager.chainedGodRespawn.spawnPointTransform : spawnPointManager.chainedGodRespawn.transform;
		}
		return CalculateNearestDeathRespawn();
	}

	private bool CheckUnderlandsRural()
	{
		var save = DelusionSave.Instance;
		int stage = 0;
		if (save != null && save.Facts != null) save.Facts.GetFact("underlands", out stage);
		return stage >= 10 && stage < 40;
	}

	private bool CheckUnderlandsCity()
	{
		var save = DelusionSave.Instance;
		int stage = 0;
		if (save != null && save.Facts != null) save.Facts.GetFact("underlands", out stage);
		return stage >= 40 && stage < 70;
	}

	private bool CheckUnderlandsCradle()
	{
		var save = DelusionSave.Instance;
		int stage = 0;
		if (save != null && save.Facts != null) save.Facts.GetFact("underlands", out stage);
		return stage >= 70;
	}

	private bool CheckCradleOne()
	{
		var save = DelusionSave.Instance;
		int stage = 0;
		if (save != null && save.Facts != null) save.Facts.GetFact("cradle", out stage);
		return stage >= 10 && stage < 50;
	}

	private bool CheckCradleTwo()
	{
		var save = DelusionSave.Instance;
		int stage = 0;
		if (save != null && save.Facts != null) save.Facts.GetFact("cradle", out stage);
		return stage >= 50;
	}

	private bool CheckQuestActive(Task checkTask)
	{
		return checkTask != null && checkTask.activeStage != null && !checkTask.isComplete;
	}

	public bool CheckRegionActive(int regionNum)
	{
		try
		{
			string sceneName = "REGION_" + ((DreadMasterRegions)regionNum).ToString();
			return UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName).isLoaded;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private Transform CalculateNearestDeathRespawn()
	{
		var points = GetDebugSpawnPoints();
		if (points == null || points.Count == 0)
		{
			return GetPlayerStartingPos();
		}
		Vector3 origin = player != null ? player.transform.position : Vector3.zero;
		Transform best = null;
		float bestDist = float.MaxValue;
		foreach (var point in points)
		{
			if (point == null)
			{
				continue;
			}
			Transform t = point.spawnPointTransform != null ? point.spawnPointTransform : point.transform;
			float d = Vector3.Distance(t.position, origin);
			if (d < bestDist)
			{
				bestDist = d;
				best = t;
			}
		}
		return best != null ? best : GetPlayerStartingPos();
	}

	public List<DeathRespawnPoint> GetDebugSpawnPoints()
	{
		var result = new List<DeathRespawnPoint>();
		if (spawnPointManager != null && spawnPointManager.deathRespawnPoints != null)
		{
			result.AddRange(spawnPointManager.deathRespawnPoints);
		}
		if (result.Count == 0)
		{
			result.AddRange(FindObjectsOfType<DeathRespawnPoint>());
		}
		return result;
	}

	public void PlayerMagicRespawn(bool atAirship = false)
	{
	if (player == null) player = DelusionManager.Instance.GetPlayer(false);
	DelusionNote.Instance.ConsoleLine("Home Spell [2]");
	if (player != null && spawnPointManager != null)
	{
		StartCoroutine(DelayedReturn(1f, atAirship));
		DelusionGUI.Instance.FlashWhiteScreen();
		DelusionGUI.Instance.GeneralScreenFadeWhile(1f, () => RegionSceneManager.Instance.IsLoadingOrUnloading(), false, false);
	}
	}

	public void PlayerTransitTeleport(Transform postion, bool useFadeTransition = false, bool lockPlayerDuringLoad = false)
	{
	if (player == null) player = DelusionManager.Instance.GetPlayer(false);
	if (player == null || postion == null) return;
	if (useFadeTransition)
	{
		StartCoroutine(DelayedTransit(1f, postion));
		DelusionGUI.Instance.GeneralScreenFadeWhile(1f, () => RegionSceneManager.Instance.IsLoadingOrUnloading(), false, false);
	}
	else
	{
		RepositionPlayerTeleport(postion, lockPlayerDuringLoad);
	}
	DelusionGUI.Instance.FlashWhiteScreen();
	}

	private IEnumerator DelayedReturn(float delay, bool atAirship = false)
	{
	yield return new UnityEngine.WaitForSeconds(delay);
	if (OnTeleport != null) OnTeleport.Invoke(atAirship);
	DelusionNote.Instance.ConsoleLine("Home Spell [3]");
	var dest = atAirship ? spawnPointManager.GetAirshipCrystal() : spawnPointManager.GetCrystalSpawnPos();
	DelusionManager.Instance.RepositionPlayer(dest, false);
	playerState = PlayerState.Idle;
	}

	private IEnumerator DelayedTransit(float delay, Transform position)
	{
	var pm = DelusionManager.Instance.GetPlayer(false).GetComponentInParent<PlayerMove>();
	pm.SetFreezeAllMovement(true);
	yield return new UnityEngine.WaitForSeconds(delay);
	RepositionPlayerTeleport(position, false);
	yield return null;
	yield return new UnityEngine.WaitUntil(() => !RegionSceneManager.Instance.IsLoadingOrUnloading());
	var pm2 = DelusionManager.Instance.GetPlayer(false).GetComponentInParent<PlayerMove>();
	pm2.SetFreezeAllMovement(false);
	}

	public void AcademyPortalTeleport(AcademyPortalType portal)
	{
		// Batch82: телепорт к спавну активного транзитного портала академии.
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("AcademyPortal_" + portal, true);
			save.TriggerFactEvent();
		}
		TransitAcademyPortal found = null;
		foreach (var candidate in FindObjectsOfType<TransitAcademyPortal>())
		{
			if (candidate != null && candidate.academyPortalType == portal && candidate.ReturnSpawnPoint() != null)
			{
				found = candidate;
				break;
			}
		}
		if (found != null)
		{
			PlayerTransitTeleport(found.ReturnSpawnPoint(), true, false);
			UnityEngine.Debug.Log($"[DelusionPlayerActions] AcademyPortalTeleport {portal} -> '{found.name}'");
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[DelusionPlayerActions] AcademyPortalTeleport {portal}: no active portal in scene");
		}
	}

	private void RepositionPlayerToCrystal(bool atAirship = false)
	{
		PlayerMagicRespawn(atAirship);
	}

	private void RepositionPlayerTeleport(Transform pos, bool lockPlayerDuringLoad = false)
	{
		var dm = DelusionManager.Instance;
		if (dm != null && pos != null)
		{
			dm.RepositionPlayer(pos, lockPlayerDuringLoad);
		}
	}

	public bool CanPlayerSpawnAtCrystal()
	{
		return spawnPointManager != null || FindObjectOfType<DeathRespawnPoint>() != null;
	}

	public void HoldROT()
	{
		if (player != null)
		{
			ROT_HOLD = player.transform.rotation;
		}
	}

	public bool TryReparentPlayer(ParentPriority newPriority, GameObject newParent)
	{
		if (!CheckPlayerCanBeParented(newPriority) || player == null)
		{
			return false;
		}
		currentPlayerParentPriority = newPriority;
		player.transform.SetParent(newParent != null ? newParent.transform : null, true);
		return true;
	}

	public void NullifyPlayerParent()
	{
		if (player != null)
		{
			player.transform.SetParent(null, true);
		}
		currentPlayerParentPriority = ParentPriority.None;
	}

	public bool CheckPlayerCanBeParented(ParentPriority newPriority)
	{
		if (newPriority == ParentPriority.None)
		{
			return currentPlayerParentPriority == ParentPriority.None;
		}
		return (int)newPriority >= (int)currentPlayerParentPriority;
	}

	public void SetNewParentPriority(ParentPriority priority)
	{
		currentPlayerParentPriority = priority;
	}

	private void FadeCompleteEvent()
	{
		if (questTransition)
		{
			QuestTransitionComplete();
		}
	}
}
