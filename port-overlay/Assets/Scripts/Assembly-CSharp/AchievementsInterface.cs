using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Kittehface.Framework20;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class AchievementsInterface : SingletonBehaviour<AchievementsInterface>
{
	[CompilerGenerated]
	private sealed class _003CInitialize_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CInitialize_003Ed__13(int _003C_003E1__state)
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
			throw new System.NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CInitializeCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AchievementsInterface _003C_003E4__this;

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
		public _003CInitializeCoroutine_003Ed__14(int _003C_003E1__state)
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
			throw new System.NotSupportedException();
		}
	}

	private Profiles.Profile achievementProfile;

	[Space]
	[Header("AchievementsInterface")]
	[SerializeField]
	private bool simulatePlatinum;

	[SerializeField]
	private AchievementData simulatedPlatinumAchievement;

	[SerializeField]
	private List<AchievementData> achievementData;

	private List<AchievementData> platformAchievementData;

	private List<string> platformAchievementIds;

	private static bool initialized;

	private static bool initializing;

	private bool achievementsLoaded;

	private int achievementGetCount;

	private Dictionary<string, bool> unlockedAchievements;

	protected override void Awake()
	{
		instance = this;
				initialized = true;
				achievementsLoaded = true;
				if (unlockedAchievements == null)
				{
					unlockedAchievements = new Dictionary<string, bool>();
				}
				if (achievementData != null)
				{
					foreach (var data in achievementData)
					{
						if (data == null)
						{
							continue;
						}
						string achName = data.AchievementName;
						if (!string.IsNullOrEmpty(achName))
						{
							unlockedAchievements[achName] = PlayerPrefs.GetInt("PortAchievement_" + achName, 0) != 0;
						}
					}
				}
				CheckSimulatedPlatinumAchievement();
				UnityEngine.Debug.Log("[AchievementsInterface] initialized (port: PlayerPrefs-backed, Steam no-op)");
	}

	private void Platform_OnRequestAchievementsLoad(List<object> pendingLoads)
	{
		achievementsLoaded = true;
				UnityEngine.Debug.Log("[AchievementsInterface] platform load requested (port no-op)");
	}

	[IteratorStateMachine(typeof(_003CInitialize_003Ed__13))]
	private static IEnumerator Initialize()
	{
	yield return instance.StartCoroutine(instance.InitializeCoroutine());
	}

	[IteratorStateMachine(typeof(_003CInitializeCoroutine_003Ed__14))]
	private IEnumerator InitializeCoroutine()
	{
	// Оригинал: Steam Kittehface (Profiles/UserDataInterface.SetAchievementsSaveFile/Achievements.LoadAchievements) — на Android отсутствует; порт грузит PlayerPrefs в Awake, здесь сохраняю форму оригинала (сброс флагов загрузки + Loaded-колбэк).
	yield return null;
	achievementsLoaded = false;
	achievementGetCount = 0;
	Achievements_OnAchievementsLoaded(null, true);
	while (!achievementsLoaded) yield return null;
	}

	private void Achievements_OnAchievementsLoaded(Profiles.Profile profile, bool success)
	{
		achievementsLoaded = success;
				if (success)
				{
					UnityEngine.Debug.Log("[AchievementsInterface] achievements loaded");
				}
	}

	private void Achievements_OnAchievementRetrieved(Profiles.Profile profile, IAchievement achievement)
	{
	if (profile == achievementProfile)
	{
		achievementGetCount++;
		if (achievement != null)
		{
			if (unlockedAchievements.ContainsKey(achievement.id))
			{
				unlockedAchievements[achievement.id] = achievement.completed;
			}
			else
			{
				unlockedAchievements.Add(achievement.id, achievement.completed);
			}
		}
		if (achievementGetCount == platformAchievementData.Count)
		{
			Achievements.OnAchievementRetrieved -= Achievements_OnAchievementRetrieved;
		}
	}
	}

	private void Achievements_OnAchievementUnlocked(Profiles.Profile profile, IAchievement achievement)
	{
	if (achievement != null)
	{
		if (unlockedAchievements.ContainsKey(achievement.id))
		{
			unlockedAchievements[achievement.id] = achievement.completed;
		}
		else
		{
			unlockedAchievements.Add(achievement.id, achievement.completed);
		}
	}
	CheckSimulatedPlatinumAchievement();
	}

	private void CheckSimulatedPlatinumAchievement()
	{
		if (!simulatePlatinum)
				{
					return;
				}
				string platinumId = simulatedPlatinumAchievement != null ? simulatedPlatinumAchievement.AchievementName : null;
				if (string.IsNullOrEmpty(platinumId))
				{
					platinumId = "Platinum";
				}
				UnlockAchievement(platinumId);
	}

	private bool IsAchievementValidOnPlatform(AchievementData achievementData)
	{
		if (achievementData == null)
				{
					return false;
				}
				return !string.IsNullOrEmpty(achievementData.AchievementName);
	}

	public static void UnlockAchievement(string achievementID)
	{
		if (string.IsNullOrEmpty(achievementID))
				{
					return;
				}
				bool already = IsUnlocked(achievementID);
				PlayerPrefs.SetInt("PortAchievement_" + achievementID, 1);
				PlayerPrefs.Save();
				var inst = instance;
				if (inst != null)
				{
					if (inst.unlockedAchievements == null)
					{
						inst.unlockedAchievements = new Dictionary<string, bool>();
					}
					if (!inst.unlockedAchievements.ContainsKey(achievementID) || !inst.unlockedAchievements[achievementID])
					{
						inst.achievementGetCount++;
					}
					inst.unlockedAchievements[achievementID] = true;
				}
				if (!already)
				{
					UnityEngine.Debug.Log($"[AchievementsInterface] unlocked '{achievementID}'");
				}
	}

	public static void LockAchievement(string achievementID)
	{
		if (string.IsNullOrEmpty(achievementID))
				{
					return;
				}
				PlayerPrefs.DeleteKey("PortAchievement_" + achievementID);
				PlayerPrefs.Save();
				var inst = instance;
				if (inst != null && inst.unlockedAchievements != null)
				{
					inst.unlockedAchievements[achievementID] = false;
				}
				UnityEngine.Debug.Log($"[AchievementsInterface] locked '{achievementID}'");
	}

	public static void ResetAllPortAchievements()
	{
		var inst = instance;
		if (inst != null)
		{
			if (inst.achievementData != null)
			{
				foreach (var data in inst.achievementData)
				{
					if (data != null && !string.IsNullOrEmpty(data.AchievementName))
					{
						PlayerPrefs.DeleteKey("PortAchievement_" + data.AchievementName);
					}
				}
			}
			if (inst.unlockedAchievements != null)
			{
				foreach (var key in new System.Collections.Generic.List<string>(inst.unlockedAchievements.Keys))
				{
					PlayerPrefs.DeleteKey("PortAchievement_" + key);
					inst.unlockedAchievements[key] = false;
				}
			}
			inst.achievementGetCount = 0;
		}
		PlayerPrefs.Save();
	}

	public static bool IsUnlocked(string achievementID)
	{
		if (string.IsNullOrEmpty(achievementID))
				{
					return false;
				}
				var inst = instance;
				if (inst != null && inst.unlockedAchievements != null && inst.unlockedAchievements.TryGetValue(achievementID, out bool value))
				{
					return value;
				}
				return PlayerPrefs.GetInt("PortAchievement_" + achievementID, 0) != 0;
	}
}
