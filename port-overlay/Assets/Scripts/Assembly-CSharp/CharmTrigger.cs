using UnityEngine;

[RequireComponent(typeof(SFXPool))]
public class CharmTrigger : UsableBase
{
	[Header("  ~☻☼☻~  Info")]
	[Tooltip("key to save/ load from. Doors unlock by checking the identical key")]
	public string factKey;

	[Tooltip("if true, will only check the fact on load.\nOnly needs to be disabled if there is some separate way to set this fact (e.g. an alternate way to open the door)")]
	public bool recheckFactOnStartOnly;

	[Tooltip("Charm stat must be >= this to succeed.\nNote: values over 50 are not possible without charm-enhancing gear.")]
	[Header("  ~♥♥♥~  STATS")]
	public int charmRequired;

	[Tooltip("when the player is at least this close, the device will visually unfold\nChecks distance ~once per second, so should be a little extra large to compensate for this.")]
	[Header("  ~★☆★~  VFX")]
	public float unfoldDistance;

	[Tooltip("point to focus the camera on when using.")]
	public Transform lookTarget;

	[Header("  ~♪♫♪~  SFX")]
	public AudioClip sfxFoldOut;

	public float volFoldOut;

	public AudioClip sfxFoldIn;

	public float volFoldIn;

	public AudioClip sfxSuccess;

	public float volSuccess;

	private Animator anim;

	private SFXPool sfx;

	private bool isSealed;

	private bool isUnfolded;

	private float distCheckTimer;

	private float unfoldDistSqr;

	private const float distCheckRate = 0.8f;

	// Порт (batch86): чарм-устройство — разворачивается вблизи, челлендж чарма по кнопке.
	public override void OnStart()
	{
		isSealed = true;
		QuestObjectRef = GetComponent<QuestObject>();
		anim = GetComponent<Animator>();
		sfx = GetComponent<SFXPool>();
		unfoldDistSqr = unfoldDistance * unfoldDistance;
		if (recheckFactOnStartOnly)
		{
			var save = DelusionSave.Instance;
			bool factTrue = false;
			if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
			{
				save.Facts.GetFact(factKey, out factTrue);
			}
			if (factTrue)
			{
				Callback_FactIsTrue();
			}
		}
	}

	public void OnDestroy()
	{
	if (!recheckFactOnStartOnly && DelusionSave.Instance != null)
	{
		DelusionSave.Instance.OnFactChange -= Callback_FactIsTrue;
	}
	}

	public void Callback_FactIsTrue()
	{
		isSealed = false;
		isUnfolded = true;
		if (anim != null && anim.runtimeAnimatorController != null)
		{
			foreach (var p in anim.parameters)
			{
				if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
				{
					anim.SetTrigger("Open");
					break;
				}
			}
		}
		if (sfx != null && sfxSuccess != null)
		{
			sfx.Play(sfxSuccess, volSuccess > 0f ? volSuccess : 1f);
		}
		UnityEngine.Debug.Log($"[CharmTrigger] '{name}' opened (fact '{factKey}')");
	}

	public override void PlayerUse()
	{
		if (isSealed)
		{
			StartChallenge();
		}
	}

	private void StartChallenge()
	{
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.StartCharm(this))
		{
			if (lookTarget != null)
			{
				var dm = DelusionManager.Instance;
				if (dm != null)
				{
					dm.PlayerForcedLook(lookTarget);
				}
			}
			return;
		}
		// Фолбэк без PlayerActions: прямая проверка.
		if (CheckStats())
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
			{
				save.Facts.SetFact(factKey, true);
				save.TriggerFactEvent();
			}
			Callback_FactIsTrue();
		}
		else
		{
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.SetCharmInt(charmRequired);
				note.StartCharmNote(false, false, false);
			}
		}
	}

	private bool CheckStats()
	{
		var ds = DelusionStats.Instance;
		return ds != null && ds.GetCharmSkill() >= charmRequired;
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void Update()
	{
		distCheckTimer += Time.unscaledDeltaTime;
		if (distCheckTimer < distCheckRate)
		{
			return;
		}
		distCheckTimer = 0f;
		CheckDist();
	}

	private void CheckDist()
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		float distSqr = (pm.transform.position - transform.position).sqrMagnitude;
		bool near = unfoldDistSqr > 0f ? distSqr <= unfoldDistSqr : distSqr <= 25f;
		if (near && !isUnfolded)
		{
			isUnfolded = true;
			if (anim != null && anim.runtimeAnimatorController != null)
			{
				foreach (var p in anim.parameters)
				{
					if (p.name == "Unfold" && p.type == AnimatorControllerParameterType.Trigger)
					{
						anim.SetTrigger("Unfold");
						break;
					}
				}
			}
			if (sfx != null && sfxFoldOut != null)
			{
				sfx.Play(sfxFoldOut, volFoldOut > 0f ? volFoldOut : 1f);
			}
		}
		else if (!near && isUnfolded && isSealed)
		{
			isUnfolded = false;
			if (anim != null && anim.runtimeAnimatorController != null)
			{
				foreach (var p in anim.parameters)
				{
					if (p.name == "Fold" && p.type == AnimatorControllerParameterType.Trigger)
					{
						anim.SetTrigger("Fold");
						break;
					}
				}
			}
			if (sfx != null && sfxFoldIn != null)
			{
				sfx.Play(sfxFoldIn, volFoldIn > 0f ? volFoldIn : 1f);
			}
		}
	}
}
