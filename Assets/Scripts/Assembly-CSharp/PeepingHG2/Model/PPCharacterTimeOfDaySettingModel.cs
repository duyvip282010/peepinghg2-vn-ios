using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPCharacterTimeOfDaySettingModel
	{
		public PPTimeOfDay TimeOfDay;

		public List<PPCharacterPositionSettingModel> PositionSettings;

		public PPCharacterTimeOfDaySettingModel(PPDefaultCharacterTimeOfDaySetting setting)
		{
			TimeOfDay = setting.TimeOfDay;
			PositionSettings = setting.PositionSettings.Select((PPDefaultCharacterPositionSetting x) => new PPCharacterPositionSettingModel(x)).ToList();
		}

		public PPCharacterTimeOfDaySettingModel(PPEventCharacterTimeOfDaySetting setting)
		{
			TimeOfDay = setting.TimeOfDay;
			PositionSettings = setting.PositionSettings.Select((PPEventCharacterPositionSetting x) => new PPCharacterPositionSettingModel(x)).ToList();
		}
	}
}
