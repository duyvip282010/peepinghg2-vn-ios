using System;
using LuXuan.Unity.Timeline;
using NodeCanvas.DialogueTrees;
using UnityEngine.Playables;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class StartDialogueTreePlayableBehaviour : LPausablePlayableBehaviour
	{
		public string DialogueId;

		public DialogueTree DialogueTree;

		private IDialogueTimelineMediator _mediator;

		public void SetMediator(IDialogueTimelineMediator mediator)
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
				string dialogueId = ((DialogueTree != null) ? DialogueTree.name : DialogueId);
				_mediator.StartDialogue(dialogueId, OnDialogueEnd);
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator = null;
			}
		}

		private void OnDialogueEnd()
		{
			if (IsPlayable())
			{
				ResumeRootPlayable();
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				PPLog.Error("[StartDialogueTreePlayableBehaviour] Mediator 為空，請檢查對話控制器是否掛載。");
				throw new NullReferenceException("[StartDialogueTreePlayableBehaviour.IsPlayable] \ufffd\ufffd\ufffd]\ufffdm Mediator\ufffdA\ufffd\ufffd\ufffdˬd\ufffdO\ufffd_\ufffd\ufffd\ufffdb PlayableDirector \ufffd\ufffd\ufffd\ufffd\ufffd\ufffdW\ufffd]\ufffdm\ufffdC");
			}
			return true;
		}
	}
}
