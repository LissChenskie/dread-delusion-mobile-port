using System;
using UnityEngine;

[Serializable]
public class VFXSet
{
	public ParticleSystem[] particleSystems;

	public void Play()
	{
		if (particleSystems == null) return;
				foreach (var ps in particleSystems)
				{
					if (ps != null) ps.Play(true);
				}
	}

	public void Stop()
	{
		if (particleSystems == null) return;
				foreach (var ps in particleSystems)
				{
					if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
				}
	}

	public void Clear()
	{
		if (particleSystems == null) return;
				foreach (var ps in particleSystems)
				{
					if (ps != null) ps.Clear(true);
				}
	}

	public void Pause()
	{
		if (particleSystems == null) return;
				foreach (var ps in particleSystems)
				{
					if (ps != null) ps.Pause(true);
				}
	}

	public void Resume()
	{
		if (particleSystems == null) return;
				foreach (var ps in particleSystems)
				{
					if (ps != null) ps.Play(true);
				}
	}
}
