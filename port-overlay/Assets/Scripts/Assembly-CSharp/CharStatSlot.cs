using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharStatSlot : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	public enum CharSlotCategory
	{
		CoreStat = 0,
		Skill = 1,
		Story = 2,
		Status = 3,
		Faction = 4,
		FactStat = 5
	}

	public enum CharSlotStatType
	{
		Delusions = 0,
		Might = 1,
		Guile = 2,
		Wisdom = 3,
		Persona = 4
	}

	public enum CharSlotSkillType
	{
		Armour = 0,
		Weapon1 = 1,
		Weapon2 = 2,
		Attack = 3,
		Defence = 4,
		Lockpick = 5,
		Agility = 6,
		Lore = 7,
		Cast = 8,
		Charm = 9,
		Barter = 10
	}

	public enum CharSlotStoryType
	{
		StoryYouth = 0,
		StoryCareer = 1,
		StoryDownfall = 2
	}

	public enum CharSlotStatusType
	{
		Health = 0,
		Mana = 1,
		Stamina = 2,
		Regen = 3
	}

	public CharSlotCategory charSlotType;

	public CharSlotStatType typeIfStat;

	public CharSlotSkillType typeIfSkill;

	public CharSlotStoryType typeIfStory;

	public CharSlotStatusType typeIfStatus;

	public Factions typeIfFaction;

	[SerializeField]
	protected Image image;

	[SerializeField]
	protected Slider slider;

	[SerializeField]
	protected Text nameText;

	[SerializeField]
	protected Text amountText;

	[SerializeField]
	protected Button button;

	[SerializeField]
	protected InfoContextual infoContextual;

	[SerializeField]
	protected Sprite nullSprite;

	protected string contextTitle;

	protected string contextString;

	[SerializeField]
	protected string factString;

	[SerializeField]
	protected string factTextID;

	protected bool isPointerOver;

	protected Color normalColour;

	protected Color badColour;

	protected Color goodColour;

	protected Color disabledColour;

	protected Color transparentColour;

	// Порт (batch75): строка стата в панели персонажа — core/skill/story/status/faction/fact.
	private bool m_subscribedStats;

	private CharacterStats Stats()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.characterStats : null;
	}

	public void Start()
	{
		if (image != null)
		{
			normalColour = image.color;
		}
		RefreshValues();
	}

	public void OnDestroy()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && m_subscribedStats)
		{
			ds.OnStatsRefreshed -= RefreshValues;
			m_subscribedStats = false;
		}
	}

	public void OnEnable()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && !m_subscribedStats)
		{
			ds.OnStatsRefreshed += RefreshValues;
			m_subscribedStats = true;
		}
		RefreshValues();
	}

	private void NullifyValues()
	{
		if (nameText != null) nameText.text = "";
		if (amountText != null) amountText.text = "";
		if (slider != null) slider.value = 0f;
		contextTitle = "";
		contextString = "";
	}

	private void SetNullSprite()
	{
		if (image != null)
		{
			image.sprite = nullSprite;
			image.enabled = nullSprite != null;
		}
	}

	public void RefreshValues()
	{
		switch (charSlotType)
		{
			case CharSlotCategory.CoreStat:
				SetCoreStat();
				break;
			case CharSlotCategory.Skill:
				SetSkillStat();
				break;
			case CharSlotCategory.Story:
				{
					var story = SetStory();
					var db = DelusionItemDatabase.Instance;
					SetStoryValues(story != null && story.Length > 0 ? story[0] : "", story != null && story.Length > 1 ? story[1] : "", db != null ? db.ReturnSprite(GetStatImageKey()) : null);
					break;
				}
			case CharSlotCategory.Status:
				SetStatus();
				break;
			case CharSlotCategory.Faction:
				SetFactionValues(typeIfFaction);
				break;
			case CharSlotCategory.FactStat:
				SetFactStat();
				break;
			default:
				NullifyValues();
				break;
		}
	}

	private string GetStatImageKey()
	{
		var stage = typeIfStory == CharSlotStoryType.StoryYouth ? DelusionBooks.CharStoryStage.Youth
			: typeIfStory == CharSlotStoryType.StoryCareer ? DelusionBooks.CharStoryStage.Career
			: DelusionBooks.CharStoryStage.Downfall;
		return (stage.ToString() + "_" + typeIfStat).ToLowerInvariant();
	}

	public string[] SetStory()
	{
		var stats = Stats();
		CharBackstoryStat chosen = CharBackstoryStat.None;
		DelusionBooks.CharStoryStage stage = DelusionBooks.CharStoryStage.Youth;
		if (stats != null)
		{
			switch (typeIfStory)
			{
				case CharSlotStoryType.StoryCareer:
					chosen = stats.charStoryCareer;
					stage = DelusionBooks.CharStoryStage.Career;
					break;
				case CharSlotStoryType.StoryDownfall:
					chosen = stats.charStoryDownfall;
					stage = DelusionBooks.CharStoryStage.Downfall;
					break;
				default:
					chosen = stats.charStoryYouth;
					stage = DelusionBooks.CharStoryStage.Youth;
					break;
			}
		}
		var books = DelusionBooks.Instance;
		string title = books != null ? books.GetStatTitle(stage, chosen) : chosen.ToString();
		string desc = books != null ? books.GetStatDescription(stage, chosen) : chosen.ToString();
		return new[] { title, desc };
	}

	private void SetStatus()
	{
		var stats = Stats();
		if (stats == null)
		{
			NullifyValues();
			return;
		}
		var ds = DelusionStats.Instance;
		switch (typeIfStatus)
		{
			case CharSlotStatusType.Health:
				SetStatusValues("Health", "Hit points", $"{Mathf.CeilToInt(stats.currentHealth)}/{Mathf.Max(1, ds != null ? ds.characterStats.maxHealth.GetValue() : 100)}");
				if (slider != null) slider.normalizedValue = ds != null && ds.characterStats.maxHealth != null && ds.characterStats.maxHealth.GetValue() > 0 ? stats.currentHealth / ds.characterStats.maxHealth.GetValue() : 0f;
				break;
			case CharSlotStatusType.Mana:
				SetStatusValues("Mana", "Spell energy", $"{Mathf.CeilToInt(stats.currentMana)}/{Mathf.Max(1, ds != null ? ds.characterStats.maxMana.GetValue() : 100)}");
				if (slider != null) slider.normalizedValue = ds != null && ds.characterStats.maxMana != null && ds.characterStats.maxMana.GetValue() > 0 ? stats.currentMana / ds.characterStats.maxMana.GetValue() : 0f;
				break;
			case CharSlotStatusType.Stamina:
				SetStatusValues("Stamina", "Endurance", $"{Mathf.CeilToInt(stats.currentStamina)}/{Mathf.Max(1, ds != null ? ds.characterStats.maxStamina.GetValue() : 100)}");
				if (slider != null) slider.normalizedValue = ds != null && ds.characterStats.maxStamina != null && ds.characterStats.maxStamina.GetValue() > 0 ? stats.currentStamina / ds.characterStats.maxStamina.GetValue() : 0f;
				break;
			default:
				SetStatusValues("Regen", "Regeneration", (stats.regen != null ? stats.regen.GetValue() : 0).ToString());
				break;
		}
	}

	public string[] SetFaction()
	{
		var regions = DelusionRegions.Instance;
		string repText = regions != null ? regions.GetFactionRepAsString(typeIfFaction) : "Neutral";
		return new[] { typeIfFaction.ToString(), repText };
	}

	private void SetCoreStat()
	{
		var stats = Stats();
		if (stats == null)
		{
			NullifyValues();
			return;
		}
		int value = 0;
		string title = "";
		switch (typeIfStat)
		{
			case CharSlotStatType.Delusions:
				value = stats.delusions;
				title = GetText("DELUSIONS");
				break;
			case CharSlotStatType.Might:
				value = stats.might != null ? stats.might.GetValue(true) : 0;
				title = GetText("STAT_MIGHT");
				break;
			case CharSlotStatType.Guile:
				value = stats.guile != null ? stats.guile.GetValue(true) : 0;
				title = GetText("STAT_GUILE");
				break;
			case CharSlotStatType.Wisdom:
				value = stats.wisdom != null ? stats.wisdom.GetValue(true) : 0;
				title = GetText("STAT_WISDOM");
				break;
			case CharSlotStatType.Persona:
				value = stats.persona != null ? stats.persona.GetValue(true) : 0;
				title = GetText("STAT_PERSONA");
				break;
		}
		if (nameText != null) nameText.text = title;
		contextTitle = title;
		contextString = title;
		SetAmountText(value);
		if (slider != null) slider.normalizedValue = Mathf.Clamp01(value / 10f);
	}

	private void SetSkillStat()
	{
		var stats = Stats();
		if (stats == null)
		{
			NullifyValues();
			return;
		}
		switch (typeIfSkill)
		{
			case CharSlotSkillType.Armour:
				SetSkillValues(GetText("STAT_ARMOUR"), "", stats.armour);
				break;
			case CharSlotSkillType.Weapon1:
				SetWeaponDamage(0);
				break;
			case CharSlotSkillType.Weapon2:
				SetWeaponDamage(1);
				break;
			case CharSlotSkillType.Attack:
				SetSkillValues(GetText("STAT_DAMAGE"), "", stats.damage);
				break;
			case CharSlotSkillType.Defence:
				SetSkillValues(GetText("STAT_DEFENCE"), "", stats.defence);
				break;
			case CharSlotSkillType.Lockpick:
				SetSkillValues(GetText("STAT_LOCKPICK"), "", stats.lockpick);
				break;
			case CharSlotSkillType.Agility:
				SetSkillValues(GetText("STAT_AGILITY"), "", stats.agility);
				break;
			case CharSlotSkillType.Lore:
				SetSkillValues(GetText("STAT_LORE"), "", stats.lore);
				break;
			case CharSlotSkillType.Cast:
				SetSkillValues(GetText("STAT_CASTING"), "", stats.casting);
				break;
			case CharSlotSkillType.Charm:
				SetSkillValues(GetText("STAT_CHARM"), "", stats.charm);
				break;
			case CharSlotSkillType.Barter:
				SetSkillValues(GetText("STAT_BARTER"), "", stats.barter);
				break;
			default:
				NullifyValues();
				break;
		}
	}

	private void SetAmountText(int value)
	{
		if (amountText != null)
		{
			amountText.text = value.ToString();
		}
	}

	private string GetText(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return "";
		}
		var tf = DelusionTextFiles.Instance;
		return tf != null ? tf.GetText(key) : key;
	}

	private void SetWeaponDamage(int slot)
	{
		var stats = Stats();
		if (stats == null)
		{
			NullifyValues();
			return;
		}
		var stat = slot == 1 ? stats.weapon2Damage : stats.weapon1Damage;
		SetSkillValues(GetText(slot == 1 ? "STAT_WEAPON2" : "STAT_WEAPON1"), "", stat);
	}

	private void SetSkillValues(string title, string context, Stat stat)
	{
		if (nameText != null) nameText.text = title ?? "";
		contextTitle = title ?? "";
		contextString = context ?? "";
		int value = stat != null ? stat.GetValue() : 0;
		SetAmountText(value);
		if (slider != null) slider.normalizedValue = Mathf.Clamp01(value / 30f);
		BuffColouredText(stat, amountText);
	}

	private void BuffColouredText(Stat stat, Text text)
	{
		if (text == null)
		{
			return;
		}
		if (stat == null)
		{
			text.color = normalColour == default(Color) ? Color.white : normalColour;
			return;
		}
		int withBuffs = stat.GetValue();
		int noBuffs = stat.GetValueNoBuffs();
		if (withBuffs > noBuffs)
		{
			text.color = goodColour == default(Color) ? Color.green : goodColour;
		}
		else if (withBuffs < noBuffs)
		{
			text.color = badColour == default(Color) ? Color.red : badColour;
		}
		else
		{
			text.color = normalColour == default(Color) ? Color.white : normalColour;
		}
	}

	private void SetStatusValues(string title, string context, string value)
	{
		if (nameText != null) nameText.text = title ?? "";
		contextTitle = title ?? "";
		contextString = context ?? "";
		if (amountText != null) amountText.text = value ?? "";
	}

	private void SetStoryValues(string title, string context, Sprite newSprite)
	{
		if (nameText != null) nameText.text = title ?? "";
		contextTitle = title ?? "";
		contextString = context ?? "";
		if (image != null)
		{
			image.sprite = newSprite != null ? newSprite : nullSprite;
			image.enabled = image.sprite != null;
		}
		if (slider != null) slider.normalizedValue = 0f;
	}

	private void SetFactionValues(Factions faction)
	{
		var regions = DelusionRegions.Instance;
		int value = regions != null ? regions.GetFactionFact(faction) : 0;
		string rep = regions != null ? regions.GetFactionRepAsString(faction) : "Neutral";
		if (nameText != null) nameText.text = faction.ToString();
		contextTitle = faction.ToString();
		contextString = rep;
		SetAmountText(value);
		if (slider != null)
		{
			int max = regions != null && regions.maxReputation > 0 ? regions.maxReputation : 100;
			slider.normalizedValue = Mathf.Clamp01((value + max) / (float)(max * 2));
		}
		if (amountText != null)
		{
			amountText.color = value > 0 ? (goodColour == default(Color) ? Color.green : goodColour)
				: value < 0 ? (badColour == default(Color) ? Color.red : badColour)
				: (normalColour == default(Color) ? Color.white : normalColour);
		}
	}

	private void SetFactStat()
	{
		string title = GetText(factTextID);
		if (nameText != null) nameText.text = title;
		contextTitle = title;
		contextString = title;
		int value = 0;
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null && !string.IsNullOrEmpty(factString))
		{
			int intValue;
			bool boolValue;
			if (save.Facts.GetFact(factString, out intValue))
			{
				value = intValue;
			}
			else if (save.Facts.GetFact(factString, out boolValue))
			{
				value = boolValue ? 1 : 0;
			}
		}
		SetAmountText(value);
		if (slider != null) slider.normalizedValue = Mathf.Clamp01(value / 10f);
	}

	public virtual void OnItemChange()
	{
		RefreshValues();
	}

	private void OnDisable()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && m_subscribedStats)
		{
			ds.OnStatsRefreshed -= RefreshValues;
			m_subscribedStats = false;
		}
	}

	protected virtual void OnValidate()
	{
		// Редакторная валидация: не трогаем сериализацию, только перерисовка при доступности статов.
		if (Application.isPlaying)
		{
			RefreshValues();
		}
	}

	private void ShowTooltip()
	{
		if (infoContextual != null)
		{
			infoContextual.ShowGeneralTooltip(contextTitle, contextString);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isPointerOver = true;
		ShowTooltip();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isPointerOver = false;
		if (infoContextual != null)
		{
			infoContextual.HideTooltip();
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		ShowTooltip();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (infoContextual != null)
		{
			infoContextual.HideTooltip();
		}
	}
}
