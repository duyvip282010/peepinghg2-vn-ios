using System;
using LuXuan.DialogueSystem;
using LuXuan.Localization;

namespace PeepingHG2.DialogueSystem
{
	public class DialoguePresenter_AutoBubble
	{
		private readonly ILocalizationService _localizationService;

		private readonly IDialogueUIPool_AutoBubble _dialogueUIPool;

		private readonly IDialogueUIReferenceRepository_AutoBubble _dialogueUIReferenceRepository;

		private IDialogueUI_AutoBubble _currentDialogueUI;

		public DialoguePresenter_AutoBubble(ILocalizationService localizationService, IDialogueUIPool_AutoBubble dialogueUIPool, IDialogueUIReferenceRepository_AutoBubble dialogueUIReferenceRepository)
		{
			_localizationService = localizationService;
			_dialogueUIPool = dialogueUIPool;
			_dialogueUIReferenceRepository = dialogueUIReferenceRepository;
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_currentDialogueUI = GetOrCreateUI();
			_currentDialogueUI.SetUIType(uiType);
		}

		public void ShowDialogueUI(DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			_currentDialogueUI = GetOrCreateUI();
			_currentDialogueUI.Show(uiType, checkIfHid, instant);
		}

		public void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null)
		{
			if (_currentDialogueUI != null)
			{
				_currentDialogueUI.Hide(checkIfShowed, instant, OnFinish);
			}
			void OnFinish()
			{
				ReturnUI();
				onFinish?.Invoke();
			}
		}

		public void ShowDialogueLine(DialogueActor actor, DialogueString dialogueLine, Action onFinish)
		{
			_currentDialogueUI = GetOrCreateUI();
			_currentDialogueUI.ShowDialogueLine(_dialogueUIReferenceRepository[actor.Id], actor, _localizationService, dialogueLine, onFinish);
		}

		private IDialogueUI_AutoBubble GetOrCreateUI()
		{
			if (_currentDialogueUI == null)
			{
				_currentDialogueUI = _dialogueUIPool.Get();
			}
			return _currentDialogueUI;
		}

		private void ReturnUI()
		{
			if (_currentDialogueUI != null)
			{
				_dialogueUIPool.Return(_currentDialogueUI);
				_currentDialogueUI = null;
			}
		}
	}
}
