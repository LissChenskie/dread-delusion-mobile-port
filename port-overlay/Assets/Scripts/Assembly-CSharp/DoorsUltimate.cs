using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(SaveableObject))]
[RequireComponent(typeof(SFXPool))]
public class DoorsUltimate : MonoBehaviour, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CMakeRubble_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsUltimate _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CMakeRubble_003Ed__59(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	[Header("♥ LOCKPICK ♥")]
	public bool unlockableByPick;

	public SkillDifficulty lockDifficulty;

	[Header("♥ KEY ITEM ♥")]
	public bool unlockableByItem;

	public string itemNeededID;

	public bool destroyItemOnUse;

	[Tooltip("if set to true, the item must ALSO match the needed rarity.")]
	public bool requireRarity;

	[Tooltip("if requireRarity is true, the item must be this rare")]
	public ItemRarity itemNeededRarity;

	[Header("♥ BREAKABLE ♥")]
	public bool unlockableBySmash;

	public int mightRequired;

	[Header("♥ BY FACT ♥")]
	public bool unlockableByFact;

	[Tooltip("door unlocks when this fact = true")]
	public string factID;

	[Tooltip("if true, the door swings open when the fact becomes true. If false, it unlocks, but still must be opened by the player. ")]
	public bool factOpensItself;

	[Header("♥ LORE TRIGGERs ♥")]
	public bool unlockableByLore;

	public LoreTrigger[] loreTriggers;

	[Tooltip("if true, the door swings open when the lore switches are all on. If false, it unlocks, but still must be opened by the player. ")]
	public bool loreOpensItself;

	[Header("♥ ENEMIES ♥")]
	public DoorsDelusionStats.EnemyCanOpen enemyCanOpen;

	[Header("♥ etc ♥")]
	[Tooltip("unlocking or opening the door will set this fact to true")]
	public string factToSet;

	[Header("~~~BACK~END~~~")]
	public GameObject[] doorBasic;

	public GameObject[] doorSmashable;

	public GameObject doorSmashableRubble;

	public GameObject silverLocks;

	public GameObject goldLocks;

	public GameObject itemLock;

	public GameObject specialLock;

	private const float rubbleClearTime = 2.5f;

	public GameObject[] disableOnSmash;

	public GameObject[] enableOnSmash;

	[Tooltip("When picking the lock, this is where the camera temporarily force-looks")]
	public Transform lookTarget;

	[Tooltip("this clip plays when you open the door")]
	public AudioClip sfxOpen;

	[Tooltip("this clip plays when you break a door by attacking")]
	public AudioClip sfxSmash;

	[Tooltip("this clip plays when you unlock a door remotely but it isn't set to open itself")]
	public AudioClip sfxUnlock;

	[Tooltip("volume of sfx")]
	public float sfxVol;

	private Animator doorAnim;

	private float lastAnimTime;

	private const float ANIMATOR_DISABLE_DELAY = 3f;

	private AudioSource doorAudio;

	private DoorState st8;

	private bool smashOnly;

	private bool loreComplete;

	private bool factIsSet;

	private SFXPool sfxPool;

	private OffMeshLink link;

	public bool doorDebugging;

	private bool hasBeenInitialized;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch78): универсальная дверь — pick/item/fact/lore/smash, сейв состояния, SFX, навлинк.
	private float m_animDisableAt = -1f;
	private bool m_rubbleCleared;

	private bool AnimHas(string param)
	{
		if (doorAnim == null || doorAnim.runtimeAnimatorController == null)
		{
			return false;
		}
		foreach (var p in doorAnim.parameters)
		{
			if (p.name == param)
			{
				return true;
			}
		}
		return false;
	}

	private void AnimTrigger(string triggerName)
	{
		if (doorAnim != null && AnimHas(triggerName))
		{
			doorAnim.SetTrigger(triggerName);
		}
	}

	public DoorState GetSt8()
	{
		return st8;
	}

	public void OnEnable()
	{
		if (!hasBeenInitialized)
		{
			Initialize();
		}
	}

	public void Initialize()
	{
		if (hasBeenInitialized)
		{
			return;
		}
		hasBeenInitialized = true;
		if (doorAnim == null)
		{
			doorAnim = GetComponentInChildren<Animator>(true);
		}
		if (doorAudio == null)
		{
			doorAudio = GetComponent<AudioSource>();
		}
		if (sfxPool == null)
		{
			sfxPool = GetComponent<SFXPool>();
		}
		if (link == null)
		{
			link = GetComponentInChildren<OffMeshLink>(true);
		}
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (saveData.IsActive())
		{
			st8 = DoorState.unlocked;
			if (factToSet != null)
			{
				// Сохранённое состояние разблокировано ранее.
			}
		}
		UpdateLockObject();
		RefreshNavLink();
	}

	public void Awake()
	{
		Initialize();
	}

	public void Start()
	{
		// Оригинал (batch294, ISIL Start): подписка на изменение фактов при unlockableByFact (отписка в OnDestroy).
		if (unlockableByFact)
		{
			DelusionSave.Instance.OnFactChange += Callback_FactIsTrue;
		}
		Initialize();
		CheckTriggers();
	}

	public void OnDestroy()
	{
	if (DelusionSave.Instance != null && unlockableByFact)
	{
		DelusionSave.Instance.OnFactChange -= Callback_FactIsTrue;
	}
	}

	public void Callback_FactIsTrue()
	{
		factIsSet = true;
		if (factOpensItself)
		{
			UnlockDoor(true, false);
		}
		UpdateLockObject();
	}

	public bool CanBeOpenedByEnemy()
	{
		switch (enemyCanOpen)
		{
			case DoorsDelusionStats.EnemyCanOpen.Always:
				return st8 != DoorState.smashed;
			case DoorsDelusionStats.EnemyCanOpen.Never:
				return false;
			default:
				return st8 == DoorState.unlocked || st8 == DoorState.open;
		}
	}

	public void CheckTriggers()
	{
		if (unlockableByFact && !string.IsNullOrEmpty(factID))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				bool value;
				if (save.Facts.GetFact(factID, out value) && value)
				{
					factIsSet = true;
				}
			}
		}
		UpdateLockObject();
	}

	public void AnimDone()
	{
		if (st8 == DoorState.midOpen)
		{
			st8 = DoorState.open;
		}
		else if (st8 == DoorState.midClose)
		{
			st8 = DoorState.unlocked;
		}
		else if (st8 == DoorState.midPick)
		{
			st8 = DoorState.locked;
		}
		RefreshNavLink();
		DisableAnimatorCoroutine();
		UpdateLockObject();
	}

	private void Update()
	{
		if (m_animDisableAt > 0f && Time.time >= m_animDisableAt)
		{
			m_animDisableAt = -1f;
			if (doorAnim != null)
			{
				doorAnim.enabled = false;
			}
		}
	}

	public bool TryUseDoor()
	{
		if (st8 == DoorState.open)
		{
			CloseDoor();
			return true;
		}
		if (st8 == DoorState.unlocked)
		{
			OpenDoor(PlayerMove.instance != null ? PlayerMove.instance.transform : null, true);
			return true;
		}
		if (st8 == DoorState.locked)
		{
			return TryUnlockByUse();
		}
		return false;
	}

	public void UseDoor()
	{
		TryUseDoor();
	}

	private bool TryUnlockByUse()
	{
		CheckTriggers();
		if (TryUseItem())
		{
			UnlockDoor(true, false);
			return true;
		}
		if (factIsSet)
		{
			UnlockDoor(true, false);
			return true;
		}
		if (unlockableByLore && loreTriggers != null && loreTriggers.Length > 0 && !loreComplete)
		{
			var actions = DelusionPlayerActions.Instance;
			var ds = DelusionStats.Instance;
			int cost = ds != null ? ds.CheckLoreManaNeeded(lockDifficulty) : 10;
			if (actions != null && actions.StartLore(cost, loreTriggers[0]))
			{
				UnityEngine.Debug.Log($"[DoorsUltimate] lore challenge started cost={cost} on '{name}'");
				return true;
			}
		}
		if (unlockableByPick)
		{
			StartLockpick();
			return true;
		}
		if (unlockableBySmash)
		{
			MightCheckFailedNote();
		}
		return false;
	}

	public void TrySmash(int str)
	{
		if (!unlockableBySmash)
		{
			return;
		}
		if (str >= mightRequired)
		{
			SmashDoor(true);
		}
		else
		{
			MightCheckFailedNote();
		}
	}

	private void SmashDoor(bool makeRubble)
	{
	SetFactIfNotAlreadySet();
	st8 = DoorState.smashed;
	UpdateLockObject();
	DelusionManager.Instance.ToggleObjectArray(doorSmashable, false);
	DelusionManager.Instance.ToggleObjectArray(doorBasic, false);
	foreach (var go in disableOnSmash) go.SetActive(false);
	foreach (var go in enableOnSmash) go.SetActive(true);
	if (makeRubble)
	{
		PlaySFX(sfxSmash);
		if (doorSmashableRubble != null) StartCoroutine(MakeRubble());
	}
	}


	[IteratorStateMachine(typeof(_003CMakeRubble_003Ed__59))]
	private IEnumerator MakeRubble()
	{
	if (doorSmashable != null && doorSmashable.Length >= 1)
	{
		doorSmashableRubble.transform.position = doorSmashable[0].transform.position;
		doorSmashableRubble.transform.rotation = doorSmashable[0].transform.rotation;
	}
	doorSmashableRubble.SetActive(true);
	yield return new UnityEngine.WaitForSeconds(2.5f);
	Destroy(doorSmashableRubble);
	}

	public void OpenDoor(Transform user = null, bool playSound = false)
	{
		if (st8 == DoorState.locked || st8 == DoorState.smashed || st8 == DoorState.open)
		{
			return;
		}
		st8 = DoorState.midOpen;
		if (doorAnim != null)
		{
			doorAnim.enabled = true;
		}
		AnimTrigger("Open");
		if (playSound)
		{
			PlaySFX(sfxOpen);
		}
		if (user != null && PlayerMove.instance != null && user == PlayerMove.instance.transform && lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
		RefreshNavLink();
	}

	private void CloseDoor()
	{
		if (st8 != DoorState.open)
		{
			return;
		}
		st8 = DoorState.midClose;
		if (doorAnim != null)
		{
			doorAnim.enabled = true;
		}
		AnimTrigger("Close");
		PlaySFX(sfxOpen);
		RefreshNavLink();
	}

	private void DisableAnimatorCoroutine()
	{
		lastAnimTime = Time.time;
		m_animDisableAt = Time.time + ANIMATOR_DISABLE_DELAY;
	}

	private void UpdateLockObject()
	{
		bool locked = st8 == DoorState.locked;
		SetLockObject(silverLocks, locked && unlockableByPick);
		SetLockObject(goldLocks, locked && unlockableByItem);
		SetLockObject(itemLock, locked && unlockableByItem);
		SetLockObject(specialLock, locked && (unlockableByLore || unlockableByFact));
	}

	private void SetLockObject(GameObject lockObj, bool isActive)
	{
		if (lockObj != null)
		{
			lockObj.SetActive(isActive);
		}
	}

	private void StartLockpick()
	{
		st8 = DoorState.midPick;
		if (doorAnim != null)
		{
			doorAnim.enabled = true;
		}
		AnimTrigger("Lockpick");
		var ds = DelusionStats.Instance;
		int lockpick = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
		int threshold = ds != null ? ds.CheckLoreManaNeeded(lockDifficulty) : 10;
		bool success = lockpick * 2 >= threshold;
		OnRollComplete(success);
	}

	private void OnRollComplete(bool isSuccess)
	{
		if (isSuccess)
		{
			PlaySFX(sfxUnlock);
			UnlockDoor(true, false);
		}
		else
		{
			st8 = DoorState.locked;
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.StartSimpleNote(null, "LOCKPICK_FAIL", false);
			}
			UnityEngine.Debug.LogWarning($"[DoorsUltimate] lockpick failed on '{name}'");
			UpdateLockObject();
		}
	}

	public void UnlockDoor(bool alsoOpen, bool fromSave)
	{
	if (saveData != null) saveData.ToggleActivate(true);
	SetFactIfNotAlreadySet();
	if (!fromSave) PlaySFX(sfxUnlock);
	if (st8 == DoorState.locked || st8 == DoorState.midPick)
	{
		st8 = DoorState.unlocked;
		UpdateLockObject();
	}
	if (alsoOpen) OpenDoor(null, !fromSave);
	if (!fromSave)
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.unlock);
	}
	foreach (var lt in loreTriggers)
	{
		if (lt.loreStats != null) lt.loreStats.isSealed = false;
		lt.loreObjAnim.SetTrigger("activate");
		lt.loreSpecsEffect.SetActive(false);
	}
	}

	private bool TryUseItem()
	{
		if (!unlockableByItem || string.IsNullOrEmpty(itemNeededID))
		{
			return false;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return false;
		}
		ItemInstance owned;
		if (requireRarity)
		{
			owned = inv.GetItemFromInventory(itemNeededID, itemNeededRarity);
		}
		else
		{
			owned = inv.GetItemFromInvAnyRarity(itemNeededID);
		}
		if (owned == null)
		{
			return false;
		}
		if (destroyItemOnUse)
		{
			inv.RemoveItem(owned, 1, false);
		}
		PlaySFX(sfxUnlock);
		return true;
	}

	private void PlaySFX(AudioClip clip)
	{
		if (clip == null)
		{
			return;
		}
		if (sfxPool != null)
		{
			sfxPool.Play(clip, sfxVol > 0f ? sfxVol : 1f);
		}
		else if (doorAudio != null)
		{
			doorAudio.PlayOneShot(clip, sfxVol > 0f ? sfxVol : 1f);
		}
	}

	private bool IsPlayerInFront()
	{
		var pm = PlayerMove.instance;
		return pm != null && IsInFront(pm.transform);
	}

	private bool IsInFront(Transform t)
	{
		if (t == null)
		{
			return false;
		}
		Vector3 to = t.position - transform.position;
		to.y = 0f;
		Vector3 fwd = transform.forward;
		fwd.y = 0f;
		if (to.sqrMagnitude < 0.0001f || fwd.sqrMagnitude < 0.0001f)
		{
			return true;
		}
		return Vector3.Dot(fwd.normalized, to.normalized) > 0f;
	}

	private void RefreshNavLink()
	{
		if (link != null)
		{
			link.activated = st8 == DoorState.unlocked || st8 == DoorState.open || st8 == DoorState.smashed;
		}
	}

	private void MightCheckFailedNote()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "NEED_MIGHT", false);
		}
		UnityEngine.Debug.LogWarning($"[DoorsUltimate] smash failed on '{name}': mightRequired={mightRequired}");
	}

	private void SetDoorUSaveData(bool isUnlocked, bool isSmashed)
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ChangeValue(isUnlocked);
		saveData.ChangeValue(isSmashed ? 1 : 0);
		saveData.ToggleActivate(isUnlocked);
	}

	private void SetFactIfNotAlreadySet()
	{
	if (factIsSet) return;
	if (string.IsNullOrEmpty(factToSet)) return;
	factIsSet = true;
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null) save.Facts.SetFact(factToSet, true);
	}

	object ISaveable.CaptureState()
	{
	if (saveData == null) return null;
	if (doorDebugging)
	{
		var note = DelusionNote.Instance;
		if (note != null) note.DebugAndConsole(string.Format("Saving Door: changed={0}, unlocked={1}, smashed={2}", saveData.CheckDefaultChanged(), saveData.IsActive(), saveData.ReturnBool()));
	}
	if (saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (!hasBeenInitialized) Initialize();
	if (state is SaveData restored) saveData = restored;
	if (doorDebugging && saveData != null)
	{
		var note = DelusionNote.Instance;
		if (note != null) note.DebugAndConsole(string.Format("Loading Door: changed={0}, unlocked={1}, smashed={2}", saveData.CheckDefaultChanged(), saveData.IsActive(), saveData.ReturnBool()));
	}
	if (saveData == null) return;
	if (saveData.ReturnBool()) SmashDoor(false);
	else if (saveData.IsActive()) UnlockDoor(false, true);
	}
}
