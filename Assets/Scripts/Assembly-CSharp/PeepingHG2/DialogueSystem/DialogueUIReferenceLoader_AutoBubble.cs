namespace PeepingHG2.DialogueSystem
{
	public class DialogueUIReferenceLoader_AutoBubble
	{
		private readonly IDialogueUIReferenceRepository_AutoBubble _repository;

		private readonly IDialogueUIReferenceProvider_AutoBubble _provider;

		public DialogueUIReferenceLoader_AutoBubble(IDialogueUIReferenceRepository_AutoBubble repository, IDialogueUIReferenceProvider_AutoBubble provider)
		{
			_repository = repository;
			_provider = provider;
			Load();
		}

		public void Load()
		{
			_repository.AddRange(_provider.GetAll());
		}
	}
}
