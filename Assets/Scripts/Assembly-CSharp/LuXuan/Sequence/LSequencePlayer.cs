using System;
using System.Collections.Generic;
using R3;

namespace LuXuan.Sequence
{
	public class LSequencePlayer : ILSequencePlayer, IDisposable
	{
		private readonly List<ILSequence> _currentSequences = new List<ILSequence>();

		private IDisposable _updatePlayingDisposable;

		public bool IsPlaying { get; private set; }

		public bool IsEmpty => _currentSequences.Count <= 0;

		public ILSequence CurrentPlayingSequence { get; private set; }

		public event Action OnStart;

		public event Action OnEnd;

		public event Action OnStop;

		public event Action OnPause;

		public event Action OnResume;

		public LSequencePlayer()
		{
			_updatePlayingDisposable = Observable.EveryUpdate().Subscribe((Unit _) =>
			{
				UpdatePlaying();
			});
		}

		public void Dispose()
		{
			_updatePlayingDisposable?.Dispose();
		}

		public void UpdatePlaying()
		{
			if (IsPlaying && CurrentPlayingSequence != null)
			{
				CurrentPlayingSequence.OnPlaying();
				if (!CurrentPlayingSequence.IsPlaying)
				{
					PlayNextSequence();
				}
			}
		}

		public void Add(ILSequence sequence)
		{
			if (sequence != null && !_currentSequences.Contains(sequence))
			{
				_currentSequences.Add(sequence);
			}
		}

		public void Add(IEnumerable<ILSequence> sequences)
		{
			if (sequences == null)
			{
				return;
			}
			foreach (ILSequence sequence in sequences)
			{
				Add(sequence);
			}
		}

		public void Remove(ILSequence sequence)
		{
			if (sequence != null && _currentSequences.Contains(sequence))
			{
				_currentSequences.Remove(sequence);
			}
		}

		public bool Contains(ILSequence sequence)
		{
			return _currentSequences.Contains(sequence);
		}

		public void Play()
		{
			if (_currentSequences.Count <= 0)
			{
				PPLog.Warning("[LSequencePlayer.Play] 沒有序列可以播放。");
				return;
			}
			OnStart?.Invoke();
			IsPlaying = true;
			PlayNextSequence();
		}

		private void PlayNextSequence()
		{
			if (_currentSequences.Count > 0)
			{
				CurrentPlayingSequence = _currentSequences[0];
				_currentSequences.RemoveAt(0);
				CurrentPlayingSequence.StartPlaying();
			}
			else
			{
				End();
			}
		}

		private void End()
		{
			IsPlaying = false;
			CurrentPlayingSequence = null;
			OnEnd?.Invoke();
		}

		public void Stop()
		{
			if (IsPlaying)
			{
				IsPlaying = false;
				CurrentPlayingSequence.Stop();
				CurrentPlayingSequence = null;
				_currentSequences.Clear();
				OnStop?.Invoke();
			}
		}

		public void Pause()
		{
			CurrentPlayingSequence?.OnPause();
			OnPause?.Invoke();
		}

		public void Resume()
		{
			CurrentPlayingSequence?.OnResume();
			OnResume?.Invoke();
		}

		public override string ToString()
		{
			return $"IsPlaying: {IsPlaying}, IsEmpty: {IsEmpty}, \n{GetCurrentQueuesString()}";
		}

		public string GetCurrentQueuesString()
		{
			string text = "Current Queues: ";
			if (_currentSequences == null)
			{
				return text + "null";
			}
			text += $"Count = {_currentSequences.Count}, ";
			ILSequence[] array = _currentSequences.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				text = text + array[i].GetType().Name + ", ";
			}
			return text + "Current Playing Sequence: " + CurrentPlayingSequence?.GetType().Name;
		}
	}
}
