using System.Collections.Generic;
using UnityEngine;
using XNode;

[CreateNodeMenu("Add Dialogue Node")]
public class DialogueGraphNode : Node
{
	private string m_GUID;

	private Vector2 m_cachePos;

	[NodeEnum]
	public EDialogueTransitionType Type;

	public bool OverrideSpeaker;

	public string Title;

	public float Time;

	public string SpeakerTag;

	public DialogueNodeTextData Text;

	public DialogueNodeActionData OnNodeEnter;

	public bool EnableNodeBranching;

	public DialogueBranching Branching;

	public List<DialogueNodeTextData> Choices;

	public List<DialogueNodeActionData> OnChoice;

	public Color nodeColor;

	// Порт (batch44): GUID реально хранится в m_GUID (база возвращала null).
	public string GUID => m_GUID != null ? m_GUID : "";

	protected override void Init()
	{
		if (string.IsNullOrEmpty(m_GUID))
		{
			m_GUID = System.Guid.NewGuid().ToString();
		}
	}

	public void ResetGUID()
	{
		m_GUID = System.Guid.NewGuid().ToString();
	}

	public void UpdateTitle()
	{
	name = "DialogueNode: " + Title;
	}

	public override object GetValue(NodePort port)
	{
		return null;
	}

	private void RefreshType()
	{
	if (Choices.Count > 1) Type = EDialogueTransitionType.Branch;
	}

	[ContextMenu("Dialogue Input/Add")]
	public void AddDialogueInputPort()
	{
	}

	[ContextMenu("Dialogue Input/Remove")]
	public void RemoveInputPort()
	{
	}

	[ContextMenu("Dialogue Output/Add")]
	public void AddDialogueOutput()
	{
	}

	public void FixPortOrder()
	{
	}

	[ContextMenu("Fix Choice Data")]
	public void Uncorrupt()
	{
	}

	[ContextMenu("Dialogue Output/Remove empty connections")]
	public void ClearDynamicConnections()
	{
	}

	public void RemovePort(int i)
	{
	}

	public void SwapPorts(int i, int j)
	{
	}

	// Порт (batch44): обход связей XNode-портов (Output Node N / Branch If True|False).
	public List<DialogueGraphNode> GetNext()
	{
		var result = new List<DialogueGraphNode>();
		foreach (var port in Outputs)
		{
			if (port == null)
			{
				continue;
			}
			foreach (var conn in port.GetConnections())
			{
				if (conn != null && conn.node is DialogueGraphNode)
				{
					result.Add((DialogueGraphNode)conn.node);
				}
			}
		}
		return result;
	}

	public DialogueGraphNode GetChoiceConnection(int index)
	{
		int idx = 0;
		foreach (var port in Outputs)
		{
			if (port == null)
			{
				continue;
			}
			foreach (var conn in port.GetConnections())
			{
				if (conn != null && conn.node is DialogueGraphNode)
				{
					if (idx == index)
					{
						return (DialogueGraphNode)conn.node;
					}
					idx++;
				}
			}
		}
		return null;
	}

	public List<DialogueGraphNode> GetBranches()
	{
		var result = new List<DialogueGraphNode>();
		foreach (string portName in new[] { "Branch If True", "Branch If False" })
		{
			foreach (var port in Outputs)
			{
				if (port == null || port.fieldName != portName)
				{
					continue;
				}
				foreach (var conn in port.GetConnections())
				{
					if (conn != null && conn.node is DialogueGraphNode)
					{
						result.Add((DialogueGraphNode)conn.node);
					}
				}
			}
		}
		return result;
	}

	[ContextMenu("Clear Dynamic Ports", true)]
	public bool ShouldShowClearDynamicPorts()
	{
		return false;
	}
}
