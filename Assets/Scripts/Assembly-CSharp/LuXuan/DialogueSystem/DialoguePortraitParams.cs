namespace LuXuan.DialogueSystem
{
	public class DialoguePortraitParams
	{
		public DialoguePortraitId PortraitId { get; set; }

		public DialoguePortraitType PortraitType { get; set; }

		public string PortraitAssetPath { get; set; }

		public DialoguePortraitDisplayType DisplayType { get; set; }

		public DialoguePortraitSkinId SkinId { get; set; }

		public DialoguePortraitEmotionId[] EmotionIds { get; set; }

		public DialoguePortraitParams()
		{
		}

		public DialoguePortraitParams(DialoguePortraitId portraitId, DialoguePortraitDisplayType displayType, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			PortraitId = portraitId;
			DisplayType = displayType;
			SkinId = skinId;
			EmotionIds = emotionIds;
		}

		public DialoguePortraitParams(DialoguePortraitId portraitId, DialoguePortraitType portraitType, string portraitAssetPath, DialoguePortraitDisplayType displayType, DialoguePortraitSkinId skinId, DialoguePortraitEmotionId[] emotionIds)
		{
			PortraitId = portraitId;
			PortraitType = portraitType;
			PortraitAssetPath = portraitAssetPath;
			DisplayType = displayType;
			SkinId = skinId;
			EmotionIds = emotionIds;
		}

		public override string ToString()
		{
			string[] array = new string[EmotionIds.Length];
			for (int i = 0; i < EmotionIds.Length; i++)
			{
				array[i] = EmotionIds[i];
			}
			return $"Id: {PortraitId}, Type: {PortraitType}, Asset Path: {PortraitAssetPath}, " + string.Format("Display Type: {0}, Skin Id: {1}, Emotion Ids: {2}", DisplayType, SkinId, string.Join(", ", array));
		}
	}
}
