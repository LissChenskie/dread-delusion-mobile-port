using UnityEngine;
public class KeepDistance : AIState
{
	public float distance;

	public float panicRatio;

	public bool walking;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				agent.SetWalking(walking);
				GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
				Transform targetTransform = target != null ? target.transform : null;
				if (targetTransform == null)
				{
					return;
				}
				Vector3 self = agent.transform.position;
				float dist = Vector3.Distance(self, targetTransform.position);
				float want = distance > 0f ? distance : 6f;
				float panic = panicRatio > 0f ? panicRatio : 0.6f;
				if (dist < want * panic)
				{
					Vector3 away = self - targetTransform.position;
					away.y = 0f;
					away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward;
					agent.Go(self + away * (want - dist + 3f), 0.5f);
				}
				else if (dist > want * 1.5f)
				{
					agent.Follow(targetTransform, want * 0.8f, false);
				}
				else if (agent.ArrivedOrStopped())
				{
					agent.Look(targetTransform.position);
				}
	}

	public override void Enter()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.SetWalking(walking);
				}
	}

	public override void Exit()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.SetWalking(false);
				}
	}
}
