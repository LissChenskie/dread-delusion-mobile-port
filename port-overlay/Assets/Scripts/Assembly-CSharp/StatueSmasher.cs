using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

public class StatueSmasher : MonoBehaviour
{
	private Rigidbody[] rbs;

	public TrailRenderer_Base smoke;

	private Transform smokeTr;

	public ParticleSystem particles;

	public float trailKillDelay;

	public float pieceDeleteTime;

	private float killDelay;

	private float age;

	public AnimationCurve coreMoveCurve;

	public Vector3 coreMoveDist;

	private Vector3 coreA;

	private Vector3 coreB;

	private bool done;

	private int c;

	private float f;

	private void Awake()
	{
		if (rbs == null || rbs.Length == 0)
				{
					rbs = GetComponentsInChildren<Rigidbody>(true);
				}
				if (smoke != null)
				{
					smokeTr = smoke.transform;
				}
				if (trailKillDelay <= 0f)
				{
					trailKillDelay = 2f;
				}
				if (pieceDeleteTime <= 0f)
				{
					pieceDeleteTime = 6f;
				}
	}

	private void OnEnable()
	{
		age = 0f;
				killDelay = 0f;
				done = false;
				c = 0;
				f = 0f;
				if (rbs != null)
				{
					foreach (var rb in rbs)
					{
						if (rb != null)
						{
							rb.isKinematic = false;
							rb.velocity = new Vector3(Random.Range(-1f, 1f), Random.Range(0.5f, 2f), Random.Range(-1f, 1f));
							rb.angularVelocity = new Vector3(Random.Range(-3f, 3f), Random.Range(-3f, 3f), Random.Range(-3f, 3f));
						}
					}
				}
				if (particles != null)
				{
					particles.Play(true);
				}
				if (smoke != null)
				{
					smoke.gameObject.SetActive(true);
				}
	}

	private void Update()
	{
		if (done)
				{
					return;
				}
				age += Time.deltaTime;
				f = age;
				if (smokeTr != null && coreMoveCurve != null)
				{
					float t = coreMoveCurve.Evaluate(Mathf.Clamp01(age / Mathf.Max(0.01f, trailKillDelay)));
					smokeTr.position = Vector3.Lerp(coreA, coreB, t) + (coreMoveDist * t);
				}
				if (smoke != null && smoke.gameObject.activeInHierarchy && age >= trailKillDelay)
				{
					smoke.gameObject.SetActive(false);
				}
				if (age >= pieceDeleteTime)
				{
					done = true;
					if (particles != null)
					{
						particles.Stop(true);
					}
					if (rbs != null)
					{
						foreach (var rb in rbs)
						{
							if (rb != null)
							{
								rb.gameObject.SetActive(false);
							}
						}
					}
					UnityEngine.Debug.Log($"[StatueSmasher] '{name}': pieces cleaned up");
				}
	}
}
