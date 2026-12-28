using FMOD.Studio;
using PeepingHG2.Manager;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline
{
	internal sealed class VoiceClipBehaviour : PlayableBehaviour
	{
		private EventInstance _voice;

		private bool _entered;

		private bool _paused;

		public string VoiceKey { get; set; }

		public void Play()
		{
			if (!_entered)
			{
				_entered = true;
				_voice = PPAudioManager.PlayTimelineVoice(VoiceKey);
			}
			else if (_paused)
			{
				if (_voice.isValid())
				{
					_voice.setPaused(paused: false);
				}
				_paused = false;
			}
		}

		public void Pause()
		{
			if (!_paused && _voice.isValid())
			{
				_voice.setPaused(paused: true);
				_paused = true;
			}
		}

		public void Stop()
		{
			if (_voice.isValid())
			{
				_voice.stop(STOP_MODE.IMMEDIATE);
				_voice.release();
			}
			_voice = default;
			_entered = false;
			_paused = false;
		}

		public override void OnGraphStop(Playable playable)
		{
			Stop();
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			Stop();
		}
	}
}
