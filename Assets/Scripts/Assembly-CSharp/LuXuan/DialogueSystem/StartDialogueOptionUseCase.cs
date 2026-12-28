using System;
using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public class StartDialogueOptionUseCase : IStartDialogueOptionUseCase
	{
		private readonly IDialogueTextFormatter _textFormatter;

		public event Action<DialogueOptions, Action<int>> OnDialogueOptionsStart;

		public StartDialogueOptionUseCase(IDialogueNodeEditorMediator nodeEditorMediator, IDialogueTextFormatter textFormatter)
		{
			_textFormatter = textFormatter;
			nodeEditorMediator.SetOnDialogueOptionsStartAction(StartDialogueOptions);
		}

		public void StartDialogueOptions(DialogueOptionParams optionParams, Action<int> onOptionSelected)
		{
			DialogueOptions dialogueOptions = new DialogueOptions();
			foreach (KeyValuePair<DialogueStringParams, int> option in optionParams.Options)
			{
				dialogueOptions.AddOption(_textFormatter.Format(option.Key));
			}
			dialogueOptions.SetAvailableTime(optionParams.AvailableTime);
			OnDialogueOptionsStart?.Invoke(dialogueOptions, onOptionSelected);
		}
	}
}
