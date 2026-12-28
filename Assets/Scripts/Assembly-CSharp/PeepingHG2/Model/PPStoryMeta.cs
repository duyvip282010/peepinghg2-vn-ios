using System;
using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPStoryMeta
	{
		public int Id;

		public string NextEventId;

		public string NextConditionIds;

		public PPStoryNeedMeta NeedMeta;

		public string TriggerId;

		public int TriggerTimes;

		public string StoryId;

		public PPLocationType ArriveLocationType;

		public List<string> MonitorIds;

		public PPStoryMeta(PPStoryMetaRawData rawData)
		{
			Id = rawData.id;
			NextEventId = rawData.next_event_id;
			NextConditionIds = rawData.next_condition_ids;
			NeedMeta = new PPStoryNeedMeta(rawData);
			TriggerId = rawData.trigger_id;
			TriggerTimes = rawData.trigger_times;
			StoryId = rawData.story_id;
			ArriveLocationType = ParseArriveLocation(rawData);
			MonitorIds = (from x in rawData.monitor_ids.ToTrimmedList()
				where !string.IsNullOrEmpty(x)
				select x).ToList();
		}

		private static PPLocationType ParseArriveLocation(PPStoryMetaRawData rawData)
		{
			if (string.IsNullOrWhiteSpace(rawData.arrive_location_id))
			{
				return PPLocationType.None;
			}
			if (Enum.TryParse<PPLocationType>(rawData.arrive_location_id.Trim(), out var result))
			{
				return result;
			}
			PPLog.Error($"[Story] 列 {rawData.id} 的 arrive_location_id '{rawData.arrive_location_id}' 不是合法的 PPLocationType 名稱，視為空白（不可通行）");
			return PPLocationType.None;
		}
	}
}
