using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("給予物品", 0)]
	[Category("物品")]
	[Description("給予物品")]
	public class PPNode_GiveItem : ActionBasedDTNode
	{
		[PPItemId]
		[ParamLabel("物品ID")]
		public string ItemId;

		public override string name => "給予物品：" + ItemId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.GiveItem(ItemId, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
