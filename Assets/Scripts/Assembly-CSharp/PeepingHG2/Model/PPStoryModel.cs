using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPStoryModel
	{
		public int Id { get; private set; }

		public string EventId { get; private set; }

		public string NextEventId { get; private set; }

		public List<string> NextConditionIds { get; private set; }

		public string TriggerId { get; private set; }

		public int TriggerTimes { get; private set; }

		public List<string> StoryIds { get; private set; }

		public PPStoryNeedModel NeedModel { get; private set; }

		public PPLocationType ArriveLocationType { get; private set; }

		public bool HasArriveLocation => ArriveLocationType != PPLocationType.None;

		public List<string> MonitorIds => NeedModel.MonitorIds;

		public static PPStoryModel Create(PPStoryMeta meta, string eventId)
		{
			return new PPStoryModel(meta, eventId);
		}

		private PPStoryModel(PPStoryMeta meta, string eventId)
		{
			Id = meta.Id;
			EventId = eventId;
			NextEventId = meta.NextEventId;
			NextConditionIds = meta.NextConditionIds.ToTrimmedList();
			ArriveLocationType = meta.ArriveLocationType;
			TriggerId = meta.TriggerId;
			TriggerTimes = 0;
			StoryIds = new List<string>();
			while (StoryIds.Count < meta.TriggerTimes + 1)
			{
				StoryIds.Add("");
			}
			if (StoryIds.Count == 0)
			{
				StoryIds.Add(meta.StoryId);
			}
			else
			{
				StoryIds[meta.TriggerTimes] = meta.StoryId;
			}
			NeedModel = PPStoryNeedModel.Create(meta.NeedMeta, meta.MonitorIds);
		}

		public string GetStoryId(bool triggerTimesPlus = true)
		{
			string result = StoryIds[TriggerTimes];
			if ((TriggerTimes < StoryIds.Count - 1) & triggerTimesPlus)
			{
				TriggerTimes++;
			}
			return result;
		}
	}
}
