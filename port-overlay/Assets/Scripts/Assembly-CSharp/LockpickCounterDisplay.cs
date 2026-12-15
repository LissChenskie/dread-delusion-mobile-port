using UnityEngine;
using UnityEngine.UI;

public class LockpickCounterDisplay : MonoBehaviour
{
	public Text lockpickText;

	public Image[] lockpickImages;

	public GameObject lockpickParent;

	public CharacterStats characterStats;

	public static LockpickCounterDisplay instance;

	private float timer;

	private float fade;

	private const float fadeInRate = 12f;

	private const float fadeOutRate = 6f;

	private void Awake()
	{
		instance = this;
					if (characterStats == null && DelusionStats.Instance != null)
					{
						characterStats = DelusionStats.Instance.characterStats;
					}
	}

	public void RevealPickDisplay(float hangTime)
	{
		timer = hangTime > 0f ? hangTime : 2f;
					UpdateText();
	}

	private void UpdateText()
	{
		if (characterStats == null && DelusionStats.Instance != null)
					{
						characterStats = DelusionStats.Instance.characterStats;
					}
					int picks = characterStats != null ? characterStats.picks : 0;
					if (lockpickText != null)
					{
						lockpickText.text = picks.ToString();
					}
					if (lockpickImages != null)
					{
						for (int i = 0; i < lockpickImages.Length; i++)
						{
							if (lockpickImages[i] != null)
							{
								lockpickImages[i].enabled = i < picks;
							}
						}
					}
	}

	private void UpdateFade()
	{
		if (lockpickParent == null)
					{
						return;
					}
					float target = timer > 0f ? 1f : 0f;
					float rate = target > fade ? fadeInRate : fadeOutRate;
					fade = Mathf.MoveTowards(fade, target, rate * Time.unscaledDeltaTime);
					SetAlpha(lockpickParent, fade);
					lockpickParent.SetActive(fade > 0.01f);
	}

	private void Update()
	{
		if (timer > 0f)
					{
						timer -= Time.unscaledDeltaTime;
					}
					UpdateFade();
	}
	private Image[] m_cachedImages;
	private Text[] m_cachedTexts;
	private GameObject m_cachedRoot;

	private void SetAlpha(GameObject root, float alpha)
	{
		if (root == null)
		{
			return;
		}
		// Batch103 (perf): кэш массивов вместо GetComponentsInChildren каждый кадр.
		if (m_cachedRoot != root || m_cachedImages == null)
		{
			m_cachedRoot = root;
			m_cachedImages = root.GetComponentsInChildren<Image>(true);
			m_cachedTexts = root.GetComponentsInChildren<Text>(true);
		}
		var images = m_cachedImages;
		foreach (var img in images)
		{
			if (img != null)
			{
				Color col = img.color;
				col.a = alpha;
				img.color = col;
			}
		}
		var texts = m_cachedTexts;
		foreach (var txt in texts)
		{
			if (txt != null)
			{
				Color col = txt.color;
				col.a = alpha;
				txt.color = col;
			}
		}
	}
}
