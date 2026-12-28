namespace LuXuan.DialogueSystem
{
	public interface IDialoguePortraitParamsUpdater
	{
		DialoguePortraitParams UpdateParams(DialogueActorId actorId, DialoguePortraitParams newParams);

		void ResetAllParams();

		void ResetAllEmotionIds();
	}
}
