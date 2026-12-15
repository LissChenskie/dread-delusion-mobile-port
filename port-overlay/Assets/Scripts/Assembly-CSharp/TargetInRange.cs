using XNode;

public class TargetInRange : AITransition
{
	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData notInRange;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData noTarget;

	public float distance;

	public override AIState Evaluate(TransitionData data)
	{
		if (data.target == null)
		{
			var agent = Agent();
			UnityEngine.Debug.Log(string.Format("{0} : no target {1}", agent != null ? agent.gameObject.name : "null", data));
			return Traverse("noTarget");
		}
		output = data;
		notInRange = data;
		float dist = UnityEngine.Vector3.Distance(data.target.transform.position, Agent().transform.position);
		if (dist < distance)
		{
			return Traverse("output");
		}
		return Traverse("notInRange");
	}
}
