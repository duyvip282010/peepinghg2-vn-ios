using NodeCanvas.DialogueTrees;
using PeepingHG2.DialogueSystem.NodeCanvas;

namespace PeepingHG2.Manager
{
	public class PPRematchLineSkipper : IDialogueNodeExecuteInterceptor
	{
		private static readonly PPRematchLineSkipper s_Instance = new PPRematchLineSkipper();

		private DialogueTree m_Root;

		public static void Begin(DialogueTree tree)
		{
			DialogueTree dialogueTree = RootOf(tree);
			if (!(dialogueTree == null))
			{
				IDialogueNodeExecuteInterceptor postExecuteInterceptor = ActionBasedDTNode.PostExecuteInterceptor;
				if (postExecuteInterceptor != null && postExecuteInterceptor != s_Instance)
				{
					PPLog.Warning("[Rematch] 掛上台詞略過時已經有別的第二攔截器（" + postExecuteInterceptor.GetType().Name + "），已覆蓋");
				}
				s_Instance.m_Root = dialogueTree;
				ActionBasedDTNode.PostExecuteInterceptor = s_Instance;
			}
		}

		public static void End(DialogueTree tree)
		{
			if (!(s_Instance.m_Root == null) && !(RootOf(tree) != s_Instance.m_Root))
			{
				s_Instance.m_Root = null;
				if (ActionBasedDTNode.PostExecuteInterceptor == s_Instance)
				{
					ActionBasedDTNode.PostExecuteInterceptor = null;
				}
			}
		}

		public bool TryIntercept(ActionBasedDTNode node)
		{
			if (m_Root == null || !(node is DialogueNode_DialogueLine))
			{
				return false;
			}
			if (!(node.graph is DialogueTree dialogueTree) || RootOf(dialogueTree) != m_Root)
			{
				return false;
			}
			dialogueTree.Continue();
			return true;
		}

		private static DialogueTree RootOf(DialogueTree tree)
		{
			return (tree?.rootGraph as DialogueTree) ?? tree;
		}
	}
}
