namespace LuXuan.DialogueSystem.Unity
{
	public interface IDialoguePortraitHandler
	{
		DialoguePortraitType PortraitType { get; }

		void Initialize();

		void Reset();

		void Activate(bool active);

		void Attach(DialogueActorId actor, IDialoguePortraitLoader loader, DialoguePortraitId id, string assetPath, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds);
	}
}
