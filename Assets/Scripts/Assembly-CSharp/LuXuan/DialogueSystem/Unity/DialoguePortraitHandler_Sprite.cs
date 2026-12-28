using System;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	[AddTypeMenu("Sprite", 0)]
	public class DialoguePortraitHandler_Sprite : IDialoguePortraitHandler
	{
		[SerializeField]
		private DialoguePortraitType _portraitType;

		[SerializeField]
		private GameObject _imageRoot;

		[SerializeField]
		private Image _spriteImage;

		private Sprite _oriSprite;

		public DialoguePortraitType PortraitType => _portraitType;

		public void Initialize()
		{
			_oriSprite = _spriteImage.sprite;
			Activate(active: false);
		}

		public void Reset()
		{
			_spriteImage.sprite = _oriSprite;
		}

		public void Activate(bool active)
		{
			if (_imageRoot.activeSelf != active)
			{
				_imageRoot.SetActive(active);
			}
		}

		public void Attach(DialogueActorId actor, IDialoguePortraitLoader loader, DialoguePortraitId id, string assetPath, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			_spriteImage.sprite = _oriSprite;
			loader.LoadPortraitCallback(id, assetPath, (IDialoguePortrait portrait) =>
			{
				if (portrait is DialoguePortrait_Sprite dialoguePortrait_Sprite)
				{
					DialoguePortraitEmotionId id2 = null;
					if (emotionIds != null)
					{
						id2 = ((emotionIds.Length != 0) ? emotionIds[0] : null);
					}
					_spriteImage.sprite = dialoguePortrait_Sprite.Portrait.GetSprite(skinId, id2);
				}
			});
		}
	}
}
