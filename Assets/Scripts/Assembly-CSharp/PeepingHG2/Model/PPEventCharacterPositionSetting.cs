using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPEventCharacterPositionSetting : PPDefaultCharacterPositionSetting
	{
		public List<string> SkipConditionIds;

		public List<string> NeedKeyIds;

		public List<string> ItemIds;

		public List<string> SkipItemIds;

		public PPEventCharacterPositionSetting(PPEventCharacterSettingRawData rawData, PPLocationType locationType)
			: base(rawData, locationType)
		{
			SkipConditionIds = rawData.skip_condition_ids.ToTrimmedList();
			NeedKeyIds = rawData.need_key_ids.ToTrimmedList();
			ItemIds = rawData.item_id.ToTrimmedList();
			SkipItemIds = rawData.skip_item_id.ToTrimmedList();
		}
	}
}
