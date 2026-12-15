using UnityEngine;

public class CharCharm : MonoBehaviour
{
	[Header("Charm Fact")]
	public string charmFactID;

	[Header("Charm Rewards")]
	public bool popupsActive;

	public int GlimmersGiven;

	public int CoinGiven;

	public string itemGiven;

	public ItemRarity itemGivenRarity;

	[Header("Task Updated")]
	public string taskID;

	public int taskStage;

	private bool CheckFactID()
	{
		if (string.IsNullOrEmpty(charmFactID))
				{
					return false;
				}
				var save = DelusionSave.Instance;
				bool value = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(charmFactID, out value);
				}
				return value;
	}

	private void SetFactID()
	{
		if (string.IsNullOrEmpty(charmFactID))
				{
					return;
				}
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null)
				{
					save.Facts.SetFact(charmFactID, true);
					save.TriggerFactEvent();
				}
	}

	public void Success()
	{
		SetFactID();
				var ds = DelusionStats.Instance;
				if (ds != null)
				{
					if (GlimmersGiven != 0)
					{
						ds.IncreaseGlimmers(GlimmersGiven, popupsActive, true);
					}
					if (CoinGiven != 0)
					{
						ds.ChangeCoin(CoinGiven, popupsActive, true);
					}
				}
				if (!string.IsNullOrEmpty(itemGiven))
				{
					var inv = DelusionInventory.Instance;
					if (inv != null)
					{
						var item = inv.CreateItem(itemGiven, itemGivenRarity, 1);
						if (item != null)
						{
							inv.StoreItem(item, ItemPopupMode.PopupIfNew, 1, true);
						}
					}
				}
				if (!string.IsNullOrEmpty(taskID))
				{
					var tasks = DelusionTasks.Instance;
					if (tasks != null)
					{
						tasks.TaskStageTrigger(taskID, taskStage, popupsActive);
					}
				}
				UnityEngine.Debug.Log($"[CharCharm] '{name}': charm success fact='{charmFactID}'");
	}

	public void Fail()
	{
		UnityEngine.Debug.Log($"[CharCharm] '{name}': charm failed fact='{charmFactID}'");
				var note = DelusionNote.Instance;
				if (note != null)
				{
					note.StartSimpleNote(null, "CHARM_FAIL", false);
				}
	}
}
