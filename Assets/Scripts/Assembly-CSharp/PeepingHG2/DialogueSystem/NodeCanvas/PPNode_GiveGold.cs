using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("給予金幣", 0)]
	[Category("物品")]
	[Description("給予金幣，並跳 toast 通知金幣變化")]
	public class PPNode_GiveGold : ActionBasedDTNode
	{
		[ParamLabel("金幣數量")]
		public int Amount;

		public override string name => $"給予金幣：{Amount}";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.GiveGold(Amount, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
