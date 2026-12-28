using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("開啟次要 HCG 畫面", 0)]
	[Category("CG/Secondary")]
	[Description("在主 HCG 播放時疊加另一個 HCG（在主 CG 之上、對話框之下）。對同一個 CG ID 再執行一次只會換動畫，並從目前大小／位置 Tween 到新值。主 HCG 關閉時會一併關閉。可以跟主 HCG 用同一個 CG ID（各自開不同軌道），開遮罩只露出一塊當特寫鏡頭。次要 HCG 一律不播音效。取消「顯示」可以先隱藏著跟主 HCG 一起播（對拍），之後用「設定次要 HCG 顯示」露出來。")]
	public class PPNode_ShowSecondaryCGView : ActionBasedDTNode
	{
		[ParamLabel("CG 畫面 ID")]
		public PPShowCharacterCGSetting CGSetting = new PPShowCharacterCGSetting();

		[ParamLabel("是否循環播放")]
		public bool IsLooping = true;

		[ParamLabel("顯示（取消＝先隱藏著照常播放，之後用「設定次要 HCG 顯示」露出來）")]
		public bool Visible = true;

		[UnityEngine.Header("大小與位置")]
		[ParamLabel("Scale（相對 prefab 原始大小，長寬同比例）")]
		public float Scale = 1f;

		[ParamLabel("Offset（畫布像素，相對 prefab 原始位置）")]
		public Vector2 Offset = Vector2.zero;

		[UnityEngine.Header("遮罩（只露出 CG 上的一塊）")]
		[ParamLabel("使用遮罩")]
		public bool UseMask;

		[ParamLabel("遮罩範圍（CG 原始位置下的畫布像素，640×360，原點左上）")]
		public Rect MaskRect = new Rect(0f, 0f, 640f, 360f);

		[UnityEngine.Header("Tween（時間 0 = 立即套用）")]
		[ParamLabel("Tween 時間（秒）")]
		public float TweenDuration;

		[ParamLabel("Ease")]
		public Ease TweenEase = Ease.OutQuad;

		[ParamLabel("首次開啟時從起始值開始")]
		public bool UseStartValues;

		[ParamLabel("起始 Scale")]
		public float StartScale = 1f;

		[ParamLabel("起始 Offset")]
		public Vector2 StartOffset = Vector2.zero;

		[ParamLabel("等待 Tween 完成再推進")]
		public bool WaitForComplete;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(CGSetting.CGId))
				{
					return "沒有設定次要 HCG 畫面";
				}
				string text = ((CGSetting.AdditionalAnimations != null && CGSetting.AdditionalAnimations.Count > 0) ? " (+Stacked)" : "");
				string text2 = ((TweenDuration > 0f) ? ($" Tween {TweenDuration:F1}s" + (WaitForComplete ? " [等待]" : "")) : "");
				string text3 = (UseMask ? $" 遮罩 ({MaskRect.x:F0}, {MaskRect.y:F0}, {MaskRect.width:F0}×{MaskRect.height:F0})" : "");
				string text4 = (Visible ? "" : " [隱藏]");
				return $"開啟次要 HCG：{CGSetting.CGId} 播放動畫：{CGSetting.Animation}{text} Scale {Scale:F2} Offset ({Offset.x:F0}, {Offset.y:F0}){text3}{text2}{text4}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			PPSecondaryCGTweenSetting tween = new PPSecondaryCGTweenSetting
			{
				Duration = TweenDuration,
				Ease = TweenEase,
				UseStartValues = UseStartValues,
				StartScale = StartScale,
				StartOffset = StartOffset
			};
			PPSecondaryCGMaskSetting mask = new PPSecondaryCGMaskSetting
			{
				Enabled = UseMask,
				Rect = MaskRect
			};
			Singleton<PPNodeAction>.Instance.ShowSecondaryCGView(CGSetting, IsLooping, Scale, Offset, tween, WaitForComplete, () =>
			{
				NodeEnd();
			}, mask, Visible);
			return Status.Running;
		}
	}
}
