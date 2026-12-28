using System;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using LuXuan.UI;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueUI_AutoBubble
	{
		void Initialize(IUILayerManager uILayerManager);

		void Activate(bool active);

		void SetUIType(DialogueUiType uiType);

		void Show(DialogueUiType uiType, bool checkIfHid, bool instant);

		void Hide(bool checkIfShowed, bool instant, Action onFinish = null);

		void ShowDialogueLine(IDialogueUIReference_AutoBubble uiReference, DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish);
	}
}
