using System;

namespace LuXuan.Audio
{
	public interface ILMusicPlayer : IDisposable
	{
		IAudio Music { get; }

		void Play(IAudio music, bool replayIfSameMusic = false);

		void Stop();

		void Pause();

		void Resume();
	}
}
