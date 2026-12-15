using System;

[Serializable]
public class LoreCompletion
{
	public bool allTriggersComplete;

	public bool loreChallengeComplete;

	private bool isChangedFromDefault;

	public void ToggleTriggersComplete(bool newValue)
	{
		allTriggersComplete = newValue;
				isChangedFromDefault = allTriggersComplete || loreChallengeComplete;
	}

	public void ToggleChallengeComplete(bool newValue)
	{
		loreChallengeComplete = newValue;
				isChangedFromDefault = allTriggersComplete || loreChallengeComplete;
	}

	public bool CheckDefaultChanged()
	{
		return isChangedFromDefault;
	}
}
