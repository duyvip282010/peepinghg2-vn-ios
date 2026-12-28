using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDefaultCharacterWeekdaySetting
	{
		public bool IsFoldoutForEditor;

		public PPWeekday Weekday;

		public List<PPDefaultCharacterTimeOfDaySetting> TimeOfDaySettings;

		public PPDefaultCharacterWeekdaySetting(PPWeekday weekday)
		{
			Weekday = weekday;
			TimeOfDaySettings = new List<PPDefaultCharacterTimeOfDaySetting>
			{
				new PPDefaultCharacterTimeOfDaySetting(PPTimeOfDay.Morning),
				new PPDefaultCharacterTimeOfDaySetting(PPTimeOfDay.Afternoon),
				new PPDefaultCharacterTimeOfDaySetting(PPTimeOfDay.Evening),
				new PPDefaultCharacterTimeOfDaySetting(PPTimeOfDay.Night)
			};
		}
	}
}
