using System;
using System.Collections.Generic;
using LuXuan.Sequence;
using LuXuan.Sequence.Unity;
using VContainer.Unity;

namespace PeepingHG2.Sequence
{
	public class LSequencePresenter : IStartable, IDisposable
	{
		private readonly ILSequenceService _sequenceService;

		private readonly LSequenceProvider_Mono _sequenceProvider;

		private readonly IEnumerable<ILSequence> _sequences;

		public LSequencePresenter(ILSequenceService sequenceService, LSequenceProvider_Mono sequenceProvider)
		{
			_sequenceService = sequenceService;
			_sequenceProvider = sequenceProvider;
			_sequences = sequenceProvider.GetAll();
			_sequenceService.AddSequence(_sequences);
		}

		public void Dispose()
		{
			_sequenceService.RemoveSequence(_sequences);
		}

		public void Start()
		{
			_sequenceService.PlaySequence(_sequenceProvider.GetStartupSequenceIds());
		}
	}
}
