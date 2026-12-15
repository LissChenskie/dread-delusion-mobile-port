public class DoorsUltimate_InteractTrigger : UsableBase
{
	public DoorsUltimate door;

	public override void PlayerUse()
	{
		if (door != null)
				{
					door.TryUseDoor();
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
