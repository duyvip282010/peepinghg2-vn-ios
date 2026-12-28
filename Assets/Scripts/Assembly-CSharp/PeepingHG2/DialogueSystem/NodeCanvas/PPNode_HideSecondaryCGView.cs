using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉次要 HCG 畫面", 0)]
	[Category("CG/Secondary")]
	[Description("關閉疊加在主 HCG 上的次要 HCG，主 HCG 不受影響")]
	public class PPNode_HideSecondaryCGView : ActionBasedDTNode
	{
		public override string name => "關閉次要 HCG 畫面";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideSecondaryCGView(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
