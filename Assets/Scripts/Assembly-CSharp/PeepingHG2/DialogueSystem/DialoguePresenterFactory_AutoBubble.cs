using LuXuan.Localization;

namespace PeepingHG2.DialogueSystem
{
	public class DialoguePresenterFactory_AutoBubble
	{
		private readonly ILocalizationService _localizationService;

		private readonly IDialogueUIPool_AutoBubble _dialogueUIPool;

		private readonly IDialogueUIReferenceRepository_AutoBubble _dialogueUIReferenceRepository;

		public DialoguePresenterFactory_AutoBubble(ILocalizationService localizationService, IDialogueUIPool_AutoBubble dialogueUI, IDialogueUIReferenceRepository_AutoBubble dialogueUIReferenceRepository)
		{
			_localizationService = localizationService;
			_dialogueUIPool = dialogueUI;
			_dialogueUIReferenceRepository = dialogueUIReferenceRepository;
		}

		public DialoguePresenter_AutoBubble Create()
		{
			return new DialoguePresenter_AutoBubble(_localizationService, _dialogueUIPool, _dialogueUIReferenceRepository);
		}
	}
}
