namespace LuXuan.DialogueSystem
{
	public interface IDialogueActorSettings
	{
		DialogueActorId Actor { get; }

		DialogueStringParams GetNameStringParams();

		DialoguePortraitSettings GetPortraitSettings(DialoguePortraitId id);
	}
}
