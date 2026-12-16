using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MaterialFadeAlpha : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFadeMaterialAlpha_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MaterialFadeAlpha _003C_003E4__this;

		public float aValue;

		public float aTime;

		private float _003Ct_003E5__2;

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
		public _003CFadeMaterialAlpha_003Ed__7(int _003C_003E1__state)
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

	public MeshRenderer[] children;

	private void Start()
	{
		if (children == null || children.Length == 0)
				{
					children = GetComponentsInChildren<MeshRenderer>(true);
				}
				ApplyAlpha(m_targetAlpha);
	}

	public void FadeDownInstant()
	{
		CancelFade();
				ApplyAlpha(0f);
	}

	public void FadeUpInstant()
	{
		CancelFade();
				ApplyAlpha(m_targetAlpha);
	}

	public void FadeDown()
	{
		StartFade(0f, fadeTime > 0f ? fadeTime : 1f);
	}

	public void FadeUp()
	{
		StartFade(m_targetAlpha, fadeTime > 0f ? fadeTime : 1f);
	}

	[IteratorStateMachine(typeof(_003CFadeMaterialAlpha_003Ed__7))]
	private IEnumerator FadeMaterialAlpha(float aValue, float aTime)
	{
	float t = 0f;
	while (t < 1f)
	{
		if (children != null)
		{
			foreach (var rend in children)
			{
				if (rend == null) continue;
				var mat = rend.material;
				if (mat == null) continue;
				var c = mat.color;
				float f = Mathf.Clamp01(t);
				float na = c.a + (aValue - c.a) * f;
				mat.color = new Color(c.r, c.g, c.b, na);
			}
		}
		yield return null;
		t += Time.deltaTime / aTime;
	}
	}
	private float m_targetAlpha = 1f;
	private float m_fadeFrom;
	private float m_fadeTo;
	private float m_fadeTime;
	private float m_fadeElapsed;
	private bool m_fading;

	private void Update()
	{
		if (!m_fading)
		{
			return;
		}
		m_fadeElapsed += Time.deltaTime;
		float t = m_fadeTime > 0f ? Mathf.Clamp01(m_fadeElapsed / m_fadeTime) : 1f;
		ApplyAlpha(Mathf.Lerp(m_fadeFrom, m_fadeTo, t));
		if (t >= 1f)
		{
			m_fading = false;
		}
	}

	private void StartFade(float to, float time)
	{
		m_fadeFrom = CurrentAlpha();
		m_fadeTo = to;
		m_fadeTime = time;
		m_fadeElapsed = 0f;
		m_fading = true;
	}

	private void CancelFade()
	{
		m_fading = false;
	}

	private float CurrentAlpha()
	{
		if (children != null && children.Length > 0 && children[0] != null && children[0].material != null && children[0].material.HasProperty("_Color"))
		{
			return children[0].material.color.a;
		}
		return m_targetAlpha;
	}

	private void ApplyAlpha(float alpha)
	{
		alpha = Mathf.Clamp01(alpha);
		m_targetAlpha = alpha;
		if (children == null)
		{
			return;
		}
		foreach (var rend in children)
		{
			if (rend == null)
			{
				continue;
			}
			var mats = rend.materials;
			if (mats == null)
			{
				continue;
			}
			foreach (var mat in mats)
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
}
