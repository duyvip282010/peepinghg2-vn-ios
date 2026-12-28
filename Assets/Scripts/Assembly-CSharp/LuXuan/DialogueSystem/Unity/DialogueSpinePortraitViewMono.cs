using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public class DialogueSpinePortraitViewMono : MonoBehaviour
	{
		[SerializeField]
		private DialogueActorId _actor;

		[SerializeReference]
		[SubclassSelector]
		private IDialogueSpinePortraitViewModel[] _models;

		public DialogueActorId Actor => _actor;

		private void Awake()
		{
			IDialogueSpinePortraitViewModel[] models = _models;
			for (int i = 0; i < models.Length; i++)
			{
				models[i].Initialize();
			}
		}

		public void SetModel(DialoguePortraitId id, DialoguePortrait_Spine portrait, DialoguePortraitSkinId skinId, params DialoguePortraitEmotionId[] emotionIds)
		{
			IDialogueSpinePortraitViewModel[] models = _models;
			foreach (IDialogueSpinePortraitViewModel dialogueSpinePortraitViewModel in models)
			{
				if (dialogueSpinePortraitViewModel.Id == id)
				{
					dialogueSpinePortraitViewModel.SetMaterials(portrait.Portrait);
					dialogueSpinePortraitViewModel.SetSkin(skinId);
					dialogueSpinePortraitViewModel.SetEmotions(emotionIds);
				}
			}
		}

		public void ResetAllModels()
		{
			IDialogueSpinePortraitViewModel[] models = _models;
			foreach (IDialogueSpinePortraitViewModel obj in models)
			{
				obj.ResetMaterial();
				obj.ResetSkin();
				obj.ResetEmotions();
				obj.Activate(active: false);
			}
		}

		public void ActivateModel(DialoguePortraitId id)
		{
			IDialogueSpinePortraitViewModel[] models = _models;
			foreach (IDialogueSpinePortraitViewModel obj in models)
			{
				obj.Activate(obj.Id == id);
			}
		}

		public void DeativateAllModels()
		{
			IDialogueSpinePortraitViewModel[] models = _models;
			foreach (IDialogueSpinePortraitViewModel obj in models)
			{
				obj.ResetEmotions();
				obj.Activate(active: false);
			}
		}
	}
}
