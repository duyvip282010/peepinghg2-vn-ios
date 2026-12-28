using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉單一監控", 0)]
	[Category("監控")]
	[Description("收掉目前的單一監控頁並退出監視模式。要從監視畫面接著開別的頁面（小遊戲等）時，先放這個節點，否則監視模式會殘留")]
	public class PPNode_CloseSingleMonitor : ActionBasedDTNode
	{
		public override string name => "關閉單一監控";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.CloseSingleMonitor(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
