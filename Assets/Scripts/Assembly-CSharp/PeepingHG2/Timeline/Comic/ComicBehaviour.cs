using System;
using Common.Utilities;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.Comic
{
	[Serializable]
	public class ComicBehaviour : PlayableBehaviour
	{
		[NonSerialized]
		public ComicClip Clip;

		private bool m_Fired;

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (!Application.isPlaying || Clip == null || m_Fired)
			{
				return;
			}
			m_Fired = true;
			switch (Clip.Action)
			{
			case ComicClip.ComicAction.ShowPage:
				if (!string.IsNullOrEmpty(Clip.ComicId))
				{
					Singleton<PPNodeAction>.Instance.ShowComicPage(Clip.ComicId, Clip.FadeDuration);
				}
				break;
			case ComicClip.ComicAction.PlayPanel:
				if (Clip.IsCloseOnly)
				{
					Singleton<PPNodeAction>.Instance.CloseComicPanels(Clip.ComicId);
				}
				else if (!string.IsNullOrEmpty(Clip.PanelId))
				{
					Singleton<PPNodeAction>.Instance.PlayComicPanel(Clip.ComicId, Clip.PanelId, Clip.CloseCurrentPanels);
				}
				break;
			case ComicClip.ComicAction.HidePage:
				Singleton<PPNodeAction>.Instance.HideComicPage(Clip.FadeDuration);
				break;
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
			if (playableDirector == null || playableDirector.state == PlayState.Playing)
			{
				m_Fired = false;
			}
		}
	}
}
