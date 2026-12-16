using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class DelusionNote : MonoSingleton<DelusionNote>
{
	private delegate void debug(string message);

	[CompilerGenerated]
	private sealed class _003CNoteFadeOff_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionNote _003C_003E4__this;

		private float _003CfadeSpeed_003E5__2;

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
		public _003CNoteFadeOff_003Ed__44(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CNoteFadeOn_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionNote _003C_003E4__this;

		private float _003CfadeSpeed_003E5__2;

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
		public _003CNoteFadeOn_003Ed__42(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CNoteStay_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionNote _003C_003E4__this;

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
		public _003CNoteStay_003Ed__43(int _003C_003E1__state)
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

	public GameObject noteObject;

	public CanvasGroup noteCanvasGroup;

	public Image displaySprite;

	public Text displayText;

	public float noteFadeTime;

	public float noteStayTime;

	public Sprite defaultSprite;

	public bool noteIsDisplaying;

	private int charmValueNeeded;

	public GameObject consoleObject;

	public CanvasGroup consoleCanvasGroup;

	private const int consoleHistoryLength = 10;

	public Text consoleText;

	private readonly Queue<string> consoleStrings;

	public Text consoleFactText;

	private readonly Queue<string> consoleFactStrings;

	public Text errorText;

	private readonly Queue<string> consoleErrorStrings;

	private readonly StringBuilder consoleStringBuilder;

	private Queue<Notification> noteQueue;

	// Порт (batch74): очередь уведомлений (fade/stay/fade в Update) и игровая консоль (3 ленты по 10 строк).
	// Readonly-очереди базы не инициализированы в экспорте — свои очереди рядом, поля базы не трогаем.
	private readonly Queue<string> m_consoleStrings = new Queue<string>();
	private readonly Queue<string> m_consoleFactStrings = new Queue<string>();
	private readonly Queue<string> m_consoleErrorStrings = new Queue<string>();
	private int m_notePhase;
	private float m_noteTimer;

	public bool ConsoleVisible
	{
		get
		{
			return consoleObject != null && consoleObject.activeInHierarchy;
		}
		set
		{
			if (consoleObject != null)
			{
				consoleObject.SetActive(value);
			}
			if (consoleCanvasGroup != null)
			{
				consoleCanvasGroup.alpha = value ? 1f : 0f;
			}
		}
	}

	public override void Init()
	{
		if (noteQueue == null)
		{
			noteQueue = new Queue<Notification>();
		}
		if (noteCanvasGroup != null)
		{
			noteCanvasGroup.alpha = 0f;
		}
		if (noteObject != null)
		{
			noteObject.SetActive(false);
		}
		UnityEngine.Debug.Log("[DelusionNote] Init (port)");
	}

	private void Update()
	{
		if (!noteIsDisplaying || noteCanvasGroup == null)
		{
			return;
		}
		float fadeTime = noteFadeTime > 0f ? noteFadeTime : 0.4f;
		float stayTime = noteStayTime > 0f ? noteStayTime : 2.5f;
		m_noteTimer += Time.unscaledDeltaTime;
		switch (m_notePhase)
		{
			case 1:
				noteCanvasGroup.alpha = Mathf.Clamp01(m_noteTimer / fadeTime);
				if (m_noteTimer >= fadeTime)
				{
					m_notePhase = 2;
					m_noteTimer = 0f;
					noteCanvasGroup.alpha = 1f;
				}
				break;
			case 2:
				if (m_noteTimer >= stayTime)
				{
					m_notePhase = 3;
					m_noteTimer = 0f;
				}
				break;
			case 3:
				noteCanvasGroup.alpha = 1f - Mathf.Clamp01(m_noteTimer / fadeTime);
				if (m_noteTimer >= fadeTime)
				{
					m_notePhase = 0;
					m_noteTimer = 0f;
					noteIsDisplaying = false;
					if (noteObject != null)
					{
						noteObject.SetActive(false);
					}
					CheckQueue();
				}
				break;
		}
	}

	public void DebugLine(string logString, string stackTrace, LogType type)
	{
		string line = string.IsNullOrEmpty(stackTrace) ? logString : logString + " " + stackTrace;
		switch (type)
		{
			case LogType.Error:
			case LogType.Exception:
			case LogType.Assert:
				ConsoleError(line);
				break;
			case LogType.Warning:
				FactConsoleLine(line);
				break;
			default:
				ConsoleLine(line);
				break;
		}
	}

	public void DebugAndConsole(string newText)
	{
		UnityEngine.Debug.Log(newText);
		ConsoleLine(newText);
	}

	public void FactConsoleLine(string newText)
	{
		ConsoleLineLogic(newText, m_consoleFactStrings);
		ConsoleTextOutput(m_consoleFactStrings, consoleFactText);
	}

	public void ConsoleLine(string newText)
	{
		ConsoleLineLogic(newText, m_consoleStrings);
		ConsoleTextOutput(m_consoleStrings, consoleText);
	}

	public void ConsoleError(string newText)
	{
		ConsoleLineLogic(newText, m_consoleErrorStrings);
		ConsoleTextOutput(m_consoleErrorStrings, errorText);
	}

	private void ConsoleLineLogic(string newText, Queue<string> strings)
	{
		if (strings == null || string.IsNullOrEmpty(newText))
		{
			return;
		}
		strings.Enqueue(newText);
		while (strings.Count > consoleHistoryLength)
		{
			strings.Dequeue();
		}
	}

	private void ConsoleTextOutput(Queue<string> strings, Text output)
	{
		if (output == null || strings == null)
		{
			return;
		}
		var sb = new StringBuilder();
		foreach (string line in strings)
		{
			if (sb.Length > 0) sb.Append('\n');
			sb.Append(line);
		}
		output.text = sb.ToString();
	}

	public void StartNewNote(Sprite newSprite, string newText, bool isStackable)
	{
		if (!isStackable && noteIsDisplaying) return;
		if (noteQueue == null) noteQueue = new Queue<Notification>();
		var note = CreateNotification(newSprite, newText);
		if (!noteQueue.Contains(note)) noteQueue.Enqueue(note);
		CheckQueue();
	}

	public void CancelQueue()
	{
		if (noteQueue != null)
		{
			noteQueue.Clear();
		}
		noteIsDisplaying = false;
		m_notePhase = 0;
		m_noteTimer = 0f;
		if (noteCanvasGroup != null)
		{
			noteCanvasGroup.alpha = 0f;
		}
		if (noteObject != null)
		{
			noteObject.SetActive(false);
		}
	}

	public void SetCharmInt(int charmNeeded)
	{
		charmValueNeeded = charmNeeded;
	}

	public void StartCharmNote(bool isSuccess, bool isStackable, bool isLuckyWin)
	{
		string text = isSuccess
			? (isLuckyWin ? $"Charmed! (lucky, needed {charmValueNeeded})" : $"Charmed! (needed {charmValueNeeded})")
			: $"Failed to charm (needed {charmValueNeeded})";
		StartNewNote(defaultSprite, text, isStackable);
	}

	public void StartEnticeNote(bool isSuccess, bool isCertain)
	{
		string text;
		if (isSuccess)
		{
			text = isCertain ? "Enticed!" : "Enticed (lucky!)";
		}
		else
		{
			text = "Not enticed";
		}
		StartNewNote(defaultSprite, text, false);
	}

	public void StartSimpleNote(string spriteLookupRef, string textLookupRef, bool isStackable)
	{
		var db = DelusionItemDatabase.Instance;
		var sprite = db != null ? db.ReturnSprite(spriteLookupRef) : null;
		var tf = DelusionTextFiles.Instance;
		string text = tf != null ? tf.GetText(textLookupRef) : textLookupRef;
		StartNewNote(sprite != null ? sprite : defaultSprite, text, isStackable);
	}

	public void StartSimpleNoteDblString(string spriteLookupRef, string textLookupRef, string extraText, bool isStackable)
	{
		var db = DelusionItemDatabase.Instance;
		var sprite = db != null ? db.ReturnSprite(spriteLookupRef) : null;
		var tf = DelusionTextFiles.Instance;
		string text = (tf != null ? tf.GetText(textLookupRef) : textLookupRef) + (extraText ?? "");
		StartNewNote(sprite != null ? sprite : defaultSprite, text, isStackable);
	}

	private void CheckQueue()
	{
		if (noteIsDisplaying || noteQueue == null || noteQueue.Count == 0)
		{
			return;
		}
		DisplayNotification(noteQueue.Dequeue());
	}

	private Notification CreateNotification(Sprite newSprite, string newText)
	{
		return new Notification
		{
			noteSprite = newSprite != null ? newSprite : defaultSprite,
			noteText = newText ?? ""
		};
	}

	private void DisplayNotification(Notification note)
	{
		if (note == null)
		{
			return;
		}
		noteIsDisplaying = true;
		m_notePhase = 1;
		m_noteTimer = 0f;
		if (noteObject != null)
		{
			noteObject.SetActive(true);
		}
		if (noteCanvasGroup != null)
		{
			noteCanvasGroup.alpha = 0f;
		}
		if (displaySprite != null)
		{
			displaySprite.sprite = note.noteSprite;
			displaySprite.enabled = note.noteSprite != null;
		}
		if (displayText != null)
		{
			displayText.text = note.noteText;
		}
	}

	[IteratorStateMachine(typeof(_003CNoteFadeOn_003Ed__42))]
	private IEnumerator NoteFadeOn()
	{
	noteCanvasGroup.alpha = 0f;
	float velocity = Mathf.Abs(noteCanvasGroup.alpha - 1f) / noteFadeTime;
	while (!Mathf.Approximately(noteCanvasGroup.alpha, 1f))
	{
		float delta = 1f - noteCanvasGroup.alpha;
		float step = Time.unscaledDeltaTime * velocity;
		if (step < Mathf.Abs(delta))
		{
			float coeff = delta >= 0f ? 1f : -1f;
			noteCanvasGroup.alpha += coeff * step;
		}
		else noteCanvasGroup.alpha = 1f;
		yield return null;
	}
	StartCoroutine(NoteStay());
	}

	[IteratorStateMachine(typeof(_003CNoteStay_003Ed__43))]
	private IEnumerator NoteStay()
	{
	yield return new WaitForSecondsRealtime(noteStayTime);
	StartCoroutine(NoteFadeOff());
	}

	[IteratorStateMachine(typeof(_003CNoteFadeOff_003Ed__44))]
	private IEnumerator NoteFadeOff()
	{
	float velocity = Mathf.Abs(noteCanvasGroup.alpha - 0f) / noteFadeTime;
	if (noteCanvasGroup == null)
	{
		noteIsDisplaying = false;
		CheckQueue();
		yield break;
	}
	while (!Mathf.Approximately(noteCanvasGroup.alpha, 0f))
	{
		float delta = -noteCanvasGroup.alpha;
		float step = Time.unscaledDeltaTime * velocity;
		if (step < Mathf.Abs(delta))
		{
			float coeff = delta >= 0f ? 1f : -1f;
			noteCanvasGroup.alpha += coeff * step;
		}
		else noteCanvasGroup.alpha = 0f;
		yield return null;
	}
	noteIsDisplaying = false;
	CheckQueue();
	}
}
