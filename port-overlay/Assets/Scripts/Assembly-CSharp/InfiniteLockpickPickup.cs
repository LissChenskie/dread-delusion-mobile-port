using UnityEngine;

public class InfiniteLockpickPickup : MonoBehaviour
{
	[Header("Variables")]
	public AudioClip itemPickupSound;

	public BoxCollider boxCollider;

	public bool maxOutPicks;

	private void Start()
	{
		if (boxCollider == null)
				{
					boxCollider = GetComponent<BoxCollider>();
				}
	}

	public void InstantUse()
	{
		var ds = DelusionStats.Instance;
				if (ds == null || ds.characterStats == null)
				{
					return;
				}
				if (maxOutPicks)
				{
					int missing = ds.characterStats.maxPicks - ds.characterStats.picks;
					if (missing > 0)
					{
						ds.IncreaseLockpics(missing, true);
					}
				}
				else
				{
					ds.IncreaseLockpics(1, true);
				}
				if (itemPickupSound != null)
				{
					var audio = GetComponent<AudioSource>();
					if (audio != null)
					{
						audio.PlayOneShot(itemPickupSound);
					}
				}
				if (boxCollider != null)
				{
					boxCollider.enabled = false;
				}
				UnityEngine.Debug.Log($"[InfiniteLockpickPickup] '{name}': lockpicks granted maxOut={maxOutPicks}");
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
					InstantUse();
				}
	}
}
