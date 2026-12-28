using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("開啟黑幕", 0)]
	[Category("劇情")]
	[Description("開啟黑幕，畫面變黑後會推下一個Node")]
	[Color("000000")]
	public class PPNode_OpenTransition : ActionBasedDTNode
	{
		public override string name => "開啟黑幕";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.OpenTransition(HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
