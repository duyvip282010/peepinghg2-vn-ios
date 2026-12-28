using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPStoryNeedModel
	{
		public List<string> EventIds { get; private set; }

		public List<string> KeyIds { get; private set; }

		public List<string> ConditionIds { get; private set; }

		public List<string> SkipConditions { get; private set; }

		public List<string> ItemIds { get; private set; }

		public List<string> SkipItemIds { get; private set; }

		public bool HasWeekday { get; private set; }

		public List<PPWeekday> Weekdays { get; private set; }

		public bool HasTimeOfDay { get; private set; }

		public List<PPTimeOfDay> TimeOfDays { get; private set; }

		public bool HasLocationType { get; private set; }

		public PPLocationType LocationType { get; private set; }

		public bool IsMonitor { get; private set; }

		public List<string> MonitorIds { get; private set; }

		public static PPStoryNeedModel Create(PPStoryNeedMeta meta, List<string> monitorIds = null)
		{
			return new PPStoryNeedModel(meta, monitorIds);
		}

		private PPStoryNeedModel(PPStoryNeedMeta meta, List<string> monitorIds)
		{
			EventIds = meta.EventIds;
			KeyIds = meta.KeyIds;
			ConditionIds = meta.Conditions;
			SkipConditions = meta.SkipConditions;
			ItemIds = meta.ItemIds;
			SkipItemIds = meta.SkipItemIds;
			HasWeekday = meta.HasWeekday;
			Weekdays = meta.Weekdays;
			HasTimeOfDay = meta.HasTimeOfDay;
			TimeOfDays = meta.TimeOfDays;
			HasLocationType = meta.HasLocationType;
			LocationType = meta.LocationType;
			IsMonitor = meta.IsMonitor;
			MonitorIds = monitorIds ?? new List<string>();
		}
	}
}
