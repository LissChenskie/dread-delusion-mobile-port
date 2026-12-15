using UnityEngine;

public class ExplosionAnimComplete : StateMachineBehaviour
{
	public enum ExplosionType
	{
		MagicMissile = 0,
		Explosion = 1,
		SpellEffect = 2
	}

	public enum OnAnimationStateType
	{
		OnStateEnter = 0,
		OnStateExit = 1
	}

	public ExplosionType explosionType;

	public OnAnimationStateType animStateType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animStateType == OnAnimationStateType.OnStateEnter)
				{
					CheckMissileType(animator);
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animStateType == OnAnimationStateType.OnStateExit)
				{
					CheckMissileType(animator);
				}
	}

	private void CheckMissileType(Animator animator)
	{
		switch (explosionType)
				{
					case ExplosionType.MagicMissile:
						MissileExplosion(animator);
						break;
					case ExplosionType.Explosion:
						Explosion(animator);
						break;
					case ExplosionType.SpellEffect:
						SpellEffect(animator);
						break;
				}
	}

	private void Explosion(Animator animator)
	{
		var explosion = animator != null ? animator.GetComponentInParent<Explosion>() : null;
				if (explosion != null)
				{
					explosion.ExplosionAnimComplete();
				}
	}

	private void MissileExplosion(Animator animator)
	{
		var explosion = animator != null ? animator.GetComponentInParent<Explosion>() : null;
				if (explosion != null)
				{
					explosion.ExplosionAnimComplete();
					return;
				}
				if (animator != null)
				{
					animator.gameObject.SetActive(false);
				}
	}

	private void SpellEffect(Animator animator)
	{
		var effect = animator != null ? animator.GetComponentInParent<SpellEffect>() : null;
				if (effect != null)
				{
					effect.AnimComplete();
				}
	}
}
