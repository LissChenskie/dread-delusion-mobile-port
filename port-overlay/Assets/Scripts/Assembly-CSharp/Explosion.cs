using UnityEngine;

public class Explosion : MonoBehaviour
{
	[Header("Scripts")]
	public WeaponCollider explosionCollider;

	[Header("Stats")]
	public AudioSource explosionSFX;

	public int explosionDamage;

	[Header("Graphics")]
	public GameObject explosionGfx;

	public Animator explosionAnim;

	public string animationString;

	// Порт (batch65): взрывной эффект с коллайдером урона (слоу через WeaponCollider.canSlow/slowMultiplier).
	private void Start()
	{
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(false);
		}
	}

	public void StartExplosion(int explosionDmg, float slowMultiplier, int burnTimer)
	{
		explosionDamage = explosionDmg;
		gameObject.SetActive(true);
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(true);
		}
		if (explosionCollider != null)
		{
			explosionCollider.damage = explosionDmg;
			explosionCollider.burnTimer = burnTimer;
			explosionCollider.canSlow = slowMultiplier > 0f && slowMultiplier < 1f;
			explosionCollider.slowMultiplier = slowMultiplier;
			explosionCollider.ClearHitList();
			var col = explosionCollider.GetComponent<Collider>();
			if (col != null)
			{
				col.enabled = true;
			}
		}
		if (explosionAnim != null && explosionAnim.runtimeAnimatorController != null)
		{
			if (!string.IsNullOrEmpty(animationString) && explosionAnim.HasState(0, Animator.StringToHash(animationString)))
			{
				explosionAnim.Play(animationString);
			}
			else
			{
				explosionAnim.SetTrigger("Explode");
			}
		}
		if (explosionSFX != null)
		{
			explosionSFX.Play();
		}
		Invoke(nameof(ExplosionAnimComplete), 0.8f);
	}

	public void ExplosionAnimComplete()
	{
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(false);
		}
		CancelInvoke(nameof(ExplosionAnimComplete));
		gameObject.SetActive(false);
	}
}
