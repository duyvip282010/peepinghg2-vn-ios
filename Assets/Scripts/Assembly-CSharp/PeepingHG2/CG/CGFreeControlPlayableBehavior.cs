using System;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGFreeControlPlayableBehavior : LPausablePlayableBehaviour
	{
		private ICGFreeControlTimelineMediator _mediator;

		internal void SetMediator(ICGFreeControlTimelineMediator mediator)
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
				_mediator.StartFreeControl();
				_mediator.OnFreeControlStop += OnFreeControlStop;
			}
		}

		public void OnFreeControlStop()
		{
			if (IsPlayable())
			{
				_mediator.OnFreeControlStop -= OnFreeControlStop;
				ResumeRootPlayable();
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator.OnFreeControlStop -= OnFreeControlStop;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[CGFreeControlPlayableBehavior.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
