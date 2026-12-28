using System;

namespace LuXuan.Unity.Timeline
{
	public interface ITimelineController
	{
		string Id { get; }

		bool IsPlaying { get; }

		event Action<string> OnPlay;

		event Action<string> OnStop;

		event Action<string> OnResume;

		event Action<string> OnPause;

		void Play();

		void Stop();

		void Pause();

		void Resume();
	}
}
