using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
	private CanvasGroup canvasGroup;

	public Slider enemyHealthSlider;

	public float activeTimer;

	public float timeBeforeFade;

	public GameObject burnIcon;

	public GameObject slowIcon;

	public GameObject poisonIcon;

	public GameObject armourIcon;

	public GameObject charmIcon;

	public EnemyStats currentEnemy;

	// Порт (batch48): показ/фейд полоски здоровья врага + иконки состояний из EnemyStats.
	private void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		if (burnIcon != null) burnIcon.SetActive(false);
		if (slowIcon != null) slowIcon.SetActive(false);
		if (poisonIcon != null) poisonIcon.SetActive(false);
		if (armourIcon != null) armourIcon.SetActive(false);
		if (charmIcon != null) charmIcon.SetActive(false);
	}

	public void DisplayEnemyHealthBar_BuffRecover(EnemyStats enemyStats)
	{
		if (currentEnemy != null && activeTimer > 0f && currentEnemy == enemyStats) Refresh();
	}

	public void DisplayEnemyHealthBar_BuffDamage(EnemyStats enemyStats)
	{
		if (currentEnemy == null || currentEnemy != enemyStats) return;
		gameObject.SetActive(true);
		currentEnemy = enemyStats;
		activeTimer = timeBeforeFade;
		Refresh();
	}

	private void OnDisable()
	{
		if (!Application.isPlaying) return;
		if (canvasGroup != null) canvasGroup.alpha = 0f;
		activeTimer = 0f;
	}

	public void DisplayEnemyHealthBar(EnemyStats enemyStats)
	{
		gameObject.SetActive(true);
		currentEnemy = enemyStats;
		activeTimer = timeBeforeFade;
		Refresh();
	}

	private void Refresh()
	{
		if (currentEnemy == null) return;
		if (enemyHealthSlider != null) enemyHealthSlider.value = (float)currentEnemy.currentHealth / currentEnemy.maxHealth;
		UnityEngine.Debug.Log("enemyStats.isBurned: " + currentEnemy.isBurned + "enemyStats.isSlowed: " + currentEnemy.isSlowed + "enemyStats.isPoisoned: " + currentEnemy.isPoisoned);
		if (burnIcon != null) burnIcon.SetActive(currentEnemy.isBurned > 0);
		if (slowIcon != null) slowIcon.SetActive(currentEnemy.isSlowed > 0);
		if (poisonIcon != null) poisonIcon.SetActive(currentEnemy.isPoisoned > 0);
		if (charmIcon != null) charmIcon.SetActive(currentEnemy.isCharmed > 0);
		if (armourIcon != null) armourIcon.SetActive(currentEnemy.relativeArmourHigh);
	}

	private void Update()
	{
		if (activeTimer > 0f)
	{
			activeTimer -= Time.deltaTime;
			if (canvasGroup != null) canvasGroup.alpha = 1f;
		}
		else if (canvasGroup != null && canvasGroup.alpha > 0f)
	{
			canvasGroup.alpha -= Time.deltaTime;
		}
	}
}
