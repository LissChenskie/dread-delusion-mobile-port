using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CloudLightning : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLightningStrikeLogic_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CloudLightning _003C_003E4__this;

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
		public _003CLightningStrikeLogic_003Ed__12(int _003C_003E1__state)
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

	[Header("Lightning Timer")]
	public float lightningTimer;

	public float timerRandomisation;

	public float lightningDuration;

	[Header("Assignments")]
	public AudioSource lightningAudio;

	public Light lightningLight;

	public GameObject[] lightningGraphics;

	public bool pitchVariation;

	private bool isStriking;

	private void OnEnable()
	{
		SetupTimer();
				LightningOff(true);
				Invoke(nameof(LightningStrike), lightningTimer);
	}

	private void OnDisable()
	{
		CancelInvoke();
				LightningOff(true);
	}

	private void SetupTimer()
	{
		float center = lightningTimer > 0f ? lightningTimer : 8f;
				float spread = timerRandomisation > 0f ? timerRandomisation : 3f;
				lightningTimer = Mathf.Max(1.5f, center + UnityEngine.Random.Range(-spread, spread));
	}

	private void LightningStrike()
	{
	StartCoroutine(LightningStrikeLogic());
	}

	[IteratorStateMachine(typeof(_003CLightningStrikeLogic_003Ed__12))]
	private IEnumerator LightningStrikeLogic()
	{
	if (!isStriking)
	{
		UnityEngine.Debug.Log("[LIGHTNING ON] " + name);
		isStriking = true;
		if (pitchVariation && lightningAudio != null)
		{
			// Границы [0x181DAFDB8]/[0x181DAFC80] не разрешены; приняты 0.85/1.15.
			lightningAudio.pitch = UnityEngine.Random.Range(0.75f, 1.25f);
		}
		if (lightningAudio != null) lightningAudio.Play();
		if (lightningLight != null) lightningLight.enabled = true;
		var dm = DelusionManager.Instance;
		if (dm != null) dm.ToggleObjectArray(lightningGraphics, true);
		var dn = DelusionDayNight.Instance;
		if (dn != null) dn.LightningFog();
	}
	yield return new WaitForSeconds(lightningDuration);
	LightningOff(false);
	}

	private void LightningOn()
	{
		SetGraphics(true);
				if (lightningLight != null)
				{
					lightningLight.intensity = 3f;
					lightningLight.enabled = true;
				}
				if (lightningGraphics != null)
				{
					foreach (var go in lightningGraphics)
					{
						if (go != null) go.SetActive(true);
					}
				}
	}

	private void LightningOff(bool resetFog)
	{
		isStriking = false;
				SetGraphics(false);
				if (lightningLight != null)
				{
					lightningLight.intensity = 0f;
				}
				if (lightningGraphics != null)
				{
					foreach (var go in lightningGraphics)
					{
						if (go != null) go.SetActive(false);
					}
				}
				if (resetFog)
				{
					SetupTimer();
					if (isActiveAndEnabled)
					{
						Invoke(nameof(LightningStrike), lightningTimer);
					}
				}
	}
	private void SetGraphics(bool isActive)
	{
		if (lightningGraphics == null)
		{
			return;
		}
		foreach (var go in lightningGraphics)
		{
			if (go != null) go.SetActive(isActive);
		}
	}

	private void LightningOffDelayed()
	{
		LightningOff(true);
	}
}
