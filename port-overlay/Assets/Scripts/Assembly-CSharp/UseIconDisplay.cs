using UnityEngine;
using UnityEngine.UI;

public class UseIconDisplay : MonoBehaviour
{
	[Header("Current Display")]
	public UseIconDisplayMode useIconMode;

	public SkillDifficulty skillDifficulty;

	[Header("Assignments")]
	public bool crosshairActive;

	public GameObject difficultyFrames;

	public GameObject difficultyGlow;

	public GameObject useIcon;

	public Text textPrompt;

	public Image imagePrompt;

	public Image difficultyFramesIMG;

	public Image useIconIMG;

	public Sprite useUse;

	public Sprite useBed;

	public Sprite useLock;

	public Sprite useLore;

	public Sprite useTalk;

	public Sprite useDoor;

	public Sprite useTeleport;

	public Sprite nullSprite;

	public Sprite frameEasy;

	public Sprite frameMedium;

	public Sprite frameHard;

	public Sprite frameBrutal;

	public Sprite useDock;

	// Порт (batch85): иконка взаимодействия у прицела + рамка сложности скилла.
	private void Start()
	{
		UpdateDisplay();
	}

	private void Update()
	{
		if (crosshairActive && useIcon != null)
		{
			useIcon.SetActive(useIconMode != UseIconDisplayMode.None);
		}
	}

	public void SkillDisplay()
	{
		UpdateDisplay();
	}

	private void DisplayFrames(bool isActive)
	{
		if (difficultyFrames != null)
		{
			difficultyFrames.SetActive(isActive);
		}
		if (difficultyGlow != null)
		{
			difficultyGlow.SetActive(isActive);
		}
		if (isActive && difficultyFramesIMG != null)
		{
			Sprite frame = null;
			switch (skillDifficulty)
			{
				case SkillDifficulty.brutal: frame = frameBrutal; break;
				case SkillDifficulty.hard: frame = frameHard; break;
				case SkillDifficulty.medium: frame = frameMedium; break;
				default: frame = frameEasy; break;
			}
			difficultyFramesIMG.sprite = frame;
			difficultyFramesIMG.enabled = frame != null;
		}
	}

	private void UpdateDisplay()
	{
		bool showing = useIconMode != UseIconDisplayMode.None;
		if (useIcon != null)
		{
			useIcon.SetActive(showing);
		}
		if (useIconIMG != null)
		{
			Sprite sprite = null;
			switch (useIconMode)
			{
				case UseIconDisplayMode.Bed: sprite = useBed; break;
				case UseIconDisplayMode.Lock: sprite = useLock; break;
				case UseIconDisplayMode.Lore: sprite = useLore; break;
				case UseIconDisplayMode.Talk: sprite = useTalk; break;
				case UseIconDisplayMode.Door: sprite = useDoor; break;
				case UseIconDisplayMode.Teleport: sprite = useTeleport; break;
				case UseIconDisplayMode.Dock: sprite = useDock; break;
				default: sprite = useUse; break;
			}
			useIconIMG.sprite = showing && sprite != null ? sprite : nullSprite;
			useIconIMG.enabled = showing && useIconIMG.sprite != null;
		}
		DisplayFrames(showing && (useIconMode == UseIconDisplayMode.Lock || useIconMode == UseIconDisplayMode.Lore));
		DisplayInteractText(showing);
	}

	// ISIL: объект подсказки не выключается. Геймпад даёт спрайт кнопки, иначе текст; в скрытом состоянии текст пустой
	// (иначе остаётся заглушка «A» из сцены).
	private void DisplayInteractText(bool v)
	{
		var input = DelusionInput.Instance;
		Sprite glyph = v && input != null ? input.GetInputSprite("Interact") : null;
		if (imagePrompt != null)
		{
			if (glyph != null) imagePrompt.sprite = glyph;
			imagePrompt.enabled = glyph != null;
		}
		if (textPrompt != null)
		{
			textPrompt.text = v && glyph == null ? (input != null ? input.GetInputString("Interact") : "Interact") : "";
		}
	}
}
