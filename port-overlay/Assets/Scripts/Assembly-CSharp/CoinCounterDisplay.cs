using UnityEngine;
using UnityEngine.UI;

public class CoinCounterDisplay : MonoBehaviour
{
	public Text coinText;

	public Image[] coinImages;

	public GameObject coinParent;

	public CharacterStats characterStats;

	public static CoinCounterDisplay instance;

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

	public void RevealCoinDisplay(float hangTime)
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
					int coin = characterStats != null ? characterStats.coin : 0;
					if (coinText != null)
					{
						coinText.text = coin.ToString();
					}
					if (coinImages != null)
					{
						for (int i = 0; i < coinImages.Length; i++)
						{
							if (coinImages[i] != null)
							{
								coinImages[i].enabled = coin > 0;
							}
						}
					}
	}

	private void UpdateFade()
	{
		if (coinParent == null)
					{
						return;
					}
					float target = timer > 0f ? 1f : 0f;
					float rate = target > fade ? fadeInRate : fadeOutRate;
					fade = Mathf.MoveTowards(fade, target, rate * Time.unscaledDeltaTime);
					SetAlpha(coinParent, fade);
					coinParent.SetActive(fade > 0.01f);
	}

	private void Update()
	{
		if (timer > 0f)
					{
						timer -= Time.unscaledDeltaTime;
					}
					UpdateFade();
	}
	private void SetAlpha(GameObject root, float alpha)
	{
		if (root == null)
		{
			return;
		}
		var images = root.GetComponentsInChildren<Image>(true);
		foreach (var img in images)
		{
			if (img != null)
			{
				Color col = img.color;
				col.a = alpha;
				img.color = col;
			}
		}
		var texts = root.GetComponentsInChildren<Text>(true);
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
