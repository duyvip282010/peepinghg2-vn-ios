using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("收回金幣", 0)]
	[Category("物品")]
	[Description("收回金幣（不足時扣到 0），並跳 toast 通知實際扣掉的數量")]
	public class PPNode_TakeGold : ActionBasedDTNode
	{
		[ParamLabel("金幣數量")]
		public int Amount;

		public override string name => $"收回金幣：{Amount}";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.TakeGold(Amount, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
