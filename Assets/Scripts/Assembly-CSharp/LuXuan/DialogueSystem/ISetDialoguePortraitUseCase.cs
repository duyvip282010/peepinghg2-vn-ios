using System;

namespace LuXuan.DialogueSystem
{
	public interface ISetDialoguePortraitUseCase
	{
		event Action<DialogueActorId, DialoguePortraitParams> OnSetDialoguePortrait;

		void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams);
	}
}
