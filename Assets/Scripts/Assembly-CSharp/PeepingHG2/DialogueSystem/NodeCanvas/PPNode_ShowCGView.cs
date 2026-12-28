using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("[舊版（棄用）]顯示 CG 畫面", 0)]
	[Category("CG")]
	[Description("顯示指定的 CG 畫面")]
	[Color("d94a26")]
	public class PPNode_ShowCGView : ActionBasedDTNode
	{
		[ParamLabel("CG 畫面 ID")]
		public PPShowCharacterCGSetting CGSetting = new PPShowCharacterCGSetting();

		[ParamLabel("是否循環播放")]
		public bool IsLooping;

		[ParamLabel("播放時間")]
		public float Duration;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(CGSetting.CGId))
				{
					return "沒有設定 CG 畫面";
				}
				string text = ((CGSetting.AdditionalAnimations != null && CGSetting.AdditionalAnimations.Count > 0) ? " (+Stacked)" : "");
				return "顯示 CG 畫面：" + CGSetting.CGId + " 播放動畫：" + CGSetting.Animation + text;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (string.IsNullOrEmpty(CGSetting.CGId))
			{
				NodeEnd();
				return Status.Running;
			}
			Singleton<PPNodeAction>.Instance.ShowCGView(CGSetting, IsLooping, Duration, HandleShowComplete);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}
	}
}
