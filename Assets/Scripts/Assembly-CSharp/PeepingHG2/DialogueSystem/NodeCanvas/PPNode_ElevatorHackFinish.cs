using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("電梯駭入收尾", 0)]
	[Category("電梯")]
	[Description("電梯性愛 H 劇情的收尾，放在樹的最後：黑幕 → 推進一個時段 → 傳送回駭入前那一層的電梯落點。\n黑幕全黑、傳送與推進時段都做完後才推進到下一個節點；黑幕何時退由傳送落地的地點劇情檢查決定（同一般傳送）。\n前面記得先放「關閉 CG 畫面」與「關閉對話框」。")]
	public class PPNode_ElevatorHackFinish : ActionBasedDTNode
	{
		public override string name => "電梯駭入收尾（黑幕 → 推進時段 → 傳回原樓層）";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.FinishElevatorHack(HandleFinishComplete);
			return Status.Running;
		}

		private void HandleFinishComplete()
		{
			NodeEnd();
		}
	}
}
