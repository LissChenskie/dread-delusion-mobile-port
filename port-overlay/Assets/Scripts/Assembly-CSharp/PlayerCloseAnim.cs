using UnityEngine;

public class PlayerCloseAnim : MonoBehaviour
{
	public enum TypeOfAudio
	{
		PlayAudioSource_WhenClose = 0,
		PlayOneShot_OnEnterExit = 1,
		Both = 2
	}

	public bool isSavePoint;

	public Animator anim;

	public AudioSource objAudio;

	public AudioClip audioToPlayOnEnter;

	public AudioClip audioToPlayOnExit;

	[Tooltip("if you assign to this it will randomize which one each time it plays. If left empty, will fallback to audioToPlayOnEnter")]
	public AudioClip[] audiosToRandomlyPlayOnEnter;

	[Tooltip("if you assign to this it will randomize which one each time it plays. If left empty, will fallback to audioToPlayOnExit")]
	public AudioClip[] audiosToRandomlyPlayOnExit;

	private SFXPool sfxPool;

	private float timeAtPlayerExit;

	private bool playerIsPresent;

	private const float PLAYER_ANIMATOR_DELAY = 5f;

	public TypeOfAudio typeOfAudio;

	private void Awake()
	{
		if (sfxPool == null)
				{
					sfxPool = GetComponent<SFXPool>();
				}
				if (anim == null)
				{
					anim = GetComponent<Animator>();
				}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (!isPlayer && !other.CompareTag("Player"))
				{
					return;
				}
				playerIsPresent = true;
				CancelInvoke(nameof(DisableAnimatorCoroutine));
				if (anim != null)
				{
					anim.enabled = true;
				}
				SetAnimTrigger("PlayerNear");
				PlayAudio(true);
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || PlayerMove.instance == null)
				{
					return;
				}
				if (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null)
				{
					playerIsPresent = false;
					timeAtPlayerExit = Time.time;
					SetAnimTrigger("PlayerAway");
					PlayAudio(false);
					Invoke(nameof(DisableAnimatorCoroutine), PLAYER_ANIMATOR_DELAY);
				}
	}

	private void DisableAnimatorCoroutine()
	{
		if (playerIsPresent || anim == null)
				{
					return;
				}
				if (Time.time - timeAtPlayerExit >= PLAYER_ANIMATOR_DELAY)
				{
					anim.enabled = false;
				}
	}

	private void PlayAudio(bool isActive)
	{
		AudioClip clip = null;
				if (isActive)
				{
					clip = audiosToRandomlyPlayOnEnter != null && audiosToRandomlyPlayOnEnter.Length > 0
						? audiosToRandomlyPlayOnEnter[Random.Range(0, audiosToRandomlyPlayOnEnter.Length)]
						: audioToPlayOnEnter;
				}
				else
				{
					clip = audiosToRandomlyPlayOnExit != null && audiosToRandomlyPlayOnExit.Length > 0
						? audiosToRandomlyPlayOnExit[Random.Range(0, audiosToRandomlyPlayOnExit.Length)]
						: audioToPlayOnExit;
				}
				if (clip == null)
				{
					return;
				}
				if (typeOfAudio == TypeOfAudio.PlayAudioSource_WhenClose || typeOfAudio == TypeOfAudio.Both)
				{
					if (objAudio == null && sfxPool == null)
					{
						objAudio = GetComponent<AudioSource>();
					}
					if (objAudio != null)
					{
						if (objAudio.clip != clip) objAudio.clip = clip;
						objAudio.Play();
					}
				}
				if ((typeOfAudio == TypeOfAudio.PlayOneShot_OnEnterExit || typeOfAudio == TypeOfAudio.Both) && sfxPool != null)
				{
					sfxPool.Play(clip, 1f);
				}
	}
	private void SetAnimTrigger(string triggerName)
	{
		if (anim == null || anim.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in anim.parameters)
		{
			if (prm.name == triggerName && prm.type == AnimatorControllerParameterType.Trigger)
			{
				anim.SetTrigger(triggerName);
				break;
			}
		}
	}
}
