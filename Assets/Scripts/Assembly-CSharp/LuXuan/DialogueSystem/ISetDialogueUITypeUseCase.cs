using System;

namespace LuXuan.DialogueSystem
{
	public interface ISetDialogueUITypeUseCase
	{
		event Action<DialogueUiType> OnSetDialogueUIType;

		void SetDialogueUIType(DialogueUiType uiType);
	}
}
