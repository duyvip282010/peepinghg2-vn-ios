using System;
using LuXuan.SceneManagement;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace PeepingHG2.CG
{
	[Serializable]
	public class PlayCGPlayableBehavior : LPausablePlayableBehaviour
	{
		public CGMode CGMode;

		public string CGId;

		public CGTransitionParams TransitionParams;

		private ICGTimelineMediator _mediator;

		internal void SetMediator(ICGTimelineMediator mediator)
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
				_mediator.PlayCG(SceneType.Gameplay, CGMode, CGId, TransitionParams);
				_mediator.OnFinish += OnCGFinish;
				_mediator.OnStop += OnCGStop;
			}
		}

		private void OnCGFinish(CGMode cgMode, string cgId)
		{
			if (IsPlayable())
			{
				_mediator.OnFinish -= OnCGFinish;
				ResumeRootPlayable();
			}
		}

		private void OnCGStop(CGMode cgMode, string cgId)
		{
			if (IsPlayable())
			{
				_mediator.OnStop -= OnCGStop;
				ResumeRootPlayable();
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator.OnFinish -= OnCGFinish;
				_mediator.OnStop -= OnCGStop;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[PlayCGPlayableBehavior.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
