using System;
using System.Collections.Generic;
using LuXuan.Sequence;
using LuXuan.Sequence.Unity;
using UnityEngine;
using VContainer;

namespace PeepingHG2.CG
{
	public class CGSequenceProvider_Mono : MonoBehaviour, ILSequenceProvider, IDisposable
	{
		[SerializeField]
		private LSequence_Mono[] _storySequences;

		[SerializeField]
		private LSequence_Mono[] _replaySequences;

		private IEnumerable<LSequence_Mono> _allSequences;

		private IEnumerable<LSequence_Mono> AllSequences
		{
			get
			{
				if (_allSequences == null)
				{
					List<LSequence_Mono> list = new List<LSequence_Mono>();
					list.AddRange(_storySequences);
					list.AddRange(_replaySequences);
					_allSequences = list;
				}
				return _allSequences;
			}
		}

		[Inject]
		public void InjectAllSequences(IObjectResolver container)
		{
			foreach (LSequence_Mono allSequence in AllSequences)
			{
				container.Inject(allSequence);
			}
		}

		public void Dispose()
		{
			foreach (LSequence_Mono allSequence in AllSequences)
			{
				allSequence.Dispose();
			}
		}

		public IEnumerable<ILSequence> GetAll()
		{
			return AllSequences;
		}

		public ILSequence[] GetStorySequences()
		{
			return _storySequences;
		}

		public ILSequence[] GetReplaySequences()
		{
			return _replaySequences;
		}
	}
}
