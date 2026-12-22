using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "CharacterStats", menuName = "CharacterDataObjs/New CharacterStats", order = 3)]
public class CharacterStats : ScriptableObject
{
	public CharBackstoryStat charStoryYouth;

	public CharBackstoryStat charStoryCareer;

	public CharBackstoryStat charStoryDownfall;

	[Header("World State")]
	public CharWorldState charWorldState;

	[Header("Days Played")]
	public int daysPlayed;

	[Header("Difficulty Mode")]
	public bool charHardMode;

	[Header("Alchemy Combos")]
	public List<AlchemyCombo> alchemyIngredientComboList;

	[Header("Important Lists")]
	public List<string> booksReadList;

	public List<string> mapMarkersList;

	public List<string> factionList;

	public List<string> otherStatsList;

	public string lastSavePoint;

	[Header("Player Status")]
	public float currentHealth;

	public float currentMana;

	public float currentStamina;

	public float staminaThreshold;

	public List<Buff> allBuffs;

	public List<Buff> buffsToReload;

	public List<string> simpleBuffs;

	[Header("Core Stats")]
	public int coin;

	public int picks;

	public int maxPicks;

	public int glimmers;

	public int delusions;

	public int totalDelusions;

	public int totalGlimmersGained;

	public int totalAttributePoints;

	public StatCore might;

	public StatCore guile;

	public StatCore wisdom;

	public StatCore persona;

	public Stat armour;

	public Stat weapon1Damage;

	public Stat weapon2Damage;

	public QuickSlot itemQuickSlot;

	public QuickSlot spellQuickSlot;

	public WeaponSlot weaponSlot;

	[Header("Stats")]
	public Stat maxHealth;

	public Stat maxMana;

	public Stat maxStamina;

	public Stat regen;

	[Header("Active Stats")]
	public Stat damage;

	public Stat lockpick;

	public Stat charm;

	public Stat lore;

	[Header("Passive Stats")]
	public Stat defence;

	public Stat agility;

	public Stat casting;

	public Stat barter;

	public List<Stat> allStatsList;

	[Header("Other Checks")]
	public bool playerHasInvJournal;

	public int timesDied;

	// Порт (batch46): сброс баффов и полный ресет прогресса (новая игра).
	public void ClearBuffs()
	{
		if (allBuffs != null)
		{
			allBuffs.Clear();
		}
		if (buffsToReload != null)
		{
			buffsToReload.Clear();
		}
		if (simpleBuffs != null)
		{
			simpleBuffs.Clear();
		}
	}

	public void ResetStats()
	{
		ClearBuffs();
		charWorldState = CharWorldState.NewGame;
		// ISIL ResetStats обнуляет и предысторию. Без этого оставались значения из экспортированного
		// CharacterStats.asset (сейв разработчика), и создание персонажа пропускалось.
		charStoryYouth = CharBackstoryStat.None;
		charStoryCareer = CharBackstoryStat.None;
		charStoryDownfall = CharBackstoryStat.None;
		daysPlayed = 0;
		charHardMode = false;
		coin = 0;
		picks = 0;
		glimmers = 0;
		delusions = 0;
		totalDelusions = 0;
		totalGlimmersGained = 0;
		totalAttributePoints = 0;
		timesDied = 0;
		playerHasInvJournal = false;
		lastSavePoint = null;
		if (booksReadList != null) booksReadList.Clear();
		if (mapMarkersList != null) mapMarkersList.Clear();
		if (factionList != null) factionList.Clear();
		if (otherStatsList != null) otherStatsList.Clear();
		if (alchemyIngredientComboList != null) alchemyIngredientComboList.Clear();
		if (might != null) might.ResetStat();
		if (guile != null) guile.ResetStat();
		if (wisdom != null) wisdom.ResetStat();
		if (persona != null) persona.ResetStat();
		currentHealth = maxHealth != null ? maxHealth.GetValue() : 100f;
		currentMana = maxMana != null ? maxMana.GetValue() : 0f;
		currentStamina = maxStamina != null ? maxStamina.GetValue() : 100f;
		staminaThreshold = currentStamina * 0.25f;
	}
}
