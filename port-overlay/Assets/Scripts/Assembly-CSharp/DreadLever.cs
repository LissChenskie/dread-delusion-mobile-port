using UnityEngine;

public class DreadLever : MonoBehaviour
{
	private bool leverIsPulled;

	private Animator leverAnim;

	public Light leverLight;

	public AudioSource leverAudio;

	public AudioClip leverPullClip;

	public GameObject dreadLever;

	public GameObject targetObject;

	public GameObject targetObject2;

	public GameObject targetObject3;

	private void Start()
	{
		leverAnim = GetComponent<Animator>();
				ResetActions();
	}

	public void PlayerUse()
	{
		if (leverIsPulled)
				{
					return;
				}
				leverIsPulled = true;
				SetAnimTrigger("Pull");
				if (leverAudio != null && leverPullClip != null)
				{
					leverAudio.PlayOneShot(leverPullClip);
				}
				if (leverLight != null)
				{
					leverLight.intensity = 2f;
					leverLight.enabled = true;
				}
				ApplyPulledState();
				UnityEngine.Debug.Log($"[DreadLever] '{name}': pulled");
	}

	public void ResetLever()
	{
		leverIsPulled = false;
				SetAnimTrigger("Reset");
				if (leverLight != null)
				{
					leverLight.intensity = 0.5f;
				}
				ResetActions();
	}

	public void ResetLeverInstant()
	{
		leverIsPulled = false;
				ResetActions();
	}

	private void ResetActions()
	{
		SetActive(dreadLever, true);
				SetActive(targetObject, true);
				SetActive(targetObject2, false);
				SetActive(targetObject3, false);
	}
	private void SetAnimTrigger(string triggerName)
	{
		if (leverAnim == null || leverAnim.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in leverAnim.parameters)
		{
			if (prm.name == triggerName && prm.type == AnimatorControllerParameterType.Trigger)
			{
				leverAnim.SetTrigger(triggerName);
				break;
			}
		}
	}

	private void ApplyPulledState()
	{
		SetActive(targetObject, false);
		SetActive(targetObject2, true);
		SetActive(targetObject3, true);
	}

	private void SetActive(GameObject go, bool isActive)
	{
		if (go != null)
		{
			go.SetActive(isActive);
		}
	}
}
