using System;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[CreateAssetMenu(fileName = "DialogueSprites", menuName = "LuXuan/Dialogue/DialogueSprites")]
	public class DialogueSprites : ScriptableObject
	{
		[Serializable]
		public struct Settings
		{
			[Serializable]
			public struct Emotion
			{
				public DialoguePortraitEmotionId Id;

				public Sprite Sprite;
			}

			public DialoguePortraitSkinId SkinId;

			public Emotion[] Emotions;

			public readonly Sprite GetSprite(DialoguePortraitEmotionId id)
			{
				for (int i = 0; i < Emotions.Length; i++)
				{
					if (Emotions[i].Id == id)
					{
						return Emotions[i].Sprite;
					}
				}
				if (Emotions.Length != 0)
				{
					return Emotions[0].Sprite;
				}
				throw new Exception($"[DialogueSprites.Settings.GetSprite] 找不到名為 {id} 的表情，且作為 Fallback 用的第一個表情也不存在。");
			}
		}

		[SerializeField]
		private Settings[] _sprites;

		public Sprite GetSprite(DialoguePortraitSkinId skinId, DialoguePortraitEmotionId id)
		{
			for (int i = 0; i < _sprites.Length; i++)
			{
				if (_sprites[i].SkinId == skinId)
				{
					return _sprites[i].GetSprite(id);
				}
			}
			if (_sprites.Length != 0)
			{
				return _sprites[0].GetSprite(id);
			}
			throw new Exception($"[DialogueSprites.GetSprite] 找不到名為 {skinId} 的造型，且作為 Fallback 用的第一個造型也不存在。");
		}
	}
}
