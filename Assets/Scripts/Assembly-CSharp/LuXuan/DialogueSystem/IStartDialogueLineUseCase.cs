using System;

namespace LuXuan.DialogueSystem
{
	public interface IStartDialogueLineUseCase
	{
		event Action<DialogueActor, DialogueString, Action> OnDialogueLineStart;

		void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish);
	}
}
