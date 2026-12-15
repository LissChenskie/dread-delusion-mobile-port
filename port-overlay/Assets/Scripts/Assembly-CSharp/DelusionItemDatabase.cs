using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class DelusionItemDatabase : MonoSingleton<DelusionItemDatabase>
{
	[CompilerGenerated]
	private sealed class _003CDelayedParse_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedParse_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("DATABASE FILES")]
	public ItemDatabaseData database;

	public TextAsset textDatabaseMaster;

	public TextAsset textItemDescriptions_English;

	public TextAsset textItemDescriptions_French;

	public TextAsset textItemDescriptions_German;

	public TextAsset textItemDescriptions_Spanish;

	public TextAsset alchemyComboData;

	public TextAsset playerHouseUpgradeData;

	[HideInInspector]
	public ItemUpgradeData itemUpgradeData;

	[Header("Default Null Sprite")]
	public Sprite defaultSprite;

	[Header("Icon Sprites")]
	public Sprite[] iconSprites;

	[Header("Emblem Sprites")]
	public Sprite[] emblemSprites;

	[Header("Weapon Sprites")]
	public Sprite[] weaponSprites;

	[Header("Armour Sprites")]
	public Sprite[] armourSprites;

	[Header("Accessory Sprites")]
	public Sprite[] accessorySprites;

	[Header("Useable Sprites")]
	public Sprite[] useableSprites;

	[Header("Spell Sprites")]
	public Sprite[] spellSprites;

	[Header("Key Sprites")]
	public Sprite[] keySprites;

	[Header("Factions / Quests")]
	public Sprite[] factionSprites;

	[Header("Big Illustrations")]
	public Sprite[] illuSprites;

	public Dictionary<string, Sprite> itemSpriteDict;

	public Dictionary<string, string[]> itemDescriptionDict;

	public Dictionary<string, string[]> itemNameDict;

	private Dictionary<DelusionLanguage, Dictionary<string, string[]>> itemNameLocalizations;

	private Dictionary<DelusionLanguage, Dictionary<string, string[]>> itemDescriptionLocalizations;

	private readonly StringBuilder sb;

	// Порт (batch43): ленивый однократный парсинг мастер-текстов базы предметов.
	// Форматы вскрыты по ассетам Resources/delusion_itemdatabase/* :
	// master — 15 колонок (|), тексты — id + пары имя/описание по редкостям, '#' = перенос строки.
	private bool m_parsed;

	private static string Field(string[] fields, int i)
	{
		return fields != null && i >= 0 && i < fields.Length ? fields[i] : "";
	}

	private static T ParseEnumOr<T>(string text, T fallback) where T : struct
	{
		T value;
		return Enum.TryParse<T>(text != null ? text.Trim() : "", true, out value) ? value : fallback;
	}

	private static int[] ParseInts(string csv)
	{
		if (string.IsNullOrWhiteSpace(csv))
		{
			return new int[0];
		}
		var parts = csv.Split(',');
		var result = new List<int>();
		foreach (var p in parts)
		{
			int v;
			if (int.TryParse(p.Trim(), out v))
			{
				result.Add(v);
			}
		}
		return result.ToArray();
	}

	private static float ParseFloatOr(string text, float fallback)
	{
		float v;
		return float.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : fallback;
	}

	private void EnsureParsed()
	{
		if (m_parsed)
		{
			return;
		}
		try
		{
			if (textDatabaseMaster != null)
			{
				ParseItemData(textDatabaseMaster);
			}
			ParseLanguageData();
			if (alchemyComboData != null)
			{
				ParseAlchemyComboData(alchemyComboData);
			}
			if (playerHouseUpgradeData != null)
			{
				ParsePlayerHouseData(playerHouseUpgradeData);
			}
			GenerateSpriteDictionary();
			m_parsed = true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionItemDatabase] lazy parse failed: {ex.Message}");
		}
	}

	public override void Init()
	{
		EnsureParsed();
		int count = database != null && database.itemDatabaseDictionary != null ? database.itemDatabaseDictionary.Count : 0;
		UnityEngine.Debug.Log($"[DelusionItemDatabase] Init (port): {count} items parsed");
	}

	[IteratorStateMachine(typeof(_003CDelayedParse_003Ed__27))]
	private IEnumerator DelayedParse()
	{
		return null;
	}

	private void ParseLanguageData()
	{
		if (itemNameLocalizations == null)
		{
			itemNameLocalizations = new Dictionary<DelusionLanguage, Dictionary<string, string[]>>();
		}
		if (itemDescriptionLocalizations == null)
		{
			itemDescriptionLocalizations = new Dictionary<DelusionLanguage, Dictionary<string, string[]>>();
		}
		LoadItemLocalizations(DelusionLanguage.English, textItemDescriptions_English);
		LoadItemLocalizations(DelusionLanguage.French, textItemDescriptions_French);
		LoadItemLocalizations(DelusionLanguage.German, textItemDescriptions_German);
		LoadItemLocalizations(DelusionLanguage.Spanish, textItemDescriptions_Spanish);
		SetActiveItemLocalizations();
		UpdateItemText();
	}

	private void GenerateSpriteDictionary()
	{
		if (itemSpriteDict == null)
		{
			itemSpriteDict = new Dictionary<string, Sprite>();
		}
		Sprite[][] groups = new Sprite[][]
		{
			iconSprites, emblemSprites, weaponSprites, armourSprites, accessorySprites,
			useableSprites, spellSprites, keySprites, factionSprites, illuSprites
		};
		foreach (var group in groups)
		{
			if (group == null)
			{
				continue;
			}
			foreach (var s in group)
			{
				if (s != null)
				{
					AddSprite(s.name, s);
				}
			}
		}
		if (defaultSprite != null)
		{
			AddSprite(defaultSprite.name, defaultSprite);
		}
	}

	private void AddSprite(string spriteName, Sprite spriteToAdd)
	{
		if (string.IsNullOrEmpty(spriteName) || spriteToAdd == null)
		{
			return;
		}
		if (itemSpriteDict == null)
		{
			itemSpriteDict = new Dictionary<string, Sprite>();
		}
		if (!itemSpriteDict.ContainsKey(spriteName))
		{
			itemSpriteDict[spriteName] = spriteToAdd;
		}
	}

	public void ParseItemData(TextAsset textDatabase)
	{
		if (textDatabase == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionItemDatabase] ParseItemData (port): null TextAsset");
			return;
		}
		if (database == null)
		{
			database = ScriptableObject.CreateInstance<ItemDatabaseData>();
		}
		if (database.itemDatabaseDictionary == null)
		{
			database.itemDatabaseDictionary = new Dictionary<string, Item>();
		}
		if (database.itemDEBUG_List == null)
		{
			database.itemDEBUG_List = new List<Item>();
		}
		string[] lines = textDatabase.text.Split('\n');
		foreach (string rawLine in lines)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			string[] f = line.Split('|');
			if (f.Length < 12)
			{
				continue;
			}
			string id = Field(f, 0).Trim().Trim('"');
			string categoryText = Field(f, 1).Trim();
			// Шапка/комментарии таблицы: пустой или не-енуный category — не предмет.
			ItemCategory category;
			if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(categoryText) || !Enum.TryParse<ItemCategory>(categoryText, true, out category))
			{
				continue;
			}
			var item = new Item();
			item.itemID = id;
			item.itemCategory = category;
			item.subItemCategory = ParseEnumOr<SubItemCategory>(Field(f, 2), SubItemCategory.None);
			if (!string.IsNullOrWhiteSpace(Field(f, 3)))
			{
				var sprites = new List<string>();
				foreach (var sp in Field(f, 3).Split(','))
				{
					string t = sp.Trim();
					if (t.Length > 0)
					{
						sprites.Add(t);
					}
				}
				item.spriteIDs = sprites.ToArray();
			}
			item.statValues = ParseInts(Field(f, 4));
			item.isStackable = string.Equals(Field(f, 5).Trim(), "Yes", StringComparison.OrdinalIgnoreCase);
			item.buyValues = ParseInts(Field(f, 6));
			item.isSellable = false;
			foreach (int bv in item.buyValues)
			{
				if (bv > 0)
				{
					item.isSellable = true;
					break;
				}
			}
			item.castTime = ParseFloatOr(Field(f, 7), 0f);
			item.isAlchemyIngredient = string.Equals(Field(f, 9).Trim(), "Yes", StringComparison.OrdinalIgnoreCase);
			item.hasRarity = string.Equals(Field(f, 10).Trim(), "Yes", StringComparison.OrdinalIgnoreCase);
			item.sellCategory = ParseEnumOr<SellCategory>(Field(f, 11), SellCategory.None);
			item.skillModifier = ParseEnumOr<SkillType>(Field(f, 12), SkillType.None);
			int modAmt;
			item.skillModAmount = int.TryParse(Field(f, 13).Trim(), out modAmt) ? modAmt : 0;
			item.skillModMultiplier = ParseFloatOr(Field(f, 14), 0f);
			item.usableEquip = item.subItemCategory != SubItemCategory.None;
			database.itemDatabaseDictionary[id] = item;
			database.itemDEBUG_List.Add(item);
		}
	}

	private void LoadItemLocalizations(DelusionLanguage language, TextAsset textDescriptions)
	{
		if (textDescriptions == null)
		{
			return;
		}
		var names = new Dictionary<string, string[]>();
		var descriptions = new Dictionary<string, string[]>();
		string[] lines = textDescriptions.text.Split('\n');
		foreach (string rawLine in lines)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			string[] f = line.Split('|');
			if (f.Length < 3)
			{
				continue;
			}
			string id = Field(f, 0).Trim().Trim('"');
			if (string.IsNullOrEmpty(id))
			{
				continue;
			}
			var nameArr = new string[7];
			var descArr = new string[7];
			for (int r = 0; r < 7; r++)
			{
				nameArr[r] = Field(f, 1 + r * 2);
				descArr[r] = BuildItemDescription(Field(f, 2 + r * 2));
			}
			names[id] = nameArr;
			descriptions[id] = descArr;
		}
		if (itemNameLocalizations == null)
		{
			itemNameLocalizations = new Dictionary<DelusionLanguage, Dictionary<string, string[]>>();
		}
		if (itemDescriptionLocalizations == null)
		{
			itemDescriptionLocalizations = new Dictionary<DelusionLanguage, Dictionary<string, string[]>>();
		}
		itemNameLocalizations[language] = names;
		itemDescriptionLocalizations[language] = descriptions;
	}

	private void SetActiveItemLocalizations()
	{
		// Активный язык пока English (выбор языка — batch настроек); фолбэк на первый загруженный.
		Dictionary<string, string[]> names;
		Dictionary<string, string[]> descriptions;
		if (itemNameLocalizations != null && itemNameLocalizations.TryGetValue(DelusionLanguage.English, out names))
		{
			itemNameDict = names;
		}
		if (itemDescriptionLocalizations != null && itemDescriptionLocalizations.TryGetValue(DelusionLanguage.English, out descriptions))
		{
			itemDescriptionDict = descriptions;
		}
	}

	private void UpdateItemText()
	{
		if (database == null || database.itemDatabaseDictionary == null)
		{
			return;
		}
		foreach (var kv in database.itemDatabaseDictionary)
		{
			if (kv.Value == null)
			{
				continue;
			}
			string[] names;
			if (itemNameDict != null && itemNameDict.TryGetValue(kv.Key, out names))
			{
				kv.Value.itemNames = names;
			}
			string[] descriptions;
			if (itemDescriptionDict != null && itemDescriptionDict.TryGetValue(kv.Key, out descriptions))
			{
				kv.Value.itemDescriptions = descriptions;
			}
		}
	}

	private void ParseAlchemyComboData(TextAsset textDatabase)
	{
		if (textDatabase == null)
		{
			return;
		}
		if (database == null)
		{
			database = ScriptableObject.CreateInstance<ItemDatabaseData>();
		}
		if (database.alchemyMasterComboList == null)
		{
			database.alchemyMasterComboList = new List<AlchemyCombo>();
		}
		string[] lines = textDatabase.text.Split('\n');
		bool headerDone = false;
		foreach (string rawLine in lines)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			if (!headerDone)
			{
				// Первые две строки — пояснение редкостей и шапка колонок.
				if (line.StartsWith("item rarities") || line.StartsWith("END ITEM"))
				{
					if (line.StartsWith("END ITEM"))
					{
						headerDone = true;
					}
					continue;
				}
				headerDone = true;
			}
			string[] f = line.Split('|');
			if (f.Length < 6)
			{
				continue;
			}
			var combo = new AlchemyCombo(Field(f, 0).Trim(), ConvertStringToRarity(Field(f, 1)), Field(f, 2).Trim(), ConvertStringToRarity(Field(f, 3)), CheckIfAcceptsAnyRarity(Field(f, 3)), Field(f, 4).Trim(), ConvertStringToRarity(Field(f, 5)), CheckIfAcceptsAnyRarity(Field(f, 5)));
			// Конструктор базы пустой (тело не перенесено) — поля выставляем явно.
			combo.itemID_End = Field(f, 0).Trim();
			combo.itemRarity_End = ConvertStringToRarity(Field(f, 1));
			combo.itemID_A = Field(f, 2).Trim();
			combo.itemRarity_A = ConvertStringToRarity(Field(f, 3));
			combo.itemA_AcceptsAnyRarity = CheckIfAcceptsAnyRarity(Field(f, 3));
			combo.itemID_B = Field(f, 4).Trim();
			combo.itemRarity_B = ConvertStringToRarity(Field(f, 5));
			combo.itemB_AcceptsAnyRarity = CheckIfAcceptsAnyRarity(Field(f, 5));
			database.alchemyMasterComboList.Add(combo);
		}
		UnityEngine.Debug.Log($"[DelusionItemDatabase] alchemy combos parsed: {database.alchemyMasterComboList.Count}");
	}

	private ItemRarity ConvertStringToRarity(string rarityNumber)
	{
		if (string.IsNullOrWhiteSpace(rarityNumber) || CheckIfAcceptsAnyRarity(rarityNumber))
		{
			return ItemRarity.Poor;
		}
		int n;
		if (int.TryParse(rarityNumber.Trim(), out n))
		{
			if (n < 0)
			{
				return ItemRarity.Poor;
			}
			if (n > (int)ItemRarity.Emberian)
			{
				return ItemRarity.Emberian;
			}
			return (ItemRarity)n;
		}
		ItemRarity parsed;
		return Enum.TryParse<ItemRarity>(rarityNumber.Trim(), true, out parsed) ? parsed : ItemRarity.Poor;
	}

	private bool CheckIfAcceptsAnyRarity(string rarityNumber)
	{
		if (string.IsNullOrWhiteSpace(rarityNumber))
		{
			return true;
		}
		string t = rarityNumber.Trim();
		return t == "-1" || string.Equals(t, "any", StringComparison.OrdinalIgnoreCase);
	}

	private void ParsePlayerHouseData(TextAsset textDatabase)
	{
		if (textDatabase == null)
		{
			return;
		}
		if (database == null)
		{
			database = ScriptableObject.CreateInstance<ItemDatabaseData>();
		}
		if (database.playerHouseUpgradeData == null)
		{
			database.playerHouseUpgradeData = new List<PlayerHouseUpgradeMats>();
		}
		string[] lines = textDatabase.text.Split('\n');
		bool headerDone = false;
		foreach (string rawLine in lines)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			if (!headerDone)
			{
				if (line.StartsWith("item rarities") || line.StartsWith("0 House ID"))
				{
					if (line.StartsWith("0 House ID"))
					{
						headerDone = true;
					}
					continue;
				}
				headerDone = true;
			}
			string[] f = line.Split('|');
			if (f.Length < 7)
			{
				continue;
			}
			var mats = new List<ItemUpgradeMats>();
			for (int slot = 0; slot < 3; slot++)
			{
				string mid = Field(f, 4 + slot * 3).Trim();
				if (string.IsNullOrEmpty(mid))
				{
					var empty = new ItemUpgradeMats(true);
					empty.noItem = true;
					empty.itemID = null;
					empty.rarity = ItemRarity.Poor;
					empty.amount = 0;
					mats.Add(empty);
				}
				else
				{
					int amt;
					var m = new ItemUpgradeMats(mid, ConvertStringToRarity(Field(f, 5 + slot * 3)), int.TryParse(Field(f, 6 + slot * 3).Trim(), out amt) ? amt : 0);
					m.noItem = false;
					m.itemID = mid;
					m.rarity = ConvertStringToRarity(Field(f, 5 + slot * 3));
					m.amount = int.TryParse(Field(f, 6 + slot * 3).Trim(), out amt) ? amt : 0;
					mats.Add(m);
				}
			}
			int lvl;
			int coin;
			var entry = new PlayerHouseUpgradeMats(Field(f, 0).Trim(), Field(f, 1).Trim(), int.TryParse(Field(f, 2).Trim(), out lvl) ? lvl : 0, int.TryParse(Field(f, 3).Trim(), out coin) ? coin : 0, mats.ToArray());
			entry.houseID = Field(f, 0).Trim();
			entry.sectionID = Field(f, 1).Trim();
			entry.upgradeLevel = int.TryParse(Field(f, 2).Trim(), out lvl) ? lvl : 0;
			entry.coinsNeeded = int.TryParse(Field(f, 3).Trim(), out coin) ? coin : 0;
			entry.itemsNeeded = mats.ToArray();
			database.playerHouseUpgradeData.Add(entry);
		}
		UnityEngine.Debug.Log($"[DelusionItemDatabase] player house upgrades parsed: {database.playerHouseUpgradeData.Count}");
	}

	private string BuildItemDescription(string itemDescription)
	{
		// '#' в таблицах текстов = перенос строки (шапка файла описаний).
		return itemDescription != null ? itemDescription.Replace("#", "\n") : null;
	}

	public Sprite ReturnSprite(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return defaultSprite;
		}
		if (itemSpriteDict == null)
		{
			GenerateSpriteDictionary();
		}
		Sprite sprite;
		if (itemSpriteDict != null && itemSpriteDict.TryGetValue(key, out sprite))
		{
			return sprite;
		}
		return defaultSprite;
	}

	public Item GetItem(string itemID)
	{
		if (string.IsNullOrEmpty(itemID))
		{
			return null;
		}
		if (database == null || database.itemDatabaseDictionary == null || database.itemDatabaseDictionary.Count == 0)
		{
			EnsureParsed();
		}
		Item item;
		if (database != null && database.itemDatabaseDictionary != null && database.itemDatabaseDictionary.TryGetValue(itemID, out item))
		{
			return item;
		}
		return null;
	}

	public List<PlayerHouseUpgradeMats> GetPlayerHouseUpgrades(string houseID)
	{
		var result = new List<PlayerHouseUpgradeMats>();
		if (database == null || database.playerHouseUpgradeData == null || database.playerHouseUpgradeData.Count == 0)
		{
			if (playerHouseUpgradeData != null)
			{
				ParsePlayerHouseData(playerHouseUpgradeData);
			}
		}
		if (database != null && database.playerHouseUpgradeData != null)
		{
			foreach (var entry in database.playerHouseUpgradeData)
			{
				if (entry != null && entry.houseID == houseID)
				{
					result.Add(entry);
				}
			}
		}
		return result;
	}

	// Порт (batch62): материалы апгрейда по тиру редкости. Исходная таблица ItemUpgradeData
	// в ассетах не найдена (вероятно хардкод в оригинальном Init) — дефолты ниже приблизительные
	// (ore/thread по растущим количествам); поля структуры сохранены 1:1.
	public ItemUpgradeMats GetUpgradeMatsFor(ItemInstance fromItem, ItemRarity toRarity)
	{
		if (itemUpgradeData == null)
		{
			BuildDefaultUpgradeData();
		}
		var result = new ItemUpgradeMats(true);
		if (itemUpgradeData == null || fromItem == null || fromItem.item == null || toRarity <= fromItem.rarity)
		{
			return result;
		}
		var d = itemUpgradeData;
		ItemUpgradeMats chosen = null;
		switch (fromItem.item.subItemCategory)
		{
			case SubItemCategory.Weapon:
				if (fromItem.barterValue == ItemInstance.BarterValue.Cheap)
				{
					chosen = toRarity == ItemRarity.Common ? d.weaponCommonCheap : toRarity == ItemRarity.Fine ? d.weaponFineCheap : toRarity == ItemRarity.Emberian ? d.weaponEmberianCheap : d.weaponFineCheap;
				}
				else if (fromItem.barterValue == ItemInstance.BarterValue.Expensive)
				{
					chosen = toRarity == ItemRarity.Common ? d.weaponCommonExpensive : toRarity == ItemRarity.Fine ? d.weaponFineExpensive : toRarity == ItemRarity.Emberian ? d.weaponEmberianExpensive : d.weaponFineExpensive;
				}
				else
				{
					switch (toRarity)
					{
						case ItemRarity.Common: chosen = d.weaponCommon; break;
						case ItemRarity.Fine: chosen = d.weaponFine; break;
						case ItemRarity.Shroomweave: chosen = d.weaponShroom; break;
						case ItemRarity.Clockwork: chosen = d.weaponClockwork; break;
						case ItemRarity.Void: chosen = d.weaponVoid; break;
						case ItemRarity.Emberian: chosen = d.weaponEmberian; break;
					}
				}
				break;
			case SubItemCategory.Head:
				chosen = toRarity <= ItemRarity.Common ? d.hatsCommon : d.hatsFine;
				break;
			case SubItemCategory.Body:
				chosen = toRarity <= ItemRarity.Common ? d.clothingCommon : toRarity == ItemRarity.Fine ? d.clothingFine : toRarity == ItemRarity.Emberian ? d.armourEmberian : d.armourFine;
				break;
			default:
				chosen = toRarity <= ItemRarity.Common ? d.armourCommon : toRarity <= ItemRarity.Void ? d.armourFine : d.armourEmberian;
				break;
		}
		if (chosen == null)
		{
			return result;
		}
		result.noItem = chosen.noItem;
		result.itemID = chosen.itemID;
		result.rarity = chosen.rarity;
		result.amount = chosen.amount;
		return result;
	}

	private void BuildDefaultUpgradeData()
	{
		var d = new ItemUpgradeData();
		d.itemNull = new ItemUpgradeMats(true);
		d.weaponCommon = new ItemUpgradeMats("ore", ItemRarity.Common, 2);
		d.weaponFine = new ItemUpgradeMats("ore", ItemRarity.Fine, 3);
		d.weaponShroom = new ItemUpgradeMats("ore", ItemRarity.Shroomweave, 2);
		d.weaponClockwork = new ItemUpgradeMats("ore", ItemRarity.Clockwork, 2);
		d.weaponVoid = new ItemUpgradeMats("ore", ItemRarity.Void, 2);
		d.weaponEmberian = new ItemUpgradeMats("ore", ItemRarity.Emberian, 3);
		d.weaponCommonCheap = new ItemUpgradeMats("ore", ItemRarity.Common, 1);
		d.weaponFineCheap = new ItemUpgradeMats("ore", ItemRarity.Fine, 2);
		d.weaponEmberianCheap = new ItemUpgradeMats("ore", ItemRarity.Emberian, 2);
		d.weaponCommonExpensive = new ItemUpgradeMats("ore", ItemRarity.Common, 3);
		d.weaponFineExpensive = new ItemUpgradeMats("ore", ItemRarity.Fine, 5);
		d.weaponEmberianExpensive = new ItemUpgradeMats("ore", ItemRarity.Emberian, 5);
		d.armourCommon = new ItemUpgradeMats("thread", ItemRarity.Common, 2);
		d.armourFine = new ItemUpgradeMats("thread", ItemRarity.Common, 4);
		d.armourEmberian = new ItemUpgradeMats("ore", ItemRarity.Emberian, 2);
		d.clothingCommon = new ItemUpgradeMats("thread", ItemRarity.Common, 2);
		d.clothingFine = new ItemUpgradeMats("thread", ItemRarity.Common, 4);
		d.hatsCommon = new ItemUpgradeMats("thread", ItemRarity.Common, 1);
		d.hatsFine = new ItemUpgradeMats("thread", ItemRarity.Common, 3);
		itemUpgradeData = d;
		UnityEngine.Debug.Log("[DelusionItemDatabase] default upgrade mats table built (approximation, original table not in assets)");
	}

	private void RefreshItemFromDatabase(Item newItem, Item databaseItem)
	{
		if (newItem == null || databaseItem == null)
		{
			return;
		}
		newItem.itemID = databaseItem.itemID;
		newItem.itemNames = databaseItem.itemNames;
		newItem.itemCategory = databaseItem.itemCategory;
		newItem.subItemCategory = databaseItem.subItemCategory;
		newItem.sellCategory = databaseItem.sellCategory;
		newItem.spriteIDs = databaseItem.spriteIDs;
		newItem.itemDescriptions = databaseItem.itemDescriptions;
		newItem.isStackable = databaseItem.isStackable;
		newItem.isSellable = databaseItem.isSellable;
		newItem.hasRarity = databaseItem.hasRarity;
		newItem.usableEquip = databaseItem.usableEquip;
		newItem.isAlchemyIngredient = databaseItem.isAlchemyIngredient;
		newItem.buyValues = databaseItem.buyValues;
		newItem.statValues = databaseItem.statValues;
		newItem.castTime = databaseItem.castTime;
		newItem.skillModifier = databaseItem.skillModifier;
		newItem.skillModAmount = databaseItem.skillModAmount;
		newItem.skillModMultiplier = databaseItem.skillModMultiplier;
	}
}
