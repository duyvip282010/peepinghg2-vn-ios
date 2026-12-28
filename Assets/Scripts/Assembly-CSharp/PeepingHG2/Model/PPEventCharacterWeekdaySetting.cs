using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPEventCharacterWeekdaySetting
	{
		public bool IsFoldoutForEditor;

		public PPWeekday Weekday;

		public List<PPEventCharacterTimeOfDaySetting> TimeOfDaySettings;

		public PPEventCharacterWeekdaySetting(PPWeekday weekday)
		{
			Weekday = weekday;
			TimeOfDaySettings = new List<PPEventCharacterTimeOfDaySetting>
			{
				new PPEventCharacterTimeOfDaySetting(PPTimeOfDay.Morning),
				new PPEventCharacterTimeOfDaySetting(PPTimeOfDay.Afternoon),
				new PPEventCharacterTimeOfDaySetting(PPTimeOfDay.Evening),
				new PPEventCharacterTimeOfDaySetting(PPTimeOfDay.Night)
			};
		}
	}
}
