using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("收回物品", 0)]
	[Category("物品")]
	[Description("收回物品")]
	public class PPNode_TakeItem : ActionBasedDTNode
	{
		[PPItemId]
		[ParamLabel("物品ID")]
		public string ItemId;

		public override string name => "收回物品：" + ItemId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.TakeItem(ItemId, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
