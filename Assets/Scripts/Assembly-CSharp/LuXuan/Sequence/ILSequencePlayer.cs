using System;
using System.Collections.Generic;

namespace LuXuan.Sequence
{
	public interface ILSequencePlayer : IDisposable
	{
		bool IsPlaying { get; }

		bool IsEmpty { get; }

		ILSequence CurrentPlayingSequence { get; }

		event Action OnStart;

		event Action OnEnd;

		bool Contains(ILSequence sequence);

		void Add(ILSequence sequence);

		void Add(IEnumerable<ILSequence> sequences);

		void Remove(ILSequence sequence);

		void Play();

		void Stop();

		void Pause();

		void Resume();
	}
}
