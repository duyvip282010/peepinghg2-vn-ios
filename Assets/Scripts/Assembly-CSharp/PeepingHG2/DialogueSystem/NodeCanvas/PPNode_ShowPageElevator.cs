using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("打開電梯介面", 0)]
	[Category("頁面控制")]
	[Description("打開電梯介面")]
	public class PPNode_ShowPageElevator : ActionBasedDTNode
	{
		[ParamLabel("是否使用客製時間")]
		public bool m_hasCustomDuration;

		[ParamLabel("電梯轉場客製時間")]
		public float m_customDuration = 0.5f;

		public override string name => "打開電梯";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowPageView_Elevator(null, HandleShowComplete, m_hasCustomDuration, m_customDuration);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}
	}
}
