using System;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGOneMoreTimePlayableBehavior : LPausablePlayableBehaviour
	{
		private ICGOneMoreTimeTimelineMediator _mediator;

		internal void SetMediator(ICGOneMoreTimeTimelineMediator mediator)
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
				_mediator.StartWaitingOneMoreTime();
				_mediator.OnOneMoreTime += OnOneMoreTime;
			}
		}

		public void OnOneMoreTime()
		{
			if (IsPlayable())
			{
				_mediator.OnOneMoreTime -= OnOneMoreTime;
				ResumeRootPlayable();
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator.OnOneMoreTime -= OnOneMoreTime;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[CGOneMoreTimePlayableBehavior.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
