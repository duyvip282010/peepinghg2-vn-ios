using System;
using LuXuan.Localization;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueLineWithPortraitPlayableBehaviour : LPausablePlayableBehaviour
	{
		[SerializeReference]
		public DialogueTimelineActorPortraitParams ActorPortrait = new DialogueTimelineActorPortraitParams
		{
			Actor = new DialogueActorId(),
			Portrait = new DialogueTimelinePortraitParams(null, null, null, Array.Empty<DialoguePortraitEmotionId>())
		};

		public DialogueTimelineLineParams DialogueLine = new DialogueTimelineLineParams();

		public bool InstantHideUI;

		public bool WaitForAdvance = true;

		private IDialogueTimelineMediator _mediator;

		private Playable _rootPlayable;

		private TimelineClip _previousOverlappingClip;

		private TimelineClip _nextOverlappingClip;

		public bool IsLastLine => _nextOverlappingClip == null;

		public void SetMediator(IDialogueTimelineMediator mediator)
		{
			_mediator = mediator;
		}

		public void SetOverlappingClips(TimelineClip previousClip, TimelineClip nextClip)
		{
			_previousOverlappingClip = previousClip;
			_nextOverlappingClip = nextClip;
		}

		protected override bool IsPausable()
		{
			if (IsPlayable())
			{
				return WaitForAdvance;
			}
			return false;
		}

		public override void OnGraphStart(Playable playable)
		{
			base.OnGraphStart(playable);
			if (_rootPlayable.Equals(default))
			{
				_rootPlayable = playable.GetGraph().GetRootPlayable(0);
			}
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				DialogueActorId actor = ActorPortrait.Actor;
				DialogueTimelinePortraitParams portrait = ActorPortrait.Portrait;
				DialoguePortraitParams portraitParams = new DialoguePortraitParams(portrait.Id, portrait.DisplayType, portrait.SkinId, portrait.EmotionIds);
				_mediator.SetDialoguePortrait(actor, portraitParams);
				DialogueStringParams dialogueLineParams = new DialogueStringParams(new LocalizationKey((Guid)DialogueLine.LocalizedString.TableReference, (long)DialogueLine.LocalizedString.TableEntryReference), DialogueLine.GetArguments());
				_mediator.StartDialogueLine(actor, dialogueLineParams, WaitForAdvance ? new Action(OnDialogueLineAdvanced) : null);
			}
		}

		public override void OnBehaviourEnd(Playable playable, FrameData info)
		{
			if (IsPlayable() && IsLastLine && !WaitForAdvance)
			{
				_mediator.HideDialogueUI(checkIfShowed: false, InstantHideUI);
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator.HideDialogueUI(checkIfShowed: false, InstantHideUI);
			}
		}

		private void OnDialogueLineAdvanced()
		{
			if (!IsPlayable())
			{
				return;
			}
			if (IsLastLine)
			{
				_mediator.HideDialogueUI(checkIfShowed: false, InstantHideUI, () =>
				{
					ResumeRootPlayable();
				});
				return;
			}
			if (_rootPlayable.IsValid() && _nextOverlappingClip != null)
			{
				_rootPlayable.SetTime(_nextOverlappingClip.start);
			}
			ResumeRootPlayable();
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[DialogueLineWithPortraitPlayableBehaviour.IsPlayable] 未設置 Mediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
