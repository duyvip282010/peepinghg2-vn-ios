using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPEventCharacterTimeOfDaySetting
	{
		public bool IsFoldoutForEditor;

		public PPTimeOfDay TimeOfDay;

		public List<PPEventCharacterPositionSetting> PositionSettings;

		public PPEventCharacterTimeOfDaySetting(PPTimeOfDay timeOfDay)
		{
			TimeOfDay = timeOfDay;
			PositionSettings = new List<PPEventCharacterPositionSetting>();
		}
	}
}
