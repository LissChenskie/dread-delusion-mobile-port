using UnityEngine;

public class AnimSFX : SFXPool
{
	[Header("~~ ANIM EVENT PARAMS ~~")]
	public AudioClip[] sfx;

	public float minPitch;

	public float maxPitch;

	public float vol;

	private void ANIM_PLAY_SFX()
	{
		if (sfx == null || sfx.Length == 0)
				{
					return;
				}
				var clip = sfx[Random.Range(0, sfx.Length)];
				if (clip == null)
				{
					return;
				}
				var pool = GetComponent<SFXPool>();
				if (pool != null)
				{
					float minP = minPitch > 0f ? minPitch : 1f;
					float maxP = maxPitch > minP ? maxPitch : minP;
					pool.Play(clip, vol > 0f ? vol : 1f, minP, maxP);
				}
				else
				{
					var source = GetComponent<AudioSource>();
					if (source != null)
					{
						source.PlayOneShot(clip, vol > 0f ? vol : 1f);
					}
				}
	}
}
