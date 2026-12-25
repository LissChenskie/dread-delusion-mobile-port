using UnityEngine;
using UnityEngine.UI;

public class CoinDisplaySeperate : MonoBehaviour
{
	public Text coinNum;

	// Порт (batch53): текст монет отдельного дисплея из DelusionStats/факта coin.
	private void Start()
	{
		if (DelusionGUI.instance != null) DelusionGUI.instance.OnGUIChange += RefreshText;
		RefreshText();
	}

	private void OnDestroy()
	{
	if (DelusionGUI.instance != null)
	{
		DelusionGUI.instance.OnGUIChange -= RefreshText;
	}
	}

	public void RefreshText()
	{
		if (coinNum == null)
		{
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			coinNum.text = ds.characterStats.coin.ToString();
			return;
		}
		var save = DelusionSave.Instance;
		int coin = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("coin", out coin);
		}
		coinNum.text = coin.ToString();
	}
}
