using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放分鏡格", 0)]
	[Category("漫畫分鏡")]
	[Description("打開目前漫畫頁的一格（播入場與 Animator），等指定秒數後推進下一個節點。等待期間擋住玩家點擊。推進秒數 -1＝等這格動畫播完、0＝立刻推進。勾「關掉目前在場上的分鏡格」會先立刻關掉已打開的格子；分鏡格留空＝只關不開")]
	public class PPNode_PlayComicPanel : ActionBasedDTNode
	{
		[PPComicId]
		[ParamLabel("漫畫 ID")]
		public string ComicId;

		[PPComicPanelId("ComicId")]
		[ParamLabel("分鏡格")]
		public string PanelId;

		[ParamLabel("關掉目前在場上的分鏡格")]
		public bool CloseCurrentPanels;

		[ParamLabel("推進秒數（-1 = 等動畫播完，0 = 立刻推進）")]
		public float AdvanceDelay = -1f;

		private DG.Tweening.Sequence m_WaitSeq;

		private bool m_Waiting;

		private bool IsCloseOnly
		{
			get
			{
				if (string.IsNullOrEmpty(PanelId))
				{
					return CloseCurrentPanels;
				}
				return false;
			}
		}

		public override string name
		{
			get
			{
				if (IsCloseOnly)
				{
					if (!(AdvanceDelay > 0f))
					{
						return "關掉場上的分鏡格";
					}
					return $"關掉場上的分鏡格（{AdvanceDelay} 秒後推進）";
				}
				if (string.IsNullOrEmpty(PanelId))
				{
					return "沒有設定分鏡格";
				}
				string text;
				if (AdvanceDelay < 0f)
				{
					text = "等動畫播完";
				}
				else
				{
					text = ((AdvanceDelay == 0f) ? "立刻推進" : $"{AdvanceDelay} 秒後推進");
				}
				string text2 = (CloseCurrentPanels ? "關掉其他格，" : string.Empty);
				return "播放分鏡格：" + PanelId + "（" + text2 + text + "）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			float num;
			if (IsCloseOnly)
			{
				Singleton<PPNodeAction>.Instance.CloseComicPanels(ComicId);
				num = Mathf.Max(0f, AdvanceDelay);
			}
			else
			{
				float num2 = Singleton<PPNodeAction>.Instance.PlayComicPanel(ComicId, PanelId, CloseCurrentPanels);
				if (num2 < 0f)
				{
					num = 0f;
				}
				else
				{
					num = ((AdvanceDelay < 0f) ? num2 : AdvanceDelay);
				}
			}
			if (num <= 0f)
			{
				Singleton<PPNodeAction>.Instance.DelayAction(() =>
				{
					NodeEnd();
				});
				return Status.Running;
			}
			if (PPPage.Instance != null)
			{
				PPPage.Instance.ShowBlock();
			}
			m_Waiting = true;
			m_WaitSeq = DOTween.Sequence();
			m_WaitSeq.AppendInterval(num);
			m_WaitSeq.AppendCallback(HandleWaitComplete);
			m_WaitSeq.Play();
			return Status.Running;
		}

		protected override void OnReset()
		{
			base.OnReset();
			if (m_Waiting)
			{
				KillWaitSeq();
				HideBlock();
			}
		}

		private void HandleWaitComplete()
		{
			if (m_Waiting)
			{
				KillWaitSeq();
				HideBlock();
				NodeEnd();
			}
		}

		private void KillWaitSeq()
		{
			m_Waiting = false;
			if (m_WaitSeq != null && m_WaitSeq.IsActive())
			{
				m_WaitSeq.Kill();
			}
			m_WaitSeq = null;
		}

		private static void HideBlock()
		{
			if (PPPage.Instance != null)
			{
				PPPage.Instance.HideBlock();
			}
		}
	}
}
