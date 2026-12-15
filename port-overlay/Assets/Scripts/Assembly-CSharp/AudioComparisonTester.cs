using UnityEngine;

public class AudioComparisonTester : MonoBehaviour
{
	public AudioClip clip1;

	public AudioClip clip2;

	public AudioClip clip3;

	public AudioClip clip4;

	private void Start()
	{
		var source = GetComponent<AudioSource>();
				if (source == null)
				{
					source = gameObject.AddComponent<AudioSource>();
				}
				AudioClip[] clips = { clip1, clip2, clip3, clip4 };
				UnityEngine.Debug.Log("[AudioComparisonTester] clips assigned: " + CountClips(clips) + "/4 (press play in editor to compare)");
	}
	private int CountClips(AudioClip[] clips)
	{
		int count = 0;
		foreach (var clip in clips)
		{
			if (clip != null) count++;
		}
		return count;
	}
}
