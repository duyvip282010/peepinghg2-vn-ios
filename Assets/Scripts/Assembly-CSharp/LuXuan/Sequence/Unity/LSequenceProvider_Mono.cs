using System;
using System.Collections.Generic;
using LuXuan.Checker;
using UnityEngine;
using VContainer;

namespace LuXuan.Sequence.Unity
{
	public class LSequenceProvider_Mono : MonoBehaviour, ILSequenceProvider, IDisposable
	{
		[Serializable]
		public class ConditionalSequence
		{
			[SerializeField]
			private UniversalChecker_Mono _condition;

			[SerializeField]
			private LSequence_Mono _sequence;

			public bool TryGetSequenceIfConditionMet(out ILSequence sequence)
			{
				if (_condition.Check())
				{
					sequence = _sequence;
					return true;
				}
				sequence = null;
				return false;
			}
		}

		[SerializeField]
		private LSequence_Mono[] _sequences;

		[SerializeField]
		private ConditionalSequence[] _startupSequences;

		[Inject]
		public void InjectAllSequences(IObjectResolver container)
		{
			LSequence_Mono[] sequences = _sequences;
			foreach (LSequence_Mono instance in sequences)
			{
				container.Inject(instance);
			}
		}

		public void Dispose()
		{
			LSequence_Mono[] sequences = _sequences;
			for (int i = 0; i < sequences.Length; i++)
			{
				sequences[i].Dispose();
			}
		}

		public IEnumerable<ILSequence> GetAll()
		{
			return _sequences;
		}

		public IEnumerable<string> GetStartupSequenceIds()
		{
			if (_startupSequences == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			ConditionalSequence[] startupSequences = _startupSequences;
			for (int i = 0; i < startupSequences.Length; i++)
			{
				if (startupSequences[i].TryGetSequenceIfConditionMet(out var sequence))
				{
					list.Add(sequence.Id);
				}
			}
			return list;
		}
	}
}
