using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AnimatorIdleStateListener : MonoBehaviour
{
	[CompilerGenerated]
	private Action<Animator, AnimatorStateInfo, int> m_IdleStateEntered;

	public event Action<Animator, AnimatorStateInfo, int> IdleStateEntered
	{
		[CompilerGenerated]
		add
		{
			m_IdleStateEntered += value;
		}
		[CompilerGenerated]
		remove
		{
			m_IdleStateEntered -= value;
		}
	}

	public void EnterIdleState(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (m_IdleStateEntered != null)
				{
					m_IdleStateEntered.Invoke(animator, stateInfo, layerIndex);
				}
	}
}
