using System;
using System.Collections.Generic;

namespace LuXuan.Sequence
{
	public sealed class LSequenceService : ILSequenceService, IDisposable
	{
		private readonly Dictionary<string, ILSequence> _sceneSequenceDict = new Dictionary<string, ILSequence>();

		private readonly ILSequencePlayer _sequencePlayer;

		public LSequenceService()
		{
			_sequencePlayer = new LSequencePlayer();
		}

		public void Dispose()
		{
			_sequencePlayer.Dispose();
		}

		public void AddSequence(IEnumerable<ILSequence> sequences)
		{
			if (sequences == null)
			{
				return;
			}
			foreach (ILSequence sequence in sequences)
			{
				if (!_sceneSequenceDict.ContainsKey(sequence.Id))
				{
					_sceneSequenceDict.Add(sequence.Id, sequence);
				}
			}
		}

		public void RemoveSequence(ILSequence sequence)
		{
			if (_sceneSequenceDict.ContainsKey(sequence.Id))
			{
				_sceneSequenceDict.Remove(sequence.Id);
			}
		}

		public void RemoveSequence(IEnumerable<ILSequence> sequences)
		{
			if (sequences == null)
			{
				return;
			}
			foreach (ILSequence sequence in sequences)
			{
				if (_sceneSequenceDict.ContainsKey(sequence.Id))
				{
					_sceneSequenceDict.Remove(sequence.Id);
				}
			}
		}

		public void PlaySequence(string sequenceId)
		{
			if (!string.IsNullOrEmpty(sequenceId))
			{
				if (!_sceneSequenceDict.TryGetValue(sequenceId, out var value))
				{
					throw new KeyNotFoundException("[LSequenceService.PlaySequence] 在字典中找不到 SequenceId: " + sequenceId + "，無法播放序列。");
				}
				_sequencePlayer.Add(value);
				if (!_sequencePlayer.IsEmpty)
				{
					_sequencePlayer.Play();
				}
			}
		}

		public void PlaySequence(IEnumerable<string> sequenceIds)
		{
			if (sequenceIds == null)
			{
				return;
			}
			foreach (string sequenceId in sequenceIds)
			{
				if (!string.IsNullOrEmpty(sequenceId))
				{
					if (!_sceneSequenceDict.TryGetValue(sequenceId, out var value))
					{
						throw new KeyNotFoundException("[LSequenceService.PlaySequence] 在字典中找不到 SequenceId: " + sequenceId + "，無法播放序列。");
					}
					_sequencePlayer.Add(value);
				}
			}
			if (!_sequencePlayer.IsEmpty)
			{
				_sequencePlayer.Play();
			}
		}

		public void StopAllSequences()
		{
			_sequencePlayer.Stop();
		}
	}
}
