using System.Collections.Generic;
using UnityEngine;

public class RegionDetector : MonoBehaviour
{
	private Collider[] colliders;

	private Vector3 center;

	private Vector3 halfExtents;

	private int mask;

	private PlayerMove player;

	private HashSet<DreadMasterRegions> masterRegions;

	private HashSet<DreadSubRegions> subRegions;

	private void Awake()
	{
		player = FindObjectOfType<PlayerMove>();
				colliders = GetComponentsInChildren<Collider>(true);
				BoxCollider box = GetComponent<BoxCollider>();
				if (box != null)
				{
					center = box.center;
					halfExtents = box.size * 0.5f;
				}
				if (mask == 0)
				{
					mask = ~0;
				}
				masterRegions = new HashSet<DreadMasterRegions>();
				subRegions = new HashSet<DreadSubRegions>();
	}

	private Collider[] m_overlapBuffer = new Collider[512];
	private float m_refreshTimer;

	// Время последнего прохода: триггеры выходят из зоны только если детектор действительно работает.
	public static float LastRunFixedTime = -100f;

	private void FixedUpdate()
	{
		// Batch103 (perf): OverlapBox каждый FixedUpdate давал аллокацию массива на шаг физики — троттлим до 4 Гц + NonAlloc.
		m_refreshTimer += Time.fixedDeltaTime;
		if (m_refreshTimer < 0.25f)
		{
			return;
		}
		m_refreshTimer = 0f;
		LastRunFixedTime = Time.fixedTime;
		RefreshRegions(colliders != null ? colliders.Length : 0);
	}

	private void RefreshRegions(int n)
	{
		if (masterRegions == null) masterRegions = new HashSet<DreadMasterRegions>();
				if (subRegions == null) subRegions = new HashSet<DreadSubRegions>();
				masterRegions.Clear();
				subRegions.Clear();
				if (m_overlapBuffer == null)
				{
					m_overlapBuffer = new Collider[512];
				}
				int hitCount = Physics.OverlapBoxNonAlloc(transform.position + center, halfExtents.sqrMagnitude > 0f ? halfExtents : Vector3.one * 2f, m_overlapBuffer, Quaternion.identity, mask, QueryTriggerInteraction.Collide);
				for (int hi = 0; hi < hitCount; hi++)
				{
					var hit = m_overlapBuffer[hi];
					if (hit == null)
					{
						continue;
					}
					var trigger = hit.GetComponentInParent<RegionTrigger>();
					if (trigger != null)
					{
						masterRegions.Add(trigger.thisMasterRegion);
						subRegions.Add(trigger.thisSubRegion);
						// ISIL RegionDetector.FixedUpdate: отметить триггер, внутри которого игрок.
						trigger.BeInside();
					}
				}
	}
}
