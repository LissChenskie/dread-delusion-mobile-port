using UnityEngine;

public class DialogueSystemDB : ScriptableObject
{
	public static DialogueNodeTextData EmptyDialogueNodeTextData;

	public static DialogueNodeActionData EmptyDialogueNodeActionData;

	public static DialogueBranching EmptyDialogueBranching;

	public static HideChoiceCondition EmptyHideChoiceCondition;

	static DialogueSystemDB()
	{
		EmptyDialogueNodeTextData = new DialogueNodeTextData();
		EmptyDialogueNodeActionData = new DialogueNodeActionData();
		EmptyDialogueBranching = new DialogueBranching();
		EmptyHideChoiceCondition = new HideChoiceCondition();
	}
}
