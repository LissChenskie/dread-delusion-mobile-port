public class AirshipWheel : UsableBase
{
	public AirshipController airship;

	public override void PlayerUse()
	{
		if (airship == null)
				{
					airship = GetComponentInParent<AirshipController>();
				}
				if (airship != null)
				{
					airship.Use();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[AirshipWheel] '{name}': no airship assigned");
				}
	}
}
