using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("再戰一回", 0)]
	[Category("CG")]
	[Color("2e86ff")]
	[Description("顯示「再戰一回／離開」。再戰一回＝回到指定的自由互動節點重玩，之後到按下離開前的台詞都略過；離開＝往下推進。FreeH 到這裡之間的節點會重跑，條件、劇情進度等節點要放在這個節點之後")]
	public class PPNode_Rematch : ActionBasedDTNode
	{
		public NodeReference<PPNode_FreeH> FreeHNode = new NodeReference<PPNode_FreeH>();

		public override string name => "再戰一回";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (!Singleton<PPNodeAction>.Instance.ShowRematchPrompt(HandleRematch, HandleExit))
			{
				PPLog.Warning("[Rematch] " + graph?.name + "：目前沒開 CG，再戰一回面板無法顯示，直接往下推進");
				HandleExit();
			}
			return Status.Running;
		}

		public override void OnGraphStoped()
		{
			base.OnGraphStoped();
			PPRematchLineSkipper.End(DLGTree);
		}

		private void HandleRematch()
		{
			if (!graph.isRunning || DLGTree.currentNode != this)
			{
				return;
			}
			PPNode_FreeH target = FreeHNode?.Get(graph);
			if (target == null)
			{
				PPLog.Warning("[Rematch] " + graph.name + "：再戰一回節點沒有指定自由互動節點（或節點已刪除），當成離開");
				HandleExit();
				return;
			}
			PPRematchLineSkipper.Begin(DLGTree);
			Singleton<PPNodeAction>.Instance.PlayRematchTransition(() =>
			{
				if (graph.isRunning && DLGTree.currentNode == this)
				{
					DLGTree.EnterNode(target);
				}
			});
		}

		private void HandleExit()
		{
			PPRematchLineSkipper.End(DLGTree);
			NodeEnd();
		}
	}
}
