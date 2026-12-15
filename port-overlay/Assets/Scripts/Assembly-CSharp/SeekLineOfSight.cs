using UnityEngine;
public class SeekLineOfSight : AIState
{
	public enum Method
	{
		Random = 0,
		Approach = 1
	}

	public float searchRadius;

	public float perpendicularBias;

	public Method method;

	private bool arrived;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
				Transform targetTransform = target != null ? target.transform : null;
				if (target != null && agent.CheckLineOfSight(target))
				{
					arrived = true;
					Resume();
					return;
				}
				if (agent.ArrivedOrStopped())
				{
					FindNextPoint();
				}
	}

	private void FindNextPoint()
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				float r = searchRadius > 0f ? searchRadius : 8f;
				Vector3 origin = agent.transform.position;
				Vector3 point;
				if (method == Method.Approach && PlayerMove.instance != null)
				{
					Vector3 toPlayer = PlayerMove.instance.transform.position - origin;
					toPlayer.y = 0f;
					float bias = perpendicularBias;
					float ang = Random.Range(-1f, 1f) * bias;
					Vector3 dir = Quaternion.Euler(0f, ang, 0f) * toPlayer.normalized;
					point = origin + dir * (r * Random.Range(0.4f, 1f));
				}
				else
				{
					point = origin + new Vector3(Random.Range(-r, r), 0f, Random.Range(-r, r));
				}
				agent.Go(point, 0.5f);
	}

	public override void Enter()
	{
		arrived = false;
				FindNextPoint();
	}

	public override void Exit()
	{
		arrived = false;
	}
}
