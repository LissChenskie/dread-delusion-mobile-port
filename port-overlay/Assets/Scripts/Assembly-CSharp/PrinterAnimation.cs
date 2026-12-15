using UnityEngine;

public class PrinterAnimation : StateMachineBehaviour
{
	public enum PrinterAnimType
	{
		infoPrinted = 0,
		printDisposed = 1
	}

	private InfoPrinter infoPrinter;

	public PrinterAnimType animType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var printer = FindPrinter(animator);
				if (printer == null)
				{
					return;
				}
				switch (animType)
				{
					case PrinterAnimType.infoPrinted:
						printer.PaperPrinted();
						break;
					case PrinterAnimType.printDisposed:
						printer.PaperDisposed();
						break;
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		
	}
	private InfoPrinter FindPrinter(Animator animator)
	{
		if (infoPrinter != null)
		{
			return infoPrinter;
		}
		var root = animator != null ? animator.gameObject : null;
		infoPrinter = root != null ? root.GetComponentInParent<InfoPrinter>() : null;
		return infoPrinter;
	}
}
