using System;
using System.Collections.Generic;

namespace LuXuan.Sequence
{
	public interface ILSequenceService : IDisposable
	{
		void AddSequence(IEnumerable<ILSequence> sequences);

		void RemoveSequence(ILSequence sequence);

		void RemoveSequence(IEnumerable<ILSequence> sequence);

		void PlaySequence(string sequenceId);

		void PlaySequence(IEnumerable<string> sequenceIds);

		void StopAllSequences();
	}
}
