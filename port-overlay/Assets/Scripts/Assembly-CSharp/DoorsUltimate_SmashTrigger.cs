using UnityEngine;

public class DoorsUltimate_SmashTrigger : MonoBehaviour
{
	public DoorsUltimate door;

	public void Smash()
	{
		if (door == null)
				{
					door = GetComponentInParent<DoorsUltimate>();
				}
				if (door != null)
				{
					door.TrySmash(int.MaxValue);
					UnityEngine.Debug.Log($"[DoorsUltimate_SmashTrigger] '{name}': smash triggered");
				}
	}
}
