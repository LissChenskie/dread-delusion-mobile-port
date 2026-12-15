using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoSubtitleDisplay : MonoBehaviour
{
	[SerializeField]
	private VideoPlayer vidPlayer;

	[SerializeField]
	private Text uiText;

	[SerializeField]
	private VideoSubtitleSO sublist;

	[SerializeField]
	private float vidPlayerTime;

	public void Update()
	{
		if (vidPlayer == null || uiText == null || sublist == null || sublist.subtitles == null)
				{
					return;
				}
				vidPlayerTime = (float)vidPlayer.time;
				string current = "";
				foreach (var line in sublist.subtitles)
				{
					if (vidPlayerTime >= line.time && (line.duration <= 0f || vidPlayerTime <= line.time + line.duration))
					{
						var tf = DelusionTextFiles.Instance;
						current = tf != null ? tf.GetText(line.locKey) : line.locKey;
						if (string.IsNullOrEmpty(current))
						{
							current = line.placeholder ?? "";
						}
						break;
					}
				}
				if (uiText.text != current)
				{
					uiText.text = current;
				}
	}
}
