using Kittehface.Framework20;
using UnityEngine;

public class Inquisitor : SingletonBehaviour<Inquisitor>
{
	[Header("Inquisitor Fields")]
	[SerializeField]
	private FrameTimingViewer frameTimingViewer;

	private bool runF5Test;

	private bool runF9Test;

	private bool subscribed;

	private float m_reportTimer;

	protected override void Awake()
	{
		if (frameTimingViewer == null)
				{
					frameTimingViewer = GetComponent<FrameTimingViewer>();
				}
				if (!subscribed)
				{
					DelusionInput.TestF5 += DelusionInput_TestF5;
					DelusionInput.TestF9 += DelusionInput_TestF9;
					subscribed = true;
				}
				UnityEngine.Debug.Log("[Inquisitor] debug tools ready (F5 collider report, F9 renderer cleanup)");
	}

	protected override void OnDestroy()
	{
		if (subscribed)
				{
					DelusionInput.TestF5 -= DelusionInput_TestF5;
					DelusionInput.TestF9 -= DelusionInput_TestF9;
					subscribed = false;
				}
	}

	private void DelusionInput_TestF5()
	{
		runF5Test = !runF5Test;
				UnityEngine.Debug.Log($"[Inquisitor] F5 collider report {(runF5Test ? "started" : "stopped")}");
	}

	private void DelusionInput_TestF9()
	{
		runF9Test = true;
				UnityEngine.Debug.Log("[Inquisitor] F9 renderer cleanup requested");
	}

	private void Update()
	{
		if (runF9Test)
				{
					runF9Test = false;
					DeleteAllDisabledRenderers();
				}
				if (!runF5Test)
				{
					return;
				}
				m_reportTimer += Time.unscaledDeltaTime;
				if (m_reportTimer >= 1f)
				{
					m_reportTimer = 0f;
					RunColliderReport();
				}
	}

	private void DisableAllComponents<T>() where T : MonoBehaviour
	{
		var components = GetComponentsInChildren<T>(true);
		int disabled = 0;
		foreach (var component in components)
		{
			if (component != null && component.enabled)
			{
				component.enabled = false;
				disabled++;
			}
		}
		UnityEngine.Debug.Log($"[Inquisitor] disabled {disabled} components of type {typeof(T).Name}");
	}

	private void DeleteAllDisabledRenderers()
	{
		int removed = 0;
				var behaviours = FindObjectsOfType<MonoBehaviour>();
				foreach (var behaviour in behaviours)
				{
					if (behaviour == null)
					{
						continue;
					}
					var rend = behaviour.GetComponent<Renderer>();
					if (rend == null && behaviour is Renderer)
					{
						rend = behaviour as Renderer;
					}
					if (rend != null && !rend.enabled)
					{
						UnityEngine.Object.Destroy(behaviour);
						removed++;
					}
				}
				UnityEngine.Debug.Log($"[Inquisitor] removed {removed} behaviours on disabled renderers");
	}

	private void RunColliderReport()
	{
		Vector3 center = PlayerMove.instance != null ? PlayerMove.instance.transform.position : transform.position;
				var hits = Physics.OverlapSphere(center, 30f, ~0, QueryTriggerInteraction.Collide);
				int count = hits != null ? hits.Length : 0;
				UnityEngine.Debug.Log($"[Inquisitor] collider report near player: {count} colliders");
				if (hits != null)
				{
					var counts = new Dictionary<string, int>();
					foreach (var hit in hits)
					{
						if (hit == null)
						{
							continue;
						}
						string typeName = hit.GetType().Name;
						counts[typeName] = counts.TryGetValue(typeName, out int existing) ? existing + 1 : 1;
					}
					foreach (var pair in counts)
					{
						UnityEngine.Debug.Log($"[Inquisitor]   {pair.Key}: {pair.Value}");
					}
				}
	}
}
