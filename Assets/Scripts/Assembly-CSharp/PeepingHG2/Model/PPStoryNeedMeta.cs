using System;
using System.Collections.Generic;
using Common.Utilities;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPStoryNeedMeta
	{
		public List<string> EventIds;

		public List<string> KeyIds;

		public List<string> Conditions;

		public List<string> SkipConditions;

		public List<string> ItemIds;

		public List<string> SkipItemIds;

		public List<PPWeekday> Weekdays;

		public bool HasWeekday;

		public List<PPTimeOfDay> TimeOfDays;

		public bool HasTimeOfDay;

		public PPLocationType LocationType;

		public bool HasLocationType;

		public bool IsMonitor;

		public PPStoryNeedMeta(PPStoryMetaRawData rawData)
		{
			EventIds = rawData.need_event_ids.ToTrimmedList();
			KeyIds = rawData.need_key_ids.ToTrimmedList();
			Conditions = rawData.condition_ids.ToTrimmedList();
			SkipConditions = rawData.skip_condition_ids.ToTrimmedList();
			ItemIds = rawData.item_id.ToTrimmedList();
			SkipItemIds = rawData.skip_item_id.ToTrimmedList();
			Weekdays = new List<PPWeekday>();
			if (string.IsNullOrEmpty(rawData.weekday))
			{
				HasWeekday = false;
			}
			else
			{
				HasWeekday = true;
				string[] array = new string[7] { "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日" };
				foreach (string item in ReadGoogleSheets.SplitTokens(rawData.weekday))
				{
					int num = Array.IndexOf(array, item.Trim());
					PPWeekday result;
					if (num >= 0)
					{
						Weekdays.Add((PPWeekday)num);
					}
					else if (Enum.TryParse<PPWeekday>(item.Trim(), out result))
					{
						Weekdays.Add(result);
					}
				}
			}
			TimeOfDays = new List<PPTimeOfDay>();
			if (string.IsNullOrEmpty(rawData.time_of_day))
			{
				HasTimeOfDay = false;
			}
			else
			{
				HasTimeOfDay = true;
				string[] array2 = new string[4] { "早上", "下午", "晚上", "深夜" };
				foreach (string item2 in ReadGoogleSheets.SplitTokens(rawData.time_of_day))
				{
					int num2 = Array.IndexOf(array2, item2.Trim());
					PPTimeOfDay result2;
					if (num2 >= 0)
					{
						TimeOfDays.Add((PPTimeOfDay)num2);
					}
					else if (Enum.TryParse<PPTimeOfDay>(item2.Trim(), out result2))
					{
						TimeOfDays.Add(result2);
					}
				}
			}
			if (string.IsNullOrEmpty(rawData.location_id))
			{
				HasLocationType = false;
				LocationType = PPLocationType.None;
			}
			else
			{
				HasLocationType = true;
				LocationType = (PPLocationType)Enum.Parse(typeof(PPLocationType), rawData.location_id);
			}
			IsMonitor = rawData.is_monitor;
		}
	}
}
