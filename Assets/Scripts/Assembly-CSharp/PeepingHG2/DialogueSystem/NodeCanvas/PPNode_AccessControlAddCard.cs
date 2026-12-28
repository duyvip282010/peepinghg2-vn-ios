using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("門禁：新增卡片", 0)]
	[Category("頁面控制")]
	[Description("在門禁設定頁新增一張玩家自訂卡片（同按「新增」）。只在門禁設定頁開著時有效；已有自訂卡片時不新增（一張限制）。")]
	public class PPNode_AccessControlAddCard : ActionBasedDTNode
	{
		public override string name => "門禁：新增卡片";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.AddAccessControlCard(HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
