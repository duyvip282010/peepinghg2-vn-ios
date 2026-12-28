using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉對話框", 0)]
	[Category("對話框")]
	[Description("關閉對話框")]
	public class PPNode_HideDialogue : ActionBasedDTNode
	{
		public override string name => "關閉對話框";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideDialogueUI(HandleHideComplete);
			return Status.Running;
		}

		private void HandleHideComplete()
		{
			NodeEnd();
		}
	}
}
