using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class SetDialoguePortraitPlayableBehaviour : LPlayableBehaviour
	{
		[SerializeReference]
		[AutoNewReference]
		private DialogueTimelineActorPortraitParams[] _actorPortraits = new DialogueTimelineActorPortraitParams[1]
		{
			new DialogueTimelineActorPortraitParams()
		};

		private IDialogueTimelineMediator _mediator;

		public void SetMediator(IDialogueTimelineMediator mediator)
		{
			_mediator = mediator;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				DialogueTimelineActorPortraitParams[] actorPortraits = _actorPortraits;
				foreach (DialogueTimelineActorPortraitParams dialogueTimelineActorPortraitParams in actorPortraits)
				{
					DialogueTimelinePortraitParams portrait = dialogueTimelineActorPortraitParams.Portrait;
					DialoguePortraitParams portraitParams = new DialoguePortraitParams(portrait.Id, portrait.DisplayType, portrait.SkinId, portrait.EmotionIds);
					_mediator.SetDialoguePortrait(dialogueTimelineActorPortraitParams.Actor, portraitParams);
				}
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
				throw new NullReferenceException("[SetDialoguePortraitPlayableBehaviour.IsPlayable] 未設置 DialogueTimelineMediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
