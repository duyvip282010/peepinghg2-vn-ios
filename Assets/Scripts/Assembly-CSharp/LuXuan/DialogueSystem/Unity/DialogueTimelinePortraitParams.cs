using System;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueTimelinePortraitParams
	{
		[SerializeReference]
		public DialoguePortraitId Id;

		[SerializeReference]
		public DialoguePortraitDisplayType DisplayType;

		[SerializeReference]
		public DialoguePortraitSkinId SkinId;

		public DialoguePortraitEmotionId[] EmotionIds;

		public DialogueTimelinePortraitParams()
		{
			Id = new DialoguePortraitId();
			DisplayType = new DialoguePortraitDisplayType();
			SkinId = new DialoguePortraitSkinId();
			EmotionIds = Array.Empty<DialoguePortraitEmotionId>();
		}

		public DialogueTimelinePortraitParams(DialoguePortraitId id, DialoguePortraitDisplayType displayType, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] expressionIds)
		{
			Id = id;
			DisplayType = displayType;
			SkinId = skinId;
			EmotionIds = expressionIds;
		}
	}
}
