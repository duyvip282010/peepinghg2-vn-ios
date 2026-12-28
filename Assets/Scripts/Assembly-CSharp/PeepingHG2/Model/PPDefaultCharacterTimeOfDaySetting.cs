using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDefaultCharacterTimeOfDaySetting
	{
		public bool IsFoldoutForEditor;

		public PPTimeOfDay TimeOfDay;

		public List<PPDefaultCharacterPositionSetting> PositionSettings;

		public PPDefaultCharacterTimeOfDaySetting(PPTimeOfDay timeOfDay)
		{
			TimeOfDay = timeOfDay;
			PositionSettings = new List<PPDefaultCharacterPositionSetting>();
		}
	}
}
