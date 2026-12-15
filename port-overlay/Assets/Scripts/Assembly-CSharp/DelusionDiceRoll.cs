using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DelusionDiceRoll : MonoSingleton<DelusionDiceRoll>
{
	[CompilerGenerated]
	private sealed class _003CEndRollScreen_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionDiceRoll _003C_003E4__this;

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
		public _003CEndRollScreen_003Ed__26(int _003C_003E1__state)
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

	public Events.DiceRollComplete OnDiceRollComplete;

	[Header("GUI assignments")]
	public Image skillIcon;

	public Image diceSprite_Required;

	public GameObject result_object;

	private Image diceSprite_Result;

	public Animator slidingDoor;

	public Slider rollTimerSlider;

	private Color diceWhite;

	private Color diceGreen;

	private Color diceRed;

	[Header("Dice Roll Data")]
	public bool diceRollActive;

	public float rollCharge;

	public float chargeOverTime;

	public float endDelay;

	private DiceResult currentResult;

	private SkillRollType currentRollType;

	[Header("Easy Requirements")]
	private int[] EasyTable;

	[Header("Medium Requirements")]
	private int[] MediumTable;

	[Header("Hard Requirements")]
	private int[] HardTable;

	[Header("Brutal Requirements")]
	private int[] BrutalTable;

	public override void Init()
	{
		if (diceWhite == default(Color)) diceWhite = Color.white;
				if (diceGreen == default(Color)) diceGreen = Color.green;
				if (diceRed == default(Color)) diceRed = Color.red;
				if (diceSprite_Result == null && diceSprite_Required != null)
				{
					diceSprite_Result = diceSprite_Required;
				}
				if (result_object != null) result_object.SetActive(false);
				UnityEngine.Debug.Log("[DelusionDiceRoll] init");
	}

	private void Update()
	{
		if (!diceRollActive)
				{
					return;
				}
				float chargeSpeed = chargeOverTime > 0f ? chargeOverTime : 1f;
				rollCharge += Time.unscaledDeltaTime * chargeSpeed;
				if (rollTimerSlider != null)
				{
					rollTimerSlider.value = Mathf.Clamp01(rollCharge);
				}
				if (rollCharge >= 1f)
				{
					diceRollActive = false;
					RollComplete();
				}
	}

	public DiceNumber SimpleDiceRoll()
	{
		return (DiceNumber)UnityEngine.Random.Range(0, 6);
	}

	public bool StartLockpickRoll(SkillDifficulty diff)
	{
		var ds = DelusionStats.Instance;
				int skill = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
				currentRollType = SkillRollType.lockpick;
				currentResult = GenerateDiceRoll(skill, diff, false);
				StartRolling();
				return currentResult != null && currentResult.isSuccess;
	}

	private void StartRolling()
	{
		diceRollActive = true;
				rollCharge = 0f;
				if (rollTimerSlider != null) rollTimerSlider.value = 0f;
				if (result_object != null) result_object.SetActive(true);
				if (slidingDoor != null && slidingDoor.runtimeAnimatorController != null)
				{
					foreach (var prm in slidingDoor.parameters)
					{
						if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							slidingDoor.SetTrigger("Open");
							break;
						}
					}
				}
	}

	private void RollComplete()
	{
	if (result_object != null) result_object.SetActive(true);
	bool success = currentResult != null && currentResult.isSuccess;
	var audio = DelusionAudio.Instance;
	if (diceSprite_Result != null)
	{
		diceSprite_Result.color = success ? diceGreen : diceRed;
		if (audio != null) audio.PlayAudio(success ? audio.lockpickSucceed : audio.lockpickFail);
	}
	if (slidingDoor != null) slidingDoor.SetBool("open", true);
	StartCoroutine(EndRollScreen());
	}

	[IteratorStateMachine(typeof(_003CEndRollScreen_003Ed__26))]
	private IEnumerator EndRollScreen()
	{
	yield return new WaitForSeconds(endDelay);
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.DeactivateGUI();
	diceRollActive = false;
	if (OnDiceRollComplete != null) OnDiceRollComplete.Invoke(currentResult != null && currentResult.isSuccess);
	if (currentResult == null || currentResult.isSuccess) yield break;
	var buffs = DelusionBuffs.Instance;
	var note = DelusionNote.Instance;
	if (currentResult.isNearMiss && buffs != null && buffs.CheckItemBuffs("superPick"))
	{
		if (note != null) note.StartSimpleNote("IconLuck", "NOTE_PICK_NEAR_MISS", true);
		yield break;
	}
	if (note != null) note.StartSimpleNote("IconLargeLock", "NOTE_PICK_FAIL", true);
	var ds = DelusionStats.Instance;
	if (ds != null) ds.ChangePicks(-1);
	}

	private void RollFailed(bool isNearMiss)
	{
		UnityEngine.Debug.LogWarning($"[DelusionDiceRoll] roll failed nearMiss={isNearMiss}");
				var note = DelusionNote.Instance;
				if (note != null)
				{
					note.StartSimpleNote(null, isNearMiss ? "DICE_NEAR_MISS" : "DICE_FAIL", false);
				}
	}

	public DiceResult GenerateDiceRoll(int skillNum, SkillDifficulty diff, bool usesEasyBuff)
	{
		// Оригинал (batch105): buff снижает required через ReduceDiceNumber (не наоборот).
		DiceNumber requiredNum = CalculateRequiredRoll(skillNum, diff);
		if (usesEasyBuff)
		{
			requiredNum = ReduceDiceNumber(requiredNum);
		}
		int rolled = (int)SimpleDiceRoll();
		var resultNum = (DiceNumber)Mathf.Clamp(rolled, 0, 5);
		bool success = rolled >= (int)requiredNum;
		bool nearMiss = !success && rolled + 1 == (int)requiredNum;
		var result = new DiceResult(requiredNum, resultNum, success, nearMiss);
		result.requiredNumber = requiredNum;
		result.resultNumber = resultNum;
		result.isSuccess = success;
		result.isNearMiss = nearMiss;
		return result;
	}

	private DiceNumber CalculateRequiredRoll(int skillNum, SkillDifficulty diff)
	{
		// Оригинал (batch105): таблицы гейтов — элементы [1..4] как gate5..gate2; veryEasy отдельной формулой.
		// Значения таблиц лежат в field-RVA бинаря оригинала; фолбэки Gate() — наши прежние приближения.
		switch (diff)
		{
			case SkillDifficulty.veryEasy:
				return VeryEasyCalc(skillNum);
			case SkillDifficulty.brutal:
				return CalcRollBase(skillNum, Gate(BrutalTable, 1, 8), Gate(BrutalTable, 2, 10), Gate(BrutalTable, 3, 12), Gate(BrutalTable, 4, 14));
			case SkillDifficulty.hard:
				return CalcRollBase(skillNum, Gate(HardTable, 1, 6), Gate(HardTable, 2, 8), Gate(HardTable, 3, 10), Gate(HardTable, 4, 12));
			case SkillDifficulty.medium:
				return CalcRollBase(skillNum, Gate(MediumTable, 1, 4), Gate(MediumTable, 2, 6), Gate(MediumTable, 3, 8), Gate(MediumTable, 4, 10));
			default:
				return CalcRollBase(skillNum, Gate(EasyTable, 1, 2), Gate(EasyTable, 2, 4), Gate(EasyTable, 3, 6), Gate(EasyTable, 4, 8));
		}
	}

	private DiceNumber CalcRollBase(int skillNum, int gate5, int gate4, int gate3, int gate2)
	{
		// Оригинал (batch105): skill<gate5->six, <gate4->five, <gate3->four, <gate2->three, иначе two.
		if (skillNum < gate5) return DiceNumber.six;
		if (skillNum < gate4) return DiceNumber.five;
		if (skillNum < gate3) return DiceNumber.four;
		if (skillNum < gate2) return DiceNumber.three;
		return DiceNumber.two;
	}

	private DiceNumber VeryEasyCalc(int skillNum)
	{
		// Оригинал (batch105): skill<30 -> three, иначе two.
		return skillNum < 30 ? DiceNumber.three : DiceNumber.two;
	}

	private DiceNumber ReduceDiceNumber(DiceNumber diceNum)
	{
		// Оригинал (batch105, jump table в бинаре): 0->0, 1->1, 2->1, 3->2, 4->3, 5->4, >5->2.
		switch ((int)diceNum)
		{
			case 0: return DiceNumber.one;
			case 1: return DiceNumber.two;
			case 2: return DiceNumber.two;
			case 3: return DiceNumber.three;
			case 4: return DiceNumber.four;
			case 5: return DiceNumber.five;
			default: return DiceNumber.three;
		}
	}

	public bool CharmLuckySuccess()
	{
		// Оригинал (batch105): только с баффом perfume — 25% шанс (Random.value < 0.25).
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("perfume"))
		{
			return UnityEngine.Random.value < 0.25f;
		}
		return false;
	}
	private int Gate(int[] table, int index, int fallback)
	{
		if (table != null && index >= 0 && index < table.Length && table[index] > 0)
		{
			return table[index];
		}
		return fallback;
	}

	private void HideResult()
	{
		if (result_object != null)
		{
			result_object.SetActive(false);
		}
	}
}
