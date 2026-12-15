using UnityEngine;

public class EPTransition_Shared : EPTransition
{
	[Tooltip("references to the barriers which connect to this zone. A barrier will open when all the shared-transitions referencing it are active at the same time")]
	public EPSharedBarrier[] barriers;

	private int[] bIndex;

	public override void Init()
	{
		base.Init();
				if (barriers == null)
				{
					return;
				}
				bIndex = new int[barriers.Length];
				for (int i = 0; i < barriers.Length; i++)
				{
					bIndex[i] = barriers[i] != null ? barriers[i].InitZoneAndGetIndex() : -1;
				}
	}

	public override void UpdateValue(float progress)
	{
		currentProgress = Mathf.Clamp01(progress);
				if (barriers == null || bIndex == null)
				{
					return;
				}
				for (int i = 0; i < barriers.Length && i < bIndex.Length; i++)
				{
					if (barriers[i] != null && bIndex[i] >= 0)
					{
						barriers[i].SetAmt(bIndex[i], currentProgress);
					}
				}
	}

	public override void CompleteFadeIn()
	{
		currentProgress = 1f;
				if (barriers == null || bIndex == null)
				{
					return;
				}
				for (int i = 0; i < barriers.Length && i < bIndex.Length; i++)
				{
					if (barriers[i] != null && bIndex[i] >= 0)
					{
						barriers[i].TransitionEnd(bIndex[i], true);
					}
				}
	}

	public override void CompleteFadeOut()
	{
		currentProgress = 0f;
				if (barriers == null || bIndex == null)
				{
					return;
				}
				for (int i = 0; i < barriers.Length && i < bIndex.Length; i++)
				{
					if (barriers[i] != null && bIndex[i] >= 0)
					{
						barriers[i].TransitionEnd(bIndex[i], false);
					}
				}
	}
}
