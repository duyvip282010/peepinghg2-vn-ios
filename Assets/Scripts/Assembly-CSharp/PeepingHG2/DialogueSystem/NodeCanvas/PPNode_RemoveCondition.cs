using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("移除條件", 0)]
	[Category("劇情")]
	[Description("移除特定的條件")]
	public class PPNode_RemoveCondition : ActionBasedDTNode
	{
		[ParamLabel("條件ID")]
		public string ConditionId;

		public override string name => "移除條件：" + ConditionId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.RemoveCondition(ConditionId);
			HandlePlayComplete();
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
