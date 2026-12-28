using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("檢查條件", 0)]
	[Category("劇情")]
	[Description("檢查特定的條件是否滿足，True 走第一條線，False 走第二條線")]
	[Color("b3ff7f")]
	public class PPNode_CheckCondition : ActionBasedDTNode
	{
		[ParamLabel("條件ID")]
		public string[] ConditionIdList = new string[0];

		public override int maxOutConnections => 2;

		public override string name => "檢查條件：" + string.Join(", ", ConditionIdList);

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			bool flag = Singleton<PPNodeAction>.Instance.HasCondition(ConditionIdList);
			NodeEnd((!flag) ? 1 : 0);
			return Status.Running;
		}
	}
}
