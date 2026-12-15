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

	private void FixedUpdate()
	{
		RefreshRegions(colliders != null ? colliders.Length : 0);
	}

	private void RefreshRegions(int n)
	{
		if (masterRegions == null) masterRegions = new HashSet<DreadMasterRegions>();
				if (subRegions == null) subRegions = new HashSet<DreadSubRegions>();
				masterRegions.Clear();
				subRegions.Clear();
				Collider[] hits = Physics.OverlapBox(transform.position + center, halfExtents.sqrMagnitude > 0f ? halfExtents : Vector3.one * 2f, Quaternion.identity, mask, QueryTriggerInteraction.Collide);
				if (hits == null)
				{
					return;
				}
				foreach (var hit in hits)
				{
					if (hit == null)
					{
						continue;
					}
					var trigger = hit.GetComponentInParent<RegionTrigger>();
					if (trigger != null)
					{
						masterRegions.Add(trigger.thisMasterRegion);
						subRegions.Add(trigger.thisSubRegion);
					}
				}
	}
}
