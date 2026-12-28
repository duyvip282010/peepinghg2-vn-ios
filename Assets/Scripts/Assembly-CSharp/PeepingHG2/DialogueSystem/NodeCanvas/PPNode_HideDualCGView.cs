using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉雙 CG 畫面", 0)]
	[Category("CG/Dual")]
	[Description("關閉並釋放雙 CG 畫面")]
	public class PPNode_HideDualCGView : ActionBasedDTNode
	{
		public override string name => "關閉雙 CG 畫面";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideDualCGView(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
