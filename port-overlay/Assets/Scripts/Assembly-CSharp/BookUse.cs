using UnityEngine;

public class BookUse : UsableBase
{
	public string bookID;

	public BookState bookState;

	public Animator bookAnim;

	public Transform lookTarget;

	private bool bookIsActive;

	private bool hasBeenInitialized;

	private float lastActiveTime;

	private const float ANIMATOR_DISABLE_DELAY = 5f;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				hasBeenInitialized = true;
				LanguageCheck();
	}

	private void OnEnable()
	{
		if (!hasBeenInitialized)
				{
					QuestObjectRef = GetComponent<QuestObject>();
					hasBeenInitialized = true;
				}
	}

	private void OnDisable()
	{
		GUIExit();
	}

	public override void PlayerUse()
	{
		StartBookOpen();
	}

	private void LanguageCheck()
	{
		var tf = DelusionTextFiles.Instance;
				if (tf == null || tf.ReturnBook(bookID) == null)
				{
					UnityEngine.Debug.LogWarning($"[BookUse] '{name}': book '{bookID}' not found in text data");
				}
	}

	private void GUIExit()
	{
		if (!bookIsActive && !hasBeenInitialized)
				{
					return;
				}
				bookIsActive = false;
				var pm = PlayerMove.instance;
				if (pm != null)
				{
					pm.SetFreezeAllMovement(false);
				}
				var dm = DelusionManager.Instance;
				if (dm != null)
				{
					dm.CancelPlayerForcedLook();
				}
				DisableAnimatorCoroutine();
	}

	private void StartBookOpen()
	{
		var books = DelusionBooks.Instance;
				bool opened = books != null && books.StartBook(bookID, bookState, true);
				if (!opened)
				{
					UnityEngine.Debug.LogWarning($"[BookUse] '{name}': could not open book '{bookID}'");
					return;
				}
				bookIsActive = true;
				lastActiveTime = Time.time;
				var ds = DelusionStats.Instance;
				if (ds != null && !string.IsNullOrEmpty(bookID))
				{
					ds.AddToBookList(bookID);
				}
				if (bookAnim != null && bookAnim.runtimeAnimatorController != null)
				{
					foreach (var p in bookAnim.parameters)
					{
						if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
						{
							bookAnim.SetTrigger("Open");
							break;
						}
					}
				}
				if (lookTarget != null)
				{
					var dm = DelusionManager.Instance;
					if (dm != null)
					{
						dm.PlayerForcedLook(lookTarget);
					}
				}
				Invoke(nameof(DisableAnimatorCoroutine), ANIMATOR_DISABLE_DELAY);
	}

	private void DisableAnimatorCoroutine()
	{
		if (bookAnim != null && Time.time - lastActiveTime >= ANIMATOR_DISABLE_DELAY)
				{
					bookAnim.enabled = false;
				}
				else if (bookAnim != null)
				{
					bookAnim.enabled = true;
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
