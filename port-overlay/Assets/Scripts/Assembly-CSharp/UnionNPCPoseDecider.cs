using UnityEngine;

public class UnionNPCPoseDecider : MonoBehaviour
{
	public enum LodSizeScale
	{
		ClosedRoom = 1,
		RoomWithWindows = 2,
		PartlyHidden = 3,
		Normal = 0,
		SeeFromHorizon = 4
	}

	public enum UnionCharPose
	{
		Slouching = 0,
		Shady = 1,
		Proud = 2
	}

	public enum UnionCharStance
	{
		Standing = 0,
		Sitting = 1,
		Lying = 2
	}

	public UnionCharPose unionPose;

	public UnionCharStance unionStance;

	[Tooltip("This will override and skip straight to the pose num in the AnimationController.")]
	public int poseOverride;

	[Tooltip("The animation speed is randomized slightly so that you won't see multiple characters playing the same animation in sync with eachother")]
	public float minAnimSpeed;

	[Tooltip("The animation speed is randomized slightly so that you won't see multiple characters playing the same animation in sync with eachother")]
	public float maxAnimSpeed;

	public Animator charAnim;

	[SerializeField]
	private bool jumpToState;

	[SerializeField]
	private string jumpTargetState;

	[Header("Level of Detail Scaling")]
	[SerializeField]
	private LodSizeScale levelOfDetailScale;

	private LODGroup lodGroup;

	private void Start()
	{
		if (charAnim == null)
				{
					charAnim = GetComponent<Animator>();
				}
				if (lodGroup == null)
				{
					lodGroup = GetComponent<LODGroup>();
				}
				CalculateLook();
				CalculatePose();
				if (levelOfDetailScale == LodSizeScale.ClosedRoom)
				{
					Invoke(nameof(DelayedCullCompletely), 0.5f);
				}
	}

	private void OnEnable()
	{
		CalculatePose();
	}

	private void DelayedCullCompletely()
	{
		if (lodGroup == null)
				{
					return;
				}
				var lods = lodGroup.GetLODs();
				if (lods == null)
				{
					return;
				}
				foreach (var lod in lods)
				{
					lod.size = 0f;
				}
				lodGroup.SetLODs(lods);
				lodGroup.enabled = false;
	}

	private void CalculateLook()
	{
		if (lodGroup == null)
				{
					return;
				}
				float mult = lodMultFromEnum(levelOfDetailScale);
				var lods = lodGroup.GetLODs();
				if (lods == null)
				{
					return;
				}
				foreach (var lod in lods)
				{
					lod.screenRelativeTransitionHeight *= mult;
				}
				lodGroup.SetLODs(lods);
	}

	private float lodMultFromEnum(LodSizeScale lodSizeScale)
	{
		switch (lodSizeScale)
				{
					case LodSizeScale.ClosedRoom: return 0.15f;
					case LodSizeScale.RoomWithWindows: return 0.4f;
					case LodSizeScale.PartlyHidden: return 0.7f;
					case LodSizeScale.SeeFromHorizon: return 2f;
					default: return 1f;
				}
	}

	private void CalculatePose()
	{
		if (charAnim == null)
				{
					charAnim = GetComponent<Animator>();
				}
				if (charAnim == null || charAnim.runtimeAnimatorController == null)
				{
					return;
				}
				int pose = poseOverride > 0 ? poseOverride : (int)unionPose;
				foreach (var prm in charAnim.parameters)
				{
					if (prm.name == "Pose" && prm.type == AnimatorControllerParameterType.Integer)
					{
						charAnim.SetInteger("Pose", pose);
					}
					else if (prm.name == "Stance" && prm.type == AnimatorControllerParameterType.Integer)
					{
						charAnim.SetInteger("Stance", (int)unionStance);
					}
				}
				if (minAnimSpeed > 0f && maxAnimSpeed > minAnimSpeed)
				{
					charAnim.speed = Random.Range(minAnimSpeed, maxAnimSpeed);
				}
				if (jumpToState && !string.IsNullOrEmpty(jumpTargetState))
				{
					charAnim.Play(jumpTargetState);
				}
	}
}
