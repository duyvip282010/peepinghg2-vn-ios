using System;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Serializable]
	public class DialogueNodePortraitParams
	{
		public DialoguePortraitId Id;

		public DialoguePortraitDisplayType DisplayType;

		public DialoguePortraitSkinId SkinId;

		public DialoguePortraitEmotionId[] EmotionIds;

		public DialogueNodePortraitParams()
		{
			Id = new DialoguePortraitId();
			DisplayType = new DialoguePortraitDisplayType();
			SkinId = new DialoguePortraitSkinId();
			EmotionIds = Array.Empty<DialoguePortraitEmotionId>();
		}

		public DialogueNodePortraitParams(DialoguePortraitId id, DialoguePortraitDisplayType displayType, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			Id = id;
			DisplayType = displayType;
			SkinId = skinId;
			EmotionIds = emotionIds;
		}

		public bool IsSameValue(DialogueNodePortraitParams other)
		{
			if (other == null)
			{
				return false;
			}
			if (Id != other.Id)
			{
				return false;
			}
			if (DisplayType != other.DisplayType)
			{
				return false;
			}
			if (SkinId != other.SkinId)
			{
				return false;
			}
			if (EmotionIds.Length != other.EmotionIds.Length)
			{
				return false;
			}
			for (int i = 0; i < EmotionIds.Length; i++)
			{
				if (EmotionIds[i] != other.EmotionIds[i])
				{
					return false;
				}
			}
			return true;
		}

		public DialogueNodePortraitParams Clone()
		{
			return new DialogueNodePortraitParams(Id, DisplayType, SkinId, EmotionIds);
		}
	}
}
