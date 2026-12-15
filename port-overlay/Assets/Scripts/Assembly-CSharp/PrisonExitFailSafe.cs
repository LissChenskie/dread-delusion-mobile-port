using UnityEngine;

public class PrisonExitFailSafe : MonoBehaviour
{
	[Tooltip("New world state. Note that world state can never go backwards; if we're past this point, it will just be ignored.")]
	public CharWorldState newCharWorldState;

	[Tooltip("Which fact to set when you leave the trigger area. Leave blank for no fact")]
	public string factToSet;

	[Tooltip("What value to set factToSet to. usually true but options are fun")]
	public bool factValue;

	private void OnTriggerExit(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					ApplyFailSafe();
				}
	}

	private void OnDestroy()
	{
		ApplyFailSafe();
	}
	private bool m_applied;

	private void ApplyFailSafe()
	{
		if (m_applied)
		{
			return;
		}
		m_applied = true;
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.ChangeCharWorldState(newCharWorldState);
		}
		if (!string.IsNullOrEmpty(factToSet))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(factToSet, factValue);
				save.TriggerFactEvent();
			}
		}
		UnityEngine.Debug.Log($"[PrisonExitFailSafe] '{name}': world state -> {newCharWorldState}, fact '{factToSet}'={factValue}");
	}
}
