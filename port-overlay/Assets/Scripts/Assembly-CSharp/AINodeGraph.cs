using System;
using System.Collections.Generic;
using UnityEngine;
using XNode;

[CreateAssetMenu]
public class AINodeGraph : NodeGraph
{
	public Agent agent;

	public AIState currentState;

	[HideInInspector]
	public string originalGUID;

	private Dictionary<Message.Type, Listen> receivers;

	private Queue<Listen> listenQueue;

	private List<AnyState> anyStates;

	private const int MAX_QUEUE_LENGTH = 6;

	private HashSet<Message.Type> ignore;

	public Action<Node, NodePort> onNodeTraverse;

	private bool immediateResume;

	private static List<AITransition> evaluationChain;

	public AIState startingNode { get; private set; }

	public static TransitionData GetFirstInput(Node node, string port, Predicate<TransitionData> cond)
	{
		// Оригинал (batch109): данные берутся из output исходного узла соединения; cond фильтрует, fallback — первая связь.
		if (node == null)
		{
			return default;
		}
		var inputPort = node.GetInputPort(port);
		if (inputPort == null || inputPort.ConnectionCount == 0)
		{
			return default;
		}
		if (inputPort.ConnectionCount == 1)
		{
			return PortData(inputPort.Connection);
		}
		for (int i = 0; i < inputPort.ConnectionCount; i++)
		{
			var data = PortData(inputPort.GetConnection(i));
			if (cond != null && cond(data))
			{
				return data;
			}
		}
		return PortData(inputPort.GetConnection(0));
	}

	private static TransitionData PortData(NodePort port)
	{
		if (port == null)
		{
			return default;
		}
		var src = port.node as AITransition;
		return src != null ? src.output : default;
	}

	public static void StartEvaluationChain()
	{
		// Оригинал (batch109): evaluationChain.Clear()
		if (evaluationChain == null)
		{
			evaluationChain = new List<AITransition>();
		}
		evaluationChain.Clear();
	}

	public static bool CheckEvaluationChain(AITransition transition)
	{
		// Оригинал (batch109): false если уже в цепочке, иначе Add + true (гард циклов Traverse).
		if (evaluationChain == null)
		{
			evaluationChain = new List<AITransition>();
		}
		if (evaluationChain.Contains(transition))
		{
			return false;
		}
		evaluationChain.Add(transition);
		return true;
	}

	public void SetIgnore(Message.Type type, bool value)
	{
		// Оригинал (batch109): HashSet Add/Remove по value.
		if (ignore == null)
		{
			ignore = new HashSet<Message.Type>();
		}
		if (value)
		{
			ignore.Add(type);
		}
		else
		{
			ignore.Remove(type);
		}
	}

	public void ReceiveMessage(Message.Type type, TransitionData data)
	{
		// Оригинал (batch109): лог "{0}, {1}" -> ignore-гард -> receivers lookup -> MAX_QUEUE_LENGTH=6 -> CanQueue -> "queued!" + SetQueued + Enqueue.
		// Порт (batch119): оригинальный Debug.Log("{0}, {1}") заглушён — на мобильном logcat на каждое сообщение крадёт кадры.
		//UnityEngine.Debug.Log(string.Format("{0}, {1}", (object)type, data));
		if (ignore != null && ignore.Contains(type))
		{
			return;
		}
		Listen listen;
		if (receivers == null || !receivers.TryGetValue(type, out listen))
		{
			return;
		}
		if (listenQueue == null || listenQueue.Count >= MAX_QUEUE_LENGTH)
		{
			return;
		}
		if (!listen.CanQueue(data))
		{
			return;
		}
		// Порт (batch119): оригинальный лог "queued!" заглушён (perf).
		//UnityEngine.Debug.Log("queued!");
		listen.SetQueued(data);
		listenQueue.Enqueue(listen);
	}

	public void Resume()
	{
		// Оригинал (batch109): immediateResume = true.
		immediateResume = true;
	}

	public bool NeedsToResume()
	{
		// Оригинал (batch109): return immediateResume.
		return immediateResume;
	}

	public void Exit()
	{
		// Оригинал (batch109): currentState.Exit() если есть.
		if (currentState != null)
		{
			currentState.Exit();
		}
	}

	public bool ProcessMessages()
	{
		// Оригинал (batch109): очередь Listen -> Evaluate -> лог "message {0}:{1} for {2} wow!" -> Transition при результате;
		// затем AnyState-узлы с копированием input текущего состояния в incomingData.
		while (listenQueue != null && listenQueue.Count > 0)
		{
			var listen = listenQueue.Dequeue();
			var result = listen.Evaluate(listen.incomingData);
				// Порт (batch119): оригинальный лог "message {0}:{1} for {2} wow!" заглушён (perf на мобильном).
			//UnityEngine.Debug.Log(string.Format("message {0}:{1} for {2} wow!", listen.type, listen.input.target, agent != null ? agent.gameObject.name : "null"));
			if (result != null)
			{
				Transition(result);
				return true;
			}
		}
		if (anyStates != null)
		{
			for (int i = 0; i < anyStates.Count; i++)
			{
				var anyState = anyStates[i];
				anyState.incomingData = currentState != null ? currentState.input : default;
				var anyResult = anyState.Evaluate(anyState.incomingData);
				if (anyResult != null)
				{
					Transition(anyResult);
					return true;
				}
			}
		}
		return false;
	}

	public void AIUpdate(float delta)
	{
		// Оригинал (batch109): сброс hasBeenTriggered у всех AnyState -> currentState.AIUpdate(delta) -> immediateResume=false.
		if (anyStates != null)
		{
			foreach (var anyState in anyStates)
			{
				anyState.hasBeenTriggered = false;
			}
		}
		if (currentState != null)
		{
			currentState.AIUpdate(delta);
		}
		immediateResume = false;
	}

	public void Initialize()
	{
		// Оригинал (batch109): Exit старого состояния -> новые коллекции -> ClearState всем нодам ->
		// второй проход: startingNode (Enter + currentState), Listen в receivers, AnyState в список. Лог ошибки без стартовой ноды.
		if (currentState != null)
		{
			currentState.Exit();
		}
		receivers = new Dictionary<Message.Type, Listen>();
		listenQueue = new Queue<Listen>();
		anyStates = new List<AnyState>();
		ignore = new HashSet<Message.Type>();
		if (nodes != null)
		{
			foreach (var node in nodes)
			{
				if (node is AIState stateNode)
				{
					stateNode.ClearState();
				}
				else if (node is AITransition transNode)
				{
					transNode.ClearState();
				}
			}
			foreach (var node in nodes)
			{
				var stateNode = node as AIState;
				if (stateNode != null && stateNode.startingNode)
				{
					startingNode = stateNode;
					stateNode.Enter();
					currentState = stateNode;
					continue;
				}
				var listen = node as Listen;
				if (listen != null)
				{
					receivers[listen.type] = listen;
					continue;
				}
				var anyState = node as AnyState;
				if (anyState != null)
				{
					anyStates.Add(anyState);
				}
			}
		}
		if (startingNode == null)
		{
			UnityEngine.Debug.LogError("No starting node on AI graph " + name);
		}
	}

	public void Transition(AIState newState)
	{
		// Оригинал (batch109): Exit старого -> Enter нового -> currentState = newState.
		if (currentState != null)
		{
			currentState.Exit();
		}
		if (newState != null)
		{
			newState.Enter();
		}
		currentState = newState;
	}
}
