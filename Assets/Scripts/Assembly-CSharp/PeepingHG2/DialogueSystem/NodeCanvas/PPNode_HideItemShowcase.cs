using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉物品展示", 0)]
	[Category("物品展示")]
	[Description("淡出目前的物品展示，淡出一開始就推進下一個節點；沒有展示時直接通過")]
	public class PPNode_HideItemShowcase : ActionBasedDTNode
	{
		[ParamLabel("淡出秒數")]
		public float FadeOutDuration = 0.3f;

		public override string name => "關閉物品展示";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideItemShowcase(FadeOutDuration);
			Singleton<PPNodeAction>.Instance.DelayAction(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
