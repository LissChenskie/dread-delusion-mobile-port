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
		if (action != null)
				{
					action.Invoke();
				}
				if (tester != null)
				{
					tester.Next();
				}
				UnityEngine.Debug.Log($"[DialogueTesterLever] '{name}': used");
	}
}
