using System;

namespace LuXuan.DialogueSystem
{
	public interface IStartDialogueOptionUseCase
	{
		event Action<DialogueOptions, Action<int>> OnDialogueOptionsStart;

		void StartDialogueOptions(DialogueOptionParams optionParams, Action<int> onOptionSelected);
	}
}
