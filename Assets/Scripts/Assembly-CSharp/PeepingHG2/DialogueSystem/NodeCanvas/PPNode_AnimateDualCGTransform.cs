using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("雙 CG 變形（縮放/位移）", 0)]
	[Category("CG/Dual")]
	[Description("以 Tween 方式對指定 Slot 的 CG Prefab 做縮放與位移，兩者可同時進行")]
	public class PPNode_AnimateDualCGTransform : ActionBasedDTNode
	{
		[ParamLabel("目標 Slot")]
		public PPDualCGSlot TargetSlot;

		[ParamLabel("Ease")]
		public Ease TweenEase = Ease.InOutQuad;

		[ParamLabel("等待 Tween 完成再推進")]
		public bool WaitForComplete = true;

		[UnityEngine.Header("縮放")]
		[ParamLabel("啟用縮放")]
		public bool EnableScale;

		[ParamLabel("目標 Scale")]
		public float TargetScale = 1f;

		[ParamLabel("縮放時間（秒）")]
		public float ScaleDuration = 1f;

		[UnityEngine.Header("位移")]
		[ParamLabel("啟用位移")]
		public bool EnableMove;

		[ParamLabel("從目前位置開始")]
		public bool MoveFromCurrent;

		[ParamLabel("位移起點")]
		public Vector2 MoveFrom = Vector2.zero;

		[ParamLabel("位移終點")]
		public Vector2 MoveTo = Vector2.zero;

		[ParamLabel("位移時間（秒）")]
		public float MoveDuration = 1f;

		public override string name
		{
			get
			{
				string text = (EnableScale ? $" 縮放→{TargetScale:F2}({ScaleDuration:F1}s)" : "");
				string text2 = (EnableMove ? $" 位移→{MoveTo}({MoveDuration:F1}s)" : "");
				string text3 = (WaitForComplete ? " [等待]" : "");
				return $"雙CG 變形：{TargetSlot}{text}{text2}{text3}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (!EnableScale && !EnableMove)
			{
				NodeEnd();
				return Status.Running;
			}
			Singleton<PPNodeAction>.Instance.AnimateDualCGTransform(TargetSlot, EnableScale, TargetScale, ScaleDuration, EnableMove, MoveFromCurrent, MoveFrom, MoveTo, MoveDuration, TweenEase, WaitForComplete ? ((PPSimpleEvent)(() =>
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
