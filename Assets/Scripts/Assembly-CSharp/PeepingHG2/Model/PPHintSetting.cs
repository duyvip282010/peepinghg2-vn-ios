using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPHintSetting
	{
		public string ActorId;

		public List<string> ConditionIds;

		public string StoryId;

		public string HintId;

		public PPHintSetting(PPHintSettingRawData rawData)
		{
			ActorId = rawData.actor_id;
			ConditionIds = rawData.condition_ids.ToTrimmedList();
			StoryId = rawData.story_id;
			HintId = rawData.hint_id;
		}
	}
}
