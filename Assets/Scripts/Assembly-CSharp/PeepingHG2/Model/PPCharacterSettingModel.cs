using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPCharacterSettingModel
	{
		public Dictionary<PPWeekday, PPCharacterWeekdaySettingModel> WeekdaySettingsDic;

		public PPCharacterSettingModel(List<PPDefaultCharacterWeekdaySetting> weekdaySettings)
		{
			WeekdaySettingsDic = weekdaySettings.ToDictionary((PPDefaultCharacterWeekdaySetting x) => x.Weekday, (PPDefaultCharacterWeekdaySetting x) => new PPCharacterWeekdaySettingModel(x));
		}

		public PPCharacterSettingModel(List<PPEventCharacterWeekdaySetting> weekdaySettings)
		{
			WeekdaySettingsDic = weekdaySettings.ToDictionary((PPEventCharacterWeekdaySetting x) => x.Weekday, (PPEventCharacterWeekdaySetting x) => new PPCharacterWeekdaySettingModel(x));
		}

		public List<PPCharacterPositionSettingModel> TryGetPositionSettingModelByActorId(string actorId)
		{
			List<PPCharacterPositionSettingModel> list = new List<PPCharacterPositionSettingModel>();
			foreach (KeyValuePair<PPWeekday, PPCharacterWeekdaySettingModel> item in WeekdaySettingsDic)
			{
				foreach (KeyValuePair<PPTimeOfDay, PPCharacterTimeOfDaySettingModel> item2 in item.Value.TimeOfDaySettingsDic)
				{
					foreach (PPCharacterPositionSettingModel positionSetting in item2.Value.PositionSettings)
					{
						if (positionSetting.ActorId == actorId)
						{
							list.Add(positionSetting);
						}
					}
				}
			}
			return list;
		}
	}
}
