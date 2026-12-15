using UnityEngine;

public class TriggerSendMessage : UsableBase
{
	[Header("Object with script:")]
	public GameObject objWithScript;

	[Header("Message to send:")]
	public string messageToSend;

	[Header("Use only one. Not fully tested:")]
	public float floatParameter;

	public int intParameter;

	public string stringParameter;

	public override void PlayerUse()
	{
		CheckParamsAndSend();
	}

	private void CheckParamsAndSend()
	{
		if (objWithScript == null || string.IsNullOrEmpty(messageToSend))
				{
					UnityEngine.Debug.LogWarning($"[TriggerSendMessage] '{name}': no target/message configured");
					return;
				}
				if (!string.IsNullOrEmpty(stringParameter))
				{
					objWithScript.SendMessage(messageToSend, stringParameter, SendMessageOptions.DontRequireReceiver);
				}
				else if (floatParameter != 0f)
				{
					objWithScript.SendMessage(messageToSend, floatParameter, SendMessageOptions.DontRequireReceiver);
				}
				else if (intParameter != 0)
				{
					objWithScript.SendMessage(messageToSend, intParameter, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					objWithScript.SendMessage(messageToSend, SendMessageOptions.DontRequireReceiver);
				}
				UnityEngine.Debug.Log($"[TriggerSendMessage] '{name}': sent '{messageToSend}' (s={stringParameter} f={floatParameter} i={intParameter})");
	}
}
