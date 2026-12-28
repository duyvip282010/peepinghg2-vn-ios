using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("展示重要物品", 0)]
	[Category("物品展示")]
	[Description("全螢幕展示重要物品的美術圖（畫在對話框下層），淡入一開始就推進下一個節點。已有展示時會換成這一張。用「關閉物品展示」收掉；對話結束時還開著會自動關閉並印警告。\n勾「等玩家按關閉」：顯示關閉按鈕並停在這個節點，玩家按下後淡出展示並推進（不用再接「關閉物品展示」）")]
	public class PPNode_ShowItemShowcase : ActionBasedDTNode
	{
		[PPItemShowcaseId]
		[ParamLabel("展示 ID")]
		public string ShowcaseId;

		[ParamLabel("淡入秒數")]
		public float FadeInDuration = 0.3f;

		[ParamLabel("等玩家按關閉")]
		[Tooltip("勾選＝顯示關閉按鈕並停在這個節點，玩家按下後淡出展示並推進；不勾＝淡入一開始就推進（原本的行為）")]
		public bool WaitForClose;

		[ParamLabel("關閉淡出秒數")]
		[Tooltip("勾「等玩家按關閉」時，按下關閉後的淡出秒數（淡出一開始就推進）")]
		public float CloseFadeOutDuration = 0.3f;

		private bool m_IsWaiting;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(ShowcaseId))
				{
					return "沒有設定展示 ID";
				}
				if (!WaitForClose)
				{
					return "展示重要物品：" + ShowcaseId;
				}
				return "展示重要物品：" + ShowcaseId + "（等關閉）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (!string.IsNullOrEmpty(ShowcaseId))
			{
				Singleton<PPNodeAction>.Instance.ShowItemShowcase(ShowcaseId, FadeInDuration);
			}
			if (!WaitForClose)
			{
				Singleton<PPNodeAction>.Instance.DelayAction(() =>
				{
					NodeEnd();
				});
				return Status.Running;
			}
			m_IsWaiting = true;
			Singleton<PPNodeAction>.Instance.WaitItemShowcaseClose(CloseFadeOutDuration, HandleClosed);
			return Status.Running;
		}

		protected override void OnReset()
		{
			base.OnReset();
			if (m_IsWaiting)
			{
				m_IsWaiting = false;
				Singleton<PPNodeAction>.Instance.CancelItemShowcaseWait();
			}
		}

		private void HandleClosed()
		{
			if (m_IsWaiting)
			{
				m_IsWaiting = false;
				Singleton<PPNodeAction>.Instance.DelayAction(() =>
				{
					NodeEnd();
				});
			}
		}
	}
}
