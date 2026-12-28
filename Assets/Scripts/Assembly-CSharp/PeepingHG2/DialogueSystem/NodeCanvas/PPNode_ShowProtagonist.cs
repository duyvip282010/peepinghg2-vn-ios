using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("解除隱藏主角", 0)]
	[Category("角色控制")]
	[Description("讓被「隱藏角色」藏起來的主角，在目前的位置變回可視")]
	public class PPNode_ShowProtagonist : ActionBasedDTNode
	{
		public override string name => "解除隱藏主角";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowProtagonist(HandleShowComplete);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}
	}
}
