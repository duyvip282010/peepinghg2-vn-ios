using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("設定次要 HCG 顯示", 0)]
	[Category("CG/Secondary")]
	[Description("暫時藏起／露出次要 HCG，不影響播放：隱藏期間動畫照跑，所以先用「開啟次要 HCG 畫面」（取消顯示）跟主 HCG 同時開播，到時機再露出來就是對拍好的。次要 HCG 沒開時直接略過。")]
	public class PPNode_SetSecondaryCGVisible : ActionBasedDTNode
	{
		[ParamLabel("顯示")]
		public bool Visible = true;

		[ParamLabel("淡入淡出時間（秒，0 = 立即）")]
		public float FadeDuration;

		[ParamLabel("等待淡入淡出完成再推進")]
		public bool WaitForComplete;

		public override string name
		{
			get
			{
				string text = ((FadeDuration > 0f) ? ($" 淡入淡出 {FadeDuration:F1}s" + (WaitForComplete ? " [等待]" : "")) : "");
				return (Visible ? "顯示" : "隱藏") + "次要 HCG" + text;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.SetSecondaryCGVisible(Visible, FadeDuration, WaitForComplete, () =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
