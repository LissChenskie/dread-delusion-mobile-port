using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedRaycast_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerRaycast _003C_003E4__this;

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
		public _003CDelayedRaycast_003Ed__22(int _003C_003E1__state)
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

	private bool use;

	public float distanceToSee;

	public float baseDistanceToTeleport;

	public float additionalDistanceToTeleport;

	private float finalDistanceToTeleport;

	private float fieldOfViewAngle;

	private GameObject useIconScriptParent;

	private UseIconDisplay useIconScript;

	private UseIconDisplayMode useIconMode;

	private SkillDifficulty skillDifficulty;

	private RaycastHit whatIHit;

	private RaycastHit newRaycastHit;

	private LayerMask mask;

	private DelusionInputAsset controls;

	private TransitCrystalPoint transitCrystal;

	private bool hasBeenInitialized;

	// Порт (batch85): прицельный поиск интерактива — иконки_use у дверей/предметов/кристаллов.
	private float m_raycastTimer;

	private void OnEnable()
	{
		RefreshPlayerData();
	}

	private void RefreshPlayerData()
	{
		if (useIconScript == null)
		{
			useIconScript = FindObjectOfType<UseIconDisplay>(true) /* HUD на старте выключен */;
		}
		if (useIconScriptParent == null && useIconScript != null)
		{
			useIconScriptParent = useIconScript.gameObject;
		}
		CalculateTeleportDistance();
		hasBeenInitialized = true;
	}

	private void OnDisable()
	{
		SetIconMode(UseIconDisplayMode.None);
	}

	private void CalculateTeleportDistance()
	{
		float computed = baseDistanceToTeleport + additionalDistanceToTeleport;
		finalDistanceToTeleport = computed > 0f ? computed : 25f;
	}

	private void Start()
	{
		RefreshPlayerData();
	}

	private void ShootRaycastDelayed()
	{
		m_raycastTimer += Time.unscaledDeltaTime;
		if (m_raycastTimer < 0.1f)
		{
			return;
		}
		m_raycastTimer = 0f;
		ShootRaycast();
	}

	[IteratorStateMachine(typeof(_003CDelayedRaycast_003Ed__22))]
	private IEnumerator DelayedRaycast()
	{
	yield return 1;
	ShootRaycast();
	}

	private void ShootRaycast()
	{
		if (ShootTeleportRaycast())
		{
			return;
		}
		ShootUsableRaycast();
	}

	private void Update()
	{
		if (!hasBeenInitialized)
		{
			RefreshPlayerData();
		}
		ShootRaycastDelayed();
	}

	private void SetIconMode(UseIconDisplayMode mode)
	{
		useIconMode = mode;
		if (useIconScript != null)
		{
			useIconScript.useIconMode = mode;
			useIconScript.skillDifficulty = skillDifficulty;
			useIconScript.SkillDisplay();
		}
	}

	private bool ShootTeleportRaycast()
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			return false;
		}
		int rayMask = mask.value != 0 ? mask.value : ~0;
		newRaycastHit = default(RaycastHit);
		if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, finalDistanceToTeleport, rayMask, QueryTriggerInteraction.Collide))
		{
			var crystal = hit.collider.GetComponentInParent<TransitCrystalPoint>();
			if (crystal != null)
			{
				whatIHit = hit;
				SetIconMode(UseIconDisplayMode.Teleport);
				transitCrystal = crystal;
				return true;
			}
		}
		return false;
	}

	private void ShootUsableRaycast()
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null)
		{
			SetIconMode(UseIconDisplayMode.None);
			return;
		}
		float dist = distanceToSee > 0f ? distanceToSee : 3.5f;
		int rayMask = mask.value != 0 ? mask.value : ~0;
		if (!Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, dist, rayMask, QueryTriggerInteraction.Collide))
		{
			SetIconMode(UseIconDisplayMode.None);
			return;
		}
		whatIHit = hit;
		newRaycastHit = hit;

		var doorDelusion = hit.collider.GetComponentInParent<DoorsDelusion>();
		if (doorDelusion != null)
		{
			DoorsDelusionCalc(doorDelusion);
			return;
		}
		var doorUltimate = hit.collider.GetComponentInParent<DoorsUltimate>();
		if (doorUltimate != null)
		{
			DoorsUltimateCalc(doorUltimate);
			return;
		}
		var doorBridge = hit.collider.GetComponentInParent<DoorsDelusionBridge>();
		if (doorBridge != null)
		{
			DoorsDelusionBridgeCalc(doorBridge);
			return;
		}
		var anchor = hit.collider.GetComponentInParent<AirshipAnchor>();
		if (anchor != null)
		{
			SetIconMode(UseIconDisplayMode.Dock);
			return;
		}
		// NPCBase в порте не наследует UsableBase, поэтому проверяется отдельно.
		if (hit.collider.GetComponentInParent<NPCBase>() != null)
		{
			SetIconMode(UseIconDisplayMode.Talk);
			return;
		}
		var usable = hit.collider.GetComponentInParent<UsableBase>();
		if (usable != null)
		{
			if (usable is NPCBase)
			{
				SetIconMode(UseIconDisplayMode.Talk);
			}
			else if (usable is RestableBed)
			{
				SetIconMode(UseIconDisplayMode.Bed);
			}
			else if (usable is CrystalSavePoint)
			{
				SetIconMode(UseIconDisplayMode.Teleport);
			}
			else if (usable is LoreTrigger)
			{
				skillDifficulty = SkillDifficulty.easy;
				SetIconMode(UseIconDisplayMode.Lore);
			}
			else if (usable is DoorsDelusion)
			{
				SetIconMode(UseIconDisplayMode.Door);
			}
			else
			{
				SetIconMode(UseIconDisplayMode.Use);
			}
			return;
		}
		SetIconMode(UseIconDisplayMode.None);
	}

	public bool EnemyInView(GameObject other)
	{
		var cam = PortBootstrap.PlayerCam;
		if (cam == null || other == null)
		{
			return false;
		}
		Vector3 toEnemy = other.transform.position - cam.transform.position;
		float dist = toEnemy.magnitude;
		if (dist > 25f)
		{
			return false;
		}
		float fov = fieldOfViewAngle > 0f ? fieldOfViewAngle : 90f;
		if (dist > 0.01f && Vector3.Angle(cam.transform.forward, toEnemy.normalized) > fov * 0.5f)
		{
			return false;
		}
		RaycastHit hit;
		return !Physics.Raycast(cam.transform.position, toEnemy.normalized, out hit, dist, ~0, QueryTriggerInteraction.Ignore)
			|| hit.collider.gameObject == other || hit.collider.transform.IsChildOf(other.transform);
	}

	private void DoorsDelusionCalc(DoorsDelusion doorScript)
	{
		if (doorScript == null || doorScript.doorStats == null)
		{
			SetIconMode(UseIconDisplayMode.Door);
			return;
		}
		var stats = doorScript.doorStats;
		if (stats.isLocked == DoorsDelusionStats.IsLocked.Locked || stats.isLocked == DoorsDelusionStats.IsLocked.needItem)
		{
			skillDifficulty = stats.skillDifficulty;
			SetIconMode(UseIconDisplayMode.Lock);
		}
		else
		{
			SetIconMode(UseIconDisplayMode.Door);
		}
	}

	private void DoorsUltimateCalc(DoorsUltimate doorScript)
	{
		if (doorScript == null)
		{
			SetIconMode(UseIconDisplayMode.Door);
			return;
		}
		if (doorScript.GetSt8() == DoorState.locked)
		{
			skillDifficulty = doorScript.lockDifficulty;
			SetIconMode(UseIconDisplayMode.Lock);
		}
		else if (doorScript.GetSt8() == DoorState.smashed)
		{
			SetIconMode(UseIconDisplayMode.None);
		}
		else
		{
			SetIconMode(UseIconDisplayMode.Door);
		}
	}

	private void DoorsDelusionBridgeCalc(DoorsDelusionBridge doorScript)
	{
		if (doorScript == null || doorScript.doorStats == null)
		{
			SetIconMode(UseIconDisplayMode.Door);
			return;
		}
		var stats = doorScript.doorStats;
		if (stats.isLocked == DoorsDelusionStats.IsLocked.Locked || stats.isLocked == DoorsDelusionStats.IsLocked.needItem)
		{
			skillDifficulty = stats.skillDifficulty;
			SetIconMode(UseIconDisplayMode.Lock);
		}
		else
		{
			SetIconMode(UseIconDisplayMode.Door);
		}
	}

	private void ShowPick()
	{
		SetIconMode(UseIconDisplayMode.Lock);
	}
}
