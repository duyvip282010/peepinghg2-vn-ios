using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("動態調整雙 CG 版面比例", 0)]
	[Category("CG/Dual")]
	[Description("以 Tween 方式調整雙 CG 的左右版面比例，可選擇性同時移動各 Slot 的畫面焦點")]
	public class PPNode_AnimateDualCGSplit : ActionBasedDTNode
	{
		[UnityEngine.Header("Split")]
		[ParamLabel("目標 Split Ratio（Slot A 占比，0~1）")]
		[Range(0f, 1f)]
		public float TargetSplitRatio = 0.5f;

		[ParamLabel("Tween 時間（秒）")]
		public float TweenDuration = 1f;

		[ParamLabel("Ease")]
		public Ease TweenEase = Ease.InOutQuad;

		[ParamLabel("等待 Tween 完成再推進")]
		public bool WaitForComplete = true;

		[UnityEngine.Header("焦點更新（選填）")]
		[ParamLabel("更新 Slot A 焦點")]
		public bool OverrideFocusA;

		[ParamLabel("Slot A 目標焦點 X（0~1）")]
		[Range(0f, 1f)]
		public float TargetFocusA = 0.5f;

		[ParamLabel("更新 Slot B 焦點")]
		public bool OverrideFocusB;

		[ParamLabel("Slot B 目標焦點 X（0~1）")]
		[Range(0f, 1f)]
		public float TargetFocusB = 0.5f;

		public override string name
		{
			get
			{
				string text = ((OverrideFocusA || OverrideFocusB) ? " +Focus" : "");
				string text2 = (WaitForComplete ? " [等待]" : "");
				return $"雙CG Split → {TargetSplitRatio:F2}  {TweenDuration:F1}s{text}{text2}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			float? targetFocusA = (OverrideFocusA ? new float?(TargetFocusA) : ((float?)null));
			float? targetFocusB = (OverrideFocusB ? new float?(TargetFocusB) : ((float?)null));
			Singleton<PPNodeAction>.Instance.AnimateDualCGSplit(TargetSplitRatio, TweenDuration, TweenEase, targetFocusA, targetFocusB, WaitForComplete ? ((PPSimpleEvent)(() =>
			{
				NodeEnd();
			})) : null);
			if (!WaitForComplete)
			{
				NodeEnd();
			}
			return Status.Running;
		}
	}
}
