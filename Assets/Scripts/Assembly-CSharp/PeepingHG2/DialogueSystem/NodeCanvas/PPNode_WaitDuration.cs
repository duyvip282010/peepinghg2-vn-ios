using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("等待時間流逝", 0)]
	[Category("劇情")]
	[Description("等待時間流逝，或被玩家點擊跳過（需勾選），再推進下個節點")]
	public class PPNode_WaitDuration : ActionBasedDTNode
	{
		[ParamLabel("描述")]
		public string Desc;

		[ParamLabel("等待時間")]
		public float Duration;

		[ParamLabel("可被點擊跳過")]
		public bool CanBeSkipped;

		private DG.Tweening.Sequence m_WaitSeq;

		private bool m_Completed;

		public override string name
		{
			get
			{
				string arg = (CanBeSkipped ? "（可跳過）" : "");
				return $"等待時間流逝：{Duration} 秒{arg}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			m_Completed = false;
			if (PPMenu.Instance != null)
			{
				PPSimpleEvent onClicked = (CanBeSkipped ? new PPSimpleEvent(HandleComplete) : null);
				PPMenu.Instance.ShowBlock(onClicked);
			}
			Singleton<PPNodeAction>.Instance.Dwell(Duration, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			if (!m_Completed)
			{
				m_Completed = true;
				if (m_WaitSeq != null && m_WaitSeq.IsActive())
				{
					m_WaitSeq.Kill();
				}
				m_WaitSeq = null;
				if (PPMenu.Instance != null)
				{
					PPMenu.Instance.Hide();
				}
				NodeEnd();
			}
		}
	}
}
