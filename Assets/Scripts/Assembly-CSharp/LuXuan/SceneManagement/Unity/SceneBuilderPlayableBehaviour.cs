using System;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace LuXuan.SceneManagement.Unity
{
	[Serializable]
	public class SceneBuilderPlayableBehaviour : LPausablePlayableBehaviour
	{
		public string SceneName;

		public bool PlayLeaveTransition = true;

		public bool PlayEnterTransition = true;

		private ISceneBuilderTimelineMediator _mediator;

		internal void SetMediator(ISceneBuilderTimelineMediator mediator)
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
				_mediator.LoadAndBuildAsync(SceneName, PlayLeaveTransition, PlayEnterTransition);
				_mediator.AfterLoadAndBuild += AfterLoadAndBuild;
			}
		}

		private void AfterLoadAndBuild(string sceneName)
		{
			if (IsPlayable())
			{
				_mediator.AfterLoadAndBuild -= AfterLoadAndBuild;
				ResumeRootPlayable();
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator.AfterLoadAndBuild -= AfterLoadAndBuild;
				_mediator = null;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[SceneBuilderPlayableBehaviour.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
