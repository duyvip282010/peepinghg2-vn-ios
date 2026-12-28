using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.InvestigationFusion
{
	[Serializable]
	public class InvestigationFusionBehaviour : PlayableBehaviour
	{
		[NonSerialized]
		public string MergedCharacterId;

		private PlayableDirector m_Director;

		private bool m_Fired;

		private bool m_Waiting;

		public override void OnGraphStart(Playable playable)
		{
			m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (Application.isPlaying && !m_Fired)
			{
				m_Fired = true;
				if (string.IsNullOrEmpty(MergedCharacterId))
				{
					PPLog.Warning("[InvestigationFusionBehaviour] clip 沒有設定合併後身分的角色 id，略過");
				}
				else if (!(Singleton<PPMainApplication>.Instance == null))
				{
					m_Waiting = true;
					SetRootSpeed(0.0);
					Singleton<PPNodeAction>.Instance.PlayInvestigationFusion(MergedCharacterId, OnFusionComplete);
				}
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			if (!m_Waiting)
			{
				PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
				if (playableDirector == null || playableDirector.state == PlayState.Playing)
				{
					m_Fired = false;
				}
			}
		}

		private void OnFusionComplete()
		{
			if (m_Waiting)
			{
				m_Waiting = false;
				ResumeTimelineAfterFrame().Forget();
			}
		}

		private void SetRootSpeed(double speed)
		{
			if (!(m_Director == null) && m_Director.playableGraph.IsValid())
			{
				Playable rootPlayable = m_Director.playableGraph.GetRootPlayable(0);
				if (rootPlayable.IsValid())
				{
					rootPlayable.SetSpeed(speed);
				}
			}
		}

		private async UniTaskVoid ResumeTimelineAfterFrame()
		{
			await UniTask.Yield();
			SetRootSpeed(1.0);
		}
	}
}
