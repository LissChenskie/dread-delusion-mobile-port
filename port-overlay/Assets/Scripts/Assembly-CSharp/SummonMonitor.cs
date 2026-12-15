using UnityEngine;

public class SummonMonitor : MonoBehaviour
{
	public string summonName;

	public Sprite uiSprite;

	public string idPrefix;

	public bool isCharm;

	private static int index;

	private int thisIndex;

	public int charmMax;

	private SummonUI summonUI;

	private EnemyStats stats;

	public void Initialize()
	{
		if (stats == null)
				{
					stats = GetComponent<EnemyStats>();
					if (stats == null)
					{
						stats = GetComponentInChildren<EnemyStats>(true);
					}
				}
				if (summonUI == null)
				{
					summonUI = FindObjectOfType<SummonUI>();
				}
				thisIndex = index;
				index++;
				if (summonUI != null)
				{
					string id = (idPrefix ?? "") + thisIndex;
					summonUI.SetSummon(uiSprite, id, summonName ?? "", isCharm);
					if (stats != null)
					{
						summonUI.SetHealth(stats.currentHealth, stats.maxHealth);
					}
				}
				UnityEngine.Debug.Log($"[SummonMonitor] '{name}': initialized summon '{summonName}' id={(idPrefix ?? "") + thisIndex}");
	}

	private void Update()
	{
		if (summonUI == null || stats == null)
				{
					return;
				}
				summonUI.SetHealth(stats.currentHealth, stats.maxHealth);
	}

	private void OnDisable()
	{
		if (summonUI != null)
				{
					summonUI.gameObject.SetActive(false);
				}
	}
}
