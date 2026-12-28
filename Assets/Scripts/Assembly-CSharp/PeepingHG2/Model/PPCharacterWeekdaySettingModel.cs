using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPCharacterWeekdaySettingModel
	{
		public PPWeekday Weekday;

		public Dictionary<PPTimeOfDay, PPCharacterTimeOfDaySettingModel> TimeOfDaySettingsDic;

		public PPCharacterWeekdaySettingModel(PPDefaultCharacterWeekdaySetting setting)
		{
			Weekday = setting.Weekday;
			TimeOfDaySettingsDic = setting.TimeOfDaySettings.ToDictionary((PPDefaultCharacterTimeOfDaySetting x) => x.TimeOfDay, (PPDefaultCharacterTimeOfDaySetting x) => new PPCharacterTimeOfDaySettingModel(x));
		}

		public PPCharacterWeekdaySettingModel(PPEventCharacterWeekdaySetting setting)
		{
			Weekday = setting.Weekday;
			TimeOfDaySettingsDic = setting.TimeOfDaySettings.ToDictionary((PPEventCharacterTimeOfDaySetting x) => x.TimeOfDay, (PPEventCharacterTimeOfDaySetting x) => new PPCharacterTimeOfDaySettingModel(x));
		}
	}
}
