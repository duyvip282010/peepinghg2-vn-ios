using System;
using Cysharp.Threading.Tasks;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.ScaleButtonGame
{
	[Serializable]
	public class ScaleButtonGameBehaviour : PlayableBehaviour
	{
		[NonSerialized]
		public double clipEnd;

		[NonSerialized]
		public bool IsGameFinished = true;

		private PlayableDirector m_Director;

		public override void OnGraphStart(Playable playable)
		{
			m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (Application.isPlaying && IsGameFinished)
			{
				IsGameFinished = false;
				PauseTimeline();
				if (PPPage.Instance != null)
				{
					PPPage.Instance.ShowScaleButtonGame(OnGameComplete);
					return;
				}
				PPLog.Warning("[ScaleButtonGameBehaviour] PPPage.Instance is null，無法開啟遊戲。自動恢復 Timeline。");
				OnGameComplete();
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		private void OnGameComplete()
		{
			if (IsGameFinished)
			{
				return;
			}
			IsGameFinished = true;
			if (!(m_Director == null) && m_Director.playableGraph.IsValid())
			{
				if (clipEnd > 0.0)
				{
					m_Director.time = clipEnd;
				}
				ResumeTimelineAfterFrame().Forget();
			}
		}

		private void PauseTimeline()
		{
			if (!(m_Director == null) && m_Director.playableGraph.IsValid())
			{
				Playable rootPlayable = m_Director.playableGraph.GetRootPlayable(0);
				if (rootPlayable.IsValid())
				{
					rootPlayable.SetSpeed(0.0);
				}
			}
		}

		private async UniTaskVoid ResumeTimelineAfterFrame()
		{
			await UniTask.Yield();
			if (m_Director != null && m_Director.playableGraph.IsValid())
			{
				m_Director.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
			}
		}
	}
}
