using System;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueController_AutoBubble : IDisposable
	{
		void ShowDialogueUI(DialogueUiType uiType, bool checkIfHid, bool instant);

		void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null);

		bool IsDialogueRunning();

		void StartDialogue(string dialogueId, Action onEnd);

		void StopDialogue(string dialogueId, bool instantHideUI, Action onUiHidden = null);

		void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish);
	}
}
