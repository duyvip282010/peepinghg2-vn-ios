using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDefaultCharacterSetting
	{
		public bool IsFoldoutForEditor;

		public int Chapter;

		public int Part;

		public List<PPDefaultCharacterWeekdaySetting> WeekdaySettings;

		public PPDefaultCharacterSetting(int chapter, int part)
		{
			Chapter = chapter;
			Part = part;
			WeekdaySettings = new List<PPDefaultCharacterWeekdaySetting>
			{
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Monday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Tuesday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Wednesday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Thursday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Friday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Saturday),
				new PPDefaultCharacterWeekdaySetting(PPWeekday.Sunday)
			};
		}
	}
}
