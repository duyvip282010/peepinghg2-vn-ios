using System;
using Common.Utilities;
using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("移動鏡頭", 0)]
	[Category("鏡頭控制")]
	[Description("移動鏡頭到指定的位置")]
	public class PPNode_MoveCamera : ActionBasedDTNode
	{
		public PPNodeMoveData[] MoveDataList;

		[ParamLabel("移動哪個地方的鏡頭")]
		public PPLocationType LocationType;

		[ParamLabel("是否為劇情鏡頭")]
		public bool IsStoryCamera;

		[ParamLabel("是否回到原本的位置？")]
		public bool IsBack;

		[ParamLabel("如果會為到原本的位置，需要多少時間")]
		public float BackDuration;

		[ParamLabel("是否提早推進？（不等鏡頭移動完，鏡頭照常移動）")]
		public bool IsAdvanceEarly;

		[ParamLabel("提早推進的話，幾秒後推進（0 = 立刻推進）")]
		public float AdvanceDelay;

		private DG.Tweening.Sequence m_AdvanceSeq;

		private bool m_Waiting;

		public override string name
		{
			get
			{
				if (MoveDataList == null || MoveDataList.Length == 0)
				{
					return "沒有設定移動鏡頭位置";
				}
				if (!IsStoryCamera && LocationType == PPLocationType.None)
				{
					return "沒有設定移動鏡頭位置";
				}
				try
				{
					string arg = (IsStoryCamera ? "劇情鏡頭" : $"{LocationType} 鏡頭");
					string arg2;
					if (IsAdvanceEarly)
					{
						arg2 = ((AdvanceDelay > 0f) ? $"（{AdvanceDelay} 秒後推進）" : "（立刻推進）");
					}
					else
					{
						arg2 = string.Empty;
					}
					return $"移動 {arg} 位移，最後位置會在 {MoveDataList[MoveDataList.Length - 1].TargetPosition}{arg2}";
				}
				catch (Exception)
				{
					return "設定有錯誤，請檢查設定";
				}
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (IsAdvanceEarly)
			{
				if (AdvanceDelay <= 0f)
				{
					StartMove(null);
					NodeEnd();
					return status;
				}
				PPPage.Instance.ShowBlock();
				StartMove(null);
				m_Waiting = true;
				m_AdvanceSeq = DOTween.Sequence();
				m_AdvanceSeq.AppendInterval(AdvanceDelay);
				m_AdvanceSeq.AppendCallback(HandleAdvanceDelayComplete);
				m_AdvanceSeq.Play();
				return Status.Running;
			}
			PPPage.Instance.ShowBlock();
			StartMove(HandleMoveComplete);
			return Status.Running;
		}

		protected override void OnReset()
		{
			base.OnReset();
			if (m_Waiting)
			{
				KillAdvanceSeq();
				PPPage.Instance.HideBlock();
			}
		}

		private void StartMove(PPSimpleEvent onMoveComplete)
		{
			if (IsStoryCamera)
			{
				Singleton<PPNodeAction>.Instance.MoveStoryCamera(MoveDataList, IsBack, BackDuration, onMoveComplete);
			}
			else
			{
				Singleton<PPNodeAction>.Instance.MoveCamera(LocationType, MoveDataList, IsBack, BackDuration, onMoveComplete);
			}
		}

		private void HandleMoveComplete()
		{
			PPPage.Instance.HideBlock();
			NodeEnd();
		}

		private void HandleAdvanceDelayComplete()
		{
			if (m_Waiting)
			{
				KillAdvanceSeq();
				PPPage.Instance.HideBlock();
				NodeEnd();
			}
		}

		private void KillAdvanceSeq()
		{
			m_Waiting = false;
			if (m_AdvanceSeq != null && m_AdvanceSeq.IsActive())
			{
				m_AdvanceSeq.Kill();
			}
			m_AdvanceSeq = null;
		}
	}
}
