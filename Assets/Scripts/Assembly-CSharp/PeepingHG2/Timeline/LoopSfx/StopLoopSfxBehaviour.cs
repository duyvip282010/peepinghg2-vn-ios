using System;
using Common.Utilities;
using FMODUnity;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.LoopSfx
{
	[Serializable]
	public class StopLoopSfxBehaviour : PlayableBehaviour
	{
		[NonSerialized]
		public StopLoopSfxClip Clip;

		private bool m_Fired;

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (Application.isPlaying && !(Clip == null) && !m_Fired)
			{
				m_Fired = true;
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (instance != null)
				{
					instance.AudioManager?.StopLoop(Clip.LoopTrackId, Clip.FadeOutDuration);
				}
				if (!Clip.TailSfx.IsNull)
				{
					RuntimeManager.PlayOneShot(Clip.TailSfx);
				}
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
