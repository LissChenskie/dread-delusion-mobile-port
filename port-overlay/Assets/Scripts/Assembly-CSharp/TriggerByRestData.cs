using System;

[Serializable]
public class TriggerByRestData
{
	public bool waitingForRest;

	public bool restCompleted;

	private bool isChangedFromDefault;

	// Порт (batch66): состояние ожидания отдыха.
	public void ChangeWaitingForRest(bool newValue)
	{
		waitingForRest = newValue;
		isChangedFromDefault = true;
	}

	public void ChangeRestCompleted(bool newValue)
	{
		restCompleted = newValue;
		isChangedFromDefault = true;
	}

	public bool CheckDefaultChanged()
	{
		return isChangedFromDefault;
	}
}
