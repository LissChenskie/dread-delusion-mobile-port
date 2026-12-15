using UnityEngine;

public class TruthVisualEffect : MonoBehaviour
{
	public static bool active;

	private bool isOn;

	private Camera cam;

	private Color m_savedBackground = Color.black;

	private void Start()
	{
		cam = GetComponent<Camera>();
				if (cam == null)
				{
					cam = Camera.main;
				}
				m_savedBackground = cam != null ? cam.backgroundColor : Color.black;
				var buffs = DelusionBuffs.Instance;
				isOn = buffs != null && buffs.CheckIfBuffPresent("RevealTruth");
				active = isOn;
	}

	private void Update()
	{
		active = isOn;
				if (cam == null)
				{
					return;
				}
				cam.backgroundColor = isOn ? m_savedBackground * 0.7f + new Color(0.15f, 0f, 0.05f) : m_savedBackground;
	}
}
