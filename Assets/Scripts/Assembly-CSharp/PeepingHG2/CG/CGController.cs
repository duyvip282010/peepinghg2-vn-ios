using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Sequence;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CGController : MonoBehaviour, ICGController, IDisposable
	{
		[SerializeField]
		private CGLifetimeScope _cgLifetimeScope;

		private readonly Dictionary<CGMode, ILSequencePlayer> _sequencePlayerDict = new Dictionary<CGMode, ILSequencePlayer>();

		private bool _isDestroyed;

		private bool _isDisposed;

		public bool IsPlaying { get; private set; }

		public event Action<CGMode> OnStart;

		public event Action<CGMode> OnFinish;

		public event Action OnStop;

		public event Action OnPause;

		public event Action OnResume;

		private void OnDestroy()
		{
			_isDestroyed = true;
			if (!_isDisposed)
			{
				Dispose();
			}
		}

		public void Dispose()
		{
			_isDisposed = true;
			foreach (ILSequencePlayer value in _sequencePlayerDict.Values)
			{
				value.Dispose();
			}
			if (!_isDestroyed)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public void BuildLiftimeScope()
		{
			_cgLifetimeScope.Build();
		}

		public void AddSequences(CGMode cgMode, params ILSequence[] sequences)
		{
			if (!_sequencePlayerDict.ContainsKey(cgMode))
			{
				_sequencePlayerDict.Add(cgMode, new LSequencePlayer());
			}
			foreach (ILSequence sequence in sequences)
			{
				if (!_sequencePlayerDict[cgMode].Contains(sequence))
				{
					_sequencePlayerDict[cgMode].Add(sequence);
				}
			}
		}

		public void RemoveSequences(CGMode cgMode, ILSequence sequence)
		{
			if (_sequencePlayerDict.ContainsKey(cgMode))
			{
				_sequencePlayerDict[cgMode].Remove(sequence);
			}
		}

		public async UniTask PlayAsync(CGMode cgMode, CancellationToken cancellationToken = default(CancellationToken))
		{
			IsPlaying = true;
			OnStart?.Invoke(cgMode);
			ILSequencePlayer sequencePlayer = _sequencePlayerDict[cgMode];
			if (!sequencePlayer.IsEmpty)
			{
				sequencePlayer.Play();
				await UniTask.WaitUntil(() => !sequencePlayer.IsPlaying, PlayerLoopTiming.Update, cancellationToken);
			}
			IsPlaying = false;
			OnFinish?.Invoke(cgMode);
		}

		public void Stop(CGMode cgMode)
		{
			IsPlaying = false;
			_sequencePlayerDict[cgMode].Stop();
			OnStop?.Invoke();
		}

		public void Pause(CGMode cgMode)
		{
			_sequencePlayerDict[cgMode].Pause();
			OnPause?.Invoke();
		}

		public void Resume(CGMode cgMode)
		{
			_sequencePlayerDict[cgMode].Resume();
			OnResume?.Invoke();
		}
	}
}
