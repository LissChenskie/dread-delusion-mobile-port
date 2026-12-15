using UnityEngine;

public class SetCharWorldState : MonoBehaviour
{
	public void Activate()
	{
		var ds = DelusionStats.Instance;
				if (ds != null)
				{
					UnityEngine.Debug.Log($"[SetCharWorldState] '{name}': activated, current world state = {ds.GetWorldState()}");
				}
	}
}
