using System;
using NodeCanvas.DialogueTrees;
using NodeCanvas.Framework;
using PeepingHG2.DialogueSystem.NodeCanvas;

namespace PeepingHG2.Manager
{
	public class PPStorySkipFilter : IDialogueNodeExecuteInterceptor
	{
		private readonly string m_DialogueId;

		private readonly Action m_OnStopSkip;

		public PPStorySkipFilter(string dialogueId, Action onStopSkip)
		{
			m_DialogueId = dialogueId;
			m_OnStopSkip = onStopSkip;
		}

		public void Install()
		{
			if (ActionBasedDTNode.ExecuteInterceptor != null && ActionBasedDTNode.ExecuteInterceptor != this)
			{
				PPLog.Warning("[PPStorySkipFilter] 掛上跳過攔截器時已經有別的攔截器（" + ActionBasedDTNode.ExecuteInterceptor.GetType().Name + "），已覆蓋");
			}
			ActionBasedDTNode.ExecuteInterceptor = this;
		}

		public void Uninstall()
		{
			if (ActionBasedDTNode.ExecuteInterceptor == this)
			{
				ActionBasedDTNode.ExecuteInterceptor = null;
			}
		}

		public bool TryIntercept(ActionBasedDTNode node)
		{
			if (!(node.graph is DialogueTree dialogueTree) || dialogueTree.rootGraph.name != m_DialogueId)
			{
				return false;
			}
			switch (PPStorySkipNodePolicy.GetMode(node.GetType()))
			{
			case PPStorySkipNodeMode.Run:
				return false;
			case PPStorySkipNodeMode.StopSkip:
				m_OnStopSkip?.Invoke();
				return false;
			case PPStorySkipNodeMode.Unclassified:
				PPLog.Warning("[PPStorySkipFilter] " + dialogueTree.name + "：節點 " + node.GetType().Name + "（" + node.name + "）沒有跳過分類，照常執行；請補進 PPStorySkipNodePolicy");
				return false;
			default:
				dialogueTree.Continue();
				return true;
			}
		}

		public void TryEndCurrentNode()
		{
			DialogueTree dialogueTree = FindRunningTree();
			if (!(dialogueTree == null))
			{
				DTNode currentNode = dialogueTree.currentNode;
				if (currentNode != null && currentNode is ActionBasedDTNode actionBasedDTNode && PPStorySkipNodePolicy.GetMode(actionBasedDTNode.GetType()) == PPStorySkipNodeMode.Skip)
				{
					currentNode.Reset(recursively: false);
					dialogueTree.Continue();
				}
			}
		}

		private DialogueTree FindRunningTree()
		{
			if (Graph.runningGraphs == null)
			{
				return null;
			}
			DialogueTree dialogueTree = null;
			foreach (Graph runningGraph in Graph.runningGraphs)
			{
				if (runningGraph is DialogueTree dialogueTree2 && dialogueTree2.parentGraph == null && dialogueTree2.name == m_DialogueId)
				{
					dialogueTree = dialogueTree2;
					break;
				}
			}
			if (dialogueTree == null || !dialogueTree.isRunning)
			{
				return null;
			}
			while (dialogueTree.currentNode is SubDialogueTree subDialogueTree && subDialogueTree.currentInstance != null && subDialogueTree.currentInstance.isRunning)
			{
				dialogueTree = subDialogueTree.currentInstance;
			}
			return dialogueTree;
		}
	}
}
