using UnityEngine;
public class DialogueTesterLever : UsableBase
{
	public enum Action
	{
		Next = 0,
		Prev = 1,
		Next10 = 2,
		Prev10 = 3,
		Next100 = 4,
		Prev100 = 5
	}

	public DialogueTester tester;

	public Action action;

	public override void PlayerUse()
	{
		if (tester == null)
		{
			UnityEngine.Debug.LogWarning($"[DialogueTesterLever] '{name}': no tester assigned");
			return;
		}
		switch (action)
		{
			case Action.Next:
				tester.Next();
				break;
			case Action.Prev:
				tester.Prev();
				break;
			case Action.Next10:
				tester.Next10();
				break;
			case Action.Prev10:
				tester.Prev10();
				break;
			case Action.Next100:
				tester.Next100();
				break;
			case Action.Prev100:
				tester.Prev100();
				break;
		}
	}
}
