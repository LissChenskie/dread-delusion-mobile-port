using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DisablePropControl : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedDisableLODs_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DisablePropControl _003C_003E4__this;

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
		public _003CDelayedDisableLODs_003Ed__20(int _003C_003E1__state)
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

	public bool getsPropsFromChildren;

	public DisableProp[] disableProps;

	[Tooltip("these object enable in the region, disable outside it")]
	public GameObject[] props;

	[Tooltip("these object enable OUTSIDE the region, disable INSIDE it. Use this for imposters or other low LOD stand-ins")]
	public GameObject[] antiprops;

	public DreadMasterRegions thisMasterRegion;

	[Tooltip("sub region will override masterRegion, if not NONE:")]
	public DreadSubRegions thisSubRegion;

	[Tooltip("If true, the Props will enable when the player is in the None Subregion, even if this sub region is something else.")]
	public bool allowNoneSubregion;

	public bool allowNoneAndMaster;

	public DreadSubRegions[] extraSubRegions;

	public bool activeDuringCutscene;

	// Порт (batch81): near-пропы активны только в своём регионе, antiprops — снаружи (LOD-импы).
	private bool m_subscribedRegions;

	private void Start()
	{
		if (getsPropsFromChildren)
		{
			GetPropChildren();
		}
		var regions = DelusionRegions.Instance;
		if (regions != null && !m_subscribedRegions)
		{
			regions.OnAnyRegionChange += AnyRegionChange;
			regions.OnMasterRegionChange += MasterRegionChange;
			regions.OnSubRegionChange += SubRegionChange;
			m_subscribedRegions = true;
		}
		AnyRegionChange();
	}

	private void OnDestroy()
	{
		var regions = DelusionRegions.Instance;
		if (regions != null && m_subscribedRegions)
		{
			regions.OnAnyRegionChange -= AnyRegionChange;
			regions.OnMasterRegionChange -= MasterRegionChange;
			regions.OnSubRegionChange -= SubRegionChange;
			m_subscribedRegions = false;
		}
	}

	private void AnyRegionChange()
	{
		if (CinemaCheck())
		{
			ActivateNear();
			return;
		}
		var regions = DelusionRegions.Instance;
		if (regions == null)
		{
			ActivateDistant();
			return;
		}
		bool masterMatches = regions.currentMasterRegion == thisMasterRegion;
		bool subSpecified = thisSubRegion != DreadSubRegions.None;
		if (subSpecified)
		{
			if (regions.currentSubRegion == DreadSubRegions.None && !allowNoneSubregion)
			{
				DisableSubRegionFailsafe();
				return;
			}
			if (CheckSubRegion(regions.currentSubRegion) && (masterMatches || allowNoneAndMaster))
			{
				ActivateNear();
			}
			else
			{
				ActivateDistant();
			}
			return;
		}
		if (masterMatches)
		{
			ActivateNear();
		}
		else
		{
			ActivateDistant();
		}
	}

	private bool CinemaCheck()
	{
		if (!activeDuringCutscene)
		{
			return false;
		}
		var cinematics = DelusionCinematics.Instance;
		return cinematics != null && cinematics.cinemaState != DelusionCinematics.CinemaState.Inactive;
	}

	private void MasterRegionChange()
	{
		AnyRegionChange();
	}

	private bool CheckSubRegion(DreadSubRegions sub)
	{
		if (sub == thisSubRegion)
		{
			return true;
		}
		if (sub == DreadSubRegions.None && allowNoneSubregion)
		{
			return true;
		}
		if (extraSubRegions != null && Array.IndexOf(extraSubRegions, sub) >= 0)
		{
			return true;
		}
		return false;
	}

	private void SubRegionChange()
	{
		AnyRegionChange();
	}

	private void DisableSubRegionFailsafe()
	{
		ActivateDistant();
	}

	private void ActivateNear()
	{
		SetArray(props, true);
		SetArray(antiprops, false);
		SetPropScript(true);
	}

	private void ActivateDistant()
	{
		SetArray(props, false);
		SetArray(antiprops, true);
		SetPropScript(false);
	}

	[IteratorStateMachine(typeof(_003CDelayedDisableLODs_003Ed__20))]
	private IEnumerator DelayedDisableLODs()
	{
		return null;
	}

	private void DisableLODs()
	{
		ActivateDistant();
	}

	private void SetPropScript(bool isNear)
	{
		if (disableProps == null)
		{
			return;
		}
		foreach (var prop in disableProps)
		{
			if (prop == null)
			{
				continue;
			}
			if (isNear) prop.ActivateNear();
			else prop.ActivateDistant();
		}
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isActive);
		}
	}

	public void GetPropChildren()
	{
		disableProps = GetComponentsInChildren<DisableProp>(true);
	}
}
