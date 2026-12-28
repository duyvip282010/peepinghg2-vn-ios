using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline
{
	internal sealed class VoiceTrackMixer : PlayableBehaviour
	{
		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			bool flag = Application.isPlaying && info.evaluationType == FrameData.EvaluationType.Playback;
			for (int i = 0; i < playable.GetInputCount(); i++)
			{
				VoiceClipBehaviour clip = GetClip(playable, i);
				if (clip != null)
				{
					if (!flag || playable.GetInputWeight(i) <= 0f)
					{
						clip.Stop();
					}
					else if (info.effectivePlayState == PlayState.Playing)
					{
						clip.Play();
					}
					else
					{
						clip.Pause();
					}
				}
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			for (int i = 0; i < playable.GetInputCount(); i++)
			{
				GetClip(playable, i)?.Pause();
			}
		}

		private static VoiceClipBehaviour GetClip(Playable playable, int index)
		{
			Playable input = playable.GetInput(index);
			if (!input.IsValid())
			{
				return null;
			}
			return ((ScriptPlayable<VoiceClipBehaviour>)input).GetBehaviour();
		}
	}
}
