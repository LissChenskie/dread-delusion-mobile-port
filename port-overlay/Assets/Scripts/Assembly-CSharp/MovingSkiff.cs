using UnityEngine;

public class MovingSkiff : MonoBehaviour
{
	private Vector3 m_startPos;
	private float m_phase;
	private void Start()
	{
		m_startPos = transform.position;
				m_phase = Random.Range(0f, 6.28f);
	}

	private void Update()
	{
		m_phase += Time.deltaTime;
				float bob = Mathf.Sin(m_phase * 0.9f) * 0.08f;
				transform.position = new Vector3(m_startPos.x, m_startPos.y + bob, m_startPos.z);
				transform.rotation = Quaternion.Euler(Mathf.Sin(m_phase * 0.6f) * 1.5f, transform.eulerAngles.y, Mathf.Sin(m_phase * 0.8f) * 2f);
	}
}
