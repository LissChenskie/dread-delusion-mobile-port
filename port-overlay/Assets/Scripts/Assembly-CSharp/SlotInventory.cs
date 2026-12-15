public class SlotInventory : SlotBase
{
	// Порт (batch53): клик по слоту инвентаря — использовать предмет из журнала.
	public override void OnUse()
	{
		if (_itemInst == null || ItemNull(_itemInst))
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.UseItemFromJournal(_itemInst);
		}
	}
}
