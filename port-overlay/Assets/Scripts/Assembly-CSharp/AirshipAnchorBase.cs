public class AirshipAnchorBase : UsableBase
{
	public AirshipAnchor anchor;

	private int hitMask;

	// Порт (batch60): рычаг якоря — делегирует AirshipAnchor.
	private void Awake()
	{
		if (anchor == null)
		{
			anchor = FindObjectOfType<AirshipAnchor>();
		}
	}

	public override void PlayerUse()
	{
		if (anchor != null)
		{
			anchor.PlayerUse();
		}
		else
		{
			UnityEngine.Debug.LogWarning("[AirshipAnchorBase] PlayerUse: no AirshipAnchor in scene");
		}
	}
}
