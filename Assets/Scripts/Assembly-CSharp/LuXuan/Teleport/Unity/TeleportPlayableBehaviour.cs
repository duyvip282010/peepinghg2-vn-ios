using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace LuXuan.Teleport.Unity
{
	[Serializable]
	public class TeleportPlayableBehaviour : LPausablePlayableBehaviour
	{
		public string SceneName;

		public string TeleportPointId;

		public bool PlayLeaveTransition = true;

		public bool PlayEnterTransition = true;

		public string TimelineIdAfterTeleport;

		private ITeleportTimelineMediator _mediator;

		private ITimelineManagerTrackMediator _timelineMediator;

		private CancellationTokenSource _playCts;

		internal void SetMediator(ITeleportTimelineMediator mediator, ITimelineManagerTrackMediator timelineMediator)
		{
			_mediator = mediator;
			_timelineMediator = timelineMediator;
		}

		protected override bool IsPausable()
		{
			return IsPlayable();
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				_mediator.Teleport(SceneName, TeleportPointId, PlayLeaveTransition, PlayEnterTransition);
				_mediator.AfterTeleporting += OnAfterTeleporting;
			}
		}

		private void OnAfterTeleporting()
		{
			if (IsPlayable())
			{
				_mediator.AfterTeleporting -= OnAfterTeleporting;
				if (!string.IsNullOrEmpty(TimelineIdAfterTeleport))
				{
					OnBehaviourPlayInternal().Forget();
				}
				else
				{
					ResumeRootPlayable();
				}
			}
		}

		private async UniTaskVoid OnBehaviourPlayInternal()
		{
			ITimelineController timelineController = _timelineMediator.Play(TimelineIdAfterTeleport);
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
				_mediator.AfterTeleporting -= OnAfterTeleporting;
				_mediator = null;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[TeleportPlayableBehaviour.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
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
