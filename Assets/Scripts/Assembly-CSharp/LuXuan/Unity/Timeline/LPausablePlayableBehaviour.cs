using UnityEngine;
using UnityEngine.Playables;

namespace LuXuan.Unity.Timeline
{
	public class LPausablePlayableBehaviour : LPlayableBehaviour
	{
		[Range(0f, 1f)]
		public float PauseNormalizedTime;

		private Playable _pausePlayable;

		private double _currentNormalizedTime;

		private bool _hasTriggeredPause;

		public bool IsPaused { get; private set; }

		public override void OnGraphStart(Playable playable)
		{
			if (_pausePlayable.Equals(default))
			{
				_pausePlayable = playable.GetGraph().GetRootPlayable(0);
			}
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (!_hasTriggeredPause && !IsPaused && IsPausable())
			{
				_currentNormalizedTime = playable.GetTime() / playable.GetDuration();
				if (_currentNormalizedTime >= (double)PauseNormalizedTime)
				{
					PauseRootPlayable();
					_hasTriggeredPause = true;
				}
			}
		}

		protected virtual bool IsPausable()
		{
			return true;
		}

		protected void PauseRootPlayable()
		{
			if (IsPausable() && !IsPaused && _pausePlayable.IsValid())
			{
				IsPaused = true;
				_pausePlayable.SetSpeed(0.0);
			}
		}

		protected void ResumeRootPlayable(bool blockPause = true)
		{
			if (blockPause)
			{
				_hasTriggeredPause = true;
			}
			if (IsPaused && _pausePlayable.IsValid())
			{
				IsPaused = false;
				_pausePlayable.SetSpeed(1.0);
			}
		}
	}
}
