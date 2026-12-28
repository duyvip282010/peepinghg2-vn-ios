using System;
using LuXuan.Localization;

namespace LuXuan.DialogueSystem.Unity
{
	public interface IDialogueOptionUI
	{
		bool IsShowing { get; }

		bool IsShowed { get; }

		void ResetOptions();

		void Show(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected);

		void Hide();

		void FocusOption(int index);
	}
}
