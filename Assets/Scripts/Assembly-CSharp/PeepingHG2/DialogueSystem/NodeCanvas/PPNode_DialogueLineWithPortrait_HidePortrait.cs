using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關掉立繪", 0)]
	[Category("對話框")]
	[Description("關掉立繪。")]
	public class PPNode_DialogueLineWithPortrait_HidePortrait : ActionBasedDTNode
	{
		public override string name => "關掉立繪";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideSpinePortrait(HandleHideComplete);
			return Status.Running;
		}

		private void HandleHideComplete()
		{
			NodeEnd();
		}
	}
}
