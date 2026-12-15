using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MaterialFadeDownDestroy : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDestroyAfterTime_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MaterialFadeDownDestroy _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDestroyAfterTime_003Ed__3(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CFadeMaterialAlpha_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MaterialFadeDownDestroy _003C_003E4__this;

		public float aValue;

		public float aTime;

		private MeshRenderer[] _003Cchildren_003E5__2;

		private float _003Ct_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CFadeMaterialAlpha_003Ed__2(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public float fadeTime;

	private void Start()
	{
		m_renderers = GetComponentsInChildren<Renderer>(true);
				m_elapsed = 0f;
	}

	[IteratorStateMachine(typeof(_003CFadeMaterialAlpha_003Ed__2))]
	private IEnumerator FadeMaterialAlpha(float aValue, float aTime)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDestroyAfterTime_003Ed__3))]
	private IEnumerator DestroyAfterTime()
	{
		return null;
	}
	private Renderer[] m_renderers;
	private float m_elapsed;

	private void Update()
	{
		m_elapsed += Time.deltaTime;
		float duration = fadeTime > 0f ? fadeTime : 1f;
		float alpha = 1f - Mathf.Clamp01(m_elapsed / duration);
		if (m_renderers != null)
		{
			foreach (var rend in m_renderers)
			{
				if (rend == null)
				{
					continue;
				}
				foreach (var mat in rend.materials)
				{
					if (mat != null && mat.HasProperty("_Color"))
					{
						Color col = mat.color;
						col.a = alpha;
						mat.color = col;
					}
				}
			}
		}
		if (alpha <= 0f)
		{
			Destroy(gameObject);
		}
	}
}
