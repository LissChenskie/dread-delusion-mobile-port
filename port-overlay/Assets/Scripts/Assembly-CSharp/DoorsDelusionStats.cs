using System;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class DoorsDelusionStats : MonoBehaviour
{
	public enum IsLocked
	{
		Unlocked = 0,
		Locked = 1,
		Barred = 2,
		Unbarred = 3,
		needItem = 4,
		bridgeUp = 5
	}

	public enum EnemyCanOpen
	{
		Auto = 0,
		Always = 1,
		Never = 2
	}

	public EnemyCanOpen enemyCanOpen;

	public IsLocked isLocked;

	public SkillDifficulty skillDifficulty;

	public string itemNeededID;

	public ItemRarity itemNeededRarity;

	public bool usesRarity;

	public bool destroyItemOnUse;

	internal bool isChangedFromDefault;

	private OffMeshLink link;

	// Порт (batch78): состояние замка + навигационная связь прохода.
	private void Awake()
	{
		if (link == null)
		{
			link = GetComponent<OffMeshLink>();
		}
		RefreshNavLink();
	}

	public void ToggleLock(IsLocked newLock)
	{
		if (isLocked != newLock)
		{
			isChangedFromDefault = true;
		}
		isLocked = newLock;
		RefreshNavLink();
	}

	public bool CheckDefaultChanged()
	{
		return isChangedFromDefault;
	}

	internal void RefreshNavLink()
	{
		if (link != null)
		{
			link.activated = isLocked == IsLocked.Unlocked || isLocked == IsLocked.Unbarred;
		}
	}
}
