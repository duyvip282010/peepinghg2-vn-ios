using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉黑幕", 0)]
	[Category("劇情")]
	[Description("關閉黑幕，畫面變回原樣後會推下一個Node")]
	[Color("000000")]
	public class PPNode_CloseTransition : ActionBasedDTNode
	{
		public override string name => "關閉黑幕";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.CloseTransition(HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
