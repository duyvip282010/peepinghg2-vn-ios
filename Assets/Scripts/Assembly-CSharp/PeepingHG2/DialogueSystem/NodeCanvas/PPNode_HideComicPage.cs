using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉漫畫頁", 0)]
	[Category("漫畫分鏡")]
	[Description("淡出目前的漫畫頁並釋放，淡出一開始就推進下一個節點；沒有漫畫頁時直接通過")]
	public class PPNode_HideComicPage : ActionBasedDTNode
	{
		[ParamLabel("淡出秒數")]
		public float FadeOutDuration = 0.3f;

		public override string name => "關閉漫畫頁";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.HideComicPage(FadeOutDuration);
			Singleton<PPNodeAction>.Instance.DelayAction(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
