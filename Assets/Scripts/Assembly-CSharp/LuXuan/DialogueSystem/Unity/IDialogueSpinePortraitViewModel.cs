namespace LuXuan.DialogueSystem.Unity
{
	public interface IDialogueSpinePortraitViewModel
	{
		DialoguePortraitId Id { get; }

		void Initialize();

		void Activate(bool active);

		void SetMaterials(DialogueMaterials dMaterials);

		void ResetMaterial();

		void SetSkin(DialoguePortraitSkinId skinId);

		void ResetSkin();

		void SetEmotions(params DialoguePortraitEmotionId[] emotionIds);

		void ResetEmotions();
	}
}
