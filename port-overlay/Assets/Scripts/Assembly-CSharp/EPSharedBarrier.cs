using System.Collections.Generic;
using UnityEngine;

public class EPSharedBarrier : MonoBehaviour
{
	private List<float> zones;

	protected float sharedAmt = 1f;

	protected virtual void SetTransAmt(float f)
	{
		sharedAmt = Mathf.Clamp01(f);
	}

	protected virtual void Init()
	{
		if (zones == null)
				{
					zones = new List<float>();
				}
	}

	public void SetAmt(int zoneIndex, float progress)
	{
		if (zones == null)
				{
					zones = new List<float>();
				}
				if (zoneIndex < 0)
				{
					return;
				}
				while (zones.Count <= zoneIndex)
				{
					zones.Add(1f);
				}
				zones[zoneIndex] = Mathf.Clamp01(progress);
				UpdateTransAmt();
	}

	public void TransitionEnd(int zoneIndex, bool fadeIn)
	{
		SetAmt(zoneIndex, fadeIn ? 1f : 0f);
	}

	public int InitZoneAndGetIndex()
	{
		if (zones == null)
				{
					zones = new List<float>();
				}
				zones.Add(1f);
				return zones.Count - 1;
	}

	private void UpdateTransAmt()
	{
		if (zones == null || zones.Count == 0)
				{
					SetTransAmt(1f);
					return;
				}
				float min = 1f;
				foreach (var value in zones)
				{
					if (value < min)
					{
						min = value;
					}
				}
				SetTransAmt(min);
	}
}
