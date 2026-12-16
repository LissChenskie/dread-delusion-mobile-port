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
	if (activeDuringCutscene && DelusionCinematics.Instance != null && DelusionCinematics.Instance.cinemaState == DelusionCinematics.CinemaState.WorldCinematic)
	{
		ActivateNear();
		SubRegionChange();
		return;
	}
	if (thisSubRegion != DreadSubRegions.None && !allowNoneAndMaster)
	{
		SubRegionChange();
		return;
	}
	if (DelusionRegions.Instance.currentMasterRegion == thisMasterRegion)
	{
		ActivateNear();
	}
	else
	{
		ActivateDistant();
	}
	SubRegionChange();
	}

	private bool CinemaCheck()
	{
	if (activeDuringCutscene && DelusionCinematics.Instance != null && DelusionCinematics.Instance.cinemaState == DelusionCinematics.CinemaState.WorldCinematic)
	{
		ActivateNear();
		return true;
	}
	return false;
	}

	private void MasterRegionChange()
	{
	if (activeDuringCutscene && DelusionCinematics.Instance != null && DelusionCinematics.Instance.cinemaState == DelusionCinematics.CinemaState.WorldCinematic)
	{
		ActivateNear();
		return;
	}
	if (thisSubRegion != DreadSubRegions.None && !allowNoneAndMaster) return;
	if (DelusionRegions.Instance.currentMasterRegion == thisMasterRegion)
	{
		ActivateNear();
	}
	else
	{
		ActivateDistant();
	}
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
	if (activeDuringCutscene && DelusionCinematics.Instance != null && DelusionCinematics.Instance.cinemaState == DelusionCinematics.CinemaState.WorldCinematic)
	{
		ActivateNear();
		return;
	}
	if (thisSubRegion == DreadSubRegions.None && thisMasterRegion == DreadMasterRegions.None && !allowNoneSubregion) return;
	var regions = DelusionRegions.Instance;
	var currentSub = regions.currentSubRegion;
	if (regions.currentMasterRegion == DreadMasterRegions.None)
	{
		if (extraSubRegions == null || extraSubRegions.Length == 0)
		{
			ActivateDistant();
			return;
		}
	}
	if (allowNoneAndMaster && regions.currentMasterRegion != thisMasterRegion)
	{
		ActivateDistant();
		return;
	}
	if (currentSub == thisSubRegion || (extraSubRegions != null && System.Array.IndexOf(extraSubRegions, currentSub) >= 0))
	{
		ActivateNear();
		return;
	}
	ActivateDistant();
	}

	private void DisableSubRegionFailsafe()
	{
		ActivateDistant();
	}

	private void ActivateNear()
	{
	SetArray(props, true);
	SetPropScript(true);
	if (antiprops != null && antiprops.Length > 0) StartCoroutine(DelayedDisableLODs());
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
	yield return null;
	yield return new UnityEngine.WaitWhile(() => RegionSceneManager.Instance.IsLoadingOrUnloading());
	var regions = DelusionRegions.Instance;
	if (thisSubRegion != DreadSubRegions.None || allowNoneSubregion)
	{
		if (thisSubRegion == regions.currentSubRegion)
		{
			SetArray(antiprops, false);
			yield break;
		}
	}
	if (thisSubRegion != DreadSubRegions.None) yield break;
	if (allowNoneSubregion) yield break;
	if (thisMasterRegion == regions.currentMasterRegion) SetArray(antiprops, false);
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
