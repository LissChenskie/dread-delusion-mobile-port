using UnityEngine;

public class ParticleSystemDestroy : MonoBehaviour
{
	private ParticleSystem m_particleSystem;

	private void Start()
	{
		if (m_particleSystem == null)
				{
					m_particleSystem = GetComponent<ParticleSystem>();
				}
	}

	private void Update()
	{
		if (m_particleSystem == null)
				{
					return;
				}
				if (!m_particleSystem.IsAlive(true))
				{
					UnityEngine.Object.Destroy(gameObject);
				}
	}
}
