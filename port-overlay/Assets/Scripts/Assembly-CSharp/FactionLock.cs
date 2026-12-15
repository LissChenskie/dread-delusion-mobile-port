using UnityEngine;

public class FactionLock : MonoBehaviour
{
	public Factions factionOwner;

	private DoorsDelusionStats doorStats;

	public DoorsDelusion doorsDelusion;

	private void Start()
	{
		CheckScripts();
				CalculateLock();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					CalculateLock();
				}
	}

	private void CheckScripts()
	{
		if (doorsDelusion != null)
				{
					doorStats = doorsDelusion.doorStats;
				}
				if (doorStats == null)
				{
					var door = GetComponentInParent<DoorsDelusion>();
					if (door != null)
					{
						doorsDelusion = door;
						doorStats = door.doorStats;
					}
				}
	}

	private void CalculateLock()
	{
		CheckScripts();
				if (doorStats == null)
				{
					UnityEngine.Debug.LogWarning($"[FactionLock] '{name}': no DoorsDelusionStats found");
					return;
				}
				var regions = DelusionRegions.Instance;
				bool member = false;
				if (regions != null)
				{
					var rep = regions.CheckFactionReputation(factionOwner);
					member = rep == FactionReputations.Accepted || rep == FactionReputations.Friendly || rep == FactionReputations.Loved;
				}
				if (member)
				{
					UnlockState();
				}
				else
				{
					LockState();
				}
	}

	private void LockState()
	{
		if (doorStats != null)
				{
					doorStats.ToggleLock(DoorsDelusionStats.IsLocked.Locked);
				}
				if (doorsDelusion != null)
				{
					doorsDelusion.CalculateLock();
				}
	}

	private void UnlockState()
	{
		if (doorStats != null)
				{
					doorStats.ToggleLock(DoorsDelusionStats.IsLocked.Unlocked);
				}
				if (doorsDelusion != null)
				{
					doorsDelusion.CalculateLock();
					doorsDelusion.UnlockDoor();
				}
	}
}
