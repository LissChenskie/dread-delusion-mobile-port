using UnityEngine;
using UnityEngine.UI;

public class DialogueTester : MonoBehaviour
{
	public DialogueTree[] dialogueTrees;

	public NPCBase npc;

	public Text text;

	public int index;

	private void Start()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (text == null)
				{
					return;
				}
				if (dialogueTrees == null || dialogueTrees.Length == 0)
				{
					text.text = "(no dialogue trees assigned)";
					return;
				}
				var tree = dialogueTrees[Mathf.Clamp(index / 100000, 0, dialogueTrees.Length - 1)];
				if (tree == null || tree.nodes == null || tree.nodes.Count == 0)
				{
					text.text = "(empty tree)";
					return;
				}
				int nodeIndex = Mathf.Clamp(index % 100000, 0, tree.nodes.Count - 1);
				index = nodeIndex;
				var node = tree.nodes[nodeIndex] as DialogueGraphNode;
				if (node == null)
				{
					text.text = $"[{nodeIndex}] ({tree.nodes[nodeIndex].GetType().Name})";
					return;
				}
				string body = node.Text != null ? (node.Text.Default ?? "") : "";
				text.text = $"[{nodeIndex}] {node.Title}\n{body}";
				if (npc != null)
				{
					text.text += $"\n-- npc: {npc.NPCTag}";
				}
	}

	public void Next()
	{
		index++;
				Refresh();
	}

	public void Prev()
	{
		index--;
				Refresh();
	}

	public void Next10()
	{
		index += 10;
				Refresh();
	}

	public void Prev10()
	{
		index -= 10;
				Refresh();
	}

	public void Next100()
	{
		index += 100;
				Refresh();
	}

	public void Prev100()
	{
		index -= 100;
				Refresh();
	}
}
