using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("新增條件", 0)]
	[Category("劇情")]
	[Description("新增特定的條件")]
	public class PPNode_AddCondition : ActionBasedDTNode
	{
		[ParamLabel("條件ID")]
		public string ConditionId;

		public override string name => "新增條件：" + ConditionId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.AddCondition(ConditionId);
			HandlePlayComplete();
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
