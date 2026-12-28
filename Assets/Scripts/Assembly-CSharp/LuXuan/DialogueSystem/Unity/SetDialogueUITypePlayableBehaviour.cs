using System;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class SetDialogueUITypePlayableBehaviour : LPlayableBehaviour
	{
		public DialogueUiType UIType;

		private IDialogueTimelineMediator _mediator;

		public void SetMediator(IDialogueTimelineMediator mediator)
		{
			_mediator = mediator;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				_mediator.SetDialogueUIType(UIType);
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator = null;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[SetDialogueUITypePlayableBehaviour.IsPlayable] 未設置 DialogueTimelineMediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
