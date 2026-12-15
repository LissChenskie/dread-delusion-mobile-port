using UnityEngine;

public class VFXAnimEvent : MonoBehaviour
{
	public VFXSet[] vfxSets;

	public void ANIM_particle_PLAY(int i)
	{
		var set = GetSet(i);
				if (set != null) set.Play();
	}

	public void ANIM_particle_STOP(int i)
	{
		var set = GetSet(i);
				if (set != null) set.Stop();
	}

	public void ANIM_particle_CLEAR(int i)
	{
		var set = GetSet(i);
				if (set != null) set.Clear();
	}

	public void ANIM_particle_PAUSE(int i)
	{
		var set = GetSet(i);
				if (set != null) set.Pause();
	}

	public void ANIM_particle_RESUME(int i)
	{
		var set = GetSet(i);
				if (set != null) set.Resume();
	}
	private VFXSet GetSet(int i)
	{
		if (vfxSets == null || i < 0 || i >= vfxSets.Length)
		{
			return null;
		}
		return vfxSets[i];
	}
}
