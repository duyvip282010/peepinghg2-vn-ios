using System;
using LuXuan.Localization;
using LuXuan.UI;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public interface IDialogueUI_SinglePortrait
	{
		bool IsShowing { get; }

		void Initialize(IUILayerManager uILayerManager);

		void RegisterSubUI(DialogueCanvasUI_SinglePortrait subUI);

		void UnregisterSubUI(DialogueCanvasUI_SinglePortrait subUI);

		void SetUIType(DialogueUiType uiType);

		void Show(DialogueUiType uiType, bool checkIfHid, bool instant);

		void Hide(bool checkIfShowed, bool instant, Action onFinish = null);

		void SetPortrait(DialogueActorId actorId, DialoguePortraitParams pParams, IDialoguePortraitLoader loader);

		void ShowDialogueLine(DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish);

		void SetDialogueLineAdvanceLocked(bool isLocked);

		void ShowDialogueOptions(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected);
	}
}
