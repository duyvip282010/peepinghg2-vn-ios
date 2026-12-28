using System;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	[AddTypeMenu("Spine", 0)]
	public class DialoguePortraitHandler_Spine : IDialoguePortraitHandler
	{
		[SerializeField]
		private DialoguePortraitType _portraitType;

		[SerializeField]
		private GameObject _imageRoot;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private DialogueSpinePortraitViewMono[] _spinePortraitViews;

		private DialogueActorId _currrentActor;

		public DialoguePortraitType PortraitType => _portraitType;

		public void Initialize()
		{
			Activate(active: false);
		}

		public void Reset()
		{
			DialogueSpinePortraitViewMono[] spinePortraitViews = _spinePortraitViews;
			for (int i = 0; i < spinePortraitViews.Length; i++)
			{
				spinePortraitViews[i].ResetAllModels();
			}
			_currrentActor = null;
		}

		public void Activate(bool active)
		{
			if (_camera.enabled != active)
			{
				_camera.enabled = active;
			}
			if (_imageRoot.activeSelf != active)
			{
				_imageRoot.SetActive(active);
			}
			if (!active)
			{
				DialogueSpinePortraitViewMono[] spinePortraitViews = _spinePortraitViews;
				for (int i = 0; i < spinePortraitViews.Length; i++)
				{
					spinePortraitViews[i].DeativateAllModels();
				}
			}
		}

		public void Attach(DialogueActorId actor, IDialoguePortraitLoader loader, DialoguePortraitId id, string assetPath, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			_currrentActor = actor;
			DialogueSpinePortraitViewMono[] spinePortraitViews = _spinePortraitViews;
			foreach (DialogueSpinePortraitViewMono view in spinePortraitViews)
			{
				if (view.Actor == actor)
				{
					loader.LoadPortraitCallback(id, assetPath, (IDialoguePortrait portrait) =>
					{
						if (portrait is DialoguePortrait_Spine portrait2 && _currrentActor == actor)
						{
							view.ActivateModel(id);
							view.SetModel(id, portrait2, skinId, emotionIds);
						}
					});
				}
				else
				{
					view.DeativateAllModels();
				}
			}
		}
	}
}
