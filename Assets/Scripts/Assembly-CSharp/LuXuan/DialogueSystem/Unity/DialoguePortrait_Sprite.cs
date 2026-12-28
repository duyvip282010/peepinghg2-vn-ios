namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortrait_Sprite : IDialoguePortrait
	{
		private readonly DialoguePortraitId _portraitId;

		private readonly DialogueSprites _portrait;

		public DialoguePortraitId PortraitId => _portraitId;

		public DialogueSprites Portrait => _portrait;

		public DialoguePortrait_Sprite(DialoguePortraitId portraitId, DialogueSprites portrait)
		{
			_portraitId = portraitId;
			_portrait = portrait;
		}
	}
}
