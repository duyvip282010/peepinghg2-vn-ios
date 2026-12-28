using System;

namespace LuXuan.DialogueSystem
{
	public interface IDialogueTimelineMediator
	{
		void SetDialogueUIType(DialogueUiType uiType);

		void ShowDialogueUI(bool checkIfHid, bool instant);

		void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null);

		void StartDialogue(string dialogueId, Action onEnd = null);

		void StopDialogue(string dialogueId, bool instantHideUI, Action onUiHidden = null);

		void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams);

		void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish);
	}
}
