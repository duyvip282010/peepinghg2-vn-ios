using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("動態調整雙 CG Slider 值", 0)]
	[Category("CG/Dual")]
	[Description("以 Tween 方式將雙 CG 的 Slider 移動到目標值（0~1）")]
	public class PPNode_AnimateDualCGSlider : ActionBasedDTNode
	{
		[ParamLabel("目標 Slider 值（0~1）")]
		[Range(0f, 1f)]
		public float TargetValue = 0.5f;

		[ParamLabel("Tween 時間（秒）")]
		public float TweenDuration = 1f;

		[ParamLabel("Ease")]
		public Ease TweenEase = Ease.InOutQuad;

		[ParamLabel("等待 Tween 完成再推進")]
		public bool WaitForComplete = true;

		[ParamLabel("開始時播放狀態（可空）")]
		[Tooltip("開始 Tween 時 Slider Animator 要切到的狀態名，例如 Advantage_L；留空不切換")]
		public string StartStateName = "";

		[ParamLabel("完成時播放狀態（可空）")]
		[Tooltip("Tween 完成時 Slider Animator 要切到的狀態名，例如 WinEnd、ClashLoop；留空不切換")]
		public string EndStateName = "";

		[ParamLabel("同時變化票數")]
		[Tooltip("勾選後票數會在 Tween 時間內從起點線性長到終點；上一段票數還沒跑完時，先用 min(1 秒, 時間/2) 從目前顯示值追到起點")]
		public bool ChangeVotes;

		[ShowIf("ChangeVotes", 1)]
		[ParamLabel("L 起點票數")]
		public int VoteLStart;

		[ShowIf("ChangeVotes", 1)]
		[ParamLabel("L 終點票數")]
		public int VoteLEnd;

		[ShowIf("ChangeVotes", 1)]
		[ParamLabel("R 起點票數")]
		public int VoteRStart;

		[ShowIf("ChangeVotes", 1)]
		[ParamLabel("R 終點票數")]
		public int VoteREnd;

		public override string name
		{
			get
			{
				string text = (WaitForComplete ? " [等待]" : "");
				string text2 = (string.IsNullOrEmpty(StartStateName) ? "" : ("  ▶" + StartStateName));
				string text3 = (string.IsNullOrEmpty(EndStateName) ? "" : ("  ■" + EndStateName));
				string text4 = (ChangeVotes ? $"\n票數 L {VoteLStart}→{VoteLEnd}  R {VoteRStart}→{VoteREnd}" : "");
				return $"雙CG Slider → {TargetValue:F2}  {TweenDuration:F1}s{text}{text2}{text3}{text4}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (ChangeVotes)
			{
				Singleton<PPNodeAction>.Instance.AnimateDualCGVotes(VoteLStart, VoteLEnd, VoteRStart, VoteREnd, TweenDuration);
			}
			Singleton<PPNodeAction>.Instance.AnimateDualCGSlider(TargetValue, TweenDuration, TweenEase, WaitForComplete ? ((PPSimpleEvent)(() =>
			{
				NodeEnd();
			})) : null, StartStateName, EndStateName);
			if (!WaitForComplete)
			{
				NodeEnd();
			}
			return Status.Running;
		}
	}
}
