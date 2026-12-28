using System;

namespace LuXuan.Sequence
{
	public interface ILSequence : IDisposable
	{
		string Id { get; }

		bool IsPlaying { get; }

		void StartPlaying();

		void OnPlaying();

		void Stop();

		void OnPause();

		void OnResume();
	}
}
