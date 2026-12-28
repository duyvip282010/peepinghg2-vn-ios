using System;
using LuXuan.Localization;

namespace LuXuan.DialogueSystem.Unity
{
	public interface IDialogueSubtitleUI
	{
		bool IsShowing { get; }

		bool IsShowed { get; }

		bool IsSkippable { get; }

		bool IsAdvanceLocked { get; }

		void SetAdvanceLocked(bool isLocked);

		void ResetSubtitle();

		void Show(DialogueString actorName, ILocalizationService localizationService, DialogueString subtitle, Action onFinish);

		void Hide();

		void SkipShowing();

		void AdvanceDialogue();

		void SetAdvanceTip(bool isShow);
	}
}
