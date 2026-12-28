using System;
using UnityEngine;
using VContainer;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialogueTimelineMediatorMono_SinglePortrait : MonoBehaviour, IDialogueTimelineMediator
	{
		private DialogueService_SinglePortrait _dialogueService;

		private DialogueUiType _currentDialogueUIType;

		[Inject]
		public void SetDialogueService(DialogueService_SinglePortrait dialogueService)
		{
			_dialogueService = dialogueService;
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_currentDialogueUIType = uiType;
			_dialogueService.SetDialogueUIType(_currentDialogueUIType);
		}

		public void ShowDialogueUI(bool checkIfHid, bool instant)
		{
			_dialogueService.ShowDialogueUI(_currentDialogueUIType, checkIfHid, instant);
		}

		public void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null)
		{
			_dialogueService.HideDialogueUI(checkIfShowed, instant, onFinish);
		}

		public void StartDialogue(string dialogueId, Action onEnd = null)
		{
			_dialogueService.StartDialogue(dialogueId);
			if (onEnd != null)
			{
				_dialogueService.OnDialogueEnd += OnDialogueEnd;
			}
			void OnDialogueEnd(string id)
			{
				if (id == dialogueId)
				{
					_dialogueService.OnDialogueEnd -= OnDialogueEnd;
					onEnd?.Invoke();
				}
			}
		}

		public void StopDialogue(string dialogueId, bool instantHideUI, Action onUiHidden = null)
		{
			_dialogueService.StopDialogue(dialogueId, instantHideUI, onUiHidden);
		}

		public void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams)
		{
			_dialogueService.SetDialoguePortrait(actorId, portraitParams);
		}

		public void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			_dialogueService.StartDialogueLine(actorId, dialogueLineParams, onFinish);
		}
	}
}
