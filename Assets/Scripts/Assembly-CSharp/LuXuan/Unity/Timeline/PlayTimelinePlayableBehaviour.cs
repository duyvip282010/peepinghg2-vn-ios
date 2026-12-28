using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Playables;

namespace LuXuan.Unity.Timeline
{
	[Serializable]
	public class PlayTimelinePlayableBehaviour : LPausablePlayableBehaviour
	{
		public string TimelineId;

		private ITimelineManagerTrackMediator _mediator;

		private CancellationTokenSource _playCts;

		internal void SetMediator(ITimelineManagerTrackMediator mediator)
		{
			_mediator = mediator;
		}

		protected override bool IsPausable()
		{
			return IsPlayable();
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				OnBehaviourPlayInternal().Forget();
			}
		}

		private async UniTaskVoid OnBehaviourPlayInternal()
		{
			ITimelineController timelineController = _mediator.Play(TimelineId);
			if (_playCts != null)
			{
				_playCts.Cancel();
				_playCts.Dispose();
			}
			_playCts = new CancellationTokenSource();
			await UniTask.WaitUntil(() => !timelineController.IsPlaying, PlayerLoopTiming.Update, _playCts.Token);
			OnTimelineFinish();
			_playCts.Dispose();
			_playCts = null;
		}

		private void OnTimelineFinish()
		{
			if (IsPlayable())
			{
				ResumeRootPlayable();
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				DisposeCts();
				_mediator = null;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[PlayTimelinePlayableBehaviour.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}

		private void DisposeCts()
		{
			if (_playCts != null)
			{
				_playCts.Cancel();
				_playCts.Dispose();
				_playCts = null;
			}
		}
	}
}
