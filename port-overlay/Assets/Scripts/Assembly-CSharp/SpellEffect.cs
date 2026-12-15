using UnityEngine;

public class SpellEffect : MonoBehaviour
{
	[Header("Graphics")]
	public GameObject effectGfx;

	public Animator effectAnim;

	public string animationString;

	public string animationToggleBool;

	public AudioSource explosionSFX;

	// Порт (batch65): эффект спелла — gfx + animator по имени/булу из сцены.
	private void Start()
	{
		if (effectGfx != null)
		{
			effectGfx.SetActive(false);
		}
	}

	public void StartEffect()
	{
		if (effectGfx != null)
		{
			effectGfx.SetActive(true);
		}
		if (explosionSFX != null)
		{
			explosionSFX.Play();
		}
		if (effectAnim != null && effectAnim.runtimeAnimatorController != null && !string.IsNullOrEmpty(animationString))
		{
			if (effectAnim.HasState(0, Animator.StringToHash(animationString)))
			{
				effectAnim.Play(animationString);
			}
		}
	}

	public void ToggleBool(bool isActive)
	{
		if (effectGfx != null)
		{
			effectGfx.SetActive(isActive);
		}
		if (effectAnim != null && effectAnim.runtimeAnimatorController != null && !string.IsNullOrEmpty(animationToggleBool))
		{
			foreach (var p in effectAnim.parameters)
			{
				if (p.name == animationToggleBool && p.type == AnimatorControllerParameterType.Bool)
				{
					effectAnim.SetBool(animationToggleBool, isActive);
					break;
				}
			}
		}
		if (isActive && explosionSFX != null && !explosionSFX.isPlaying)
		{
			explosionSFX.Play();
		}
	}

	public void PlayAnim(string animName)
	{
		if (effectGfx != null)
		{
			effectGfx.SetActive(true);
		}
		if (effectAnim != null && effectAnim.runtimeAnimatorController != null && !string.IsNullOrEmpty(animName) && effectAnim.HasState(0, Animator.StringToHash(animName)))
		{
			effectAnim.Play(animName);
		}
	}

	public void AnimComplete()
	{
		if (effectGfx != null)
		{
			effectGfx.SetActive(false);
		}
	}
}
