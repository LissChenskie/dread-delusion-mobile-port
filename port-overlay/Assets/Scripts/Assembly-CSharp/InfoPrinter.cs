using UnityEngine;

public class InfoPrinter : MonoBehaviour
{
	[Header("Assign.")]
	public GameObject[] infoPages;

	public Animator infoAnimation;

	[Header("Constant Print.")]
	public bool constantPrint;

	public int defaultPrint;

	[Header("Animation Type.")]
	public bool quickAnimations;

	public bool bouncesOnIdle;

	private int nextPage;

	private bool isQueued;

	// Порт (batch44): печать страниц академии — минимум: показ страницы + анимация триггером.
	private void Start()
	{
	infoAnimation.SetBool("canBounce", bouncesOnIdle);
	foreach (var page in infoPages) page.SetActive(false);
	}

	private void OnEnable()
	{
	if (constantPrint) PrintPage(defaultPrint, true);
	}

	public void PrintPageOnlyOnce(int page)
	{
		if (page == nextPage && !constantPrint)
		{
			// Уже напечатано (nextPage выставляется в PrintPage).
			return;
		}
		PrintPage(page, false);
	}

	public void PrintPageInstant(int page)
	{
		PrintPage(page, true);
	}

	public void QueuePage(int page)
	{
		isQueued = true;
		PrintPage(page, false);
	}

	public void PaperDisposed()
	{
		DisableAllPages();
	}

	public void PaperPrinted()
	{
		isQueued = false;
		PlayPrintAnim(false);
	}

	private void DisableAllPages()
	{
		if (infoPages == null)
		{
			return;
		}
		foreach (var p in infoPages)
		{
			if (p != null)
			{
				p.SetActive(false);
			}
		}
	}

	private string GetAnimName()
	{
		return quickAnimations ? "PrintQuick" : "Print";
	}

	private void PrintPage(int page, bool instant)
	{
		DisableAllPages();
		if (infoPages != null && page >= 0 && page < infoPages.Length && infoPages[page] != null)
		{
			infoPages[page].SetActive(true);
			nextPage = page;
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[InfoPrinter] PrintPage {page} out of range (pages={infoPages?.Length ?? 0}) on '{name}'");
		}
		PlayPrintAnim(instant);
	}

	private void PlayPrintAnim(bool instant)
	{
		if (infoAnimation != null)
		{
			infoAnimation.SetTrigger(GetAnimName());
		}
	}
}
