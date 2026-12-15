using UnityEngine;

public class CrystalSkull_Door : UsableBase
{
	public CrystalSkull_Master masterScript;

	public Animator anim;

	public AudioSource audioS;

	public GameObject clip;

	public bool isOpen;

	public BoxCollider colliderTrig;

	public override void PlayerUse()
	{
		if (isOpen)
				{
					return;
				}
				if (masterScript != null && masterScript.CheckSkulls())
				{
					OpenDoor();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[CrystalSkull_Door] '{name}': skulls not all placed");
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void OpenDoor()
	{
		isOpen = true;
				if (anim != null && anim.runtimeAnimatorController != null)
				{
					foreach (var prm in anim.parameters)
					{
						if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							anim.SetTrigger("Open");
							break;
						}
					}
				}
				if (audioS != null)
				{
					audioS.Play();
				}
				if (clip != null)
				{
					clip.SetActive(false);
				}
				if (colliderTrig != null)
				{
					colliderTrig.enabled = false;
				}
				UnityEngine.Debug.Log($"[CrystalSkull_Door] '{name}': opened");
	}
}
