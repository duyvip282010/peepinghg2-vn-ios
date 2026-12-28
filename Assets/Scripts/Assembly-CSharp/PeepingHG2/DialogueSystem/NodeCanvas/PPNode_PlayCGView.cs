using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放 CG 畫面", 0)]
	[Category("CG")]
	[Description("顯示指定的 CG 畫面後立即繼續下一個節點")]
	public class PPNode_PlayCGView : ActionBasedDTNode
	{
		[ParamLabel("CG 畫面 ID")]
		public PPShowCharacterCGSetting CGSetting = new PPShowCharacterCGSetting();

		[ParamLabel("是否循環播放")]
		public bool IsLooping = true;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(CGSetting.CGId))
				{
					return "沒有設定 CG 畫面";
				}
				string text = ((CGSetting.AdditionalAnimations != null && CGSetting.AdditionalAnimations.Count > 0) ? " (+Stacked)" : "");
				return "播放 CG 畫面：" + CGSetting.CGId + " 播放動畫：" + CGSetting.Animation + text;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (!string.IsNullOrEmpty(CGSetting.CGId))
			{
				Singleton<PPNodeAction>.Instance.ShowCGView(CGSetting, IsLooping, -1f);
			}
			Singleton<PPNodeAction>.Instance.DelayAction(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
