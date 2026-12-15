using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SFXPool))]
public class DoorGuard : MonoBehaviour
{
	private Animator anim;

	private int animKey_open;

	private int animKey_front;

	private SFXPool sfx;

	private float f;

	private bool isUnfolded;

	private bool isFront;

	private bool headTrackSleeping;

	[Header("  ~☼~  distance checking")]
	public float openDistance;

	public float recheckPeriod;

	[Header("  ~☻~  head tracking")]
	public Transform headtrackRoot;

	public float headtrackSpeed;

	[Tooltip("you can turn this on and off within an animation")]
	public bool HeadtrackingEnabled;

	[Header("  ~☻~  audio")]
	public AudioClip sfxFoldOut;

	public float volFoldOut;

	public AudioClip sfxFoldIn;

	public float volFoldIn;

	public AudioClip sfxChangeSides;

	public float volChangeSides;

	private void Awake()
	{
		if (anim == null)
				{
					anim = GetComponent<Animator>();
				}
				if (anim != null)
				{
					animKey_open = Animator.StringToHash("Open");
				}
				if (sfx == null)
				{
					sfx = GetComponent<SFXPool>();
				}
				if (recheckPeriod <= 0f)
				{
					recheckPeriod = 0.25f;
				}
				if (openDistance <= 0f)
				{
					openDistance = 6f;
				}
	}

	private void Update()
	{
		f += Time.unscaledDeltaTime;
				if (f < recheckPeriod)
				{
					return;
				}
				f = 0f;
				var pm = PlayerMove.instance;
				if (pm == null)
				{
					return;
				}
				float dist = Vector3.Distance(pm.transform.position, transform.position);
				float range = openDistance > 0f ? openDistance : 6f;
				bool near = dist <= range;
				headTrackSleeping = !near;
				if (near && !isUnfolded)
				{
					Unfold(true, pm.transform.position);
				}
				else if (!near && isUnfolded)
				{
					Unfold(false, pm.transform.position);
				}
				else if (near && isUnfolded)
				{
					bool front = IsPlayerInFront(pm.transform.position);
					if (front != isFront)
					{
						isFront = front;
						SetAnimTrigger(front ? "Front" : "Back");
						PlayGuardClip(sfxChangeSides, volChangeSides);
					}
				}
	}

	private void LateUpdate()
	{
		if (!HeadtrackingEnabled || headtrackRoot == null || headTrackSleeping)
				{
					return;
				}
				var pm = PlayerMove.instance;
				if (pm == null)
				{
					return;
				}
				Vector3 targetPos = pm.transform.position + Vector3.up * 1.6f;
				Vector3 dir = targetPos - headtrackRoot.position;
				if (dir.sqrMagnitude < 0.0001f)
				{
					return;
				}
				Quaternion wanted = Quaternion.LookRotation(dir.normalized);
				float speed = headtrackSpeed > 0f ? headtrackSpeed : 3f;
				headtrackRoot.rotation = Quaternion.Slerp(headtrackRoot.rotation, wanted, Time.unscaledDeltaTime * speed);
	}
	private bool IsPlayerInFront(Vector3 playerPos)
	{
		Vector3 toPlayer = playerPos - transform.position;
		return Vector3.Dot(transform.forward, toPlayer) >= 0f;
	}

	private void Unfold(bool unfold, Vector3 playerPos)
	{
		isUnfolded = unfold;
		if (unfold)
		{
			isFront = IsPlayerInFront(playerPos);
			SetAnimTrigger("Open");
			SetAnimTrigger(isFront ? "Front" : "Back");
			PlayGuardClip(sfxFoldOut, volFoldOut);
		}
		else
		{
			SetAnimTrigger("Close");
			PlayGuardClip(sfxFoldIn, volFoldIn);
		}
	}

	private void SetAnimTrigger(string triggerName)
	{
		if (anim == null || anim.runtimeAnimatorController == null || string.IsNullOrEmpty(triggerName))
		{
			return;
		}
		foreach (var prm in anim.parameters)
		{
			if (prm.name == triggerName)
			{
				if (prm.type == AnimatorControllerParameterType.Trigger)
				{
					anim.SetTrigger(triggerName);
				}
				else if (prm.type == AnimatorControllerParameterType.Bool)
				{
					anim.SetBool(triggerName, true);
				}
				break;
			}
		}
	}

	private void PlayGuardClip(AudioClip clip, float volume)
	{
		if (clip == null)
		{
			return;
		}
		if (sfx != null)
		{
			sfx.Play(clip, volume > 0f ? volume : 1f);
		}
	}
}
