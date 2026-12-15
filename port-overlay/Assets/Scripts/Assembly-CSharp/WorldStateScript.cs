using UnityEngine;

public class WorldStateScript : MonoBehaviour
{
	private void OnEnable()
	{
		var ds = DelusionStats.Instance;
				if (ds != null)
				{
					ds.OnCharWorldStateChanged += CheckWorldStates;
				}
				CheckWorldStates();
	}

	private void OnDisable()
	{
		var ds = DelusionStats.Instance;
				if (ds != null)
				{
					ds.OnCharWorldStateChanged -= CheckWorldStates;
				}
	}

	public void Start()
	{
		CheckWorldStates();
	}

	private void CheckWorldStates()
	{
		var ds = DelusionStats.Instance;
				var state = ds != null ? ds.GetWorldState() : CharWorldState.NewGame;
				UnityEngine.Debug.Log($"[WorldStateScript] '{name}': world state = {state}");
	}
}
