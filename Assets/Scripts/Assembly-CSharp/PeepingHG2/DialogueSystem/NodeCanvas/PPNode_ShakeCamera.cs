using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("震動鏡頭", 0)]
	[Category("鏡頭控制")]
	[Description("讓鏡頭震動（固定 Rumble 波形）。新的震動會先砍掉舊的，不疊加。整段長度 = 淡入 + 持續 + 淡出。")]
	public class PPNode_ShakeCamera : ActionBasedDTNode
	{
		[ParamLabel("強度（世界單位，約等於最大位移）")]
		public float Amplitude = 0.3f;

		[ParamLabel("方向（0,0 = 各方向隨機）")]
		public Vector2 Direction = Vector2.zero;

		[ParamLabel("淡入時間（強度從 0 拉到目標）")]
		public float FadeIn;

		[ParamLabel("持續時間（全強度停留）")]
		public float Duration = 0.5f;

		[ParamLabel("淡出時間（強度歸 0）")]
		public float FadeOut = 0.2f;

		[ParamLabel("停留時間（0 = 發出後立刻推進；-1 = 等整段震動結束）")]
		public float HoldDuration;

		private DG.Tweening.Sequence m_HoldSeq;

		private bool m_Holding;

		public override string name
		{
			get
			{
				string text;
				if (HoldDuration < 0f)
				{
					text = "等震完";
				}
				else
				{
					text = ((HoldDuration > 0f) ? $"停留 {HoldDuration} 秒" : "不停留");
				}
				return $"震動鏡頭：強度 {Amplitude}，{FadeIn} + {Duration} + {FadeOut} 秒（{text}）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			float num = Singleton<PPNodeAction>.Instance.ShakeCamera(Amplitude, Direction, FadeIn, Duration, FadeOut);
			float num2 = ((HoldDuration < 0f) ? num : HoldDuration);
			if (num2 <= 0f)
			{
				NodeEnd();
				return status;
			}
			m_Holding = true;
			if (PPMenu.Instance != null)
			{
				PPMenu.Instance.ShowBlock();
			}
			m_HoldSeq = DOTween.Sequence();
			m_HoldSeq.AppendInterval(num2);
			m_HoldSeq.AppendCallback(HandleHoldComplete);
			m_HoldSeq.Play();
			return Status.Running;
		}

		protected override void OnReset()
		{
			base.OnReset();
			if (m_Holding)
			{
				KillHold();
				PPCameraShake.Stop();
				if (PPMenu.Instance != null)
				{
					PPMenu.Instance.Hide();
				}
			}
		}

		private void HandleHoldComplete()
		{
			if (m_Holding)
			{
				KillHold();
				if (PPMenu.Instance != null)
				{
					PPMenu.Instance.Hide();
				}
				NodeEnd();
			}
		}

		private void KillHold()
		{
			m_Holding = false;
			if (m_HoldSeq != null && m_HoldSeq.IsActive())
			{
				m_HoldSeq.Kill();
			}
			m_HoldSeq = null;
		}
	}
}
