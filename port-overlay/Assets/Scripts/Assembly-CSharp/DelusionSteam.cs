using UnityEngine;

// Порт (batch59): Steam-слой на Android — no-op с логами (ачивки живут фактами ACHIEVEMENT_*).
public class DelusionSteam : MonoSingleton<DelusionSteam>
{
	public override void Init()
	{
		Debug.Log("[DelusionSteam] Init (port): Steam disabled on Android");
	}

	public void CheckSteamAchievement(string achievementId)
	{
	bool state = AchievementsInterface.IsUnlocked(achievementId);
	DelusionNote.Instance.DebugAndConsole("[ACHIEVEMENT]: " + achievementId + " CheckStatus: " + state.ToString());
	}

	public override void OnDestroy()
	{
	}
}
