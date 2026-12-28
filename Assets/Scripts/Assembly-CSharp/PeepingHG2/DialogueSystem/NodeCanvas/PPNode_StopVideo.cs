using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("停止影片", 0)]
	[Category("影片控制")]
	[Description("停止影片並淡出")]
	public class PPNode_StopVideo : ActionBasedDTNode
	{
		public float FadeDuration = 0.5f;

		public override string name => "停止影片";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.StopVideo(FadeDuration, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
