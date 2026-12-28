using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public class DialogueNodeEditorMediator_NodeCanvas : IDialogueNodeEditorMediator, IDisposable
	{
		private readonly DialogueNodeInjector _nodeInjector;

		private readonly DialogueTreeProvider_NodeCanvas _dialogueTreeProvider;

		private readonly DialogueTreeControllerPool _dialogueTreeControllerPool;

		private DialogueTreeController _currentDTController;

		private DialogueTree _currentDT;

		private readonly List<IDisposable> _currentDisposableNodes = new List<IDisposable>();

		private Action<DialogueUiType> _onSetDialogueUIType;

		private Action<DialogueActorId, DialoguePortraitParams> _onSetDialoguePortrait;

		private Action<DialogueActorId, DialogueStringParams, Action> _onDialogueLineStart;

		private Action<DialogueOptionParams, Action<int>> _onDialogueOptionsStart;

		public DialogueNodeEditorMediator_NodeCanvas(DialogueNodeInjector nodeInjector, DialogueTreeProvider_NodeCanvas dialogueTreeProvider, DialogueTreeControllerPool dialogueTreeControllerPool)
		{
			_nodeInjector = nodeInjector;
			_dialogueTreeProvider = dialogueTreeProvider;
			_dialogueTreeControllerPool = dialogueTreeControllerPool;
		}

		public void Dispose()
		{
			DisposeNodes();
		}

		public async UniTask<bool> StartDialogueAsync(string dialogueId, CancellationToken cancellationToken)
		{
			if (!_dialogueTreeProvider.TryGet(dialogueId, out var dialogueTree))
			{
				PPLog.Error("[DialogueNodeEditorMediator_NodeCanvas] 找不到 dialogueTreeId[" + dialogueId + "] 的對話樹，這段對話會被跳過。請確認劇情表的 story_id 與對話樹資產名稱是否一致。");
				return false;
			}
			_currentDT = dialogueTree;
			_currentDTController = _dialogueTreeControllerPool.Get();
			_currentDTController.StartDialogue(_currentDT, _currentDTController, null);
			SetupNodes(_currentDTController.graph, new List<Graph> { _currentDT });
			await UniTask.WaitUntil(() => !_currentDTController.isRunning, PlayerLoopTiming.Update, cancellationToken);
			DisposeNodes();
			_dialogueTreeControllerPool.Return(_currentDTController);
			_currentDTController = null;
			_currentDT = null;
			return true;
		}

		public void StopDialogue(string dialogueId)
		{
			if (!(_currentDTController == null))
			{
				_currentDTController.StopDialogue();
				DisposeNodes();
				_dialogueTreeControllerPool.Return(_currentDTController);
				_currentDTController = null;
				_currentDT = null;
			}
		}

		public void SetOnSetDialogueUITypeAction(Action<DialogueUiType> action)
		{
			_onSetDialogueUIType = action;
		}

		public void SetOnSetDialoguePortraitAction(Action<DialogueActorId, DialoguePortraitParams> action)
		{
			_onSetDialoguePortrait = action;
		}

		public void SetOnDialogueLineStartAction(Action<DialogueActorId, DialogueStringParams, Action> action)
		{
			_onDialogueLineStart = action;
		}

		public void SetOnDialogueOptionsStartAction(Action<DialogueOptionParams, Action<int>> action)
		{
			_onDialogueOptionsStart = action;
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_onSetDialogueUIType?.Invoke(uiType);
		}

		public void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams)
		{
			_onSetDialoguePortrait?.Invoke(actorId, portraitParams);
		}

		public void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			_onDialogueLineStart?.Invoke(actorId, dialogueLineParams, onFinish);
		}

		public void StartDialogueOptions(DialogueOptionParams optionParams, Action<int> onOptionSelected)
		{
			_onDialogueOptionsStart?.Invoke(optionParams, onOptionSelected);
		}

		private void SetupNodes(Graph graph, List<Graph> sourcePath)
		{
			foreach (Node allNode in graph.allNodes)
			{
				if (allNode is IDialogueNode dialogueNode)
				{
					dialogueNode.SetMediator(this);
				}
				if (allNode is IDisposable item)
				{
					_currentDisposableNodes.Add(item);
				}
				_nodeInjector.Inject(allNode);
				if (!(allNode is IGraphAssignable graphAssignable) || !(graphAssignable.subGraph is DialogueTree))
				{
					continue;
				}
				Graph graph2 = ((graphAssignable.subGraph == graphAssignable.currentInstance) ? FindSourceAsset(graphAssignable) : graphAssignable.subGraph);
				if (graph2 != null && sourcePath.Contains(graph2))
				{
					PPLog.Error("[DialogueNodeEditorMediator_NodeCanvas] 對話樹 " + _currentDT.name + "：子對話樹 " + graph2.name + " 循環引用（" + string.Join(" > ", sourcePath.ConvertAll((Graph g) => g.name)) + " > " + graph2.name + "），這個子樹節點不接線，執行到會出錯");
				}
				else
				{
					Graph graph3 = graphAssignable.CheckInstance();
					if (!(graph3 == null))
					{
						sourcePath.Add(graph2);
						SetupNodes(graph3, sourcePath);
						sourcePath.RemoveAt(sourcePath.Count - 1);
					}
				}
			}
		}

		private static Graph FindSourceAsset(IGraphAssignable assignable)
		{
			if (assignable.instances == null)
			{
				return null;
			}
			foreach (KeyValuePair<Graph, Graph> instance in assignable.instances)
			{
				if (instance.Value == assignable.currentInstance)
				{
					return instance.Key;
				}
			}
			return null;
		}

		private void DisposeNodes()
		{
			if (_currentDisposableNodes == null || _currentDisposableNodes.Count == 0)
			{
				return;
			}
			foreach (IDisposable currentDisposableNode in _currentDisposableNodes)
			{
				currentDisposableNode.Dispose();
			}
			_currentDisposableNodes.Clear();
		}
	}
}
