using UnityEngine;

public class TriggerDemoEndMessage : MonoBehaviour
{
	private bool messageTriggered;

	private void OnTriggerEnter(Collider other)
	{
		if (other == null || messageTriggered)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					TriggerMessage();
				}
	}

	private void OnTriggerExit(Collider other)
	{
		
	}

	private void TriggerMessage()
	{
		messageTriggered = true;
				var note = DelusionNote.Instance;
				if (note != null)
				{
					note.StartSimpleNote(null, "DEMO_END", false);
				}
				UnityEngine.Debug.Log("[TriggerDemoEndMessage] demo end message shown");
	}
}
