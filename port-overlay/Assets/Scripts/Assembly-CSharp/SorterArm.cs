using UnityEngine;

public class SorterArm : MonoBehaviour
{
	private enum ST8
	{
		idle = 0,
		pretake = 1,
		take = 2,
		hold = 3,
		put = 4
	}

	public Transform root;

	public Transform[] shelfPoints;

	public float idleTimeMin;

	public float idleTimeMax;

	public float rotationTime;

	private Quaternion rootNeutral;

	private Quaternion fromRot;

	private Quaternion toRot;

	private ST8 st8;

	private float idleTimer;

	private Animator anim;

	private int animHash;

	private Vector3 pickedPoint;

	private int pickedIndex;

	private float lerpProg;

	private void Start()
	{
		if (root == null)
				{
					root = transform;
				}
				rootNeutral = root.rotation;
				anim = GetComponent<Animator>();
				if (anim != null)
				{
					animHash = Animator.StringToHash("Grab");
				}
				st8 = ST8.idle;
				ResetIdleTimer();
	}

	private void Update()
	{
		switch (st8)
				{
					case ST8.idle:
						idleTimer -= Time.deltaTime;
						if (idleTimer <= 0f)
						{
							PickNextPoint();
						}
						break;
					case ST8.pretake:
					case ST8.take:
					case ST8.put:
						lerpProg += Time.deltaTime / (rotationTime > 0f ? rotationTime : 1.5f);
						float t = Mathf.Clamp01(lerpProg);
						root.rotation = Quaternion.Slerp(fromRot, toRot, t * t * (3f - 2f * t));
						if (lerpProg >= 1f)
						{
							if (st8 == ST8.put)
							{
								st8 = ST8.idle;
								ResetIdleTimer();
							}
							else
							{
								st8 = ST8.hold;
							}
						}
						break;
				}
	}

	public void ANIM_FinishGrab()
	{
		fromRot = root.rotation;
				toRot = rootNeutral;
				lerpProg = 0f;
				st8 = ST8.put;
	}

	private void ResetIdleTimer()
	{
		float min = idleTimeMin > 0f ? idleTimeMin : 2f;
				float max = idleTimeMax > min ? idleTimeMax : min + 3f;
				idleTimer = Random.Range(min, max);
	}

	private void PickNextPoint()
	{
		if (shelfPoints == null || shelfPoints.Length == 0)
				{
					ResetIdleTimer();
					return;
				}
				int next = Random.Range(0, shelfPoints.Length);
				if (shelfPoints.Length > 1 && next == pickedIndex)
				{
					next = (next + 1) % shelfPoints.Length;
				}
				pickedIndex = next;
				var target = shelfPoints[next];
				pickedPoint = target != null ? target.position : transform.position;
				Vector3 dir = pickedPoint - root.position;
				dir.y = 0f;
				fromRot = root.rotation;
				toRot = dir.sqrMagnitude > 0.01f ? Quaternion.LookRotation(dir.normalized) : rootNeutral;
				lerpProg = 0f;
				st8 = ST8.pretake;
				if (anim != null && anim.runtimeAnimatorController != null)
				{
					foreach (var prm in anim.parameters)
					{
						if (prm.name == "Grab" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							anim.SetTrigger("Grab");
							break;
						}
					}
				}
	}
}
