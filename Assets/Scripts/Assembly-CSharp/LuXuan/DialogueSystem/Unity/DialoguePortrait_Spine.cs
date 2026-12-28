namespace LuXuan.DialogueSystem.Unity
{
	public class DialoguePortrait_Spine : IDialoguePortrait
	{
		private readonly DialoguePortraitId _portraitId;

		private readonly DialogueMaterials _portrait;

		public DialoguePortraitId PortraitId => _portraitId;

		public DialogueMaterials Portrait => _portrait;

		public DialoguePortrait_Spine(DialoguePortraitId portraitId, DialogueMaterials portrait)
		{
			_portraitId = portraitId;
			_portrait = portrait;
		}
	}
}
