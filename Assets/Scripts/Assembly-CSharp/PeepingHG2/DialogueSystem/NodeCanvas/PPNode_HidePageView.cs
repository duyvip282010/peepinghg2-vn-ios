using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉介面", 0)]
	[Category("頁面控制")]
	[Description("關閉當前正在顯示的介面")]
	public class PPNode_HidePageView : ActionBasedDTNode
	{
		public override string name => "關閉當前正在顯示的介面";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HidePageView(HandleHideComplete);
			return Status.Running;
		}

		private void HandleHideComplete()
		{
			NodeEnd();
		}
	}
}
