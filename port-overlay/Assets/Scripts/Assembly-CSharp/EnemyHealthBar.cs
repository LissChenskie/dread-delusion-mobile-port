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
		if (canvasGroup == null)
		{
			canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
		}
	}

	public void DisplayEnemyHealthBar_BuffRecover(EnemyStats enemyStats)
	{
		DisplayEnemyHealthBar(enemyStats);
	}

	public void DisplayEnemyHealthBar_BuffDamage(EnemyStats enemyStats)
	{
		DisplayEnemyHealthBar(enemyStats);
	}

	private void OnDisable()
	{
		currentEnemy = null;
	}

	public void DisplayEnemyHealthBar(EnemyStats enemyStats)
	{
		if (enemyStats == null)
		{
			return;
		}
		currentEnemy = enemyStats;
		activeTimer = timeBeforeFade > 0f ? timeBeforeFade : 3f;
		if (canvasGroup == null)
		{
			canvasGroup = GetComponent<CanvasGroup>();
		}
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 1f;
		}
		Refresh();
	}

	private void Refresh()
	{
		if (currentEnemy == null)
		{
			return;
		}
		if (enemyHealthSlider != null)
		{
			float normalized = currentEnemy.maxHealth > 0 ? Mathf.Clamp01(currentEnemy.currentHealth / currentEnemy.maxHealth) : 0f;
			enemyHealthSlider.normalizedValue = normalized;
		}
		if (burnIcon != null)
		{
			burnIcon.SetActive(currentEnemy.isBurned > 0);
		}
		if (slowIcon != null)
		{
			slowIcon.SetActive(currentEnemy.isSlowed > 0);
		}
		if (poisonIcon != null)
		{
			poisonIcon.SetActive(currentEnemy.isPoisoned > 0);
		}
		if (charmIcon != null)
		{
			charmIcon.SetActive(currentEnemy.isCharmed > 0);
		}
	}

	private void Update()
	{
		if (currentEnemy == null)
		{
			return;
		}
		Refresh();
		activeTimer -= Time.unscaledDeltaTime;
		if (activeTimer <= 0f && canvasGroup != null)
		{
			canvasGroup.alpha = Mathf.Max(0f, canvasGroup.alpha - Time.unscaledDeltaTime * 2f);
			if (canvasGroup.alpha <= 0f)
			{
				currentEnemy = null;
			}
		}
	}
}
