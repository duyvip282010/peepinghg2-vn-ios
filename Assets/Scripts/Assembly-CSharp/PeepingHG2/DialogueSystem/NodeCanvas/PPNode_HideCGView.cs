using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉 CG 畫面", 0)]
	[Category("CG")]
	[Description("關閉當前正在播放的 CG 畫面")]
	public class PPNode_HideCGView : ActionBasedDTNode
	{
		public override string name => "關閉 CG 畫面";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideCGView(HandleHideComplete);
			return Status.Running;
		}

		private void HandleHideComplete()
		{
			NodeEnd();
		}
	}
}
