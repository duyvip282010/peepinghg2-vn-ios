using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("拖曳互動環節", 0)]
	[Category("CG")]
	[Color("2e86ff")]
	[Description("進入拖曳互動環節，玩家需按住 LMB 並往特定方向拖曳來推進動畫。\n第 1 條線＝拖曳完成。\n第 2 條線（可不接）＝每次回彈播完後走這條，通常接 Probability Selector 隨機播回彈劇情，劇情結尾再接回這個節點，等玩家再拉一次。")]
	public class PPNode_DragH : ActionBasedDTNode
	{
		private const int k_FinishOutput = 0;

		private const int k_ReboundOutput = 1;

		public override string name => "拖曳互動環節";

		public override int maxOutConnections => 2;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			bool flag = outConnections.Count > 1;
			Singleton<PPNodeAction>.Instance.StartDragH(HandleFinish, flag ? new PPSimpleEvent(HandleRebound) : null);
			return Status.Running;
		}

		private void HandleFinish()
		{
			NodeEnd();
		}

		private void HandleRebound()
		{
			NodeEnd(1);
		}
	}
}
