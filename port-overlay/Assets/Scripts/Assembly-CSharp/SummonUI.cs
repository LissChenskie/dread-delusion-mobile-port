using UnityEngine;
using UnityEngine.UI;

public class SummonUI : MonoBehaviour
{
	public string summonID;

	public Image summonIcon;

	public Slider health;

	public Sprite hpBarSprite;

	public Sprite charmBarSprite;

	public Text nameText;

	public GameObject buffBar;

	public GameObject[] buffs;

	public GameObject[] debuffs;

	// Порт (batch83): UI призванного существа — портрет, HP-бар, баффы/дебаффы.
	private void Start()
	{
	}

	public void SetSummon(Sprite newSprite, string newID, string name = "", bool isCharm = false)
	{
		summonID = newID;
		if (summonIcon != null)
		{
			summonIcon.sprite = newSprite;
			summonIcon.enabled = newSprite != null;
		}
		if (nameText != null)
		{
			nameText.text = name ?? "";
		}
		if (health != null)
		{
			var img = health.targetGraphic as Image;
			if (img != null)
			{
				img.sprite = isCharm ? charmBarSprite : hpBarSprite;
			}
		}
		gameObject.SetActive(true);
	}

	public void SetAllBuffs(bool isActive)
	{
		if (buffBar != null)
		{
			buffBar.SetActive(isActive);
		}
	}

	public void DispellPositiveBuffs()
	{
		SetDamageBuff(false);
		SetHealthBuff(false);
	}

	public void DispellNegativeDebuffs()
	{
		SetPoisonDebuff(false);
		SetBurnDebuff(false);
		SetSlowDebuff(false);
		SetCurseDebuff(false);
	}

	public void SetHealth(int currentHealth, int maxHealth)
	{
		if (health != null)
		{
			health.maxValue = maxHealth > 0 ? maxHealth : 1;
			health.value = currentHealth;
		}
	}

	private void SetBuffSlot(GameObject[] array, int index, bool isActive)
	{
		if (array == null || index < 0 || index >= array.Length || array[index] == null)
		{
			return;
		}
		array[index].SetActive(isActive);
		CheckBuffContainer();
	}

	public void SetDamageBuff(bool isActive)
	{
		SetBuffSlot(buffs, 0, isActive);
	}

	public void SetHealthBuff(bool isActive)
	{
		SetBuffSlot(buffs, 1, isActive);
	}

	public void SetPoisonBuff(bool isActive)
	{
		SetBuffSlot(buffs, 2, isActive);
	}

	public void SetBurnDebuff(bool isActive)
	{
		SetBuffSlot(debuffs, 1, isActive);
	}

	public void SetSlowDebuff(bool isActive)
	{
		SetBuffSlot(debuffs, 2, isActive);
	}

	public void SetPoisonDebuff(bool isActive)
	{
		SetBuffSlot(debuffs, 0, isActive);
	}

	public void SetCurseDebuff(bool isActive)
	{
		SetBuffSlot(debuffs, 3, isActive);
	}

	private void CheckBuffContainer()
	{
		bool any = CheckBuffs(buffs) || CheckBuffs(debuffs);
		if (buffBar != null)
		{
			buffBar.SetActive(any);
		}
	}

	private bool CheckBuffs(GameObject[] array)
	{
		if (array == null)
		{
			return false;
		}
		foreach (var go in array)
		{
			if (go != null && go.activeInHierarchy)
			{
				return true;
			}
		}
		return false;
	}
}
