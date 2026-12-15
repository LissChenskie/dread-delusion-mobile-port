using UnityEngine;
using UnityEngine.Playables;

public class CutsceneTrigger : MonoBehaviour
{
	public enum CutsceneTriggerType
	{
		proximity = 0,
		use = 1,
		dialogue = 2
	}

	public PlayableDirector sceneToPlay;

	public CutsceneTriggerType triggerType;

	public bool triggerOncePerSession;

	public string triggerOncePerFact;

	public bool canSkipCinematic;

	private bool hasBeenPlayed;

	private TriggerWithScript triggerAfterCutscene;

	private void Start()
	{
		if (sceneToPlay != null)
				{
					sceneToPlay.stopped += OnDirectorStopped;
				}
	}

	private bool CheckConditions()
	{
		if (triggerOncePerSession && hasBeenPlayed)
				{
					return false;
				}
				if (!string.IsNullOrEmpty(triggerOncePerFact))
				{
					var save = DelusionSave.Instance;
					bool played = false;
					if (save != null && save.Facts != null)
					{
						save.Facts.GetFact(triggerOncePerFact, out played);
					}
					if (played)
					{
						return false;
					}
				}
				return true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (triggerType != CutsceneTriggerType.proximity || other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					TriggerCutscene();
				}
	}

	public void PlayerUse()
	{
		if (triggerType == CutsceneTriggerType.use)
				{
					TriggerCutscene();
				}
	}

	public void TriggerCutscene()
	{
		if (!CheckConditions())
				{
					return;
				}
				hasBeenPlayed = true;
				if (!string.IsNullOrEmpty(triggerOncePerFact))
				{
					var save = DelusionSave.Instance;
					if (save != null && save.Facts != null)
					{
						save.Facts.SetFact(triggerOncePerFact, true);
						save.TriggerFactEvent();
					}
				}
				if (sceneToPlay != null)
				{
					sceneToPlay.Play();
					UnityEngine.Debug.Log($"[CutsceneTrigger] '{name}': playing '{sceneToPlay.name}'");
				}
				else
				{
					AfterCutscene();
				}
	}

	private void AfterCutscene()
	{
		if (triggerAfterCutscene != null)
				{
					triggerAfterCutscene.Activate(false, false);
				}
	}

	private void OnDisable()
	{
		if (sceneToPlay != null)
				{
					sceneToPlay.stopped -= OnDirectorStopped;
				}
	}
	private void OnDirectorStopped(UnityEngine.Playables.PlayableDirector director)
	{
		AfterCutscene();
	}
}
