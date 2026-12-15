using UnityEngine;

public class ArrowPool : MonoBehaviour
{
	public Arrow[] arrowPool;

	public Transform defaultPosition;

	private int currentArrow;

	public WeaponColliderBase.WeaponOwner weaponOwner;

	private void Start()
	{
		if (defaultPosition != null)
				{
					transform.position = defaultPosition.position;
				}
				SetAllArrowsActive(false);
	}

	public void SetAllArrowsActive(bool isActive)
	{
		if (arrowPool == null)
				{
					return;
				}
				foreach (var arrow in arrowPool)
				{
					if (arrow != null)
					{
						arrow.gameObject.SetActive(isActive);
					}
				}
	}

	public void SelectNextArrow(ItemRarity rarity, int damage)
	{
		Arrow next = NextArrow();
				if (next != null)
				{
					ShootArrow(next, rarity, damage);
				}
	}

	private void ShootArrow(Arrow arrow, ItemRarity rarity, int damage)
	{
		if (arrow == null)
				{
					return;
				}
				if (defaultPosition != null)
				{
					arrow.transform.position = defaultPosition.position;
					arrow.transform.rotation = defaultPosition.rotation;
				}
				arrow.gameObject.SetActive(true);
				arrow.LooseArrow(rarity, damage, weaponOwner);
				UnityEngine.Debug.Log($"[ArrowPool] shot arrow rarity={rarity} damage={damage}");
	}
	private Arrow NextArrow()
	{
		if (arrowPool == null || arrowPool.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < arrowPool.Length; i++)
		{
			currentArrow = (currentArrow + 1) % arrowPool.Length;
			var candidate = arrowPool[currentArrow];
			if (candidate != null && !candidate.gameObject.activeInHierarchy)
			{
				return candidate;
			}
		}
		currentArrow = (currentArrow + 1) % arrowPool.Length;
		return arrowPool[currentArrow];
	}
}
