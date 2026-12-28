using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPEventCharacterSetting
	{
		public bool IsFoldoutForEditor;

		public string EventId;

		public List<PPEventCharacterWeekdaySetting> WeekdaySettings;

		public PPEventCharacterSetting(string eventId)
		{
			EventId = eventId;
			WeekdaySettings = new List<PPEventCharacterWeekdaySetting>
			{
				new PPEventCharacterWeekdaySetting(PPWeekday.Monday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Tuesday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Wednesday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Thursday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Friday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Saturday),
				new PPEventCharacterWeekdaySetting(PPWeekday.Sunday)
			};
		}
	}
}
