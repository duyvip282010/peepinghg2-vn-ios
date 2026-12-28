using System.Collections.Generic;
using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("設定雙 CG 動畫", 0)]
	[Category("CG/Dual")]
	[Description("更新雙 CG 中指定 Slot 的動畫，立即推進至下一個節點")]
	public class PPNode_SetDualCGAnimation : ActionBasedDTNode
	{
		[ParamLabel("目標 Slot")]
		public PPDualCGSlot TargetSlot;

		[ParamLabel("動畫名稱")]
		public string Animation = string.Empty;

		[ParamLabel("是否循環播放")]
		public bool IsLoop = true;

		[HideInInspector]
		public string m_FilterCGId = string.Empty;

		[HideInInspector]
		public List<PPAnimationTrack> AdditionalAnimations = new List<PPAnimationTrack>();

		public override string name
		{
			get
			{
				List<PPAnimationTrack> additionalAnimations = AdditionalAnimations;
				string arg = ((additionalAnimations != null && additionalAnimations.Count > 0) ? " (+Stacked)" : "");
				return $"雙CG 設定動畫：{TargetSlot} → {Animation}{arg}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.SetDualCGAnimation(TargetSlot, Animation, IsLoop, AdditionalAnimations, () =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
