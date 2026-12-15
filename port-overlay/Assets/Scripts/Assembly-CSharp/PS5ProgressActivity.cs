public static class PS5ProgressActivity
{
	private const string ProgressActivityName = "GameProgress";

	public static void Start()
	{
		UnityEngine.Debug.Log("[PS5ProgressActivity] progress activity started (no-op on Android)");
	}

	public static void Finish()
	{
		UnityEngine.Debug.Log("[PS5ProgressActivity] progress activity finished (no-op on Android)");
	}
}
