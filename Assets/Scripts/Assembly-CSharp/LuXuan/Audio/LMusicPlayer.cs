using System;

namespace LuXuan.Audio
{
	public sealed class LMusicPlayer : ILMusicPlayer, IDisposable
	{
		public IAudio Music { get; private set; }

		public void Dispose()
		{
			Music?.Dispose();
		}

		public void Play(IAudio music, bool replayIfSameMusic = false)
		{
			if (music == null)
			{
				return;
			}
			music.Initialize();
			if (music.IsSameAudio(Music) && !replayIfSameMusic)
			{
				if (music != Music)
				{
					music.Dispose();
				}
			}
			else
			{
				Stop();
				Music = music;
				Music.Play();
			}
		}

		public void Stop()
		{
			if (Music != null)
			{
				Music.Dispose();
				Music = null;
			}
		}

		public void Pause()
		{
			if (Music != null)
			{
				Music.Pause();
			}
		}

		public void Resume()
		{
			if (Music != null)
			{
				Music.Resume();
			}
		}
	}
}
