using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace LuXuan.DialogueSystem
{
	public interface IDialogueNodeEditorMediator : IDisposable
	{
		UniTask<bool> StartDialogueAsync(string dialogueId, CancellationToken cancellationToken);

		void StopDialogue(string dialogueId);

		void SetOnSetDialogueUITypeAction(Action<DialogueUiType> action);

		void SetOnSetDialoguePortraitAction(Action<DialogueActorId, DialoguePortraitParams> action);

		void SetOnDialogueLineStartAction(Action<DialogueActorId, DialogueStringParams, Action> action);

		void SetOnDialogueOptionsStartAction(Action<DialogueOptionParams, Action<int>> action);

		void SetDialogueUIType(DialogueUiType uiType);

		void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams);

		void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish);

		void StartDialogueOptions(DialogueOptionParams optionParams, Action<int> onOptionSelected);
	}
}
