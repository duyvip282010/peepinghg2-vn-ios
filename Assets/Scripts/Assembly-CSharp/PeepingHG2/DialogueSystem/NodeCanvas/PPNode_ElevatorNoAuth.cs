using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("電梯沒有權限", 0)]
	[Category("電梯")]
	[Description("電梯沒有權限")]
	public class PPNode_ElevatorNoAuth : ActionBasedDTNode
	{
		public override string name => "電梯顯示沒有權限";

		private PPPageView_Elevator GetElevatorPage()
		{
			return PPPage.Instance.CurrentPage as PPPageView_Elevator;
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			PPPageView_Elevator elevatorPage = GetElevatorPage();
			if (elevatorPage == null)
			{
				return Status.Failure;
			}
			elevatorPage.ShowNoAuthScreen();
			Singleton<PPNodeAction>.Instance.DelayAction(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
