public class FactToggleDebug : UsableBase
{
	public string factToToggle;

	public bool factValue;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				CheckFactBool();
	}

	public override void PlayerUse()
	{
		ToggleFact();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void ToggleFact()
	{
		if (string.IsNullOrEmpty(factToToggle))
				{
					return;
				}
				var save = DelusionSave.Instance;
				if (save == null || save.Facts == null)
				{
					return;
				}
				bool current = false;
				save.Facts.GetFact(factToToggle, out current);
				factValue = !current;
				save.Facts.SetFact(factToToggle, factValue);
				save.TriggerFactEvent();
				UnityEngine.Debug.Log($"[FactToggleDebug] '{factToToggle}' = {factValue}");
	}

	private void CheckFactBool()
	{
		if (string.IsNullOrEmpty(factToToggle))
				{
					return;
				}
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(factToToggle, out factValue);
				}
	}
}
